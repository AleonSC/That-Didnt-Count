using Prone.Sim;
using UnityEngine;

namespace Prone
{
    /// <summary>What the hands at this machine want. Both have a pointer: the eyes of whoever is late follow it. Presses wait until the next step of the game takes them.</summary>
    public sealed class Hands
    {
        readonly int who;
        Stick hold;
        int room = -1;
        bool skip, held, worked, tired;

        /// <summary>On the HUD, from the top left.</summary>
        public Vector2 Pointer { get; private set; }
        /// <summary>Where they look, in degrees.</summary>
        public Vector2 Gaze { get; private set; }
        /// <summary>The thing under the pointer, or -1. Death only.</summary>
        public int Over { get; private set; } = -1;
        /// <summary>The button is down.</summary>
        public bool Holds => held;

        public Hands(int who) { this.who = who; Reset(); }

        public void Reset()
        {
            hold = default; hold.Pitch = -6f; room = -1; skip = held = worked = false; tired = true; Over = -1;
            Gaze = new Vector2(0f, -6f); Pointer = new Vector2(UI.W * 0.5f, UI.H * 0.5f);
        }

        /// <summary>Once every picture.</summary>
        public void Read(Match g, ProneView view, ProneInput f, float dt)
        {
            bool late = g.Late == who, press = f.Hold && !held;
            Pointer += new Vector2(f.Move.x, -f.Move.y) * UI.H + new Vector2(f.Push.x, -f.Push.y) * (1500f * dt);
            Pointer = new Vector2(Mathf.Clamp(Pointer.x, 0f, UI.W), Mathf.Clamp(Pointer.y, 0f, UI.H));
            held = f.Hold;
            if (!held) hold.On = 0;
            if (g.Phase > Phase.Day) { hold.On = 0; hold.Work = false; Over = -1; tired = true; return; }
            if (f.Room >= 0 && (g.Phase == Phase.Day || !late)) room = f.Room;
            int tab = ProneHud.TabAt(Pointer);
            if (press && tab >= 0 && (g.Phase == Phase.Day || !late)) { room = tab; return; }
            if (late) Live(g, view, f, press, dt); else Haunt(g, view, press);
        }

        void Live(Match g, ProneView view, in ProneInput f, bool press, float dt)
        {
            Over = -1;
            // The same button skips a room while they look around: it has to be let go before it means work
            if (!f.Work) tired = false;
            if (g.Phase == Phase.Look) { skip |= f.Work && !worked; tired = true; }
            worked = f.Work;
            hold.Work = f.Work && !tired && g.Phase == Phase.Day;
            if (hold.Work || g.You.Away) hold.On = 0;
            else if (press && g.You.Head < 0.3f && g.Phase == Phase.Day) hold.On = Grab(g, view) + 1;

            if (g.You.Head >= 0.5f || hold.On != 0) return;
            float x = Pointer.x / UI.W * 2f - 1f, y = Pointer.y / UI.H * 2f - 1f;
            var to = new Vector2(x * Rules.Yaw, -6f + (y < 0f ? -y * (Rules.High + 6f) : y * (Rules.Low + 6f)));
            Gaze = Vector2.MoveTowards(Gaze, Vector2.Lerp(Gaze, to, 1f - Mathf.Exp(-12f * dt)), 260f * dt);
            hold.Yaw = Gaze.x; hold.Pitch = Gaze.y;
        }

        /// <summary>How near the pointer is to the middle of that, or 9 if it isn't on it.</summary>
        float Near(in Rect r, float more)
        {
            var d = Pointer - r.center;
            float x = d.x / (r.width * 0.5f + more), y = d.y / (r.height * 0.5f + more);
            return x * x + y * y > 1f ? 9f : d.magnitude / 2000f;
        }

        /// <summary>What they get hold of: a thing that's there, or something that is nothing.</summary>
        int Grab(Match g, ProneView view)
        {
            int best = Stick.Nowhere - 1, r = (int)g.You.Room;
            float least = 1f;
            for (int i = r * Rules.PerRoom; i < (r + 1) * Rules.PerRoom; i++)
            {
                if (!g.Items[i].Here || !view.Box(i, out var box)) continue;
                float n = Near(box, 60f);
                if (n < least) { least = n; best = i; }
            }
            for (int i = r * Rules.MessPerRoom; i < (r + 1) * Rules.MessPerRoom; i++)
            {
                if (!view.Box(Places.Mess[i * 2 + (g.Mess >> i & 1)], out var box)) continue;
                float n = Near(box, 0f);
                if (n < least) { least = n; best = Stick.Nowhere - 1; }
            }
            return best;
        }

        void Haunt(Match g, ProneView view, bool press)
        {
            hold.Work = false;
            int r = (int)g.It.Room;
            if (hold.On == 0)
            {
                Over = -1;
                float least = 1f;
                if (!g.It.Away)
                    for (int i = r * Rules.PerRoom; i < (r + 1) * Rules.PerRoom; i++)
                    {
                        if (!g.Items[i].Armed || g.Items[i].Off || !view.Box(i, out var box)) continue;
                        float n = Near(box, 40f);
                        if (n < least) { least = n; Over = i; }
                    }
                if (press && Over >= 0) hold.On = Over + 1;
            }
            else if (g.It.Away || g.Items[hold.On - 1].Off) { hold.On = 0; Over = -1; }
        }

        /// <summary>For one step of the game.</summary>
        public Stick Take()
        {
            var s = hold;
            s.Room = room; s.Skip = skip;
            room = -1; skip = false;
            return Stick.Unpack(s.Pack());
        }
    }
}
