using System.Collections.Generic;
using UnityEngine;

namespace Prone
{
    /// <summary>Where the pieces of the pictures belong. Written by Art/AccidentProne/pack.py.</summary>
    public static class ProneBoxes
    {
        /// <summary>The room all round you: so many dots, this many degrees to either side, and from so far down to so far up. Then Death's picture and the one of your hands.</summary>
        public const int Wide = 3600, High = 1728, Gap = 16, DeathWide = 1600, DeathHigh = 900, CloseWide = 1920, CloseHigh = 1080;
        public const float Side = 100f, Low = -58f, Top = 38f;

        /// <summary>What the files are called, in the order of Room, of Thing and of Match.Mess.</summary>
        public static readonly string[] Rooms = { "bath", "bed", "kitchen", "hall" };
        public static readonly string[] Things = { "soap", "dryer", "cabinet", "heater", "candle", "bleach", "case", "fan", "lamp", "iron", "marbles", "dumbbell", "stove", "ball", "knives", "kettle", "pan", "banana", "skate", "sword", "clock", "umbrella", "lead", "fuses" };
        public static readonly string[] Mess = { "rack", "roll", "mat", "picture", "teddy", "slippers", "picture", "drawer", "cereal", "mat", "picture", "boots" };
        /// <summary>How many pictures there are of your hands at work in each room.</summary>
        public static readonly int[] Frames = { 12, 12, 12, 16 };
        /// <summary>Where Death's hand touches, in its two pictures: 0 to 1 from the top left.</summary>
        public static readonly Vector2[] Touch = { new Vector2(0.2981f, 0.2054f), new Vector2(0.2981f, 0.2054f) };

        /// <summary>Metres from you, and then from where Death looks: as it should be and nudged in its first place, and the same in its second.</summary>
        public static readonly float[,] Far =
        {
            { 1.63f, 2.13f, 2.12f, 2.09f, 3.48f, 4.03f, 3.63f, 3.98f }, // bath: soap
            { 2.04f, 1.74f, 2.09f, 1.73f, 4.01f, 3.76f, 4.03f, 3.73f }, // bath: dryer
            { 2.00f, 2.12f, 2.40f, 2.37f, 3.30f, 3.48f, 4.17f, 4.18f }, // bath: cabinet
            { 2.42f, 1.92f, 2.67f, 1.93f, 4.37f, 3.87f, 4.49f, 3.87f }, // bath: heater
            { 1.90f, 1.95f, 2.19f, 2.20f, 3.94f, 3.96f, 4.08f, 4.09f }, // bath: candle
            { 2.21f, 1.71f, 2.33f, 1.76f, 4.07f, 3.75f, 4.27f, 3.79f }, // bath: bleach
            { 1.95f, 1.90f, 2.07f, 1.74f, 3.38f, 3.00f, 3.45f, 3.28f }, // bed: case
            { 1.50f, 1.38f, 1.57f, 1.40f, 3.22f, 3.15f, 3.28f, 3.18f }, // bed: fan
            { 2.06f, 1.74f, 2.11f, 2.07f, 3.74f, 3.41f, 4.08f, 3.99f }, // bed: lamp
            { 2.25f, 2.09f, 1.96f, 2.04f, 4.09f, 4.00f, 3.94f, 3.97f }, // bed: iron
            { 2.42f, 2.05f, 1.83f, 2.01f, 4.32f, 3.99f, 3.86f, 3.98f }, // bed: marbles
            { 2.22f, 2.08f, 2.13f, 1.99f, 4.05f, 3.91f, 4.00f, 3.87f }, // bed: dumbbell
            { 1.55f, 1.58f, 1.66f, 1.62f, 2.99f, 3.10f, 3.38f, 3.19f }, // kitchen: stove
            { 1.96f, 1.88f, 2.40f, 2.47f, 3.90f, 3.85f, 4.13f, 4.17f }, // kitchen: ball
            { 1.89f, 1.66f, 2.37f, 2.10f, 3.39f, 3.29f, 4.21f, 3.93f }, // kitchen: knives
            { 2.13f, 1.82f, 1.74f, 1.37f, 3.80f, 3.62f, 2.95f, 2.73f }, // kitchen: kettle
            { 1.69f, 1.70f, 1.49f, 1.37f, 3.41f, 3.35f, 3.32f, 3.21f }, // kitchen: pan
            { 2.29f, 2.02f, 1.95f, 1.96f, 4.06f, 3.85f, 3.92f, 3.81f }, // kitchen: banana
            { 2.25f, 1.98f, 1.65f, 1.97f, 4.17f, 3.97f, 3.16f, 3.96f }, // hall: skate
            { 2.11f, 2.11f, 2.12f, 2.10f, 3.96f, 3.96f, 3.95f, 3.91f }, // hall: sword
            { 1.79f, 1.37f, 1.99f, 1.62f, 3.25f, 3.05f, 3.55f, 3.38f }, // hall: clock
            { 2.83f, 1.96f, 2.34f, 1.94f, 4.58f, 3.81f, 4.34f, 3.86f }, // hall: umbrella
            { 1.39f, 2.25f, 2.41f, 2.28f, 3.13f, 4.22f, 4.46f, 4.32f }, // hall: lead
            { 2.42f, 2.50f, 2.40f, 2.47f, 4.18f, 4.25f, 3.98f, 4.04f }, // hall: fuses
        };
        /// <summary>The same for what's harmless: neat and crooked.</summary>
        public static readonly float[,] MessFar =
        {
            { 1.90f, 1.90f, 2.84f, 2.85f }, // bath: rack
            { 2.46f, 2.04f, 4.14f, 3.80f }, // bath: roll
            { 1.89f, 1.92f, 3.68f, 3.72f }, // bath: mat
            { 1.94f, 1.95f, 2.94f, 2.92f }, // bed: picture
            { 1.68f, 1.76f, 3.03f, 3.08f }, // bed: teddy
            { 2.03f, 1.99f, 3.83f, 3.76f }, // bed: slippers
            { 2.07f, 2.10f, 3.31f, 3.35f }, // kitchen: picture
            { 1.75f, 1.75f, 3.70f, 3.70f }, // kitchen: drawer
            { 2.24f, 2.28f, 4.04f, 4.07f }, // kitchen: cereal
            { 2.52f, 2.46f, 4.38f, 4.33f }, // hall: mat
            { 2.20f, 2.22f, 4.06f, 4.06f }, // hall: picture
            { 2.25f, 2.17f, 3.61f, 3.48f }, // hall: boots
        };

        /// <summary>Where each thing is in Death's picture. In the order of Places.Things.</summary>
        public static readonly Rect[] Spots =
        {
            new Rect(496f, 443f, 37f, 21f), new Rect(604f, 616f, 37f, 27f), new Rect(1281f, 508f, 33f, 27f), new Rect(956f, 624f, 38f, 28f), // bath: soap
            new Rect(904f, 237f, 72f, 32f), new Rect(739f, 233f, 75f, 62f), new Rect(624f, 201f, 72f, 58f), new Rect(670f, 236f, 76f, 61f), // bath: dryer
            new Rect(1289f, 101f, 252f, 283f), new Rect(1268f, 19f, 245f, 306f), new Rect(1066f, 109f, 173f, 182f), new Rect(1000f, 107f, 213f, 209f), // bath: cabinet
            new Rect(955f, 502f, 103f, 82f), new Rect(808f, 602f, 126f, 51f), new Rect(1072f, 500f, 113f, 100f), new Rect(662f, 599f, 132f, 57f), // bath: heater
            new Rect(641f, 376f, 33f, 38f), new Rect(621f, 383f, 36f, 30f), new Rect(999f, 225f, 34f, 37f), new Rect(996f, 230f, 38f, 32f), // bath: candle
            new Rect(1035f, 568f, 33f, 65f), new Rect(921f, 372f, 29f, 59f), new Rect(574f, 535f, 30f, 61f), new Rect(638f, 368f, 29f, 59f), // bath: bleach
            new Rect(31f, 80f, 344f, 110f), new Rect(160f, 42f, 394f, 185f), new Rect(56f, -9f, 270f, 198f), new Rect(208f, 6f, 249f, 197f), // bed: case
            new Rect(577f, -20f, 360f, 140f), new Rect(553f, 29f, 326f, 171f), new Rect(773f, -20f, 349f, 140f), new Rect(749f, 29f, 306f, 170f), // bed: fan
            new Rect(1159f, 393f, 94f, 138f), new Rect(1107f, 519f, 98f, 107f), new Rect(551f, 374f, 74f, 117f), new Rect(616f, 590f, 126f, 75f), // bed: lamp
            new Rect(1094f, 338f, 55f, 70f), new Rect(1022f, 356f, 74f, 52f), new Rect(960f, 338f, 51f, 70f), new Rect(1011f, 356f, 65f, 52f), // bed: iron
            new Rect(1055f, 315f, 27f, 30f), new Rect(863f, 582f, 86f, 72f), new Rect(832f, 260f, 26f, 33f), new Rect(757f, 608f, 152f, 51f), // bed: marbles
            new Rect(520f, 178f, 88f, 34f), new Rect(533f, 170f, 65f, 66f), new Rect(569f, 178f, 86f, 34f), new Rect(597f, 170f, 40f, 66f), // bed: dumbbell
            new Rect(286f, 286f, 64f, 117f), new Rect(315f, 415f, 66f, 107f), new Rect(447f, 518f, 40f, 100f), new Rect(333f, 496f, 114f, 50f), // kitchen: stove
            new Rect(881f, 184f, 49f, 52f), new Rect(785f, 186f, 50f, 52f), new Rect(1108f, 184f, 54f, 52f), new Rect(1149f, 186f, 54f, 52f), // kitchen: ball
            new Rect(1236f, 414f, 88f, 103f), new Rect(1172f, 461f, 112f, 65f), new Rect(475f, 316f, 35f, 80f), new Rect(452f, 375f, 54f, 43f), // kitchen: knives
            new Rect(1174f, 366f, 103f, 94f), new Rect(1096f, 364f, 65f, 97f), new Rect(1317f, 498f, 140f, 137f), new Rect(1212f, 503f, 97f, 136f), // kitchen: kettle
            new Rect(503f, 112f, 87f, 166f), new Rect(421f, 109f, 116f, 147f), new Rect(617f, 112f, 86f, 166f), new Rect(645f, 109f, 102f, 147f), // kitchen: pan
            new Rect(1143f, 370f, 42f, 28f), new Rect(961f, 625f, 114f, 71f), new Rect(566f, 379f, 36f, 28f), new Rect(533f, 627f, 131f, 89f), // kitchen: banana
            new Rect(475f, 328f, 103f, 108f), new Rect(713f, 506f, 94f, 124f), new Rect(361f, 571f, 115f, 174f), new Rect(820f, 506f, 92f, 127f), // hall: skate
            new Rect(704f, 95f, 179f, 173f), new Rect(704f, 95f, 179f, 173f), new Rect(679f, 91f, 252f, 56f), new Rect(852f, 68f, 53f, 251f), // hall: sword
            new Rect(1167f, 126f, 339f, 631f), new Rect(1094f, 127f, 216f, 630f), new Rect(181f, 115f, 282f, 575f), new Rect(337f, 115f, 199f, 575f), // hall: clock
            new Rect(1128f, 432f, 90f, 143f), new Rect(938f, 452f, 200f, 239f), new Rect(595f, 422f, 66f, 141f), new Rect(511f, 440f, 198f, 232f), // hall: umbrella
            new Rect(451f, 464f, 71f, 92f), new Rect(585f, 537f, 638f, 45f), new Rect(781f, 527f, 62f, 40f), new Rect(387f, 523f, 746f, 52f), // hall: lead
            new Rect(418f, 155f, 107f, 120f), new Rect(418f, 155f, 107f, 120f), new Rect(1223f, 181f, 101f, 147f), new Rect(1223f, 181f, 101f, 147f), // hall: fuses
        };

        /// <summary>From the top left corner.</summary>
        public static readonly Dictionary<string, RectInt> All = new Dictionary<string, RectInt>
        {
            { "bath/room-bleach00", new RectInt(2494, 1336, 120, 168) },
            { "bath/room-bleach01", new RectInt(2100, 954, 132, 196) },
            { "bath/room-bleach10", new RectInt(1122, 1296, 140, 180) },
            { "bath/room-bleach11", new RectInt(1318, 944, 120, 180) },
            { "bath/room-cabinet00", new RectInt(2828, 320, 380, 476) },
            { "bath/room-cabinet01", new RectInt(2710, 232, 476, 1336) },
            { "bath/room-cabinet10", new RectInt(2334, 386, 312, 440) },
            { "bath/room-cabinet11", new RectInt(2238, 394, 396, 464) },
            { "bath/room-candle00", new RectInt(1272, 840, 324, 328) },
            { "bath/room-candle01", new RectInt(1102, 736, 488, 520) },
            { "bath/room-candle10", new RectInt(2140, 524, 244, 304) },
            { "bath/room-candle11", new RectInt(1996, 440, 448, 456) },
            { "bath/room-dryer00", new RectInt(2010, 664, 308, 272) },
            { "bath/room-dryer01", new RectInt(1594, 502, 596, 448) },
            { "bath/room-dryer10", new RectInt(1342, 526, 232, 400) },
            { "bath/room-dryer11", new RectInt(1402, 520, 296, 396) },
            { "bath/room-heater00", new RectInt(2152, 1162, 404, 352) },
            { "bath/room-heater01", new RectInt(1626, 1402, 792, 324) },
            { "bath/room-heater10", new RectInt(2410, 1106, 368, 324) },
            { "bath/room-heater11", new RectInt(1190, 1404, 816, 324) },
            { "bath/room-mat-0", new RectInt(782, 1574, 628, 152) },
            { "bath/room-mat-1", new RectInt(750, 1572, 704, 156) },
            { "bath/room-rack-0", new RectInt(3268, 640, 332, 324) },
            { "bath/room-rack-1", new RectInt(3274, 604, 324, 372) },
            { "bath/room-roll-0", new RectInt(2744, 1004, 104, 136) },
            { "bath/room-roll-1", new RectInt(2640, 1526, 276, 200) },
            { "bath/room-soap00", new RectInt(886, 1044, 136, 76) },
            { "bath/room-soap01", new RectInt(1000, 1404, 344, 224) },
            { "bath/room-soap10", new RectInt(2950, 1008, 120, 92) },
            { "bath/room-soap11", new RectInt(2194, 1448, 380, 204) },
            { "bath/death-bleach00", new RectInt(1022, 556, 76, 104) },
            { "bath/death-bleach01", new RectInt(900, 362, 60, 88) },
            { "bath/death-bleach10", new RectInt(552, 522, 72, 104) },
            { "bath/death-bleach11", new RectInt(596, 356, 84, 88) },
            { "bath/death-cabinet00", new RectInt(1278, 78, 296, 348) },
            { "bath/death-cabinet01", new RectInt(1092, 0, 456, 752) },
            { "bath/death-cabinet10", new RectInt(1050, 90, 216, 244) },
            { "bath/death-cabinet11", new RectInt(990, 96, 252, 240) },
            { "bath/death-candle00", new RectInt(584, 298, 164, 160) },
            { "bath/death-candle01", new RectInt(488, 250, 264, 272) },
            { "bath/death-candle10", new RectInt(938, 152, 148, 172) },
            { "bath/death-candle11", new RectInt(864, 106, 248, 248) },
            { "bath/death-dryer00", new RectInt(886, 226, 156, 132) },
            { "bath/death-dryer01", new RectInt(696, 158, 268, 200) },
            { "bath/death-dryer10", new RectInt(588, 160, 120, 200) },
            { "bath/death-dryer11", new RectInt(608, 176, 160, 172) },
            { "bath/death-heater00", new RectInt(898, 446, 216, 208) },
            { "bath/death-heater01", new RectInt(724, 528, 264, 196) },
            { "bath/death-heater10", new RectInt(1016, 448, 224, 224) },
            { "bath/death-heater11", new RectInt(604, 528, 284, 196) },
            { "bath/death-mat-0", new RectInt(572, 640, 140, 132) },
            { "bath/death-mat-1", new RectInt(546, 632, 180, 140) },
            { "bath/death-rack-0", new RectInt(1454, 348, 144, 324) },
            { "bath/death-rack-1", new RectInt(1432, 334, 168, 324) },
            { "bath/death-roll-0", new RectInt(1204, 448, 76, 84) },
            { "bath/death-roll-1", new RectInt(978, 646, 104, 172) },
            { "bath/death-soap00", new RectInt(472, 434, 72, 40) },
            { "bath/death-soap01", new RectInt(536, 604, 148, 60) },
            { "bath/death-soap10", new RectInt(1264, 482, 84, 72) },
            { "bath/death-soap11", new RectInt(916, 576, 100, 112) },
            { "bath/death-you-1", new RectInt(626, 350, 292, 548) },
            { "bath/death-you0", new RectInt(616, 348, 360, 552) },
            { "bath/death-you1", new RectInt(662, 350, 320, 548) },
            { "bath/death-youwork", new RectInt(650, 238, 268, 500) },
            { "bath/close-1", new RectInt(0, 192, 1412, 888) },
            { "bath/close-10", new RectInt(0, 192, 1424, 888) },
            { "bath/close-11", new RectInt(0, 192, 1420, 888) },
            { "bath/close-2", new RectInt(0, 192, 1416, 888) },
            { "bath/close-3", new RectInt(0, 192, 1416, 888) },
            { "bath/close-4", new RectInt(0, 196, 1416, 884) },
            { "bath/close-5", new RectInt(0, 196, 1420, 884) },
            { "bath/close-6", new RectInt(0, 196, 1420, 884) },
            { "bath/close-7", new RectInt(0, 192, 1420, 888) },
            { "bath/close-8", new RectInt(0, 192, 1436, 888) },
            { "bath/close-9", new RectInt(0, 192, 1424, 888) },
            { "bath/close-death0", new RectInt(808, 172, 660, 604) },
            { "bath/close-death1", new RectInt(808, 172, 660, 604) },
            { "bath/close-death10", new RectInt(804, 172, 664, 604) },
            { "bath/close-death11", new RectInt(804, 172, 664, 600) },
            { "bath/close-death2", new RectInt(804, 172, 664, 604) },
            { "bath/close-death3", new RectInt(808, 172, 660, 604) },
            { "bath/close-death4", new RectInt(808, 172, 660, 604) },
            { "bath/close-death5", new RectInt(808, 172, 660, 600) },
            { "bath/close-death6", new RectInt(804, 172, 664, 604) },
            { "bath/close-death7", new RectInt(804, 172, 664, 600) },
            { "bath/close-death8", new RectInt(804, 172, 664, 604) },
            { "bath/close-death9", new RectInt(804, 172, 664, 604) },
            { "bed/room-case00", new RectInt(248, 230, 648, 180) },
            { "bed/room-case01", new RectInt(462, 162, 524, 316) },
            { "bed/room-case10", new RectInt(262, 134, 604, 268) },
            { "bed/room-case11", new RectInt(272, 54, 756, 428) },
            { "bed/room-dumbbell00", new RectInt(1204, 542, 192, 84) },
            { "bed/room-dumbbell01", new RectInt(1192, 530, 184, 156) },
            { "bed/room-dumbbell10", new RectInt(1288, 538, 204, 84) },
            { "bed/room-dumbbell11", new RectInt(1314, 524, 128, 164) },
            { "bed/room-fan00", new RectInt(1128, 0, 1060, 392) },
            { "bed/room-fan01", new RectInt(1058, 0, 992, 540) },
            { "bed/room-fan10", new RectInt(1666, 0, 936, 412) },
            { "bed/room-fan11", new RectInt(1644, 0, 928, 552) },
            { "bed/room-iron00", new RectInt(2438, 810, 188, 228) },
            { "bed/room-iron01", new RectInt(2306, 794, 260, 304) },
            { "bed/room-iron10", new RectInt(2160, 868, 200, 240) },
            { "bed/room-iron11", new RectInt(2258, 790, 272, 312) },
            { "bed/room-lamp00", new RectInt(2484, 704, 568, 628) },
            { "bed/room-lamp01", new RectInt(2604, 952, 760, 668) },
            { "bed/room-lamp10", new RectInt(986, 782, 508, 684) },
            { "bed/room-lamp11", new RectInt(824, 1266, 936, 460) },
            { "bed/room-marbles00", new RectInt(2320, 792, 132, 156) },
            { "bed/room-marbles01", new RectInt(2014, 1440, 360, 240) },
            { "bed/room-marbles10", new RectInt(1846, 672, 116, 148) },
            { "bed/room-marbles11", new RectInt(1638, 1544, 568, 172) },
            { "bed/room-picture-0", new RectInt(3054, 494, 364, 268) },
            { "bed/room-picture-1", new RectInt(3056, 470, 396, 308) },
            { "bed/room-slippers-0", new RectInt(826, 1392, 336, 224) },
            { "bed/room-slippers-1", new RectInt(700, 1394, 504, 248) },
            { "bed/room-teddy-0", new RectInt(3128, 1028, 324, 352) },
            { "bed/room-teddy-1", new RectInt(3158, 1120, 376, 252) },
            { "bed/death-case00", new RectInt(0, 44, 388, 160) },
            { "bed/death-case01", new RectInt(120, 0, 444, 248) },
            { "bed/death-case10", new RectInt(16, 0, 324, 204) },
            { "bed/death-case11", new RectInt(168, 0, 300, 216) },
            { "bed/death-dumbbell00", new RectInt(504, 170, 116, 52) },
            { "bed/death-dumbbell01", new RectInt(504, 162, 104, 88) },
            { "bed/death-dumbbell10", new RectInt(552, 170, 112, 52) },
            { "bed/death-dumbbell11", new RectInt(572, 162, 76, 92) },
            { "bed/death-fan00", new RectInt(554, 0, 392, 176) },
            { "bed/death-fan01", new RectInt(546, 0, 344, 256) },
            { "bed/death-fan10", new RectInt(750, 0, 380, 176) },
            { "bed/death-fan11", new RectInt(726, 0, 340, 252) },
            { "bed/death-iron00", new RectInt(1066, 308, 112, 120) },
            { "bed/death-iron01", new RectInt(986, 290, 148, 168) },
            { "bed/death-iron10", new RectInt(916, 316, 108, 112) },
            { "bed/death-iron11", new RectInt(966, 290, 156, 168) },
            { "bed/death-lamp00", new RectInt(1048, 282, 308, 324) },
            { "bed/death-lamp01", new RectInt(970, 400, 400, 380) },
            { "bed/death-lamp10", new RectInt(466, 272, 252, 348) },
            { "bed/death-lamp11", new RectInt(476, 480, 368, 316) },
            { "bed/death-marbles00", new RectInt(1024, 288, 88, 92) },
            { "bed/death-marbles01", new RectInt(854, 574, 132, 88) },
            { "bed/death-marbles10", new RectInt(810, 236, 80, 72) },
            { "bed/death-marbles11", new RectInt(748, 598, 172, 68) },
            { "bed/death-picture-0", new RectInt(1390, 214, 208, 260) },
            { "bed/death-picture-1", new RectInt(1400, 230, 200, 232) },
            { "bed/death-slippers-0", new RectInt(478, 576, 140, 128) },
            { "bed/death-slippers-1", new RectInt(466, 582, 156, 144) },
            { "bed/death-teddy-0", new RectInt(1202, 542, 188, 224) },
            { "bed/death-teddy-1", new RectInt(1212, 606, 196, 168) },
            { "bed/death-you-1", new RectInt(590, 326, 356, 572) },
            { "bed/death-you0", new RectInt(584, 328, 400, 572) },
            { "bed/death-you1", new RectInt(654, 326, 316, 572) },
            { "bed/death-youwork", new RectInt(670, 246, 260, 480) },
            { "bed/close-1", new RectInt(0, 560, 1920, 520) },
            { "bed/close-10", new RectInt(0, 572, 1920, 508) },
            { "bed/close-11", new RectInt(0, 572, 1920, 508) },
            { "bed/close-2", new RectInt(0, 556, 1920, 524) },
            { "bed/close-3", new RectInt(0, 552, 1920, 528) },
            { "bed/close-4", new RectInt(0, 556, 1920, 524) },
            { "bed/close-5", new RectInt(0, 564, 1920, 516) },
            { "bed/close-6", new RectInt(0, 572, 1920, 508) },
            { "bed/close-7", new RectInt(0, 572, 1920, 508) },
            { "bed/close-8", new RectInt(0, 572, 1920, 508) },
            { "bed/close-9", new RectInt(0, 572, 1920, 508) },
            { "bed/close-death0", new RectInt(550, 0, 1200, 844) },
            { "bed/close-death1", new RectInt(550, 0, 1200, 844) },
            { "bed/close-death10", new RectInt(554, 0, 1192, 844) },
            { "bed/close-death11", new RectInt(554, 0, 1196, 844) },
            { "bed/close-death2", new RectInt(550, 0, 1200, 844) },
            { "bed/close-death3", new RectInt(554, 0, 1196, 844) },
            { "bed/close-death4", new RectInt(550, 0, 1200, 844) },
            { "bed/close-death5", new RectInt(550, 0, 1200, 844) },
            { "bed/close-death6", new RectInt(550, 0, 1200, 844) },
            { "bed/close-death7", new RectInt(550, 0, 1200, 844) },
            { "bed/close-death8", new RectInt(554, 0, 1192, 844) },
            { "bed/close-death9", new RectInt(554, 0, 1192, 844) },
            { "kitchen/room-ball00", new RectInt(1950, 540, 188, 140) },
            { "kitchen/room-ball01", new RectInt(1728, 538, 164, 164) },
            { "kitchen/room-ball10", new RectInt(2402, 566, 128, 116) },
            { "kitchen/room-ball11", new RectInt(2466, 570, 124, 132) },
            { "kitchen/room-banana00", new RectInt(2552, 878, 128, 100) },
            { "kitchen/room-banana01", new RectInt(2356, 1466, 432, 228) },
            { "kitchen/room-banana10", new RectInt(1160, 940, 144, 136) },
            { "kitchen/room-banana11", new RectInt(864, 1506, 392, 188) },
            { "kitchen/room-cereal-0", new RectInt(2290, 534, 136, 168) },
            { "kitchen/room-cereal-1", new RectInt(2278, 558, 164, 148) },
            { "kitchen/room-drawer-1", new RectInt(2184, 1112, 348, 240) },
            { "kitchen/room-kettle00", new RectInt(2668, 834, 244, 244) },
            { "kitchen/room-kettle01", new RectInt(2538, 738, 216, 396) },
            { "kitchen/room-kettle10", new RectInt(3242, 868, 272, 296) },
            { "kitchen/room-kettle11", new RectInt(3216, 780, 280, 484) },
            { "kitchen/room-knives00", new RectInt(2936, 844, 128, 252) },
            { "kitchen/room-knives01", new RectInt(2724, 960, 364, 276) },
            { "kitchen/room-knives10", new RectInt(1038, 816, 140, 204) },
            { "kitchen/room-knives11", new RectInt(840, 910, 300, 192) },
            { "kitchen/room-pan00", new RectInt(1070, 318, 188, 368) },
            { "kitchen/room-pan01", new RectInt(856, 314, 324, 320) },
            { "kitchen/room-pan10", new RectInt(1278, 266, 276, 432) },
            { "kitchen/room-pan11", new RectInt(1358, 240, 312, 352) },
            { "kitchen/room-picture-0", new RectInt(2916, 356, 304, 408) },
            { "kitchen/room-picture-1", new RectInt(2868, 356, 348, 424) },
            { "kitchen/room-stove00", new RectInt(382, 538, 276, 308) },
            { "kitchen/room-stove01", new RectInt(288, 670, 524, 612) },
            { "kitchen/room-stove10", new RectInt(514, 1142, 308, 344) },
            { "kitchen/room-stove11", new RectInt(294, 760, 552, 612) },
            { "kitchen/death-ball00", new RectInt(852, 172, 108, 76) },
            { "kitchen/death-ball01", new RectInt(748, 174, 112, 76) },
            { "kitchen/death-ball10", new RectInt(1096, 164, 76, 88) },
            { "kitchen/death-ball11", new RectInt(1140, 170, 80, 84) },
            { "kitchen/death-banana00", new RectInt(1130, 358, 68, 56) },
            { "kitchen/death-banana01", new RectInt(956, 616, 128, 92) },
            { "kitchen/death-banana10", new RectInt(546, 362, 76, 80) },
            { "kitchen/death-banana11", new RectInt(524, 618, 148, 108) },
            { "kitchen/death-cereal-0", new RectInt(1016, 164, 92, 92) },
            { "kitchen/death-cereal-1", new RectInt(1006, 180, 112, 80) },
            { "kitchen/death-drawer-1", new RectInt(904, 442, 152, 104) },
            { "kitchen/death-kettle00", new RectInt(1154, 356, 160, 144) },
            { "kitchen/death-kettle01", new RectInt(1058, 312, 124, 196) },
            { "kitchen/death-kettle10", new RectInt(1296, 486, 200, 196) },
            { "kitchen/death-kettle11", new RectInt(1202, 450, 140, 236) },
            { "kitchen/death-knives00", new RectInt(1218, 400, 144, 160) },
            { "kitchen/death-knives01", new RectInt(1112, 448, 192, 144) },
            { "kitchen/death-knives10", new RectInt(438, 304, 92, 128) },
            { "kitchen/death-knives11", new RectInt(392, 362, 144, 116) },
            { "kitchen/death-pan00", new RectInt(494, 100, 108, 200) },
            { "kitchen/death-pan01", new RectInt(408, 96, 140, 168) },
            { "kitchen/death-pan10", new RectInt(604, 92, 132, 216) },
            { "kitchen/death-pan11", new RectInt(632, 92, 128, 176) },
            { "kitchen/death-picture-0", new RectInt(1316, 94, 256, 328) },
            { "kitchen/death-picture-1", new RectInt(1302, 78, 264, 340) },
            { "kitchen/death-stove00", new RectInt(278, 286, 84, 128) },
            { "kitchen/death-stove01", new RectInt(216, 328, 280, 320) },
            { "kitchen/death-stove10", new RectInt(406, 506, 92, 196) },
            { "kitchen/death-stove11", new RectInt(226, 354, 324, 320) },
            { "kitchen/death-you-1", new RectInt(598, 362, 312, 536) },
            { "kitchen/death-you0", new RectInt(620, 376, 368, 524) },
            { "kitchen/death-you1", new RectInt(654, 366, 336, 532) },
            { "kitchen/death-youwork", new RectInt(650, 242, 276, 496) },
            { "kitchen/close-1", new RectInt(456, 0, 1464, 852) },
            { "kitchen/close-10", new RectInt(456, 0, 1464, 872) },
            { "kitchen/close-11", new RectInt(456, 0, 1464, 864) },
            { "kitchen/close-2", new RectInt(456, 0, 1464, 856) },
            { "kitchen/close-3", new RectInt(456, 0, 1464, 868) },
            { "kitchen/close-4", new RectInt(456, 0, 1464, 872) },
            { "kitchen/close-5", new RectInt(456, 0, 1464, 872) },
            { "kitchen/close-6", new RectInt(456, 0, 1464, 860) },
            { "kitchen/close-7", new RectInt(456, 0, 1464, 872) },
            { "kitchen/close-8", new RectInt(456, 0, 1464, 876) },
            { "kitchen/close-9", new RectInt(452, 0, 1468, 876) },
            { "kitchen/close-death0", new RectInt(464, 364, 976, 716) },
            { "hall/room-boots-0", new RectInt(3144, 1278, 216, 244) },
            { "hall/room-boots-1", new RectInt(3178, 1356, 284, 236) },
            { "hall/room-clock00", new RectInt(2782, 328, 452, 1164) },
            { "hall/room-clock01", new RectInt(2542, 256, 672, 1272) },
            { "hall/room-clock10", new RectInt(546, 362, 380, 1084) },
            { "hall/room-clock11", new RectInt(560, 316, 604, 1128) },
            { "hall/room-fuses00", new RectInt(1054, 518, 192, 252) },
            { "hall/room-fuses01", new RectInt(856, 518, 448, 412) },
            { "hall/room-fuses10", new RectInt(2632, 538, 220, 320) },
            { "hall/room-fuses11", new RectInt(2420, 502, 440, 456) },
            { "hall/room-lead00", new RectInt(582, 1028, 292, 284) },
            { "hall/room-lead01", new RectInt(1200, 1210, 1596, 292) },
            { "hall/room-lead10", new RectInt(1732, 1340, 200, 128) },
            { "hall/room-lead11", new RectInt(834, 1182, 1748, 280) },
            { "hall/room-mat-0", new RectInt(2308, 1284, 436, 228) },
            { "hall/room-mat-1", new RectInt(2294, 1282, 396, 264) },
            { "hall/room-picture-0", new RectInt(1320, 452, 184, 248) },
            { "hall/room-picture-1", new RectInt(1284, 448, 216, 264) },
            { "hall/room-skate00", new RectInt(942, 828, 320, 296) },
            { "hall/room-skate01", new RectInt(942, 828, 912, 824) },
            { "hall/room-skate10", new RectInt(238, 1108, 352, 460) },
            { "hall/room-skate11", new RectInt(270, 1104, 1936, 560) },
            { "hall/room-sword00", new RectInt(1566, 366, 484, 404) },
            { "hall/room-sword01", new RectInt(1506, 322, 484, 580) },
            { "hall/room-sword10", new RectInt(1486, 334, 644, 444) },
            { "hall/room-sword11", new RectInt(1486, 284, 604, 620) },
            { "hall/room-umbrella00", new RectInt(2554, 1010, 140, 316) },
            { "hall/room-umbrella01", new RectInt(2238, 998, 536, 696) },
            { "hall/room-umbrella10", new RectInt(1272, 1074, 172, 364) },
            { "hall/room-umbrella11", new RectInt(944, 1074, 548, 596) },
            { "hall/death-boots-0", new RectInt(1216, 684, 176, 176) },
            { "hall/death-boots-1", new RectInt(1182, 722, 192, 176) },
            { "hall/death-clock00", new RectInt(1160, 100, 384, 700) },
            { "hall/death-clock01", new RectInt(1072, 120, 280, 684) },
            { "hall/death-clock10", new RectInt(146, 96, 340, 624) },
            { "hall/death-clock11", new RectInt(294, 108, 272, 592) },
            { "hall/death-fuses00", new RectInt(378, 146, 156, 156) },
            { "hall/death-fuses01", new RectInt(286, 114, 296, 280) },
            { "hall/death-fuses10", new RectInt(1214, 168, 140, 216) },
            { "hall/death-fuses11", new RectInt(1082, 140, 292, 288) },
            { "hall/death-lead00", new RectInt(438, 450, 96, 128) },
            { "hall/death-lead01", new RectInt(568, 528, 676, 84) },
            { "hall/death-lead10", new RectInt(768, 518, 84, 64) },
            { "hall/death-lead11", new RectInt(370, 498, 780, 96) },
            { "hall/death-mat-0", new RectInt(976, 556, 188, 80) },
            { "hall/death-mat-1", new RectInt(956, 550, 192, 108) },
            { "hall/death-picture-0", new RectInt(562, 122, 108, 128) },
            { "hall/death-picture-1", new RectInt(550, 112, 112, 144) },
            { "hall/death-skate00", new RectInt(370, 304, 220, 176) },
            { "hall/death-skate01", new RectInt(370, 316, 472, 356) },
            { "hall/death-skate10", new RectInt(236, 540, 272, 220) },
            { "hall/death-skate11", new RectInt(236, 484, 700, 284) },
            { "hall/death-sword00", new RectInt(692, 84, 228, 196) },
            { "hall/death-sword01", new RectInt(670, 54, 224, 292) },
            { "hall/death-sword10", new RectInt(656, 80, 264, 208) },
            { "hall/death-sword11", new RectInt(656, 54, 268, 292) },
            { "hall/death-umbrella00", new RectInt(1118, 422, 108, 192) },
            { "hall/death-umbrella01", new RectInt(900, 422, 324, 300) },
            { "hall/death-umbrella10", new RectInt(576, 408, 108, 196) },
            { "hall/death-umbrella11", new RectInt(472, 408, 256, 296) },
            { "hall/death-you-1", new RectInt(622, 334, 300, 564) },
            { "hall/death-you0", new RectInt(620, 332, 384, 568) },
            { "hall/death-you1", new RectInt(654, 334, 320, 564) },
            { "hall/death-youwork", new RectInt(650, 222, 292, 516) },
            { "hall/close-1", new RectInt(0, 0, 984, 780) },
            { "hall/close-10", new RectInt(0, 0, 984, 788) },
            { "hall/close-11", new RectInt(0, 0, 984, 792) },
            { "hall/close-12", new RectInt(0, 0, 984, 788) },
            { "hall/close-13", new RectInt(0, 0, 984, 788) },
            { "hall/close-14", new RectInt(0, 0, 984, 788) },
            { "hall/close-15", new RectInt(0, 0, 984, 784) },
            { "hall/close-2", new RectInt(0, 0, 980, 788) },
            { "hall/close-3", new RectInt(0, 0, 984, 792) },
            { "hall/close-4", new RectInt(0, 0, 984, 792) },
            { "hall/close-5", new RectInt(0, 0, 984, 796) },
            { "hall/close-6", new RectInt(0, 0, 984, 796) },
            { "hall/close-7", new RectInt(0, 0, 984, 796) },
            { "hall/close-8", new RectInt(0, 0, 984, 792) },
            { "hall/close-9", new RectInt(0, 0, 984, 792) },
            { "hall/close-death0", new RectInt(864, 116, 680, 596) },
        };
    }
}
