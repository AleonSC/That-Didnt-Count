// The rules, without any pictures. Player 0 is you, player 1 your rival. Places on the wall are [a, z]: a is the way round the well in radians, z metres up from the bottom.
//   It goes after whoever is higher, and a lamp that's lit counts as LAMP metres. When it has somebody, it drags them down.
//   Some stones are loose: they come off in your hand, and hit whatever hangs below: your rival, or it.
//   The lid shuts after TIME seconds. Then the higher one has won. Whoever climbs out before that has, too.
(function (root) {
  const R = { RADIUS: .98, DEPTH: 20, START: 2, TIME: 75, WATER: .12, REACH: .80, ARM: .98, HANG: .35, APART: .30, BLIND: 1.5, LAMP: 2, LOOSE: .17, SLIP: .8,
    GIVE: .34, OFF: .8, HIT: 1.6, PUSH: 1.8, FAR: 1.15, AGAIN: 5, DRAG: 6, IT: 1.3, GRAB: .9, BACK: 3.5, REST: 5, FIRST: 6 };
  class Rng { constructor(s) { this.s = s >>> 0 || 1; } next() { let t = this.s += 0x6D2B79F5; t = Math.imul(t ^ t >>> 15, t | 1); t ^= t + Math.imul(t ^ t >>> 7, t | 61); return ((t ^ t >>> 14) >>> 0) / 4294967296; } in(a, b) { return a + (b - a) * this.next(); } }
  const TAU = Math.PI * 2, turn = d => d - TAU * Math.round(d / TAU), clamp = (x, a, b) => Math.max(a, Math.min(b, x));
  const apart = (p, q) => Math.hypot(turn(p.a - q.a) * R.RADIUS, p.z - q.z), ease = t => t * t * (3 - 2 * t);

  class Game {
    constructor(seed = 1) {
      const r = this.rng = new Rng(seed); this.t = 0; this.left = R.TIME; this.water = 0; this.over = null; this.events = []; this.falling = []; this.holds = []; this.rows = [];
      for (let z = .5, tries = 0; z < R.DEPTH - .2; z += .05) for (tries = 0; tries < 5; tries++) { const h = { a: r.in(-Math.PI, Math.PI), z: z + r.in(0, .05) }; if (this.near(h, R.APART).length) continue; h.id = this.holds.length; h.loose = z > 4 && r.next() < R.LOOSE; h.kind = Math.floor(r.in(0, 3)); h.tilt = r.in(-.2, .2); h.gone = false; this.holds.push(h); (this.rows[Math.floor(h.z)] ||= []).push(h); }
      this.p = [0, 2.1].map((a, i) => { const p = { i, a, z: R.START, vz: 0, mode: 'climb', hands: [], lamp: true, wait: 0, push: 0, busy: 0, slip: 0, best: 0, falls: 0 }; return p; }); this.p.forEach(p => this.cling(p, p.a, R.START));
      this.it = { a: 1, z: -2, mode: 'rest', wait: R.FIRST, after: -1, grab: 0, puzzled: 0 };
    }
    say(kind, o) { this.events.push({ kind, t: this.t, ...o }); }
    near(at, d) { const o = []; for (let k = Math.floor(at.z - d); k <= Math.floor(at.z + d); k++) for (const h of this.rows[k] || []) if (!h.gone && apart(h, at) < d) o.push(h); return o; }
    taken(h, but) { return this.p.some(p => p.hands.some(q => q !== but && (q.h === h || q.to === h))); }
    // both hands on the nearest good stones
    cling(p, a, z) {
      for (const d of [.7, 1, 1.5]) for (const s of [0]) {
        const all = this.near({ a, z: z + R.HANG }, d).filter(h => !h.loose && !this.taken(h, p.hands[0]) && !this.taken(h, p.hands[1])); let best = null, b = 9;
        for (const l of all) for (const r of all) { const w = turn(r.a - l.a) * R.RADIUS; if (w < .22 || apart(l, r) > R.REACH) continue; const e = Math.abs((l.z + r.z) / 2 - z - R.HANG) + Math.abs(w - .5) * .4 + Math.abs(turn((l.a + turn(r.a - l.a) / 2) - a)) * .6; if (e < b) { b = e; best = [l, r]; } }
        if (best) { p.hands = best.map(h => ({ h, to: null, t: 0, T: 1, off: 0, give: 0 })); p.mode = 'climb'; p.wait = 0; return true; }
      } return false;
    }
    hang(p) { const on = p.hands.map(h => h.h).filter(Boolean), q = on.length ? on : [p], a = q[0].a; return { a: a + q.reduce((s, h) => s + turn(h.a - a), 0) / q.length, z: q.reduce((s, h) => s + h.z, 0) / q.length - R.HANG }; }
    // can hand k of player p get to stone h?
    can(p, k, h) {
      const o = p.hands[1 - k], me = p.hands[k]; if (p.mode !== 'climb' || !o.h || o.to || me.to || me.off > 0 || o.give > 0 && !me.h || h.gone || h === me.h || h === o.h) return false;
      const w = turn(h.a - o.h.a) * R.RADIUS * (k ? 1 : -1); return apart(h, o.h) < R.REACH && apart(h, { a: p.a, z: p.z + .12 }) < R.ARM && h.z > p.z - .35 && w > -.34 && !this.taken(h) && !this.crowded(p, h);
    }
    crowded(p, h) { const q = this.p[1 - p.i]; return Math.abs(turn(h.a - q.a)) * R.RADIUS < .40 && h.z < q.z + .8 && h.z > q.z - 1.1; }
    // the hand that should go there: the lower one, unless only the other can
    hand(p, h) { const k = [0, 1].filter(k => this.can(p, k, h)); if (k.length < 2) return k.length ? k[0] : -1; const z = p.hands.map(q => q.h ? q.h.z : -9); return Math.abs(z[0] - z[1]) > .12 ? (z[0] < z[1] ? 0 : 1) : turn(h.a - p.a) > 0 ? 1 : 0; }
    reachable(p) { if (p.mode !== 'climb' || p.busy > 0 || p.hands.some(h => h.to)) return []; return this.near({ a: p.a, z: p.z + .12 }, R.ARM).filter(h => this.hand(p, h) >= 0); }
    high(i) { return this.p[i].z + (this.p[i].lamp ? R.LAMP : 0); }
    canPush(p) { const q = this.p[1 - p.i]; return p.mode === 'climb' && q.mode === 'climb' && p.push <= 0 && !p.hands.some(h => h.to || !h.h) && apart(p, q) < R.FAR + .35 && Math.abs(turn(p.a - q.a)) * R.RADIUS < R.FAR; }
    knock(p, d, why) { if (p.mode !== 'climb') return; p.mode = 'slip'; p.slip = d; p.vz = 0; p.falls++; p.hands.forEach(h => { h.h = h.to = null; h.off = h.give = 0; }); this.say('slip', { by: p.i, why }); }

    // input[i]: { to: a stone or null, lamp, push }
    step(dt, input) {
      if (this.over) return; this.t += dt; this.left -= dt; this.water = Math.max(0, this.t - 4) * R.WATER;
      for (const p of this.p) this.move(p, input[p.i] || {}, dt);
      for (const s of this.falling) {
        s.v += 9.8 * dt; const was = s.z; s.z -= s.v * dt;
        for (const p of this.p) if (p.i !== s.by && !s.hit && p.mode === 'climb' && was > p.z && s.z <= p.z + .25 && Math.abs(turn(p.a - s.a)) * R.RADIUS < .42) { s.hit = true; this.knock(p, R.HIT, 'stone'); }
        const it = this.it; if (!s.hit && it.mode === 'climb' && was > it.z && s.z <= it.z + .2 && Math.abs(turn(it.a - s.a)) * R.RADIUS < .45) { s.hit = true; it.z -= R.BACK; it.puzzled = 1; it.grab = 0; this.say('ouch', { z: it.z, a: it.a }); }
        if (s.z < this.water && !s.wet) { s.wet = true; this.say('splash', { a: s.a }); }
      } this.falling = this.falling.filter(s => s.z > this.water - 2);
      this.hunt(dt);
      const out = this.p.find(p => p.z > R.DEPTH - .5); if (out) return this.end(out.i, 'out'); if (this.left <= 0) { const d = this.p[0].z - this.p[1].z; this.left = 0; this.end(Math.abs(d) < .02 ? -1 : d > 0 ? 0 : 1, 'lid'); }
    }
    move(p, q, dt) {
      p.push = Math.max(0, p.push - dt); p.busy = Math.max(0, p.busy - dt); if (q.lamp !== undefined && q.lamp !== p.lamp) { p.lamp = q.lamp; this.say('lamp', { by: p.i, on: p.lamp }); }
      if (p.mode === 'slip') { p.vz = Math.min(7, p.vz + 11 * dt); const d = p.vz * dt; p.z -= d; p.slip -= d; if (p.slip <= 0 || p.z < this.water - .4) { p.z = Math.max(p.z, this.water - .4, R.START * .6); if (!this.cling(p, p.a, p.z)) p.slip = .2; else this.say('catch', { by: p.i }); } return; }
      if (p.mode === 'drag') return; // it has you
      const cold = (p.z - .9 < this.water ? 1.8 : 1) * (p.lamp ? 1 : R.BLIND); // in the water, and feeling your way in the dark
      p.hands.forEach((h, k) => {
        if (h.off > 0 && (h.off -= dt) <= 0) h.off = 0;
        if (h.to) { h.t += dt / h.T; if (h.t >= 1) { h.h = h.to; h.to = null; h.t = 0; if (h.h.loose) { h.give = R.GIVE; this.say('crumble', { by: p.i, h: h.h }); } else this.say('grip', { by: p.i, h: h.h }); } }
        else if (h.give > 0 && (h.give -= dt) <= 0) { const s = h.h; h.give = 0; h.h = null; h.off = R.OFF; s.gone = true; this.falling.push({ id: s.id, a: s.a, z: s.z, v: 0, by: p.i }); this.say('loose', { by: p.i, h: s }); return this.knock(p, R.SLIP, 'loose'); }
      });
      if (p.mode !== 'climb') return; if (!p.hands[0].h && !p.hands[1].h && !p.hands[0].to && !p.hands[1].to) return this.knock(p, 1, 'nothing');
      if (q.push && this.canPush(p)) { const o = this.p[1 - p.i]; p.push = R.AGAIN; p.busy = .5; this.say('push', { by: p.i, up: o.z > p.z }); this.knock(o, R.PUSH, 'push'); }
      if (q.to && p.busy <= 0 && !q.to.gone) { const k = this.hand(p, q.to); if (k >= 0) { const h = p.hands[k], from = h.h || { a: p.a + (k ? .25 : -.25), z: p.z }; h.from = { a: from.a, z: from.z }; h.to = q.to; h.h = null; h.t = 0; h.T = (.26 + .20 * apart(from, q.to)) * cold; this.say('reach', { by: p.i, k }); } }
      const b = this.hang(p), m = p.hands.find(h => h.to); if (m) { const e = ease(m.t) * .5; b.a += turn(m.to.a - b.a) * e; b.z += (m.to.z - R.HANG - b.z) * e; } const f = 1 - Math.exp(-dt * 9); p.a += turn(b.a - p.a) * f; p.z += (b.z - p.z) * f; p.best = Math.max(p.best, p.z);
    }
    hunt(dt) {
      const it = this.it, P = this.p; if (it.mode === 'rest') { it.z = this.water - 2; if ((it.wait -= dt) <= 0) { it.mode = 'climb'; it.z = this.water - .5; it.after = -1; this.say('rise'); } return; }
      if (it.mode === 'hold') { const p = P[it.after]; it.v = Math.min(8, it.v + 16 * dt); const d = it.v * dt; p.z -= d; it.drag -= d; it.z = p.z - .9; p.a += turn(it.a - p.a) * dt * 2;
        if (it.drag <= 0 || p.z < this.water + .3) { p.z = Math.max(p.z, this.water + .2, R.START * .6); p.mode = 'slip'; p.slip = .05; p.vz = 0; it.mode = 'rest'; it.wait = R.REST; this.say('letgo', { by: p.i }); } return; }
      const a = this.high(0), b = this.high(1), want = it.after < 0 ? (a >= b ? 0 : 1) : this.high(it.after) < this.high(1 - it.after) - .5 ? 1 - it.after : it.after;
      if (want !== it.after) { if (it.after >= 0) it.puzzled = .9; it.after = want; it.grab = 0; this.say('turn', { to: want }); }
      if ((it.puzzled -= dt) > 0) return; const p = P[it.after], feet = p.z - .9, d = feet - it.z, s = turn(p.a - it.a); it.a = turn(it.a + clamp(s, -dt * 1.6, dt * 1.6)); it.z += clamp(d, -dt * R.IT * 1.6, dt * R.IT);
      if (Math.abs(d) < .3 && Math.abs(s) < .5 && p.mode === 'climb') { if (!it.grab) this.say('touch', { to: p.i }); it.grab += dt; if (it.grab >= R.GRAB) { it.mode = 'hold'; it.v = 0; it.drag = R.DRAG; it.grab = 0; p.mode = 'drag'; p.falls++; p.hands.forEach(h => { h.h = h.to = null; h.off = h.give = 0; }); this.say('grab', { by: p.i }); } } else it.grab = Math.max(0, it.grab - dt);
    }
    end(winner, how) { this.over = { winner, how }; this.say('over', { winner, how }); }
  }

  // Your rival. It knows what anybody hanging there would: how high you are, what its own lamp shows, and how near the slapping sounds.
  class Bot {
    constructor(i, seed, o = {}) { const r = this.rng = new Rng(seed * 17 + i); this.i = i; this.o = { slow: .22, gap: r.in(.6, 1.8), last: r.in(11, 17), fear: r.in(3, 5.5), sharp: .8, mean: .7, lamp: true, ...o }; this.next = r.in(.5, 1.2); this.lamp = true; this.lampAt = 0; this.pushAt = 9e9; this.seen = {}; }
    think(g) {
      const i = this.i, me = g.p[i], you = g.p[1 - i], r = this.rng, o = this.o, out = { to: null, lamp: this.lamp, push: false }, it = g.it, mine = it.mode === 'climb' && it.after === i, gap = me.z - .9 - it.z, scared = mine && gap < o.fear;
      // the lamp: out when it's coming and that could send it after the other one
      if (o.lamp && g.t > this.lampAt) { const w = o.lamp === 'off' ? false : !(scared && me.z < you.z + (you.lamp ? R.LAMP : 0) + .6) && !(g.left < o.last && me.z > you.z - 1); if (w !== this.lamp) { this.lamp = w; this.lampAt = g.t + r.in(1.8, 3.2); } }
      if (g.canPush(me)) { if (this.pushAt > 1e9) this.pushAt = g.t + (r.next() < o.mean ? r.in(.25, 1.0) : r.in(2, 4)); else if (g.t > this.pushAt) { out.push = true; this.pushAt = 9e9 + 1; } } else this.pushAt = 9e9 + 1;
      if (me.mode !== 'climb' || me.hands.some(h => h.to)) { this.next = Math.max(this.next, g.t + r.in(.5, 1.5) * o.slow); return out; } if (g.t < this.next) return out;
      const all = g.reachable(me); if (!all.length) return out; const knows = h => this.seen[h.id] ??= h.loose && r.next() < (me.lamp ? o.sharp : .12) ? 1 : 2;
      if (mine && gap < 3 && gap > .2) { const s = all.find(h => knows(h) === 1 && Math.abs(turn(h.a - it.a)) * R.RADIUS < .5); if (s) { out.to = s; return out; } }
      const sprint = g.left < o.last || it.mode !== 'climb' && it.wait > 1.5 || you.mode === 'drag' || me.z - .9 < g.water + 2 || o.gap < -50; // now or never
      if (!sprint) { if (me.z > you.z - o.gap && !(scared && me.z > you.z + 2.5)) return out; }
      let best = null, b = -9; for (const h of all) { if (knows(h) === 1) continue; const k = g.hand(me, h), from = me.hands[k].h, up = h.z - (from ? from.z : me.z), side = Math.abs(turn(h.a - me.a)) * R.RADIUS, e = up - side * .45 - (Math.abs(you.z - me.z) < 3 ? Math.max(0, Math.abs(turn(h.a - you.a)) - .9) * o.mean * .25 : 0) + r.in(0, .12); if (e > b) { b = e; best = h; } }
      if (best && b > -.1) out.to = best; else if (best && g.t > this.next + .5) { out.to = best; this.next = g.t; } return out;
    }
  }
  root.WELL = { R, Rng, Game, Bot, turn, apart, clamp, ease };
})(typeof window === 'undefined' ? globalThis : window);
