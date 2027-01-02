using UnityEngine;

namespace Prone.Sim
{
    /// <summary>The other player, when it's a bot. It only knows what somebody could know who plays fair.</summary>
    public sealed class Brain
    {
        readonly float skill;
        readonly System.Random dice;
        readonly Clerk clerk;
        readonly Ghost ghost;

        /// <param name="skill">0 to 1.</param>
        public Brain(float skill, int seed)
        {
            this.skill = Mathf.Clamp01(skill); dice = new System.Random(seed);
            clerk = new Clerk(this.skill, dice); ghost = new Ghost(this.skill, dice);
        }

        public Stick Think(Match g, int who) => g.Late == who ? clerk.Think(g) : ghost.Think(g);

        static float In(System.Random r, float a, float b) => a + (b - a) * (float)r.NextDouble();

        /// <summary>Somebody in a hurry. Knows which things are there and how they should be, but not which of them Death can use.</summary>
        sealed class Clerk
        {
            const float dt = Rules.Frame;
            readonly System.Random dice;
            readonly float sharp, check, slow;
            readonly int[] order = { 0, 1, 2, 3 }, plan = new int[Rules.PerRoom];
            int planned, next, room, half, heard, just;
            float wait, looked, fright, saw, react, calm, yaw, pitch, aim;
            bool work;
            int fix;

            public Clerk(float skill, System.Random dice)
            {
                this.dice = dice; half = -1;
                sharp = Mathf.Lerp(0.66f, 0.97f, skill) + In(dice, -0.05f, 0.03f); check = Mathf.Lerp(0.55f, 0.9f, skill) + In(dice, -0.1f, 0.1f); slow = Mathf.Lerp(0.42f, 0.22f, skill);
            }

            void Reset(Match g)
            {
                half = g.Half; heard = g.Moments.Count; room = -1; planned = next = 0; just = -1; wait = In(dice, 0.3f, 0.8f); looked = saw = react = calm = yaw = aim = 0f; pitch = -6f; fright = -1f; work = false; fix = -1;
                for (int i = 0; i < 4; i++) { int k = i + dice.Next(4 - i); (order[i], order[k]) = (order[k], order[i]); }
                if (dice.NextDouble() < 0.7) { int at = System.Array.IndexOf(order, (int)Room.Bed); for (; at > 0; at--) order[at] = order[at - 1]; order[0] = (int)Room.Bed; }
            }

            void Sweep(Match g, bool all)
            {
                planned = next = 0; fix = -1;
                for (int i = 0; i < Rules.PerRoom; i++) if (g.Items[room * Rules.PerRoom + i].Here && (all || dice.NextDouble() < check)) plan[planned++] = room * Rules.PerRoom + i;
                for (int i = 0; i < planned; i++) { int k = i + dice.Next(planned - i); (plan[i], plan[k]) = (plan[k], plan[i]); }
            }

            bool Turn(float x, float y)
            {
                const float Most = 190f * dt;
                x = Mathf.Clamp(x, -Rules.Yaw, Rules.Yaw); y = Mathf.Clamp(y, Rules.Low, Rules.High);
                bool there = Mathf.Abs(x - yaw) <= 4f && Mathf.Abs(y - pitch) <= 4f;
                yaw += Mathf.Clamp(x - yaw, -Most, Most); pitch += Mathf.Clamp(y - pitch, -Most, Most);
                return there;
            }

            Stick Now(int to = -1) { var s = new Stick { Yaw = yaw, Pitch = pitch, Work = work, On = fix < 0 ? 0 : fix + 1 }; if (to >= 0) s.Room = to; return s; }

            public Stick Think(Match g)
            {
                if (half != g.Half || heard > g.Moments.Count) Reset(g);
                if (g.Phase == Phase.Look)
                {
                    // Once from one side to the other
                    aim += dt; Turn(56f * Mathf.Sin(aim * 1.7f), -12f); heard = g.Moments.Count;
                    return Now();
                }
                if (g.Phase != Phase.Day) return Now();
                var y = g.You;
                if (y.Away) { work = false; fix = -1; heard = g.Moments.Count; return Now(); }
                if (room != (int)y.Room) { room = (int)y.Room; Sweep(g, false); wait = In(dice, 0.15f, 0.4f); calm = 0f; fright = -1f; work = false; }
                for (heard = Mathf.Max(heard, g.Moments.Count - g.Moments.Kept); heard < g.Moments.Count; heard++)
                    if (g.Moments[heard].Kind == Ev.Creak && work && dice.NextDouble() < sharp) fright = In(dice, 0.25f, 0.6f);
                if ((wait -= dt) > 0f) return Now();

                if (work)
                {
                    // Head down, one eye on whatever is shiny
                    calm -= dt;
                    if (g.Behind && y.Head >= 1f)
                    {
                        if (saw == 0f) react = dice.NextDouble() < sharp && calm <= 0f ? In(dice, 0.35f, 1.1f) : 99f;
                        if ((saw += dt) > react && fright < 0f) fright = 0f;
                    }
                    else saw = 0f;
                    if (fright >= 0f && (fright -= dt) < 0f) { work = false; fright = -1f; saw = 0f; calm = 2.2f; Sweep(g, true); wait = 0.35f; return Now(); }
                    if (g.Done(room)) { work = false; wait = In(dice, 0.1f, 0.4f); }
                    return Now();
                }
                if (g.Done(room))
                {
                    foreach (int r in order) if (!g.Done(r)) return Now(r);
                    return Now();
                }
                if (fix >= 0)
                {
                    if (just != fix && y.Fixing < 1f) { if (!g.Items[fix].Off) just = fix; return Now(); }
                    fix = -1; just = -1; next++;
                    return Now();
                }
                if (next < planned)
                {
                    int t = plan[next];
                    Spot a = g.At(t, false), b = g.At(t, true);
                    if (!Turn((a.X + b.X) * 0.5f, (a.Y + b.Y) * 0.5f)) return Now();
                    if ((looked += dt) < slow) return Now();
                    looked = 0f;
                    if (g.Items[t].Off && dice.NextDouble() < sharp) { fix = t; just = -1; } else next++;
                    return Now();
                }
                if (!Turn(0f, -10f)) return Now();
                work = true; saw = 0f; fright = -1f;
                return Now();
            }
        }

        /// <summary>Death. It sees everything, and is in no hurry.</summary>
        sealed class Ghost
        {
            const float dt = Rules.Frame;
            readonly System.Random dice;
            readonly float slow, bold;
            readonly int[] can = new int[Rules.PerRoom], left = new int[4];
            int half = -1, on = -1;
            float wait, tease;

            public Ghost(float skill, System.Random dice) { this.dice = dice; slow = Mathf.Lerp(0.9f, 0.3f, skill); bold = Mathf.Lerp(0.3f, 0.85f, skill); }

            static int Off(Match g, int room) { int n = 0; for (int i = 0; i < Rules.PerRoom; i++) if (g.Items[room * Rules.PerRoom + i].Off) n++; return n; }
            Stick Go(int room, float then) { wait = then; return new Stick { Room = room }; }
            Stick Now() => new Stick { On = on + 1 };

            public Stick Think(Match g)
            {
                if (half != g.Half) { half = g.Half; on = -1; tease = 0f; wait = In(dice, 1f, 2f); }
                var d = g.It; var y = g.You;
                if (g.Phase == Phase.Look)
                {
                    // It looks round as well
                    if (d.Away || (wait -= dt) > 0f) return default;
                    return Go(((int)d.Room + 1 + dice.Next(3)) % 4, In(dice, 3f, 5f));
                }
                if (g.Phase != Phase.Day || d.Away) { on = -1; return default; }
                if (on >= 0)
                {
                    if (!g.Items[on].Off && !g.Sees(on)) return Now();
                    wait = slow + In(dice, 0.1f, 0.5f); on = -1;
                    return default;
                }
                if ((wait -= dt) > 0f) return default;

                int here = y.Away ? y.To : (int)y.Room, at = (int)d.Room, lefts = 0;
                for (int r = 0; r < 4; r++) if (!g.Done(r)) left[lefts++] = r;
                if (lefts == 0) return default;
                if (d.Left == 0)
                {
                    // Nothing left but to be seen now and then
                    if (tease > g.Time) return default;
                    tease = g.Time + In(dice, 4f, 8f);
                    return Go(!g.Done(here) && at != here ? here : left[dice.Next(lefts)], 0.5f);
                }
                int cans = 0, off = Off(g, at);
                for (int i = at * Rules.PerRoom; i < (at + 1) * Rules.PerRoom; i++) if (g.Can(i) && !g.Sees(i) && !g.Done(at)) can[cans++] = i;
                if (at == here && y.Head > 0.5f && cans > 0 && Rules.Chore - y.Done[here] > Rules.Fuse + 0.8f && off < 2) { on = can[dice.Next(cans)]; wait = 0f; return Now(); }
                if (at == here && !y.Away && y.Head < 0.5f && cans > 0 && dice.NextDouble() < bold * dt * 1.6f)
                {
                    // Behind their back, while they look elsewhere
                    on = can[0];
                    for (int i = 1; i < cans; i++) if (Mathf.Abs(g.At(can[i], false).X - y.Yaw) > Mathf.Abs(g.At(on, false).X - y.Yaw)) on = can[i];
                    return Now();
                }
                if (at != here && !g.Done(at) && cans > 0 && off < 1 && d.Left > 2) { on = can[dice.Next(cans)]; return Now(); }
                int want = -1;
                if (!g.Done(here) && at != here && (y.Head > 0.5f || dice.NextDouble() < 0.5)) want = here;
                else for (int i = 0; i < lefts && want < 0; i++) if (left[i] != here && Off(g, left[i]) == 0) want = left[i];
                if (want < 0) want = !g.Done(here) ? here : left[0];
                if (want == at) { wait = 0.2f; return default; }
                return Go(want, slow + In(dice, 0.1f, 0.5f));
            }
        }
    }
}
