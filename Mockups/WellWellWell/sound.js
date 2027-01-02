// Every sound, made from nothing. A well echoes, so everything does.
window.Sound = class {
  start() {
    if (this.a) { this.a.resume(); return; } let a; try { a = this.a = new (window.AudioContext || webkitAudioContext)(); } catch { return; }
    const c = a.createDynamicsCompressor(); this.out = a.createGain(); this.out.gain.value = .9; this.out.connect(c); c.connect(a.destination); const n = this.n = a.createBuffer(1, a.sampleRate * 2, a.sampleRate), d = n.getChannelData(0); for (let i = 0; i < d.length; i++) d[i] = Math.random() * 2 - 1;
    const w = a.createBuffer(2, a.sampleRate * 2.6, a.sampleRate); for (const k of [0, 1]) { const q = w.getChannelData(k); let l = 0; for (let i = 0; i < q.length; i++) { const t = i / q.length; l += ((Math.random() * 2 - 1) - l) * (.7 - .6 * t); q[i] = l * Math.pow(1 - t, 3.2); } } const v = a.createConvolver(), g = a.createGain(); v.buffer = w; g.gain.value = .5; this.room = v; v.connect(g); g.connect(this.out);
    const held = (type, f) => { const o = a.createOscillator(), g = a.createGain(); o.type = type; o.frequency.value = f; g.gain.value = 0; o.connect(g); g.connect(this.out); o.start(); return { o, g }; }; this.deep = held('sine', 44); this.deep2 = held('sine', 46.5); const s = a.createBufferSource(), b = a.createBiquadFilter(); s.buffer = n; s.loop = true; b.type = 'lowpass'; b.frequency.value = 160; this.air = a.createGain(); this.air.gain.value = .10; s.connect(b); b.connect(this.air); this.air.connect(this.out); s.start(); this.beat = this.breath = this.drip = this.grind = 0;
  }
  // all the time: fear 0 to 1, how long the lid still has 0 to 1
  feel(fear, left, on) {
    if (!this.a) return; const t = this.a.currentTime; for (const d of [this.deep, this.deep2]) d.g.gain.setTargetAtTime(on ? .025 + fear * .14 : 0, t, .2); this.air.gain.setTargetAtTime(on ? .10 : .04, t, .3); if (!on) return;
    if (fear > .15 && t > this.beat) { this.beat = t + 1.05 - fear * .5; this.play('heart', .25 + fear * .6); } if (t > this.breath) { this.breath = t + 2.6 - fear * 1.5; this.play('breath', .12 + fear * .3); } if (t > this.drip) { this.drip = t + .6 + Math.random() * 2.6; this.play('drip', .05 + Math.random() * .12, Math.random() * 2 - 1); } if (t > this.grind) { this.grind = t + 3 + left * 9; this.play('grind', .28 - left * .2); }
  }
  to(v, pan, cut = 20000) { const a = this.a, g = a.createGain(), p = a.createStereoPanner(), f = a.createBiquadFilter(); f.type = 'lowpass'; f.frequency.value = cut; g.gain.value = v; p.pan.value = Math.max(-1, Math.min(1, pan)); g.connect(f); f.connect(p); p.connect(this.out); p.connect(this.room); return g; }
  tone(o, f, len, v, type = 'sine', t = 0, f2) { const a = this.a, s = a.createOscillator(), g = a.createGain(), n = a.currentTime + t; s.type = type; s.frequency.setValueAtTime(f, n); if (f2) s.frequency.exponentialRampToValueAtTime(f2, n + len); g.gain.setValueAtTime(0, n); g.gain.linearRampToValueAtTime(v, n + .004); g.gain.exponentialRampToValueAtTime(.0001, n + len); s.connect(g); g.connect(o); s.start(n); s.stop(n + len + .02); }
  hiss(o, f, q, len, v, t = 0, kind = 'bandpass', up = .004, f2) { const a = this.a, s = a.createBufferSource(), b = a.createBiquadFilter(), g = a.createGain(), n = a.currentTime + t; s.buffer = this.n; s.loop = true; b.type = kind; b.frequency.setValueAtTime(f, n); if (f2) b.frequency.exponentialRampToValueAtTime(f2, n + len); b.Q.value = q; g.gain.setValueAtTime(0, n); g.gain.linearRampToValueAtTime(v, n + up); g.gain.exponentialRampToValueAtTime(.0001, n + len); s.connect(b); b.connect(g); g.connect(o); s.start(n, Math.random()); s.stop(n + len + .02); }
  play(w, v = 1, pan = 0, cut) {
    if (!this.a || v < .005) return; const o = this.to(v, pan, cut), r = Math.random, k = .9 + r() * .2;
    switch (w) {
      case 'reach': this.hiss(o, 850, .7, .2, .22, 0, 'bandpass', .07, 500); break;
      case 'grip': this.tone(o, 150 * k, .07, .5, 'sine', 0, 80); this.hiss(o, 1900 * k, 1.2, .07, .5); this.hiss(o, 3400, 2, .12, .12, .03); break;
      case 'crumble': for (let i = 0; i < 7; i++) this.hiss(o, 1400 + r() * 2600, 3, .04, .5, i * .035 + r() * .02); this.tone(o, 210, .12, .4, 'triangle', 0, 120); break;
      case 'loose': this.hiss(o, 700, .8, .28, 1.1, 0, 'bandpass', .004, 260); this.tone(o, 120, .2, .9, 'sine', 0, 50); for (let i = 0; i < 6; i++) this.tone(o, 500 + r() * 500, .04, .2, 'triangle', .1 + i * .06 + r() * .03, 300); break;
      case 'stone': this.tone(o, 190, .14, 1, 'sine', 0, 70); this.hiss(o, 1100, 1, .09, 1.1); break;
      case 'push': this.hiss(o, 420, .8, .16, 1.3, 0, 'bandpass', .03, 260); this.tone(o, 100, .14, .8, 'sine', .03, 55); break;
      case 'slip': this.hiss(o, 1500, .8, .55, .8, 0, 'bandpass', .03, 600); this.tone(o, 430, .3, .16, 'sawtooth', .02, 260); break;
      case 'catch': this.tone(o, 110, .12, .9, 'sine', 0, 60); this.hiss(o, 1500, 1, .1, .8); break;
      case 'slap': this.hiss(o, 750 * k, .9, .10, 1.3, 0, 'bandpass', .002, 330); this.hiss(o, 2500, 1.5, .05, .7); this.tone(o, 95 * k, .12, .9, 'sine', 0, 52); this.hiss(o, 1900, 6, .3, .13, .08, 'bandpass', .1, 900); break;
      case 'rise': this.hiss(o, 380, .7, 1.1, 1, 0, 'bandpass', .12, 900); this.hiss(o, 1600, 1, .8, .4, .2, 'bandpass', .1, 700); this.tone(o, 58, 1.2, .7, 'sine', 0, 92); break;
      case 'turn': for (const f of [311, 330]) this.tone(o, f, .9, .09, 'sawtooth', 0, f * .72); this.hiss(o, 480, 3, .7, .5, 0, 'bandpass', .2, 260); break;
      case 'touch': for (const f of [932, 988]) this.tone(o, f, .7, .07, 'triangle', 0, f * 1.12); this.hiss(o, 2400, 5, .5, .2, 0, 'bandpass', .2); break;
      case 'ouch': for (const f of [180, 191, 274]) this.tone(o, f, .8, .24, 'sawtooth', 0, f * .5); this.hiss(o, 900, 1, .5, .9, 0, 'bandpass', .02, 300); break;
      case 'grab': for (const f of [233, 247, 349, 370, 523, 740, 784]) this.tone(o, f, 1.4, .26, 'sawtooth', r() * .015, f * .8); this.hiss(o, 2200, .6, .9, 1.4, 0, 'bandpass', .004, 500); this.tone(o, 78, 1.3, 1.4, 'sine', 0, 30); this.hiss(o, 600, .5, 1.2, .9, .2, 'bandpass', .3, 1400); break;
      case 'splash': this.hiss(o, 600, .6, .5, 1.1, 0, 'bandpass', .006, 260); this.hiss(o, 2600, .8, .5, .4, .05, 'bandpass', .06); this.tone(o, 160, .18, .5, 'sine', .02, 420); break;
      case 'drip': { const f = 900 + r() * 900; this.tone(o, f, .07, .6, 'sine', 0, f * 1.7); this.tone(o, f * 1.3, .05, .25, 'sine', .09, f * 2); break; }
      case 'lampon': case 'lampoff': this.hiss(o, 2400, 7, .02, 1); this.tone(o, w === 'lampon' ? 1400 : 900, .04, .25, 'square'); break;
      case 'heart': this.tone(o, 60, .14, 1, 'sine', 0, 40); this.tone(o, 54, .16, .7, 'sine', .19, 36); break;
      case 'breath': this.hiss(o, 900, .9, .7, .35, 0, 'bandpass', .3, 1300); this.hiss(o, 700, .8, .8, .28, .85, 'bandpass', .2, 420); break;
      case 'grind': this.hiss(o, 210, 2.2, 1.3, 1.6, 0, 'bandpass', .3, 150); for (let i = 0; i < 8; i++) this.tone(o, 90 + r() * 35, .1, .22, 'sawtooth', i * .13 + r() * .05, 70); break;
      case 'shut': this.tone(o, 70, 1.4, 1.6, 'sine', 0, 30); this.hiss(o, 300, .6, .7, 1.8, 0, 'bandpass', .003, 120); this.tone(o, 145, .3, .7, 'triangle', 0, 70); break;
      case 'win': [[294, 0], [370, .18], [440, .36], [587, .54], [740, .8]].forEach(([f, t]) => { this.tone(o, f, 1.6, .13, 'sine', t); this.tone(o, f * 2.01, .8, .04, 'sine', t); }); break;
      case 'lose': [[294, 0], [277, .28], [233, .58], [196, .95]].forEach(([f, t]) => { this.tone(o, f, 1.8, .13, 'sine', t); this.tone(o, f * 2.01, .8, .04, 'sine', t); }); break;
    }
  }
};
