using System.Collections.Generic;
using Prone.Sim;
using UnityEngine;

namespace Prone
{
    /// <summary>
    /// What is seen by whoever plays here: through the eyes of whoever is late, in a room or down at their hands, or the same room as Death sees it. All
    /// of it is pictures (Art/AccidentProne), put together from the room and a piece for each thing in it.
    /// </summary>
    public sealed class ProneView
    {
        const float Fov = 74f;
        /// <summary>How long your hands take for one round of the work in each room.</summary>
        static readonly float[] round = { 0.62f, 1.25f, 1.1f, 1.5f };
        static readonly string[] poses = { "death-you-1", "death-you0", "death-you1", "death-youwork" };
        static readonly float[] poseFar = { 3.3f, 3.3f, 3.3f, 4.0f };

        public readonly Camera Camera;
        /// <summary>Whoever plays here is late for work, and not Death.</summary>
        public bool Late { get; private set; }
        /// <summary>How the half has ended, and for how long that is seen.</summary>
        public How End { get; private set; }
        public float Since { get; private set; }
        /// <summary>Death is right behind them: how clearly that shows in whatever is shiny. Scared: something has just creaked.</summary>
        public float Glass { get; private set; }
        public float Scared { get; private set; }
        /// <summary>At work, in seconds.</summary>
        public float Work { get; private set; }

        readonly int who;
        readonly ProneFilm film;
        readonly Material paint, glue;
        readonly Sheet room, above;
        readonly Sheet[] near = new Sheet[2];
        readonly Dictionary<string, Texture2D> pictures = new Dictionary<string, Texture2D>();
        readonly Queue<string> later = new Queue<string>();
        readonly float[] off = new float[Rules.All], pose = new float[4];
        readonly string[,] roomNames = new string[Rules.All, 4], deathNames = new string[Rules.All, 4];
        readonly string[,,] messNames = new string[Rules.AllMess, 2, 2];

        Match sim;
        Shot shot, from;
        float now, head0, walk0, drift0, yaw0, pitch0;
        int fell = -1;
        Room where;

        struct Shot { public float Yaw, Pitch, Fov, Roll, Flat, Zoom, Shift, Next, Blur, Rush, Lit, Fade, Fear, Cold, White; }

        static readonly int eyeId = Shader.PropertyToID("_Eye"), areaId = Shader.PropertyToID("_Area"), lookId = Shader.PropertyToID("_Look"), lieId = Shader.PropertyToID("_Lie"), lightId = Shader.PropertyToID("_Light"), dustId = Shader.PropertyToID("_Dust");

        /// <param name="who">Who plays here, or -1 for somebody who only watches: they see what whoever is late sees.</param>
        public ProneView(Transform world, Match g, int who)
        {
            this.who = who;
            Camera = Make.Cam(world, "Camera", Color.black);
            Camera.cullingMask = 0;
            Camera.GetComponent<PostFx>().enabled = false; // it has a film of its own
            film = Camera.gameObject.AddComponent<ProneFilm>();
            film.Paint = paint = new Material(Resources.Load<Shader>("AccidentProne/ProneFilm")) { hideFlags = HideFlags.DontSave };
            glue = new Material(Resources.Load<Shader>("AccidentProne/PronePiece")) { hideFlags = HideFlags.DontSave };
            room = new Sheet(glue, ProneBoxes.Wide, ProneBoxes.High, "Prone room"); above = new Sheet(glue, ProneBoxes.DeathWide, ProneBoxes.DeathHigh, "Prone above");
            for (int i = 0; i < 2; i++) near[i] = new Sheet(glue, ProneBoxes.CloseWide, ProneBoxes.CloseHigh, "Prone hands " + i);
            for (int i = 0; i < Rules.All; i++) for (int k = 0; k < 4; k++) { string t = ProneBoxes.Things[i] + k / 2 + k % 2; roomNames[i, k] = Name(i / Rules.PerRoom, "room-" + t); deathNames[i, k] = Name(i / Rules.PerRoom, "death-" + t); }
            for (int i = 0; i < Rules.AllMess; i++) for (int k = 0; k < 2; k++) { messNames[i, k, 0] = Name(i / Rules.MessPerRoom, "room-" + ProneBoxes.Mess[i] + "-" + k); messNames[i, k, 1] = Name(i / Rules.MessPerRoom, "death-" + ProneBoxes.Mess[i] + "-" + k); }
            Reset(g);
        }

        static string Name(int room, string what) => ProneBoxes.Rooms[room] + "/" + what;

        public void Destroy()
        {
            pictures.Clear(); later.Clear();
            room.Destroy(); above.Destroy(); near[0].Destroy(); near[1].Destroy();
            if (paint != null) Object.Destroy(paint);
            if (glue != null) Object.Destroy(glue);
        }

        Texture2D Get(string name)
        {
            if (!pictures.TryGetValue(name, out var t)) pictures[name] = t = Resources.Load<Texture2D>("AccidentProne/" + name);
            return t;
        }

        // ---------------------------------------------------------------- what happens

        /// <summary>A half begins, or it turns out that it's another game altogether.</summary>
        public void Reset(Match g)
        {
            sim = g; Late = who < 0 || g.Late == who; End = How.None; Since = Glass = Scared = 0f; fell = -1; shot = new Shot { Fov = Fov, Zoom = 1f, Lit = 1f };
            for (int i = 0; i < off.Length; i++) off[i] = g.Items[i].Off ? 1f : 0f;
            Before(g);
            if (g.Phase == Phase.Between || g.Over) { End = g.Scores[g.Half].How; fell = (int)g.Scores[g.Half].By; where = g.You.Room; Since = 9f; }

            // What they'll see first is there at once. Everything else comes while that is looked at
            foreach (string n in Needed(g, Late, (int)(Late ? g.You.Room : g.It.Room))) Get(n);
            later.Clear();
            for (int r = 0; r < Rules.Rooms; r++) foreach (string n in Needed(g, Late, r)) if (!pictures.ContainsKey(n)) later.Enqueue(n);
            for (int r = 0; r < Rules.Rooms; r++) foreach (string n in Needed(g, !Late, r)) if (!pictures.ContainsKey(n)) later.Enqueue(n);
        }

        IEnumerable<string> Needed(Match g, bool late, int r)
        {
            yield return Name(r, late ? "room" : "death");
            for (int i = r * Rules.PerRoom; i < (r + 1) * Rules.PerRoom; i++)
            {
                if (!g.Items[i].Here) continue;
                int k = g.Items[i].Second ? 2 : 0;
                yield return (late ? roomNames : deathNames)[i, k];
                if (g.Items[i].Armed) yield return (late ? roomNames : deathNames)[i, k + 1];
            }
            for (int i = r * Rules.MessPerRoom; i < (r + 1) * Rules.MessPerRoom; i++) { string n = messNames[i, g.Mess >> i & 1, late ? 0 : 1]; if (ProneBoxes.All.ContainsKey(n)) yield return n; }
            if (!late) { foreach (string p in poses) yield return Name(r, p); yield break; }
            yield return Name(r, "close");
            for (int i = 0; i < ProneBoxes.Frames[r]; i++)
            {
                if (i > 0) yield return Name(r, "close-" + i);
                string d = Name(r, "close-death" + i);
                if (ProneBoxes.All.ContainsKey(d)) yield return d;
            }
        }

        ResourceRequest coming;
        string called;
        void Load()
        {
            if (coming != null) { if (!coming.isDone) return; pictures[called] = coming.asset as Texture2D; coming = null; }
            while (later.Count > 0) { called = later.Dequeue(); if (pictures.ContainsKey(called)) continue; coming = Resources.LoadAsync<Texture2D>("AccidentProne/" + called); return; }
        }

        /// <summary>How it was a step ago.</summary>
        public void Before(Match g) { head0 = g.You.Head; walk0 = g.You.Away ? g.You.Walk : 0f; drift0 = g.It.Away ? g.It.Drift : 0f; yaw0 = g.You.Yaw; pitch0 = g.You.Pitch; }

        public void Happen(Match g, in Prone.Sim.Event e)
        {
            switch (e.Kind)
            {
                case Ev.Begin: Reset(g); break;
                case Ev.Creak: if (Late) Scared = 1f; break;
                case Ev.End: End = (How)e.N; fell = End == How.Dead ? (int)g.Scores[e.Half].By : -1; Since = 0f; from = shot; where = g.You.Room; break;
            }
        }

        // ---------------------------------------------------------------- what it looks like

        static float Ramp(float a, float b, float x) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(a, b, x));

        /// <param name="gaze">Where the eyes of whoever plays here look: their hands know that before the game does.</param>
        /// <param name="blend">How far it is from the step before to this one.</param>
        public void Draw(Match g, Vector2? gaze, float blend, float dt)
        {
            sim = g; now += dt; Load();
            if (End != How.None) Since += dt;
            var y = g.You; var d = g.It;
            bool day = End == How.None;
            Glass = Mathf.MoveTowards(Glass, day && g.Behind ? 1f : 0f, dt / 0.45f); Scared = Mathf.Max(0f, Scared - dt / 3f);
            for (int i = 0; i < off.Length; i++) off[i] = Mathf.MoveTowards(off[i], g.Items[i].Off ? 1f : 0f, dt / 0.12f);
            int seen = y.Away || y.Room != d.Room || !day ? -1 : y.Head > 0.5f ? 3 : y.Yaw < -20f ? 0 : y.Yaw > 20f ? 2 : 1;
            for (int i = 0; i < 4; i++) pose[i] = Mathf.MoveTowards(pose[i], i == seen ? 1f : 0f, dt / 0.14f);
            if (y.Head >= 1f && y.Head == head0 && g.Held[g.Late].Work && day) Work += dt;

            float bobX = Mathf.Sin(now * 0.7f) * 0.25f, bobY = Mathf.Sin(now * 1.13f) * 0.18f;
            var s = new Shot { Yaw = bobX, Pitch = -8f + bobY, Fov = Fov, Zoom = 1f, Lit = 1f, Fade = 1f };
            if (!day) Ending(ref s, bobX, bobY);
            else if (Late)
            {
                float k = y.Away ? Mathf.Lerp(walk0, y.Walk, blend) : 1f, h = Mathf.Lerp(head0, y.Head, blend);
                int r = y.Away && k > 0.5f ? y.To : (int)y.Room;
                if (h < 0.9f) Around(r);
                Hands(r, Glass, ref s);
                float e = Mathf.SmoothStep(0f, 1f, h), yaw = gaze?.x ?? Mathf.Lerp(yaw0, y.Yaw, blend), pitch = gaze?.y ?? Mathf.Lerp(pitch0, y.Pitch, blend);
                float sway = y.Away ? Mathf.Sin(now * 13f) * 0.6f : 0f, step = y.Away ? Mathf.Abs(Mathf.Sin(now * 6.5f)) * 1.2f : 0f;
                s.Yaw = yaw * (1f - e) + bobX + sway; s.Pitch = Mathf.Lerp(pitch, -30f, e) + bobY + step;
                s.Fov = Mathf.Lerp(Fov, 58f, e) - (y.Away && k < 0.5f ? 10f * Ramp(0f, 0.4f, k) : 0f);
                s.Flat = Ramp(0.38f, 0.62f, h); s.Zoom = 1.02f + 0.16f * (1f - Ramp(0.4f, 1f, h)) + bobY * 0.006f; s.Shift = (1f - h) * 0.1f;
                s.Blur = h <= 0f || h >= 1f ? 0f : Mathf.Sin(Mathf.PI * h) * 0.3f;
                s.Fade = y.Away ? 1f - Ramp(0.06f, 0.36f, k) + Ramp(0.8f, 1f, k) : 1f; s.Fear = Scared * 0.7f + (h > 0.5f ? Glass * 0.35f : 0f);
            }
            else
            {
                float k = d.Away ? Mathf.Lerp(drift0, d.Drift, blend) : 1f;
                int r = d.Away && k > 0.5f ? d.To : (int)d.Room;
                Above(r, r == (int)d.Room);
                s.Flat = 1f; s.Cold = 0.28f; s.Zoom = d.Away && k < 0.5f ? 1f + 0.25f * Ramp(0f, 0.4f, k) : 1f;
                s.Rush = d.Away ? 0.3f * Mathf.Sin(Mathf.PI * k) : 0f; s.Fade = d.Away ? 1f - Ramp(0.15f, 0.42f, k) + Ramp(0.62f, 1f, k) : 1f;
            }
            Paint(s);
        }

        /// <summary>Whatever it was, both see it from where they stood.</summary>
        void Ending(ref Shot s, float bobX, float bobY)
        {
            float t = Since;
            Around((int)where);
            if (End == How.Dead && fell >= 0)
            {
                var to = sim.At(fell, true);
                if (t < 2f)
                {
                    float k = Ramp(0.02f, 0.3f, t), r = Mathf.Max(0f, t - 0.34f) / 0.38f;
                    if (Late && t < 0.1f) { Hands((int)where, Glass, ref s); s.Zoom = 1.02f; s.Flat = 1f - Ramp(0f, 0.1f, t); }
                    s.Yaw = Mathf.Lerp(from.Yaw * 0.3f, to.X, k); s.Pitch = Mathf.Lerp(-26f, Mathf.Clamp(to.Y, -50f, 30f), k); s.Fov = Mathf.Max(20f, Fov - 52f * r * r);
                    s.Roll = Mathf.Sin(t * 60f) * 0.8f * Ramp(0.3f, 0.7f, t); s.Rush = Mathf.Min(r, 1f) * 0.5f; s.Blur = k > 0f && k < 1f ? 0.2f * Mathf.Sin(Mathf.PI * k) : 0f;
                    s.Lit = 1f + 0.5f * Ramp(0.3f, 0.7f, t); s.Fade = t > 0.72f ? 0f : 1f;
                }
                else { s.Yaw = to.X + bobX; s.Pitch = Mathf.Clamp(to.Y, -36f, 14f) + bobY; s.Fov = 60f; s.Cold = 0.55f; s.Fade = 0.28f * Ramp(0f, 0.8f, t - 2f); }
                return;
            }
            bool late = End == How.Late;
            s.Yaw = Mathf.Lerp(Late ? from.Yaw : 0f, bobX, Ramp(0f, 0.6f, t)); s.Cold = late ? Ramp(0f, 1f, t) * 0.5f : 0f;
            s.White = End == How.Out ? Ramp(0.1f, 0.9f, t) * (1f - Ramp(1.1f, 1.9f, t)) * 0.95f : 0f; s.Fade = 1f - 0.72f * Ramp(0.9f, 1.9f, t);
        }

        /// <summary>The room they are in, with everything in it.</summary>
        void Around(int r)
        {
            room.Begin(Get(Name(r, "room")));
            Things(room, r, roomNames, 0);
            room.Sort(); room.Show();
        }

        /// <summary>The same as Death sees it, and them in it.</summary>
        void Above(int r, bool them)
        {
            above.Begin(Get(Name(r, "death")));
            Things(above, r, deathNames, 1);
            if (them) for (int i = 0; i < 4; i++) if (pose[i] > 0f) Put(above, Name(r, poses[i]), pose[i], poseFar[i]);
            above.Sort(); above.Show();
        }

        void Put(Sheet to, string name, float much, float far) { if (much > 0f && ProneBoxes.All.TryGetValue(name, out var box)) to.Put(Get(name), box, much, far); }

        void Things(Sheet to, int r, string[,] names, int side)
        {
            for (int i = r * Rules.PerRoom; i < (r + 1) * Rules.PerRoom; i++)
            {
                if (!sim.Items[i].Here) continue;
                int k = sim.Items[i].Second ? 2 : 0;
                Put(to, names[i, k], 1f - off[i], ProneBoxes.Far[i, side * 4 + k]); Put(to, names[i, k + 1], off[i], ProneBoxes.Far[i, side * 4 + k + 1]);
            }
            for (int i = r * Rules.MessPerRoom; i < (r + 1) * Rules.MessPerRoom; i++) { int k = sim.Mess >> i & 1; Put(to, messNames[i, k, side], 1f, ProneBoxes.MessFar[i, side * 2 + k]); }
        }

        /// <summary>Your hands at work: two moments of it, and how far it is from one to the next. Whoever is behind you shows in whatever is shiny.</summary>
        void Hands(int r, float glass, ref Shot s)
        {
            int n = ProneBoxes.Frames[r];
            float x = Mathf.Repeat(Work / round[r], 1f) * n;
            int i = (int)x % n;
            glass = Mathf.Round(glass * 8f) / 8f;
            Moment(near[0], r, i, glass);
            if (!near[0].Is(near[0]) && near[0].Is(near[1])) near[0].Swap(near[1]);
            near[0].Show();
            Moment(near[1], r, (i + 1) % n, glass); near[1].Show();
            s.Next = Ramp(0.2f, 0.8f, x - (int)x);
        }

        void Moment(Sheet to, int r, int i, float glass)
        {
            to.Begin(Get(Name(r, "close")));
            if (i > 0) Put(to, Name(r, "close-" + i), 1f, 2f);
            string own = Name(r, "close-death" + i);
            Put(to, ProneBoxes.All.ContainsKey(own) ? own : Name(r, "close-death0"), glass, 1f);
        }

        void Paint(in Shot s)
        {
            shot = s;
            float aspect = Mathf.Max(0.1f, Camera.aspect);
            paint.SetTexture("_Room", room.Picture);
            bool hands = Late && s.Flat > 0f;
            paint.SetTexture("_Flat", hands ? near[0].Picture : above.Picture); paint.SetTexture("_Flat2", hands ? near[1].Picture : above.Picture);
            paint.SetVector(eyeId, new Vector4(s.Yaw * Mathf.Deg2Rad, s.Pitch * Mathf.Deg2Rad, Mathf.Tan(s.Fov * 0.5f * Mathf.Deg2Rad), aspect));
            paint.SetVector(areaId, new Vector4(ProneBoxes.Side, ProneBoxes.Low, ProneBoxes.Top - ProneBoxes.Low, s.Roll * Mathf.Deg2Rad));
            paint.SetVector(lookId, new Vector4(s.Flat, s.Blur, s.Rush, s.Next)); paint.SetVector(lieId, new Vector4(s.Zoom, s.Shift, s.Cold, s.Fear));
            float dots = Mathf.Max(1, Camera.pixelHeight);
            paint.SetVector(lightId, new Vector4(s.Lit, s.Fade, s.White, dots / Mathf.Max(1f, Mathf.Round(dots / 900f)))); paint.SetVector(dustId, new Vector4(NightFilm.Flicker ? Mathf.Floor(now * 24f) % 97f : 0f, 0f, 0f, 0f));
        }

        // ---------------------------------------------------------------- where things are on the screen: 0 to 1, from the top left

        /// <summary>Somewhere in the room round whoever is late, in degrees.</summary>
        public bool Spot(float x, float y, out Vector2 at)
        {
            float a = (x - shot.Yaw) * Mathf.Deg2Rad, b = y * Mathf.Deg2Rad, c = Mathf.Cos(shot.Pitch * Mathf.Deg2Rad), s = Mathf.Sin(shot.Pitch * Mathf.Deg2Rad), k = Mathf.Tan(shot.Fov * 0.5f * Mathf.Deg2Rad);
            float right = Mathf.Cos(b) * Mathf.Sin(a), ahead = Mathf.Cos(b) * Mathf.Cos(a), up = Mathf.Sin(b), far = ahead * c + up * s, high = up * c - ahead * s;
            at = far < 0.05f ? Vector2.zero : new Vector2(right / far / k * 0.5f + 0.5f, 0.5f - high / far / k * Camera.aspect * 0.5f);
            return far >= 0.05f;
        }

        /// <summary>A dot of Death's picture.</summary>
        public Vector2 Flat(float x, float y)
        {
            float k = Camera.aspect / 1.7778f, u = x / ProneBoxes.DeathWide * 2f - 1f, v = y / ProneBoxes.DeathHigh * 2f - 1f;
            if (k > 1f) v *= k; else u /= k;
            return new Vector2(u * 0.5f + 0.5f, v * 0.5f + 0.5f);
        }

        /// <summary>A thing as whoever plays here sees it now, on the screen of the HUD.</summary>
        public bool Box(int thing, out Rect r)
        {
            bool o = sim.Items[thing].Off;
            if (Late) return Box(sim.At(thing, o), out r);
            var q = ProneBoxes.Spots[thing * 4 + (sim.Items[thing].Second ? 2 : 0) + (o ? 1 : 0)];
            Vector2 a = Flat(q.xMin, q.yMin), b = Flat(q.xMax, q.yMax);
            r = Rect.MinMaxRect(a.x * UI.W, a.y * UI.H, b.x * UI.W, b.y * UI.H);
            return true;
        }

        public bool Box(in Spot s, out Rect r)
        {
            r = default;
            float a = 9f, b = 9f, c = -9f, d = -9f;
            for (int i = 0; i < 9; i++)
            {
                if (!Spot(s.X + s.W * (i % 3 - 1), s.Y + s.H * (i / 3 - 1), out var at)) return false;
                a = Mathf.Min(a, at.x); b = Mathf.Min(b, at.y); c = Mathf.Max(c, at.x); d = Mathf.Max(d, at.y);
            }
            r = Rect.MinMaxRect(a * UI.W, b * UI.H, c * UI.W, d * UI.H);
            return true;
        }
    }
}
