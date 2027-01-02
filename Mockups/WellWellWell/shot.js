// node shot.js [folder] [part of a name]: takes the pictures of the playable mockup, then plays whole matches, then a bit of one with a real mouse. Needs playwright and its chromium.
const { chromium } = require('playwright'), path = require('path'), out = process.argv[2] || path.join(__dirname, 'pictures'), only = process.argv[3] || '';
// me and my rival at [a, z], it somewhere, and then some time passes
const S = (t, you, rival, f) => `(() => { PLAY.begin(7, { think: () => ({ lamp: true }) }); const g = PLAY.g, me = g.p[0], r = g.p[1], it = g.it, put = (p, a, z) => { p.a = a; p.z = z; g.cling(p, a, z); }; g.t = ${t}; g.left = 75 - ${t}; g.water = Math.max(0, g.t - 4) * WELL.R.WATER; it.wait = 99; put(me, ${you}); put(r, ${rival}); PLAY.view.rival.fresh = PLAY.view.legs.fresh = true; PLAY.view.eye = null; PLAY.aim(0, -.1); ${f} })()`;
const SCENES = {
  'play-climb': S(30, '0, 10', '-.75, 11.9', `PLAY.aim(-.1, -.15); PLAY.run(1); PLAY.hold(true); PLAY.run(.25);`),
  'play-it': S(24, '0, 9', '2.2, 7', `it.mode = 'climb'; it.z = 6.2; it.a = .25; it.after = 0; PLAY.aim(.1, .78); PLAY.run(1.1);`),
  'play-dark': S(36, '0, 10', '2.6, 7', `PLAY.lamp(false); PLAY.aim(.05, -.1); PLAY.run(1);`),
  'play-grab': S(24, '0, 11', '.9, 10.6', `it.mode = 'climb'; it.z = 9.8; it.a = 0; it.after = 0; PLAY.aim(0, .8); PLAY.run(1.3);`),
  'play-rival': S(40, '0, 8', '.45, 11.2', `it.mode = 'climb'; it.z = 9.6; it.a = .1; it.after = 1; PLAY.aim(.15, -.35); PLAY.run(.75);`),
  'play-eyes': S(8, '0, 4.4', '2.6, 2.4', `PLAY.aim(.3, 1); PLAY.run(1.5);`),
  'play-title': `PLAY.title(); PLAY.run(1)`,
};
(async () => {
  const b = await chromium.launch({ args: ['--use-gl=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist', '--mute-audio'] }); let bad = 0;
  const open = async (q, vp) => { const p = await b.newPage({ viewport: vp }); p.on('pageerror', e => { bad++; console.log('ERR', e.message, (e.stack || '').split('\n')[1]); }); p.on('console', m => { if (m.type() === 'error') { bad++; console.log(m.text().slice(0, 1200)); } }); await p.goto('file://' + path.join(__dirname, 'index.html') + q); await p.waitForFunction(() => window.PLAY && !document.getElementById('load'), null, { timeout: 60000 }); return p; };
  if (only !== 'real' && only !== 'match') { const p = await open('?still', { width: 1920, height: 1080 }); await p.addStyleTag({ content: '*{transition:none!important}' }); for (const [n, f] of Object.entries(SCENES)) { if (!n.includes(only)) continue; const t = Date.now(); await p.evaluate(f); await p.screenshot({ path: path.join(out, n + '.jpg'), quality: 88, type: 'jpeg' }); console.log(n, Date.now() - t, 'ms'); } await p.close(); }
  if (!only || only === 'real') { // somebody who points at the highest stone they can reach that isn't cracked, with a real mouse
    const q = await open('', { width: 480, height: 270 }); await q.evaluate(() => { const v = PLAY.view; v.scale = .4; v.full.samples = 0; v.lamp.castShadow = false; v.fit(); }); await q.click('#go', { noWaitAfter: true, timeout: 90000 }); await q.mouse.down(); const t = Date.now(); let best = 0, f = 0;
    while (Date.now() - t < 60000) {
      const s = await q.evaluate(() => { const { g, view } = PLAY, me = g.p[0], l = g.reachable(me).filter(h => !h.loose).sort((a, b) => b.z - a.z); let to = null; for (const h of l) { const v = view.spot(h); if (v && Math.abs(v.x) < .95 && Math.abs(v.y) < .95) { to = [v.x, -v.y]; break; } } return { to, mode: PLAY.mode, z: me.z, t: g.t, push: g.canPush(me), near: g.it.mode === 'climb' && g.it.after === 0 && me.z - .9 - g.it.z < 2, lamp: me.lamp, score: PLAY.score }; });
      best = Math.max(best, s.z); if (s.mode === 'card') { console.log('a well is over,', s.score.join('-')); break; } if (s.to) await q.mouse.move((s.to[0] + 1) * 240, (s.to[1] + 1) * 135); if (s.push) await q.keyboard.press('e'); if (s.near === s.lamp) { await q.keyboard.press('f'); f++; } await q.waitForTimeout(50);
    } await q.mouse.up(); await q.keyboard.press('Escape'); await q.waitForFunction(() => PLAY.mode !== 'play'); const mode = await q.evaluate(() => PLAY.mode); await q.click('#go', { noWaitAfter: true, timeout: 30000 }); if (mode !== 'pause' && mode !== 'card' || await q.evaluate(() => PLAY.mode) !== 'play') { bad++; console.log("didn't pause and carry on", mode); } const z = await q.evaluate(() => [PLAY.g.t, PLAY.view.scale]); console.log(`played ${z[0].toFixed(0)} s of the well, got to ${best.toFixed(1)} m, lamp ${f} times, pixels ${z[1].toFixed(2)}`); if (best < 5) { bad++; console.log("didn't get anywhere"); }
  }
  if (!only || only === 'match') { // whole matches, without drawing them: somebody who takes a moment to see and to point, and now and then grabs a cracked stone
    const q = await open('?still', { width: 480, height: 270 }); const o = await q.evaluate(slow => { const V = PLAY.view, out = []; V.quiet = true; for (let m = 0; m < 12; m++) { PLAY.title(); document.getElementById('go').click(); let n = 0, see = 0, to = null, x = 0, y = 0; const wells = []; while (n++ < 60 * 400) {
      const { g, mode } = PLAY; if (mode === 'card') { wells.push(`${g.over.winner === 0 ? 'won' : g.over.winner ? 'lost' : 'level'} ${g.over.how} ${g.p.map(p => p.z.toFixed(0)).join(':')}`); const end = Math.max(...PLAY.score) > 1; if (end) break; document.getElementById('go').click(); continue; }
      const me = g.p[0], near = g.it.mode === 'climb' && g.it.after === 0 && me.z - .9 - g.it.z < 2.5; PLAY.lamp(!near); if (g.canPush(me) && Math.random() < .02) PLAY.push(); if (!me.hands.some(h => h.to) && (see += 1 / 60) > slow) { see = 0; const l = g.reachable(me).filter(h => !h.loose || Math.random() < (me.lamp ? .1 : .6)).sort((a, b) => b.z - a.z); to = l.find(h => { const v = V.spot(h); return v && Math.abs(v.x) < 1 && Math.abs(v.y) < 1; }); }
      if (to) { const v = V.spot(to); if (v) { x += (v.x - x) * .15; y += (-v.y - y) * .15; } } PLAY.aim(Math.max(-1, Math.min(1, x)), Math.max(-1, Math.min(1, y))); PLAY.hold(!!to && PLAY.target === to); V.quiet = true; PLAY.step(1 / 60); } out.push(wells.join(', ')); } return out; }, .3); console.log(o.join('\n')); if (o.some(x => !x)) { bad++; console.log('a match without an end'); } await q.close();
  }
  await b.close(); process.exitCode = bad ? 1 : 0;
})();
