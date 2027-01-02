using Foresight;

namespace Prone.Sim
{
    /// <summary>
    /// The two halves on the joiner's machine, a little ahead of the host's: see Foresight. What they do themselves is the same on both, late for work and
    /// as Death. What the other one does can't be known until the host says, and neither when a half is over.
    /// </summary>
    public sealed class ProneFollower : Follower<Match, Event>
    {
        const int Mine = 1;

        public ProneFollower(bool watching = false) : base(Rules.Frame, Stick.Taps, Match.Kept, true, watching) { }

        protected override Match New(int id, int about) => new Match(id) { Led = true };

        protected override void Step(Match g, long mine)
        {
            g.Step(g.Held[0].Held(), Watching ? g.Held[1].Held() : Stick.Unpack(mine));
            g.Events.Clear(); // they are in Events here
        }

        protected override bool Same(in Event a, in Event b) => a.Kind == b.Kind && a.N == b.N && a.Half == b.Half;

        /// <summary>What they do themselves. What becomes of it, only the host knows.</summary>
        protected override bool Foreseen(in Event e)
        {
            bool late = Sim.Late == Mine;
            switch (e.Kind)
            {
                case Ev.Walk: case Ev.Arrive: case Ev.Down: case Ev.Up: case Ev.Chore: return late;
                case Ev.Drift: case Ev.There: return !late;
                default: return false;
            }
        }
    }
}
