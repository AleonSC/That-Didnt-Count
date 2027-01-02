using System.Collections.Generic;
using Prone.Sim;
using UnityEngine;

namespace Prone
{
    /// <summary>
    /// What is written on the screen of Accident Prone: the clock, the four chores, and for Death what it can nudge. Whoever is late is never told that
    /// something is wrong, or what: they have to see it. [Space] in a sentence is a key.
    /// </summary>
    public sealed class ProneHud
    {
        static readonly Color cream = Rgb(0xf4efe2), blue = Rgb(0x8fc4ff), red = Rgb(0xff7a5c);
        static Color Rgb(int c) => new Color((c >> 16 & 255) / 255f, (c >> 8 & 255) / 255f, (c & 255) / 255f);
        static Color Thin(Color c, float a) => new Color(c.r, c.g, c.b, c.a * a);

        static readonly string[] chores = { "Brush teeth", "Get dressed", "Make toast", "Find keys" }, verbs = { "brush your teeth", "get dressed", "make toast", "find your keys" }, rooms = { "Bathroom", "Bedroom", "Kitchen", "Hall" };
        static readonly string[] names =
        {
            "Soap", "Hair dryer", "Medicine cabinet", "Heater", "Candle", "Drain cleaner", "Suitcase", "Ceiling fan", "Bedside lamp", "Iron", "Marbles", "Dumbbell",
            "Tea towel", "Bowling ball", "Knives", "Kettle", "Frying pan", "Banana", "Roller skate", "Sword", "Grandfather clock", "Umbrella", "Extension lead", "Fuse box",
        };
        static readonly string[,] ends =
        {
            { "You slipped", "on the soap. Of all things." }, { "You were electrocuted", "by a hair dryer in the sink." }, { "You were flattened", "by the medicine cabinet. Ironic." },
            { "You were toasted", "by the heater. Warm feet, at least." }, { "You went up in flames", "over a scented candle." }, { "You gargled drain cleaner", "Minty fresh." },
            { "You were flattened", "by your own suitcase. Bon voyage." }, { "You were sliced", "by your biggest fan." }, { "You were toasted", "by a lamp that fell over." },
            { "You were ironed out", "Not a crease on you." }, { "You lost your marbles", "and then your footing." }, { "You were flattened", "by the dumbbell you never used." },
            { "You were toasted", "by a tea towel. The bread was fine." }, { "You were bowled over", "by a ball off the shelf. Strike!" }, { "You were skewered", "by the whole knife block." },
            { "You were boiled", "by the kettle. No milk, no sugar." }, { "You were flattened", "by a frying pan. Bonk." }, { "You slipped", "on a banana peel. A classic." },
            { "You rolled away", "on one roller skate." }, { "You were skewered", "by a sword that was only for show." }, { "Your time was up", "and the grandfather clock agreed." },
            { "You ran out of luck", "Never open an umbrella indoors." }, { "You tripped", "over an extension lead. Shocking." }, { "You blew a fuse", "and it blew back." },
        };

        readonly int who;
        readonly Dictionary<string, Texture2D> pictures = new Dictionary<string, Texture2D>();
        float now, begun;

        /// <param name="who">Who plays here, or -1 for somebody who only watches.</param>
        public ProneHud(int who) { this.who = who; }

        public void Reset(Match g) { begun = g.Phase == Phase.Look && g.Stop == 0 ? 0f : 9f; }
        public void Happen(Match g, in Prone.Sim.Event e) { if (e.Kind == Ev.Begin) begun = 0f; }
        public void Update(float dt) { now += dt; begun += dt; }

        // ---------------------------------------------------------------- small things

        Texture2D Get(string name)
        {
            if (!pictures.TryGetValue(name, out var t) || t == null) pictures[name] = t = Resources.Load<Texture2D>("AccidentProne/Hud/" + name);
            return t;
        }
        void Put(string name, float x, float y, float w, float h, Color c) => ProneType.Picture(new Rect(x, y, w, h), Get(name), c);

        /// <summary>From 7:52 to 8:00.</summary>
        public static string Clock(float time) { int m = 52 + (int)(time / Rules.Day * 8f + 1e-4f); return m > 59 ? "8:00" : "7:" + m; }

        /// <summary>The same to the second, since that can decide it.</summary>
        static string Exact(float time) { int n = Mathf.Min(480, (int)(time / Rules.Day * 480f)), m = 52 + n / 60; return (m > 59 ? "8:00" : "7:" + m) + ":" + (n % 60).ToString("00"); }

        /// <summary>The same about somebody else.</summary>
        static string Them(string s) => s.Replace("You were", "They were").Replace("You ", "They ").Replace("Your ", "Their ").Replace(" your ", " their ").Replace("on you.", "on them.").Replace(" you ", " they ");

        string Name(int i) => who < 0 ? Make.PlayerName(i) : i == who ? "You" : "Rival";

        /// <summary>A key, so wide that this fits on it. Says how wide that is.</summary>
        float Key(string name, float x, float y, int size, Color c, bool draw)
        {
            float high = size * 1.16f, side = high * 0.3f, wide = Mathf.Max(high - 2f * side, ProneType.Wide(name, size) + size * 0.1f);
            if (draw)
            {
                Put("KeyLeft", x, y - high * 0.5f, side, high, c); Put("KeyMiddle", x + side - 0.5f, y - high * 0.5f, wide + 1f, high, c); Put("KeyRight", x + side + wide, y - high * 0.5f, side, high, c);
                ProneType.Write(name, x + side + wide * 0.5f, y, size, c, 0.5f);
            }
            return wide + 2f * side;
        }

        /// <summary>A sentence with keys in it: how wide it is, and there it is.</summary>
        float Say(string text, float x, float y, int size, Color c, bool draw)
        {
            float from = x;
            for (int i = 0; i < text.Length;)
            {
                bool key = text[i] == '[';
                int to = key ? text.IndexOf(']', i) : text.IndexOf('[', i);
                if (to < 0) to = text.Length;
                string bit = key ? text.Substring(i + 1, to - i - 1) : text.Substring(i, to - i);
                if (key) x += Key(bit, x, y, (int)(size * 0.9f), c, draw);
                else { if (draw) ProneType.Write(bit, x, y, size, c); x += ProneType.Wide(bit, size); }
                i = key ? to + 1 : to;
            }
            return x - from;
        }

        void Middle(string text, float y, int size, Color c) => Say(text, UI.W * 0.5f - Say(text, 0f, 0f, size, c, false) * 0.5f, y, size, c, true);

        // ---------------------------------------------------------------- the four chores, or rooms

        const float Row = 56f, Last = 62f, Edge = 56f;
        static float RowAt(int i) => UI.H - Last - (3 - i) * Row;
        /// <summary>Which of the four the pointer is on, or -1.</summary>
        public static int TabAt(Vector2 p)
        {
            if (p.x < UI.W - 330f) return -1;
            for (int i = 0; i < 4; i++) if (Mathf.Abs(p.y - RowAt(i)) < Row * 0.5f) return i;
            return -1;
        }

        void List(Match g, bool late)
        {
            bool day = g.Phase == Phase.Day;
            float time = day ? g.Time : 0f, left = Rules.Day - time;
            ProneType.Write(Clock(time), UI.W - Edge, RowAt(0) - 124f, 92, day && left < Rules.Day / 8f && Mathf.Sin(now * 9f) > 0f ? red : cream, 1f);
            ProneType.Write(Aim(g, late), UI.W - Edge, RowAt(0) - 62f, 34, Thin(cream, 0.85f), 1f);
            int here = late ? g.You.Away ? g.You.To : (int)g.You.Room : g.It.Away ? g.It.To : (int)g.It.Room;
            for (int i = 0; i < 4; i++)
            {
                float y = RowAt(i), x = UI.W - Edge, part = Mathf.Clamp01(g.You.Done[i] / Rules.Chore);
                bool done = part >= 1f;
                Color c = Thin(i == here ? blue : cream, done ? 0.5f : 1f);
                string text = late ? chores[i] : rooms[i];
                Put("KeyLeft", x - 40f, y - 20f, 12f, 40f, Thin(c, 0.75f)); Put("KeyMiddle", x - 28.5f, y - 20f, 17f, 40f, Thin(c, 0.75f)); Put("KeyRight", x - 12f, y - 20f, 12f, 40f, Thin(c, 0.75f));
                if (Controls.OnPad) Put("Arrow" + i, x - 32f, y - 12f, 24f, 24f, c); else ProneType.Write((i + 1).ToString(), x - 20f, y, 30, Thin(c, 0.75f), 0.5f);
                float wide = ProneType.Wide(text, 42), from = x - 56f - wide;
                ProneType.Write(text, from, y, 42, c);
                if (part > 0f) Put("Paint", from, done ? y : y + 22f, wide * part, 4f, c);
                if (!late && !g.You.Away && (int)g.You.Room == i) Put("Ball", from - 38f, y - 13f, 26f, 26f, Color.white);
            }
        }

        /// <summary>What there is to beat.</summary>
        string Aim(Match g, bool late)
        {
            if (g.Half == 0) return "Out by 8:00";
            var s = g.Scores[0];
            return s.How == How.Out ? "Out before " + Exact(s.Time) + " wins" : "Over " + Count(s.Chores) + " wins";
        }

        static string Count(float chores) { string n = (Mathf.Floor(chores * 10f + 0.01f) / 10f).ToString("0.#", System.Globalization.CultureInfo.InvariantCulture); return n + (n == "1" ? " chore" : " chores"); }

        // ---------------------------------------------------------------- all of it

        public void Draw(Match g, ProneView view, Hands hands)
        {
            if (view.End != How.None) { Ended(g, view); return; }
            bool late = view.Late, mine = who >= 0;
            if (!late)
            {
                Nudges(g, view, hands);
                if (hands != null) // its hand is in the room, and under everything that's written
                {
                    int n = hands.Holds ? 1 : 0;
                    var touch = ProneBoxes.Touch[n] * 558f;
                    Put("Hand" + n, hands.Pointer.x - touch.x, hands.Pointer.y - touch.y, 558f, 558f, Color.white);
                }
            }
            List(g, late);
            string say = late ? Live(g, mine) : Haunt(g, hands);
            if (say != null) Middle(say, UI.H - 76f, 44, cream);
            if (begun < 3.2f)
            {
                float a = Mathf.Clamp01(begun * 3f) * Mathf.Clamp01((3.2f - begun) * 2f);
                ProneType.Write(!mine ? Make.PlayerName(g.Late) + " is running late" : late ? "You’re running late" : "You’re Death", UI.W * 0.5f, 250f, 140, Thin(cream, a), 0.5f);
            }
            if (!mine || hands == null) return;

            var p = hands.Pointer;
            float part = late ? g.You.On != 0 && g.You.Fixing < 1f ? g.You.Fixing : 0f : g.It.Pushing;
            if (late && g.You.Head < 0.5f) Put("Aim", p.x - 11f, p.y - 11f, 22f, 22f, Color.white);
            if (part > 0f) Ring(p, part, late ? blue : cream);
        }

        string Live(Match g, bool mine)
        {
            if (!mine || g.You.Away) return null;
            string key = Controls.Say("[Space]", "[X]");
            if (g.Phase == Phase.Look) return g.Stop + 1 < Rules.Tour.Length ? "Take a good look around. " + key + " next room" : "Take a good look around. " + key + " start";
            if (g.You.Head > 0.5f) return null;
            return g.Done((int)g.You.Room) ? "Done here. Pick another room" : "Hold " + key + " to " + verbs[(int)g.You.Room];
        }

        string Haunt(Match g, Hands hands)
        {
            if (g.Phase == Phase.Look) return "They’re taking a look around. See what you can use";
            if (g.It.Left == 0) return "No nudges left. Haunt them";
            return hands != null && hands.Over >= 0 && g.Sees(hands.Over) ? "They’re looking at it" : null;
        }

        /// <summary>How many it has left, and what it could do with them in this room.</summary>
        void Nudges(Match g, ProneView view, Hands hands)
        {
            for (int i = 0; i < Rules.Nudges; i++) { bool on = i < g.It.Left; Put(on ? "Bone" : "Bone0", 52f + i * 42f, UI.H - 44f - 92f, 30f, 92f, Thin(cream, on ? 1f : 0.4f)); }
            if (g.It.Away) return;
            int r = (int)g.It.Room;
            for (int i = r * Rules.PerRoom; i < (r + 1) * Rules.PerRoom; i++)
            {
                if (!g.Items[i].Armed || g.Items[i].Off || !view.Box(i, out var box)) continue;
                float x = Mathf.Clamp(box.center.x, 40f, UI.W - 40f), y = Mathf.Clamp(box.center.y, 40f, UI.H - 60f);
                bool over = hands != null && hands.Over == i;
                if (g.Phase == Phase.Day && g.Sees(i)) Put("Eye", x - 28f, y - 20f, 56f, 40f, Thin(Color.white, 0.9f)); else Put("Dot", x - 16f, y - 16f, 32f, 32f, Thin(Color.white, over ? 1f : 0.6f));
                if (over) ProneType.Write(names[i], x, y + 46f, 36, cream, 0.5f);
            }
        }

        void Ring(Vector2 p, float part, Color c)
        {
            Put("RingBack", p.x - 55f, p.y - 55f, 110f, 110f, Color.white);
            const int Bits = 60;
            for (int i = 0; i < Bits * part; i++)
            {
                var was = ProneType.Turn(p, i * 360f / Bits);
                Put("Notch", p.x - 4f, p.y - 51f, 8f, 10f, c);
                ProneType.Back(was);
            }
        }

        // ---------------------------------------------------------------- the end of a half

        string How_(in Score s) => s.How == How.Out ? "Out at " + Exact(s.Time) : s.How == How.Settled ? Count(s.Chores) : (s.How == How.Dead ? "Dead, " : "Late, ") + Count(s.Chores);

        void Ended(Match g, ProneView view)
        {
            float t = view.Since - (view.End == How.Settled ? 0.8f : 1.9f);
            if (t <= 0f) return;
            var s = g.Scores[g.Half];
            bool me = who == g.Late, over = g.Over;
            string a, b;
            switch (s.How)
            {
                case How.Out: a = me ? "You made it out!" : "They made it out"; b = "At " + Exact(s.Time) + ", in one piece."; break;
                case How.Late: a = me ? "You’re late" : "They’re late"; b = "Still alive, though."; break;
                case How.Settled: a = s.Against(g.Scores[0]) > 0 ? me ? "You got further" : "They got further" : me ? "You’re too slow" : "They’re too slow"; b = ""; break;
                default: int i = Mathf.Max(0, (int)s.By); a = me ? ends[i, 0] : Them(ends[i, 0]); b = me ? ends[i, 1] : Them(ends[i, 1]); break;
            }
            if (who < 0 && a.StartsWith("They")) a = Make.PlayerName(g.Late) + (a.StartsWith("They’re") ? " is" + a.Substring(7) : a.StartsWith("They were") ? " was" + a.Substring(9) : a.StartsWith("They got") || s.How != How.Settled ? a.Substring(4) : a.Substring(4));
            float show = Mathf.Clamp01(t * 3f), mid = UI.H * 0.5f;
            ProneType.Write(a, UI.W * 0.5f, mid - (over ? 300f : 150f), over ? 100 : 150, Thin(cream, show), 0.5f);
            ProneType.Write(b, UI.W * 0.5f, mid - (over ? 220f : 40f), 50, Thin(cream, show), 0.5f);
            show = Mathf.Clamp01((t - 1f) * 3f);
            if (!over)
            {
                int late = g.Late ^ 1;
                ProneType.Write(who < 0 ? "Now " + Make.PlayerName(late) + " is late" : who == late ? "Now you’re the one who’s late" : "Now you’re Death", UI.W * 0.5f, mid + 120f, 76, Thin(blue, show), 0.5f);
                ProneType.Write("Another house: everything is somewhere else", UI.W * 0.5f, mid + 200f, 44, Thin(cream, show * 0.85f), 0.5f);
                return;
            }
            ProneType.Write(g.Winner < 0 ? "A draw" : who < 0 ? Make.PlayerName(g.Winner) + " wins!" : g.Winner == who ? "You win!" : "You lose", UI.W * 0.5f, mid - 30f, 160, Thin(cream, show), 0.5f);
            for (int i = 0; i < 2; i++)
            {
                int p = who > 0 ? 1 - i : i;
                float x = UI.W * 0.5f + (i == 0 ? -230f : 230f);
                ProneType.Write(Name(p), x, mid + 120f, 38, Thin(cream, show * 0.7f), 0.5f); ProneType.Write(How_(g.Scores[p == g.First ? 0 : 1]), x, mid + 172f, 46, Thin(cream, show), 0.5f);
            }
        }
    }
}
