using System.Linq;
using NUnit.Framework;
using Prone.Sim;

namespace Prone.Tests
{
    /// <summary>The rules of Accident Prone. How to run these: README, "Tests".</summary>
    public class ProneTests
    {
        static readonly Stick Idle = new Stick { Pitch = -6f };
        static Stick On(int thing, float yaw = 0f, float pitch = -6f) => new Stick { On = thing + 1, Yaw = yaw, Pitch = pitch };
        static Stick Go(Room r) { var s = Idle; s.Room = (int)r; return s; }
        /// <summary>The first player is late, the second is Death.</summary>
        static void Run(Match g, float seconds, Stick you, Stick it) { for (int i = 0; i < seconds / Rules.Frame && !g.Over; i++) g.Step(you, it); }
        static int Count(Match g, Ev kind) => g.Events.Count(e => e.Kind == kind);
        /// <summary>A match whose look around is over, with both in this room.</summary>
        static Match Ready(int seed, Room room, bool with = true)
        {
            var g = new Match(seed, 0);
            while (g.Phase == Phase.Look) g.Step(new Stick { Skip = true }, default);
            if (room != Room.Bed) Run(g, Rules.Walk + 0.2f, Go(room), with ? Go(room) : default); else if (with) Run(g, Rules.Walk, Idle, Go(room));
            g.Events.Clear();
            return g;
        }
        static int Armed(Match g, Room r, int n = 0) => Enumerable.Range((int)r * Rules.PerRoom, Rules.PerRoom).Where(i => g.Items[i].Armed).ElementAt(n);

        [Test]
        public void EveryHouseIsAnotherOne()
        {
            var seen = new int[Rules.All]; var second = new int[Rules.All]; int straight = 0; const int Houses = 400;
            for (int seed = 0; seed < Houses; seed++)
            {
                var g = new Match(seed, 0);
                for (int r = 0; r < Rules.Rooms; r++)
                {
                    var room = g.Items.Skip(r * Rules.PerRoom).Take(Rules.PerRoom).ToArray();
                    Assert.AreEqual(Rules.Armed, room.Count(i => i.Armed)); Assert.IsTrue(room.All(i => i.Here || !i.Armed)); Assert.IsFalse(room.Any(i => i.Off));
                    Assert.That(room.Count(i => i.Here && !i.Armed), Is.InRange(Rules.LeastIdle, Rules.MostIdle));
                }
                for (int i = 0; i < Rules.All; i++) { if (g.Items[i].Armed) seen[i]++; if (g.Items[i].Second) second[i]++; }
                Assert.IsFalse(g.Items[(int)Thing.Clock].Here && g.Items[(int)Thing.Clock].Second && g.Items[(int)Thing.Fuses].Here && !g.Items[(int)Thing.Fuses].Second, "the clock would stand in front of the fuses");
                for (int i = 0; i < Rules.AllMess; i++) if ((g.Mess >> i & 1) == 0) straight++;
            }
            Assert.IsTrue(seen.All(n => n > Houses * 0.35f && n < Houses * 0.65f), string.Join(" ", seen));
            Assert.IsTrue(second.All(n => n > Houses * 0.25f && n < Houses * 0.75f), string.Join(" ", second));
            Assert.That(straight, Is.InRange(Houses * Rules.AllMess * 0.45f, Houses * Rules.AllMess * 0.55f));
        }

        [Test]
        public void TheSecondHalfIsPlayedInAnotherHouse()
        {
            var g = new Match(3, 0);
            string Plan() => string.Join("", g.Items.Select(i => i.Here ? i.Second ? 2 : 1 : 0)) + g.Mess;
            string first = Plan();
            Run(g, Rules.Longest, Idle, default);
            Assert.AreEqual(1, g.Half); Assert.AreNotEqual(first, Plan());
        }

        [Test]
        public void FirstALookAround()
        {
            var g = new Match(5, 0);
            int thing = Armed(g, g.It.Room);
            Run(g, 4f * Rules.Look + 3f * Rules.Walk - 0.2f, Idle, On(thing));
            Assert.AreEqual(Phase.Look, g.Phase); Assert.IsFalse(g.Items.Any(i => i.Off), "Death has to wait"); Assert.AreEqual(3, Count(g, Ev.Arrive)); Assert.AreEqual(Room.Bed, g.You.Room);
            Run(g, 0.4f, Idle, default);
            Assert.AreEqual(Phase.Day, g.Phase); Assert.Less(g.Time, 0.5f); Assert.AreEqual(1, Count(g, Ev.Start));
            g = new Match(5, 0);
            Run(g, 1f, new Stick { Skip = true }, default);
            Assert.AreEqual(1, Count(g, Ev.Walk), "one press, one room");
        }

        [Test]
        public void DeathOnlyNudgesWhatNobodyLooksAt([Values(0, 1, 2, 3)] int room)
        {
            var g = Ready(7, (Room)room); int t = Armed(g, (Room)room);
            var to = g.At(t, true);
            Run(g, 3f, new Stick { Yaw = to.X, Pitch = to.Y }, On(t));
            Assert.IsFalse(g.Items[t].Off); Assert.Greater(g.It.Seen, 0f);
            Run(g, 1f, new Stick { Work = true }, default);
            Run(g, Rules.Nudge + 0.1f, new Stick { Work = true }, On(t));
            Assert.IsTrue(g.Items[t].Off); Assert.AreEqual(Rules.Nudges - 1, g.It.Left); Assert.AreEqual(1, Count(g, Ev.Nudge));
        }

        [Test]
        public void HarmlessThingsCantBeNudged()
        {
            var g = Ready(7, Room.Kitchen);
            for (int i = 0; i < Rules.All; i++) if (!g.Items[i].Armed) Run(g, Rules.Nudge * 1.2f, new Stick { Work = true }, On(i));
            Assert.AreEqual(Rules.Nudges, g.It.Left);
        }

        [Test]
        public void WorkNextToItAndItGetsYou()
        {
            var g = Ready(9, Room.Bath); int t = Armed(g, Room.Bath);
            var work = new Stick { Work = true };
            Run(g, 0.5f, work, default); Run(g, Rules.Nudge + 0.1f, work, On(t));
            Run(g, Rules.Creak + 0.1f, work, default);
            Assert.AreEqual(1, Count(g, Ev.Creak)); Assert.AreEqual(Phase.Day, g.Phase);
            Run(g, Rules.Fuse - Rules.Creak, work, default);
            Assert.AreEqual(Phase.Between, g.Phase); Assert.AreEqual(How.Dead, g.Scores[0].How); Assert.AreEqual((Thing)t, g.Scores[0].By);
        }

        [Test]
        public void PutItRightAndItDoesnt()
        {
            var g = Ready(9, Room.Bath); int t = Armed(g, Room.Bath);
            var work = new Stick { Work = true };
            Run(g, 0.5f, work, default); Run(g, Rules.Nudge + 0.1f, work, On(t));
            Run(g, 1f, work, default);
            var at = g.At(t, true); float yaw = UnityEngine.Mathf.Clamp(at.X, -Rules.Yaw, Rules.Yaw), pitch = UnityEngine.Mathf.Clamp(at.Y, Rules.Low, Rules.High);
            Run(g, Rules.Head + Rules.Fix + 0.1f, On(t, yaw, pitch), default);
            Assert.IsFalse(g.Items[t].Off); Assert.IsTrue(g.Events.Last(e => e.Kind == Ev.Fixed).Flag);
            Run(g, 3f, On(t, yaw, pitch), default);
            Assert.AreEqual(1, Count(g, Ev.Fixed), "once for each time they take hold of it");
            Run(g, Rules.Chore, work, default);
            Assert.IsTrue(g.Done((int)Room.Bath)); Assert.AreEqual(Phase.Day, g.Phase);
        }

        [Test]
        public void FourChoresAndOut()
        {
            var g = Ready(2, Room.Bed, false);
            foreach (var r in new[] { Room.Bed, Room.Hall, Room.Bath, Room.Kitchen }) { if (r != Room.Bed) Run(g, Rules.Walk + 0.1f, Go(r), default); Run(g, Rules.Chore + Rules.Head + 0.1f, new Stick { Work = true }, default); }
            Assert.AreEqual(How.Out, g.Scores[0].How); Assert.That(g.Scores[0].Time, Is.InRange(34f, 40f)); Assert.AreEqual(4f, g.Scores[0].Chores, 0.001f);
        }

        [Test]
        public void WhoeverGetsFurtherWins()
        {
            Score Of(How how, float chores, float time) => new Score { How = how, Chores = chores, Time = time };
            Assert.AreEqual(1, Of(How.Out, 4f, 80f).Against(Of(How.Late, 3.9f, 88f))); Assert.AreEqual(1, Of(How.Out, 4f, 60f).Against(Of(How.Out, 4f, 61f)));
            Assert.AreEqual(1, Of(How.Dead, 2f, 30f).Against(Of(How.Late, 1.5f, 88f))); Assert.AreEqual(-1, Of(How.Dead, 2f, 30f).Against(Of(How.Dead, 2f, 40f))); Assert.AreEqual(0, Of(How.Late, 0f, 88f).Against(Of(How.Late, 0f, 88f)));
            // the second one has done more: nothing left to play for
            var g = new Match(4, 0);
            Run(g, 4f * Rules.Look + 3f * Rules.Walk + Rules.Day + Rules.Between, Idle, default);
            Run(g, 4f * Rules.Look + 3f * Rules.Walk + 2f, default, new Stick { Work = true });
            Assert.IsTrue(g.Over); Assert.AreEqual(1, g.Winner); Assert.AreEqual(How.Settled, g.Scores[1].How);
        }

        static (int won, int outs, float length) Bots(float a, float b, int games)
        {
            int won = 0, outs = 0; float length = 0f, first = 0f, done = 0f;
            for (int i = 0; i < games; i++)
            {
                var g = new Match(i, i & 1); int side = i >> 1 & 1;
                var p = new[] { new Brain(side == 0 ? a : b, i * 2 + 7), new Brain(side == 0 ? b : a, i * 2 + 8) };
                while (!g.Over) g.Step(p[0].Think(g, 0), p[1].Think(g, 1));
                if (g.Winner == side) won++;
                if (g.Scores[0].How == How.Out) outs++;
                length += g.Tick * Rules.Frame / games; first += g.Scores[0].Time / games; done += g.Scores[0].Chores / games;
            }
            TestContext.WriteLine($"{a} against {b}: wins {won} of {games}; the first half: {outs} get out, {done:F1} chores, {first:F0} s; {length:F0} s in all");
            return (won, outs, length);
        }

        [Test]
        public void BotsPlayItTheWayItIsMeant()
        {
            var even = Bots(0.6f, 0.6f, 300);
            Assert.That(even.won, Is.InRange(125, 175)); Assert.That(even.outs, Is.InRange(120, 200), "half of them get out"); Assert.Less(even.length, 220f);
            var odd = Bots(1f, 0f, 200);
            Assert.Greater(odd.won, 125, "skill should count");
        }

        [Test]
        public void TheSameDiceTheSameMatch()
        {
            Match a = new Match(8), b = new Match(8); Brain x = new Brain(0.5f, 1), y = new Brain(0.5f, 1);
            for (int i = 0; i < 4000; i++) { a.Step(x.Think(a, 0), Idle); b.Step(y.Think(b, 0), Idle); }
            Assert.AreEqual(a.Moments.Count, b.Moments.Count); Assert.AreEqual(a.Chores, b.Chores); Assert.AreEqual(a.Mess, b.Mess);
        }
    }
}
