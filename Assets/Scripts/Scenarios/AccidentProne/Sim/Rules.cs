namespace Prone.Sim
{
    public enum Room { Bath, Bed, Kitchen, Hall }

    /// <summary>What can go wrong: six things in each room, in the order of Room.</summary>
    public enum Thing
    {
        None = -1,
        Soap, Dryer, Cabinet, Heater, Candle, Bleach,
        Case, Fan, Lamp, Iron, Marbles, Dumbbell,
        Stove, Ball, Knives, Kettle, Pan, Banana,
        Skate, Sword, Clock, Umbrella, Lead, Fuses,
    }

    /// <summary>A place seen from where you stand, in degrees: to the right, up, and how far it reaches each way.</summary>
    public readonly struct Spot
    {
        public readonly float X, Y, W, H;
        public Spot(float x, float y, float w, float h) { X = x; Y = y; W = w; H = h; }
    }

    /// <summary>Every number of Accident Prone. Time in seconds, angles in degrees.</summary>
    public static class Rules
    {
        public const float Frame = 1f / 60f;
        public const int Rooms = 4, PerRoom = 6, All = Rooms * PerRoom, MessPerRoom = 3, AllMess = Rooms * MessPerRoom;

        // ---- The house: shuffled for every match.

        /// <summary>How many of the six in each room Death can use, and how many of the others stand about and do nothing: between these.</summary>
        public const int Armed = 3, LeastIdle = 1, MostIdle = 2;
        /// <summary>How likely it is that something harmless is crooked from the start.</summary>
        public const float Crooked = 0.5f;
        /// <summary>Shuffled again when you swap: whoever was Death first knows the first house by heart.</summary>
        public const bool Reshuffle = true;

        // ---- Before it starts

        /// <summary>A look around: so long in each room. Death can't touch anything yet.</summary>
        public const float Look = 4f;
        /// <summary>The rooms in that order. The last one is where you begin.</summary>
        public static readonly Room[] Tour = { Room.Hall, Room.Kitchen, Room.Bath, Room.Bed };

        // ---- Whoever is late for work

        /// <summary>Until eight o'clock, a chore, from room to room, and head down or up again.</summary>
        public const float Day = 88f, Chore = 7f, Walk = 2f, Head = 0.35f;
        /// <summary>Hold this long to put something right.</summary>
        public const float Fix = 1.1f;
        /// <summary>Work this long next to something that has been nudged, and it gets you. It creaks a little before.</summary>
        public const float Fuse = 3f, Creak = 2.2f;
        /// <summary>How far they see to the side, and up and down. How far they can turn.</summary>
        public const float Side = 37f, Up = 23f, Yaw = 58f, Low = -32f, High = 16f;

        // ---- Death

        public const int Nudges = 5;
        /// <summary>How long a nudge takes, and to drift from room to room.</summary>
        public const float Nudge = 1.5f, Drift = 1.6f;

        // ---- The two halves

        /// <summary>How long the end of a half is looked at.</summary>
        public const float Between = 7f;
        /// <summary>The longest that a match can take.</summary>
        public const float Longest = 2f * (Day + 4f * Look + 3f * Walk) + Between;
    }
}
