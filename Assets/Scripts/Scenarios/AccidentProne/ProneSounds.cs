using System;
using System.Collections.Generic;
using System.Threading;
using Racing.Procedural;
using UnityEngine;

namespace Prone
{
    /// <summary>The ways it ends come after Sting: several things share one. The last four go round and round.</summary>
    public enum ProneNoise { Step, Teeth, Clothes, Toast, Keys, Cloth, Scrape, Creak, Set, Done, Drift, No, Heart, Sting, Dong, Door, Win, Lose, Slip, Shock, Smash, Fire, Gulp, Chop, Blade, Bell, Roll, Boil, Pan, Thunder, Rain, Deep, Hum, Chill, Count }

    /// <summary>Works all of them out in the background the first time the game is played, and keeps them. The tools are Apex Rush's: see Synth.</summary>
    public static class ProneSounds
    {
        static readonly AudioClip[] clips = new AudioClip[(int)ProneNoise.Count];
        static readonly Queue<KeyValuePair<int, Samples>> made = new Queue<KeyValuePair<int, Samples>>();
        static int next = -1, left;
        static bool started;

        /// <summary>The clip, or null if it isn't ready yet.</summary>
        public static AudioClip Get(ProneNoise which) => clips[(int)which];

        public static void Prepare()
        {
            if (started) return;
            started = true;
            left = clips.Length;
            if (Application.platform == RuntimePlatform.WebGLPlayer) { Work(); return; } // has no threads
            int threads = Mathf.Clamp(SystemInfo.processorCount - 2, 1, 3);
            for (int i = 0; i < threads; i++) new Thread(Work) { IsBackground = true, Name = "Accident Prone sounds", Priority = System.Threading.ThreadPriority.BelowNormal }.Start();
        }

        static void Work()
        {
            while (true)
            {
                int n = Interlocked.Increment(ref next);
                if (n >= clips.Length) return;
                Samples samples = null;
                try { samples = ProneSynth.Make((ProneNoise)n); }
                catch (Exception e) { Debug.LogException(e); }
                lock (made) made.Enqueue(new KeyValuePair<int, Samples>(n, samples));
            }
        }

        /// <summary>Turns one finished sound into a clip, which only the main thread may do. Call once a frame.</summary>
        public static void Collect()
        {
            if (left == 0) return;
            KeyValuePair<int, Samples> one;
            lock (made)
            {
                if (made.Count == 0) return;
                one = made.Dequeue();
            }
            left--;
            var s = one.Value;
            if (s == null) return;
            var clip = AudioClip.Create("Prone " + (ProneNoise)one.Key, s.data.Length / s.channels, s.channels, s.rate, false);
            clip.SetData(s.data, 0);
            clip.hideFlags = HideFlags.DontUnloadUnusedAsset; // outlives the scene it was made in
            clips[one.Key] = clip;
        }
    }

    /// <summary>The sounds themselves, made from nothing but tones and noise, in a house in the rain.</summary>
    public static class ProneSynth
    {
        const int Rate = Synth.Rate;
        enum Wave { Round, Bent, Saw, Square }

        /// <summary>One sound that is put together from tones and puffs of noise.</summary>
        sealed class Sheet
        {
            readonly float[] o;
            readonly Hiss random;
            int puffs;
            public Sheet(float seconds, int seed) { o = new float[(int)(seconds * Rate)]; random = new Hiss(seed); }
            public float Luck(float to) => random.Range(0f, to);

            public Sheet Tone(float hz, float lasts, float loud, Wave wave = Wave.Round, float at = 0f, float to = 0f)
            {
                double phase = 0;
                int first = (int)(at * Rate), n = Math.Min((int)(lasts * Rate), o.Length - first);
                for (int i = 0; i < n; i++)
                {
                    float k = (float)i / Rate / lasts;
                    phase += (to > 0f ? hz * Math.Pow(to / hz, k) : hz) / Rate;
                    o[first + i] += Shape(wave, (float)(phase % 1.0)) * loud * Falls((float)i / Rate, lasts, 0.004f);
                }
                return this;
            }

            /// <param name="to">The filter glides there.</param>
            public Sheet Puff(float hz, float q, float lasts, float loud, float at = 0f, float up = 0.004f, float to = 0f)
            {
                var f = new Filter(hz, q); var hiss = new Hiss(911 + 37 * ++puffs + (int)hz);
                int first = (int)(at * Rate), n = Math.Min((int)(lasts * Rate), o.Length - first);
                for (int i = 0; i < n; i++)
                {
                    if (to > 0f && i % 32 == 0) f.Tune(hz * (float)Math.Pow(to / hz, (float)i / n), q);
                    f.Run(hiss.Next());
                    o[first + i] += f.Band * loud * Falls((float)i / Rate, lasts, up);
                }
                return this;
            }

            /// <summary>As if through a wall, or from the other end of the room.</summary>
            public Sheet Dull(float hz)
            {
                var f = new Filter(hz, 0.6f);
                for (int i = 0; i < o.Length; i++) { f.Run(o[i]); o[i] = f.Low; }
                return this;
            }

            static float Shape(Wave w, float p) => w == Wave.Round ? Synth.Sin(p) : w == Wave.Bent ? 1f - 4f * Math.Abs(p - 0.5f) : w == Wave.Saw ? 2f * p - 1f : (float)Math.Tanh(Synth.Sin(p) * 8f);

            /// <summary>Loud at once, and then less and less until it's gone.</summary>
            static float Falls(float t, float lasts, float up) => t < up ? t / up : (float)Math.Exp(-7f * (t - up) / Math.Max(0.001f, lasts - up));

            /// <param name="room">How much of the room is heard with it.</param>
            public Samples Done(float loud, float room = 0.3f)
            {
                if (room > 0f)
                {
                    // Four echoes that go round and round, and get duller each time
                    int[] late = { (int)(0.0137f * Rate), (int)(0.0191f * Rate), (int)(0.0233f * Rate), (int)(0.0277f * Rate) };
                    var hall = new float[o.Length];
                    foreach (int d in late)
                    {
                        var line = new float[d]; float dull = 0f;
                        for (int i = 0; i < o.Length; i++) { float v = line[i % d]; hall[i] += v; dull += (v - dull) * 0.4f; line[i % d] = o[i] + dull * 0.76f; }
                    }
                    for (int i = 0; i < o.Length; i++) o[i] += hall[i] * room * 0.35f;
                }
                float peak = 1e-4f;
                foreach (float v in o) peak = Math.Max(peak, Math.Abs(v));
                int fade = Math.Min(o.Length, Rate / 30);
                for (int i = 0; i < o.Length; i++) o[i] *= loud / peak * Math.Min(1f, (o.Length - i) / (float)fade);
                return new Samples(o);
            }
        }

        public static Samples Make(ProneNoise which)
        {
            float far = which == ProneNoise.Dong || which == ProneNoise.Bell ? 3.4f : which >= ProneNoise.Sting && which < ProneNoise.Rain ? 2.4f : which == ProneNoise.Drift ? 1.6f : 1.3f;
            var s = new Sheet(far, 57 + (int)which * 19);
            switch (which)
            {
                case ProneNoise.Step: return s.Tone(120f, 0.13f, 0.9f, Wave.Round, 0f, 62f).Puff(1300f, 1.3f, 0.04f, 0.9f).Tone(380f, 0.04f, 0.3f, Wave.Bent, 0f, 240f).Done(0.8f, 0.25f);

                // The chores
                case ProneNoise.Teeth: return s.Puff(4200f, 1.6f, 0.10f, 0.6f, 0f, 0.04f).Puff(3300f, 1.6f, 0.09f, 0.5f, 0.12f, 0.03f).Done(0.4f, 0.2f);
                case ProneNoise.Clothes: return s.Puff(1100f, 0.8f, 0.2f, 0.5f, 0f, 0.08f, 600f).Done(0.4f, 0.15f);
                case ProneNoise.Toast: return s.Puff(2600f, 2f, 0.13f, 0.6f, 0f, 0.03f, 1700f).Done(0.4f, 0.15f);
                case ProneNoise.Keys: for (int i = 0; i < 5; i++) s.Tone(2500f + s.Luck(2600f), 0.09f, 0.1f, Wave.Bent, s.Luck(0.12f)); return s.Done(0.35f, 0.2f);
                case ProneNoise.Cloth: return s.Puff(900f, 0.7f, 0.22f, 0.5f, 0f, 0.09f, 500f).Done(0.4f, 0.15f);

                // Something moves behind you, and something is about to
                case ProneNoise.Scrape:
                    for (int i = 0; i < 7; i++) s.Puff(800f + i * 60f, 5f, 0.07f, 2.2f, i * 0.05f + s.Luck(0.02f), 0.02f);
                    return s.Tone(190f, 0.3f, 0.2f, Wave.Saw, 0f, 150f).Tone(150f, 0.1f, 0.5f, Wave.Round, 0.38f, 80f).Done(0.8f);
                case ProneNoise.Creak:
                    for (int i = 0; i < 9; i++) s.Tone(165f + i * 13f + s.Luck(30f), 0.07f, 0.16f, Wave.Saw, i * 0.045f + s.Luck(0.015f));
                    return s.Puff(700f, 2f, 0.3f, 0.3f, 0f, 0.1f).Dull(3800f).Done(0.75f);
                case ProneNoise.Set: return s.Tone(210f, 0.1f, 0.7f, Wave.Round, 0f, 120f).Puff(1800f, 2f, 0.04f, 1.2f).Tone(620f, 0.12f, 0.2f, Wave.Bent, 0.02f).Done(0.7f);
                case ProneNoise.Done: return s.Tone(1319f, 1.1f, 0.2f).Tone(1976f, 0.9f, 0.12f, Wave.Round, 0.07f).Done(0.5f);
                case ProneNoise.Drift: return s.Puff(420f, 1.2f, 1.3f, 1.2f, 0f, 0.5f, 900f).Tone(90f, 1.2f, 0.3f, Wave.Round, 0f, 60f).Done(0.6f, 0.5f);
                case ProneNoise.No: return s.Tone(196f, 0.16f, 0.4f, Wave.Bent, 0f, 160f).Done(0.5f, 0.1f);
                case ProneNoise.Heart: return s.Tone(62f, 0.18f, 1f, Wave.Round, 0f, 42f).Tone(56f, 0.2f, 0.7f, Wave.Round, 0.19f, 38f).Done(0.95f, 0f);

                case ProneNoise.Sting:
                    foreach (float hz in new[] { 233f, 247f, 349f, 370f, 523f, 740f }) s.Tone(hz, 0.9f, 0.2f, Wave.Saw, s.Luck(0.015f), hz * 1.06f);
                    return s.Puff(2200f, 0.6f, 0.7f, 1.4f, 0f, 0.3f, 900f).Done(0.9f);
                case ProneNoise.Dong:
                    foreach (float at in new[] { 0f, 0.9f, 1.8f }) foreach (var (hz, loud) in new[] { (196f, 0.6f), (392f, 0.3f), (523f, 0.2f), (784f, 0.1f) }) s.Tone(hz, 1.5f, loud, Wave.Round, at);
                    return s.Done(0.8f, 0.5f);
                case ProneNoise.Door:
                    s.Puff(2000f, 2f, 0.05f, 1.8f).Tone(840f, 0.4f, 0.3f, Wave.Bent).Puff(420f, 0.8f, 0.5f, 1.4f, 0.15f, 0.1f);
                    for (int i = 0; i < 9; i++) { float at = 0.7f + s.Luck(1.4f), hz = 2600f + s.Luck(1400f); s.Tone(hz, 0.07f, 0.07f, Wave.Round, at, hz * 1.3f).Tone(hz * 1.1f, 0.06f, 0.06f, Wave.Round, at + 0.09f, hz * 0.9f); } // birds
                    return s.Done(0.85f);
                case ProneNoise.Win:
                    foreach (var (hz, at) in new[] { (659f, 0f), (784f, 0.16f), (988f, 0.32f), (1319f, 0.5f) }) s.Tone(hz, 1.3f, 0.13f, Wave.Round, at).Tone(hz * 4f, 0.35f, 0.03f, Wave.Round, at);
                    return s.Done(0.5f);
                case ProneNoise.Lose:
                    foreach (var (hz, at) in new[] { (659f, 0f), (622f, 0.24f), (554f, 0.5f), (466f, 0.82f) }) s.Tone(hz, 1.5f, 0.13f, Wave.Round, at).Tone(hz * 4.02f, 0.35f, 0.03f, Wave.Round, at);
                    return s.Done(0.5f);

                // How it ends
                case ProneNoise.Slip: return s.Tone(500f, 0.35f, 0.5f, Wave.Round, 0f, 1500f).Tone(80f, 0.5f, 1.5f, Wave.Round, 0.38f, 35f).Puff(380f, 0.7f, 0.25f, 2.4f, 0.38f).Done(0.9f);
                case ProneNoise.Shock:
                    for (int i = 0; i < 14; i++) s.Puff(2500f + s.Luck(4500f), 2f, 0.05f, 1.6f, i * 0.06f + s.Luck(0.03f));
                    return s.Tone(100f, 0.9f, 0.5f, Wave.Square).Tone(50f, 1f, 0.5f, Wave.Saw).Done(0.9f);
                case ProneNoise.Smash: return Crash(s, 0.05f).Done(0.95f, 0.4f);
                case ProneNoise.Fire:
                    s.Puff(260f, 0.6f, 1.5f, 3.2f, 0f, 0.12f, 1300f);
                    for (int i = 0; i < 16; i++) s.Puff(2500f + s.Luck(2500f), 3f, 0.02f, 1.6f, s.Luck(1.2f));
                    return s.Tone(60f, 0.8f, 0.8f, Wave.Round, 0f, 36f).Done(0.9f);
                case ProneNoise.Gulp:
                    for (int i = 0; i < 4; i++) s.Tone(210f - i * 14f, 0.1f, 0.8f, Wave.Round, i * 0.19f, 420f - i * 20f).Puff(900f, 3f, 0.05f, 0.7f, i * 0.19f + 0.02f);
                    return s.Puff(3200f, 1f, 1f, 1f, 0.8f, 0.15f, 5200f).Tone(150f, 0.7f, 0.5f, Wave.Saw, 0.85f, 70f).Done(0.85f);
                case ProneNoise.Chop: for (int i = 0; i < 9; i++) s.Puff(700f, 1.2f, 0.07f, 2f, i * 0.05f, 0.02f); return Crash(s, 0.45f).Done(0.9f);
                case ProneNoise.Blade: foreach (float hz in new[] { 2100f, 3370f, 4720f }) s.Tone(hz, 0.7f, 0.2f, Wave.Bent, 0.12f + s.Luck(0.1f)); return s.Puff(5200f, 2f, 0.2f, 1.5f, 0f, 0.05f).Tone(110f, 0.25f, 1.2f, Wave.Round, 0.16f, 50f).Done(0.85f);
                case ProneNoise.Bell: foreach (float hz in new[] { 196f, 277f, 415f, 587f }) s.Tone(hz, 2.2f, 0.4f, Wave.Round, 0.12f + s.Luck(0.05f)); return Crash(s, 0.1f).Done(0.95f, 0.5f);
                case ProneNoise.Roll: for (int i = 0; i < 7; i++) s.Tone(150f + s.Luck(60f), 0.12f, 1f, Wave.Round, 0.1f + i * 0.13f, 60f).Puff(900f, 1f, 0.06f, 1.2f, 0.1f + i * 0.13f); return Crash(s, 1.05f).Done(0.9f);
                case ProneNoise.Boil: return s.Tone(1900f, 1.2f, 0.35f, Wave.Round, 0f, 2350f).Tone(1912f, 1.2f, 0.3f, Wave.Round, 0f, 2380f).Puff(4200f, 0.7f, 1.6f, 1.8f, 0.1f, 0.2f).Done(0.8f);
                case ProneNoise.Pan: foreach (float hz in new[] { 311f, 640f, 1013f, 1480f, 2210f }) s.Tone(hz, 1.5f, 0.32f, Wave.Round, 0.03f); return s.Tone(120f, 0.2f, 1.4f, Wave.Round, 0.03f, 50f).Puff(1800f, 1f, 0.05f, 2f, 0.03f).Done(0.95f);
                case ProneNoise.Thunder: return s.Puff(3500f, 0.6f, 0.12f, 3f).Puff(1400f, 0.5f, 0.3f, 2.4f, 0.06f).Puff(170f, 0.5f, 2.2f, 5f, 0.1f, 0.05f, 60f).Tone(46f, 1.6f, 1.2f, Wave.Round, 0.1f, 30f).Done(1f, 0.5f);

                case ProneNoise.Rain: var drops = new Hiss(5); var wet = new Filter(2400f, 0.5f); var all = new float[3 * Rate]; for (int i = 0; i < all.Length; i++) all[i] = drops.Next(); return Round(3f, 0.5f, t => { wet.Run(all[(int)(t * Rate) % all.Length]); return wet.Band; });
                case ProneNoise.Deep: return Round(4f, 0.9f, t => Synth.Sin(Part(47f * t)) + 0.25f * Synth.Sin(Part(94f * t)) * (0.6f + 0.4f * Synth.Sin(t / 4f)));
                case ProneNoise.Hum: var low = new Filter(420f, 0.7f); return Round(2f, 0.6f, t => { low.Run(Shape(100f * t)); return low.Low; });
                default: return Round(4f, 0.7f, t => Synth.Sin(Part(622f * t)) + Synth.Sin(Part(631f * t)));
            }
        }

        static Sheet Crash(Sheet s, float at)
        {
            s.Tone(90f, 0.6f, 1.6f, Wave.Round, at, 30f).Puff(420f, 0.5f, 0.5f, 3.6f, at);
            for (int i = 0; i < 9; i++) s.Tone(900f + s.Luck(2600f), 0.12f, 0.12f, Wave.Bent, at + 0.04f + s.Luck(0.4f));
            return s;
        }

        /// <summary>Goes round without a seam: everything in it fits into it a whole number of times. The first time round is for the filters to settle.</summary>
        static Samples Round(float seconds, float loud, Func<float, float> at)
        {
            var o = new float[(int)(seconds * Rate)];
            float peak = 1e-4f;
            for (int i = 0; i < o.Length * 2; i++) { float v = o[i % o.Length] = at((float)(i % o.Length) / Rate); if (i >= o.Length) peak = Math.Max(peak, Math.Abs(v)); }
            for (int i = 0; i < o.Length; i++) o[i] *= loud / peak;
            return new Samples(o);
        }

        static float Part(float p) => p - (float)Math.Floor(p);
        static float Shape(float p) => 2f * Part(p) - 1f;
    }
}
