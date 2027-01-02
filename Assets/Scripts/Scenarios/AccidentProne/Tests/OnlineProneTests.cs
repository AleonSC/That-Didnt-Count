using System;
using Foresight;
using Foresight.Tests;
using NUnit.Framework;
using Prone.Sim;
using UnityEngine;

namespace Prone.Tests
{
    /// <summary>The host's match and the joiner's, with a line in between. How to run these: README, "Tests".</summary>
    public class OnlineProneTests : OnlineTests<Match, Prone.Sim.Event>
    {
        protected override float Dt => Rules.Frame;
        protected override long Taps => Stick.Taps;
        protected override Match New(int seed) => new Match(seed);
        protected override Follower<Match, Prone.Sim.Event> Follower(bool watching) => new ProneFollower(watching);
        protected override Func<Match, long> Bot(int who, int seed) { var b = new Brain(0.6f, seed); return g => b.Think(g, who).Pack(); }
        protected override void Step(Match g, long a, long b) => g.Step(Stick.Unpack(a), Stick.Unpack(b));
        protected override long Again(long pressed) => Stick.Unpack(pressed).Pack();
        /// <summary>Which room, how far to the next, and how far with the chore or the nudge.</summary>
        protected override Vector3 At(Match g, int who) => g.Late == who
            ? new Vector3((int)g.You.Room, g.You.Walk, g.You.Done[(int)g.You.Room])
            : new Vector3((int)g.It.Room, g.It.Drift, 0f);
        protected override Vector3 Looks(Match g, int who) => g.Late == who ? new Vector3(g.You.Yaw / 60f, g.You.Pitch / 60f, g.You.Head) : Vector3.zero;
        protected override bool Over(Match g) => g.Over;
        protected override (string kind, int who) What(in Prone.Sim.Event e) => (e.Kind.ToString(), e.Half);
        protected override string[] Counted => new[] { "Walk", "Arrive", "Down", "Up", "Chore", "Drift", "There", "Nudge", "Fixed", "End" };
        protected override string Ends => "Over";
        protected override float Longest => Rules.Longest + 1f;
    }
}
