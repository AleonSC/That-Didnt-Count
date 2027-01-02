using Prone.Sim;
using UnityEngine;

namespace Prone
{
    /// <summary>Everything that can be heard by whoever plays here. A scrape behind you, or a creak over your head, is all the warning there is.</summary>
    public sealed class ProneAudio
    {
        static readonly ProneNoise[] work = { ProneNoise.Teeth, ProneNoise.Clothes, ProneNoise.Toast, ProneNoise.Keys };
        static readonly float[] every = { 0.31f, 0.62f, 0.55f, 0.3f };
        static readonly ProneNoise[] ends =
        {
            ProneNoise.Slip, ProneNoise.Shock, ProneNoise.Smash, ProneNoise.Fire, ProneNoise.Fire, ProneNoise.Gulp,
            ProneNoise.Smash, ProneNoise.Chop, ProneNoise.Fire, ProneNoise.Fire, ProneNoise.Roll, ProneNoise.Smash,
            ProneNoise.Fire, ProneNoise.Smash, ProneNoise.Blade, ProneNoise.Boil, ProneNoise.Pan, ProneNoise.Slip,
            ProneNoise.Roll, ProneNoise.Blade, ProneNoise.Bell, ProneNoise.Thunder, ProneNoise.Roll, ProneNoise.Shock,
        };

        readonly AudioSource rain, deep, hum, chill;
        readonly AudioSource[] shots = new AudioSource[14];
        readonly int who;
        int next, steps;
        float tick, beat, since, foot;

        static AudioSource Source(GameObject host, bool loop)
        {
            var s = host.AddComponent<AudioSource>();
            s.loop = loop; s.playOnAwake = false; s.spatialBlend = 0f; s.dopplerLevel = 0f; s.volume = 0f;
            return s;
        }

        /// <param name="who">Who listens here, or -1 for somebody who only watches.</param>
        public ProneAudio(GameObject host, int who)
        {
            this.who = who;
            ProneSounds.Prepare();
            rain = Source(host, true); deep = Source(host, true); hum = Source(host, true); chill = Source(host, true);
            for (int i = 0; i < shots.Length; i++) shots[i] = Source(host, false);
        }

        public void Reset() { tick = beat = since = foot = 0f; steps = 0; }

        void Shot(ProneNoise which, float volume, float pan = 0f, float vary = 0.05f)
        {
            var clip = ProneSounds.Get(which);
            if (clip == null || volume < 0.005f || Time.timeScale <= 0f) return;
            var s = shots[next++ % shots.Length];
            s.clip = clip;
            s.volume = Mathf.Clamp01(volume * Sfx.Volume);
            s.pitch = 1f + Random.Range(-vary, vary);
            s.panStereo = Mathf.Clamp(pan, -0.9f, 0.9f);
            s.Play();
        }

        public void Happen(Match g, ProneView view, in Prone.Sim.Event e)
        {
            bool late = view.Late, near = g.Behind;
            float Side(int thing) { float x = g.At(thing, true).X; return late ? (x - g.You.Yaw) / 70f : x / 90f; }
            switch (e.Kind)
            {
                case Ev.Begin: Reset(); break;
                case Ev.Start: Shot(ProneNoise.Done, 0.5f); break;
                case Ev.Walk: if (late) { steps = 4; foot = 0.12f; } break;
                case Ev.Arrive: if (!late && near) Shot(ProneNoise.Step, 0.35f); break;
                case Ev.Drift: if (!late) Shot(ProneNoise.Drift, 0.5f); break;
                case Ev.Down: case Ev.Up: if (late) Shot(ProneNoise.Cloth, 0.6f); break;
                case Ev.Chore: Shot(ProneNoise.Done, late || near ? 0.7f : 0.2f); break;
                // They only hear it if it's right there, and not much
                case Ev.Nudge: Shot(ProneNoise.Scrape, late ? e.Flag ? 0.2f : 0f : 0.7f, Side(e.N)); break;
                case Ev.Fixed: if (late ? e.Flag : near) Shot(ProneNoise.Set, 0.7f, Side(e.N)); break;
                case Ev.Creak: if (late || near) Shot(ProneNoise.Creak, 0.6f, Side(e.N)); break;
                case Ev.Seen: if (!late) Shot(ProneNoise.No, 0.5f); break;
                case Ev.End:
                    since = 0f; steps = 0;
                    if ((How)e.N == How.Dead) Shot(ProneNoise.Sting, 0.6f);
                    if ((How)e.N == How.Out) Shot(ProneNoise.Door, 0.8f);
                    if ((How)e.N == How.Late) Shot(ProneNoise.Dong, 0.6f);
                    break;
            }
        }

        static void Loop(AudioSource s, ProneNoise which, float volume, float pitch, float quick)
        {
            if (s.clip == null && (s.clip = ProneSounds.Get(which)) != null) s.Play();
            float k = 1f - Mathf.Exp(-quick * Time.unscaledDeltaTime);
            s.volume = Mathf.Lerp(s.volume, Time.timeScale > 0f ? volume * Sfx.Volume : 0f, k);
            s.pitch = Mathf.Lerp(s.pitch, pitch, k);
        }

        /// <param name="open">It has begun.</param>
        public void Update(Match g, ProneView view, bool open, float dt)
        {
            ProneSounds.Collect();
            var y = g.You;
            bool late = view.Late, day = open && view.End == How.None, busy = day && late && y.Head >= 1f && g.Held[g.Late].Work && !g.Done((int)y.Room);
            float fear = day && late ? Mathf.Max(view.Scared, y.Head > 0.5f ? view.Glass * 0.6f : 0f) : 0f;
            Loop(rain, ProneNoise.Rain, 0.035f, 1f, 4f);
            Loop(deep, ProneNoise.Deep, open ? 0.05f + fear * 0.32f + (late ? 0f : 0.1f) : 0f, 1f + fear * 0.19f, 4f);
            Loop(hum, ProneNoise.Hum, busy && y.Room == Room.Kitchen ? 0.05f : 0f, 1f, 18f);
            Loop(chill, ProneNoise.Chill, day && !late ? 0.014f : 0f, 1f, 3f);
            if (day)
            {
                if (steps > 0 && (foot -= dt) < 0f) { foot = 0.43f; Shot(ProneNoise.Step, 0.45f, steps-- % 2 == 0 ? 0.15f : -0.15f, 0.08f); }
                if (busy && (tick -= dt) < 0f) { tick = every[(int)y.Room]; Shot(work[(int)y.Room], 0.4f, 0f, 0.08f); }
                if (fear > 0.25f && (beat -= dt) < 0f) { beat = 1f - fear * 0.4f; Shot(ProneNoise.Heart, fear * 0.8f, 0f, 0f); }
                return;
            }
            if (view.End == How.None) return;
            bool At(float s) => since < s && view.Since >= s;
            int by = (int)g.Scores[g.Half].By;
            if (view.End == How.Dead && by >= 0 && At(0.72f)) Shot(ends[by], 0.95f, 0f, 0.02f);
            if (At(2.2f) && !g.Over) Shot((view.End == How.Out) == late ? ProneNoise.Win : ProneNoise.Lose, 0.6f, 0f, 0f);
            if (At(2.9f) && g.Over && g.Winner >= 0) Shot(who < 0 || g.Winner == who ? ProneNoise.Win : ProneNoise.Lose, 0.8f, 0f, 0f);
            since = view.Since;
        }
    }
}
