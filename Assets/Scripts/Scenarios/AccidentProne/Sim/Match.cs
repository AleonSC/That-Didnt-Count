using System.Collections.Generic;
using Foresight;
using UnityEngine;

namespace Prone.Sim
{
    /// <summary>What a player does in one step. Both halves use the same: whoever is late for work has eyes, Death doesn't need them.</summary>
    public struct Stick
    {
        /// <summary>Where they look, in degrees: to the right, and up.</summary>
        public float Yaw, Pitch;
        /// <summary>Head down, at the chore.</summary>
        public bool Work;
        /// <summary>What they hold on to, to put it right or to nudge it: 0 nothing, 1 the first thing. Nowhere: something that's nothing.</summary>
        public int On;
        public const int Nowhere = 25;
        /// <summary>Off to another room: one bit for each. Skip: on to the next room, while they look around.</summary>
        public bool Bath, Bed, Kitchen, Hall, Skip;

        /// <summary>It counts even if it was only pressed for a moment.</summary>
        public const long Taps = 31;

        void Go(ref Press p)
        {
            p.Do(ref Bath); p.Do(ref Bed); p.Do(ref Kitchen); p.Do(ref Hall); p.Do(ref Skip);
            p.Do(ref Work); p.Do(ref On, 5); p.Do(ref Yaw, -Rules.Yaw, Rules.Yaw, 12); p.Do(ref Pitch, Rules.Low, Rules.High, 11);
        }

        public long Pack() { var p = Press.Packing(); var s = this; s.Go(ref p); return p.All; }
        public static Stick Unpack(long all) { var p = Press.Unpacking(all); var s = new Stick(); s.Go(ref p); return s; }

        public int Room
        {
            get => Bath ? 0 : Bed ? 1 : Kitchen ? 2 : Hall ? 3 : -1;
            set { Bath = value == 0; Bed = value == 1; Kitchen = value == 2; Hall = value == 3; }
        }

        /// <summary>The same without what was tapped: that is over.</summary>
        public Stick Held() => Unpack(Pack() & ~Taps);
    }

    public enum Ev
    {
        /// <summary>Half N begins with the look around. Start: now it counts.</summary>
        Begin, Start,
        /// <summary>Whoever is late goes to room N, and is there.</summary>
        Walk, Arrive,
        /// <summary>Head down, and up again. Chore: the one in room N is done.</summary>
        Down, Up, Chore,
        /// <summary>They have put thing N right. Flag: it was nudged.</summary>
        Fixed,
        /// <summary>Thing N is about to go off.</summary>
        Creak,
        /// <summary>Death goes to room N, and is there.</summary>
        Drift, There,
        /// <summary>Death has nudged thing N. Flag: right next to them. Seen: it was looked at just then.</summary>
        Nudge, Seen,
        /// <summary>This half is over. N: see How.</summary>
        End,
        /// <summary>Who has won: 1 or 2, or 0.</summary>
        Over,
    }

    /// <summary>Out of the door, late for work, dead, or there is nothing left to play for.</summary>
    public enum How { None, Out, Late, Dead, Settled }

    public struct Event : IMoment
    {
        public Ev Kind;
        public int N;
        public bool Flag;
        /// <summary>In which half.</summary>
        public int Half;

        public void Sync(Tape t)
        {
            int all = (int)Kind | N << 4 | (Flag ? 1 << 10 : 0) | Half << 11;
            t.Do(ref all);
            Kind = (Ev)Mathf.Min(all & 15, (int)Ev.Over); N = all >> 4 & 31; Flag = (all >> 10 & 1) != 0; Half = all >> 11 & 1;
        }
    }

    /// <summary>Something that can go wrong.</summary>
    public struct Item
    {
        /// <summary>There at all, in which of its two places, whether Death can use it, and whether it has.</summary>
        public bool Here, Second, Armed, Off;
        /// <summary>How long somebody has worked next to it since.</summary>
        public float Fuse;
    }

    /// <summary>Whoever is late for work.</summary>
    public sealed class Sleeper
    {
        public Room Room;
        /// <summary>On the way to there, or -1. Walk: how far, 0 to 1.</summary>
        public int To = -1;
        public float Walk, Yaw, Pitch, Head;
        /// <summary>What they hold on to (see Stick.On), and how far that is, 0 to 1.</summary>
        public int On;
        public float Fixing;
        /// <summary>Seconds of work at each chore.</summary>
        public readonly float[] Done = new float[Rules.Rooms];
        public bool Away => To >= 0;
    }

    public sealed class Reaper
    {
        public Room Room;
        public int To = -1;
        public float Drift;
        public int Left;
        /// <summary>What it's pushing at, and how far that is, 0 to 1. Seen: for how long somebody has just looked at that.</summary>
        public Thing On = Thing.None;
        public float Pushing, Seen;
        public bool Away => To >= 0;
    }

    /// <summary>How a half went for whoever was late.</summary>
    public struct Score
    {
        public How How;
        public Thing By;
        /// <summary>Chores done, and when it ended.</summary>
        public float Chores, Time;

        /// <summary>Out of the door beats everything, and sooner is better. Otherwise it's the chores, then whoever lasted longer.</summary>
        public int Against(in Score o)
        {
            if (How == How.Out || o.How == How.Out) return How != o.How ? How == How.Out ? 1 : -1 : Mathf.Abs(Time - o.Time) < 0.01f ? 0 : Time < o.Time ? 1 : -1;
            if (Mathf.Abs(Chores - o.Chores) > 0.01f) return Chores > o.Chores ? 1 : -1;
            return Mathf.Abs(Time - o.Time) < 0.1f ? 0 : Time > o.Time ? 1 : -1;
        }
    }

    public enum Phase { Look, Day, Between, Over }

    /// <summary>
    /// Two halves, in steps of a sixtieth of a second: each of them is late for work once, while the other one is Death. Nothing here knows about the
    /// screen. The same seed and the same two sticks always give the same match.
    /// </summary>
    public sealed class Match : ITold<Event>
    {
        const float dt = Rules.Frame;
        public const int Kept = 24;

        /// <summary>Who is late for work first, which half it is, and who is who in it.</summary>
        public int First, Half;
        public int Late => Half == 0 ? First : First ^ 1;
        public int Death => Late ^ 1;
        public Phase Phase;
        /// <summary>Of this phase: seconds since it began.</summary>
        public float Time;
        /// <summary>How far they are with the look around: which of Rules.Tour, and for how long.</summary>
        public int Stop;
        public float Stood;

        public readonly Sleeper You = new Sleeper();
        public readonly Reaper It = new Reaper();
        public readonly Item[] Items = new Item[Rules.All];
        /// <summary>A bit for each harmless thing that is crooked.</summary>
        public int Mess;
        public readonly Score[] Scores = new Score[2];
        public readonly Stick[] Held = new Stick[2];
        public int Winner = -1;
        public bool Over => Phase == Phase.Over;

        int tick;
        public int Tick => tick;
        public Moments<Event> Moments { get; } = new Moments<Event>(Kept);
        /// <summary>What has happened since somebody last cleared this.</summary>
        public readonly List<Event> Events = new List<Event>();
        /// <summary>The joiner's copy: it doesn't say when a half is over.</summary>
        public bool Led;
        readonly Dice dice;

        /// <param name="first">Who is late for work first. -1: that is drawn.</param>
        public Match(int seed, int first = -1)
        {
            dice = new Dice(seed);
            First = dice.Next(2);
            if (first >= 0) First = first;
            Begin();
        }

        // ---------------------------------------------------------------- what anybody can know

        public static Room RoomOf(Thing t) => (Room)((int)t / Rules.PerRoom);
        /// <summary>Where it is, or would be.</summary>
        public Spot At(int i, bool off) => Places.Things[i * 4 + (Items[i].Second ? 2 : 0) + (off ? 1 : 0)];
        public bool Done(int room) => You.Done[room] >= Rules.Chore;
        public float Chores { get { float n = 0f; foreach (float d in You.Done) n += d; return n / Rules.Chore; } }
        /// <summary>Death is in the room with them.</summary>
        public bool Behind => !You.Away && !It.Away && You.Room == It.Room;

        bool Views(in Spot s, Room room) => !You.Away && You.Room == room && You.Head < 0.5f && Mathf.Abs(s.X - You.Yaw) < Rules.Side + s.W && Mathf.Abs(s.Y - You.Pitch) < Rules.Up + s.H;
        /// <summary>Any of it in view counts. Death has to keep out of sight both of where it is and of where it'll end up.</summary>
        public bool Sees(int i) => Views(At(i, true), RoomOf((Thing)i)) || !Items[i].Off && Views(At(i, false), RoomOf((Thing)i));
        /// <summary>Could Death nudge it from where it is?</summary>
        public bool Can(int i) => Phase == Phase.Day && i >= 0 && i < Rules.All && Items[i].Armed && !Items[i].Off && It.Left > 0 && !It.Away && It.Room == RoomOf((Thing)i);

        // ---------------------------------------------------------------- the house

        /// <summary>Two things in places that are too close to each other.</summary>
        static readonly (Thing, int, Thing, int)[] Clash =
        {
            (Thing.Cabinet, 1, Thing.Candle, 1), (Thing.Candle, 0, Thing.Bleach, 1), (Thing.Clock, 0, Thing.Fuses, 1), (Thing.Clock, 1, Thing.Fuses, 0), (Thing.Clock, 1, Thing.Skate, 0),
        };

        bool Fits(int room)
        {
            foreach (var (a, i, b, j) in Clash)
            {
                if ((int)RoomOf(a) != room) continue;
                Item x = Items[(int)a], y = Items[(int)b];
                if (x.Here && y.Here && x.Second == (i == 1) && y.Second == (j == 1)) return false;
            }
            return true;
        }

        /// <summary>Another house: which things there are, where, and which of them can be used.</summary>
        void Shuffle()
        {
            var order = new int[Rules.PerRoom];
            for (int r = 0; r < Rules.Rooms; r++)
            {
                int tries = 0;
                do
                {
                    for (int i = 0; i < order.Length; i++) order[i] = i;
                    int here = Rules.Armed + Rules.LeastIdle + dice.Next(Rules.MostIdle - Rules.LeastIdle + 1);
                    for (int i = 0; i < order.Length; i++)
                    {
                        int k = i + dice.Next(order.Length - i);
                        (order[i], order[k]) = (order[k], order[i]);
                        Items[r * Rules.PerRoom + order[i]] = new Item { Here = i < here, Armed = i < Rules.Armed, Second = dice.Next(2) == 1 };
                    }
                }
                while (!Fits(r) && ++tries < 50);
            }
            Mess = 0;
            for (int i = 0; i < Rules.AllMess; i++) if (dice.NextDouble() < Rules.Crooked) Mess |= 1 << i;
        }

        void Begin()
        {
            Phase = Phase.Look; Time = 0f; Stop = 0; Stood = 0f;
            if (Half == 0 || Rules.Reshuffle) Shuffle();
            else for (int i = 0; i < Items.Length; i++) { Items[i].Off = false; Items[i].Fuse = 0f; }
            You.Room = Rules.Tour[0]; You.To = -1; You.Walk = You.Yaw = You.Head = You.Fixing = 0f; You.Pitch = -6f; You.On = 0;
            System.Array.Clear(You.Done, 0, You.Done.Length);
            It.Room = (Room)new[] { 0, 2, 3 }[dice.Next(3)]; It.To = -1; It.Drift = It.Pushing = It.Seen = 0f; It.On = Thing.None; It.Left = Rules.Nudges;
        }

        void Tell(Ev kind, int n = 0, bool flag = false)
        {
            var e = new Event { Kind = kind, N = n, Flag = flag, Half = Half };
            Moments.Add(e); Events.Add(e);
        }

        // ---------------------------------------------------------------- one step

        public void Step(in Stick a, in Stick b)
        {
            tick++;
            if (tick == 1) Tell(Ev.Begin, Half);
            Held[0] = a; Held[1] = b;
            Time += dt;
            if (Phase == Phase.Over) return;
            if (Phase == Phase.Between)
            {
                if (Time < Rules.Between || Led) return;
                Half = 1; Begin(); Tell(Ev.Begin, Half);
                return;
            }
            Stick you = Held[Late], it = Held[Death];
            if (Phase == Phase.Look) { LookAround(you); Haunt(it); return; }
            if (Time >= Rules.Day) { Time = Rules.Day; Finish(How.Late); return; }
            if (Half == 1 && Settled()) { Finish(How.Settled); return; }
            if (Live(you)) Haunt(it);
        }

        void LookAround(in Stick s)
        {
            var y = You;
            y.Yaw = s.Yaw; y.Pitch = s.Pitch;
            if (y.Away) { Walking(); return; }
            Stood += dt;
            if (Stood < Rules.Look && !(s.Skip && Stood > 0.3f)) return;
            if (Stop + 1 < Rules.Tour.Length) { Stop++; Stood = 0f; Go((int)Rules.Tour[Stop]); return; }
            Phase = Phase.Day; Time = 0f;
            Tell(Ev.Start);
        }

        void Go(int room) { You.To = room; You.Walk = 0f; You.On = 0; You.Fixing = 0f; Tell(Ev.Walk, room); }

        void Walking()
        {
            var y = You;
            y.Head = Mathf.Max(0f, y.Head - dt / Rules.Head);
            if ((y.Walk += dt / Rules.Walk) < 1f) return;
            y.Room = (Room)y.To; y.To = -1; y.Walk = 0f;
            Tell(Ev.Arrive, (int)y.Room);
        }

        /// <summary>Whoever is late. Says whether it goes on.</summary>
        bool Live(in Stick s)
        {
            var y = You;
            y.Yaw = s.Yaw; y.Pitch = s.Pitch; y.On = s.On;
            if (!y.Away && s.Room >= 0 && s.Room != (int)y.Room) Go(s.Room);
            if (y.Away) { Walking(); y.On = 0; y.Fixing = 0f; return true; }

            int r = (int)y.Room;
            bool busy = s.Work && !Done(r);
            float was = y.Head;
            y.Head = Mathf.Clamp01(was + (busy ? dt : -dt) / Rules.Head);
            if (was < 0.5f && y.Head >= 0.5f) Tell(Ev.Down);
            if (was >= 0.5f && y.Head < 0.5f) Tell(Ev.Up);
            if (busy && y.Head >= 1f)
            {
                y.Done[r] = Mathf.Min(Rules.Chore, y.Done[r] + dt);
                for (int i = r * Rules.PerRoom; i < (r + 1) * Rules.PerRoom; i++)
                {
                    if (!Items[i].Off) continue;
                    float before = Items[i].Fuse;
                    Items[i].Fuse = before + dt;
                    if (before < Rules.Creak && Items[i].Fuse >= Rules.Creak) Tell(Ev.Creak, i);
                    if (Items[i].Fuse >= Rules.Fuse) { Finish(How.Dead, (Thing)i); if (!Led) return false; Items[i].Fuse = Rules.Fuse; }
                }
                if (Done(r))
                {
                    Tell(Ev.Chore, r);
                    bool all = true;
                    for (int i = 0; i < Rules.Rooms; i++) all &= Done(i);
                    if (all) { Finish(How.Out); return Led; }
                }
            }

            int on = y.On - 1;
            bool there = on >= 0 && on < Rules.All && Items[on].Here && RoomOf((Thing)on) == y.Room;
            if (y.On == 0 || y.Head >= 0.5f || there && !Sees(on)) { y.Fixing = 0f; return true; }
            bool full = y.Fixing >= 1f;
            y.Fixing = Mathf.Min(1f, y.Fixing + dt / Rules.Fix);
            if (full || y.Fixing < 1f || !there) return true;
            bool off = Items[on].Off;
            Items[on].Off = false; Items[on].Fuse = 0f;
            Tell(Ev.Fixed, on, off);
            return true;
        }

        void Haunt(in Stick s)
        {
            var d = It;
            d.Seen = Mathf.Max(0f, d.Seen - dt);
            if (!d.Away && s.Room >= 0 && s.Room != (int)d.Room) { d.To = s.Room; d.Drift = 0f; Tell(Ev.Drift, s.Room); }
            if (d.Away)
            {
                d.On = Thing.None; d.Pushing = 0f;
                if ((d.Drift += dt / Rules.Drift) < 1f) return;
                d.Room = (Room)d.To; d.To = -1; d.Drift = 0f;
                Tell(Ev.There, (int)d.Room);
                return;
            }
            int i = s.On - 1;
            if (!Can(i)) { d.On = Thing.None; d.Pushing = 0f; return; }
            if (d.On != (Thing)i) { d.On = (Thing)i; d.Pushing = 0f; }
            if (Sees(i)) { if (d.Pushing > 0f) Tell(Ev.Seen, i); d.Pushing = 0f; d.Seen = 0.6f; return; }
            if ((d.Pushing += dt / Rules.Nudge) < 1f) return;
            Items[i].Off = true; Items[i].Fuse = 0f;
            d.Left--; d.On = Thing.None; d.Pushing = 0f;
            Tell(Ev.Nudge, i, Behind);
        }

        /// <summary>The second one can't catch up any more, or can't be caught up with.</summary>
        bool Settled()
        {
            var first = Scores[0];
            return first.How == How.Out ? Time > first.Time : Chores > first.Chores + 0.01f;
        }

        void Finish(How how, Thing by = Thing.None)
        {
            if (Led) return;
            Scores[Half] = new Score { How = how, By = by, Chores = Chores, Time = Time };
            Phase = Half == 0 ? Phase.Between : Phase.Over; Time = 0f;
            Tell(Ev.End, (int)how);
            if (Half == 0) return;
            int by2 = Scores[1].Against(Scores[0]);
            Winner = by2 == 0 ? -1 : by2 > 0 ? First ^ 1 : First;
            Tell(Ev.Over, Winner + 1);
        }

        // ---------------------------------------------------------------- over the line

        public void Sync(Tape t)
        {
            t.Do(ref tick);
            int all = First | Half << 1 | (int)Phase << 2 | Stop << 4 | Winner + 1 << 6 | (int)You.Room << 8 | You.To + 1 << 10 | (int)It.Room << 13 | It.To + 1 << 15 | It.Left << 18;
            t.Do(ref all);
            First = all & 1; Half = all >> 1 & 1; Phase = (Phase)(all >> 2 & 3); Stop = all >> 4 & 3; Winner = Mathf.Min(1, (all >> 6 & 3) - 1);
            You.Room = (Room)(all >> 8 & 3); You.To = Mathf.Min(3, (all >> 10 & 7) - 1); It.Room = (Room)(all >> 13 & 3); It.To = Mathf.Min(3, (all >> 15 & 7) - 1); It.Left = all >> 18 & 7;
            int on = You.On | (int)It.On + 1 << 5;
            t.Do(ref on);
            You.On = on & 31; It.On = (Thing)Mathf.Min(Rules.All - 1, (on >> 5 & 31) - 1);
            t.Do(ref Time); t.Do(ref Stood); t.Do(ref You.Walk); t.Do(ref You.Yaw); t.Do(ref You.Pitch); t.Do(ref You.Head); t.Do(ref You.Fixing);
            for (int i = 0; i < You.Done.Length; i++) t.Do(ref You.Done[i]);
            t.Do(ref It.Drift); t.Do(ref It.Pushing); t.Do(ref It.Seen);
            for (int r = 0; r < Rules.Rooms; r++)
            {
                int bits = 0;
                for (int i = 0; i < Rules.PerRoom; i++) { var q = Items[r * Rules.PerRoom + i]; bits |= ((q.Here ? 1 : 0) | (q.Second ? 2 : 0) | (q.Armed ? 4 : 0) | (q.Off ? 8 : 0)) << 4 * i; }
                t.Do(ref bits);
                for (int i = 0; i < Rules.PerRoom; i++) { int b = bits >> 4 * i; ref var q = ref Items[r * Rules.PerRoom + i]; q.Here = (b & 1) != 0; q.Second = (b & 2) != 0; q.Armed = (b & 4) != 0; q.Off = (b & 8) != 0; }
            }
            for (int i = 0; i < Items.Length; i++) t.Do(ref Items[i].Fuse);
            t.Do(ref Mess);
            for (int i = 0; i < 2; i++)
            {
                int how = (int)Scores[i].How | (int)Scores[i].By + 1 << 3;
                t.Do(ref how);
                Scores[i].How = (How)Mathf.Min(how & 7, (int)How.Settled); Scores[i].By = (Thing)Mathf.Min(Rules.All - 1, (how >> 3 & 31) - 1);
                t.Do(ref Scores[i].Chores); t.Do(ref Scores[i].Time);
                long held = Held[i].Pack();
                int low = (int)(held & 0xFFFFFF), high = (int)(held >> 24);
                t.Do(ref low); t.Do(ref high);
                Held[i] = Stick.Unpack((long)low | (long)high << 24);
            }
            dice.Sync(t);
            Moments.Sync(t);
        }
    }
}
