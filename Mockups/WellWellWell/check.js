// node check.js [matches]: the computer against itself, and against people with one idea each.
require('./sim.js'); const { Game, Bot, R } = WELL, N = +process.argv[2] || 300, one = process.argv[3], cp = require('child_process');
if (process.env.WELL) Object.assign(R, JSON.parse(process.env.WELL)); // try other numbers: WELL='{"IT":1.4}' node check.js
const people = { 'the same': {}, 'slower': { slow: .5 }, 'as fast as it can': { gap: -99 }, 'fast, never touches the lamp': { gap: -99, lamp: false }, 'always in the dark': { lamp: 'off' }, 'far behind, late dash': { gap: 4, last: 10 }, 'close, very late dash': { gap: .5, last: 5 }, 'hangs back, never pushes': { mean: 0 }, 'grabs any stone': { sharp: 0 } };
if (!one) Promise.all(Object.keys(people).map(k => new Promise(f => cp.execFile(process.execPath, [__filename, N, k], (e, o) => f(o || String(e)))))).then(o => console.log(o.join('').trimEnd())); // each of them by itself, so it's over sooner
else { const name = one, who = people[one];
  const o = { win: 0, lose: 0, even: 0 }, c = {}; let Z = 0, z = 0, T = 0, out = 0, lead = 0, wet = 0;
  for (let s = 1; s <= N; s++) {
    const g = new Game(s), a = new Bot(0, s + 5e5, who), b = new Bot(1, s); let ahead = -1; while (!g.over) { g.step(1 / 60, [a.think(g), b.think(g)]); if (g.p[0].z < g.water + .3) wet += 1 / 60; const w = g.p[0].z > g.p[1].z ? 0 : 1; if (Math.abs(g.p[0].z - g.p[1].z) > .3 && w !== ahead) { ahead = w; lead++; } }
    o[g.over.winner < 0 ? 'even' : g.over.winner ? 'lose' : 'win']++; if (g.over.how === 'out') out++; Z += g.p[0].z; z += g.p[1].z; T += g.t; for (const e of g.events) { const k = e.kind + (e.by === 0 || e.to === 0 ? ' you' : e.by === 1 || e.to === 1 ? ' them' : ''); c[k] = (c[k] || 0) + 1; }
  } const f = k => ((c[k] || 0) / N).toFixed(1);
  console.log(name.padEnd(30), `win ${(o.win / N * 100).toFixed(0)}%`.padEnd(8), `| ${(Z / N).toFixed(0)} m, ${(z / N).toFixed(0)} m, out ${(out / N * 100).toFixed(0)}%, ${(T / N).toFixed(0)} s | caught ${f('grab you')}/${f('grab them')} pushed ${f('push them')}/${f('push you')} loose ${f('loose you')}/${f('loose them')} ouch ${f('ouch')} slips ${f('slip you')}/${f('slip them')} it turns ${((+f('turn you')) + (+f('turn them'))).toFixed(1)}, lead changes ${(lead / N).toFixed(1)}, in the water ${(wet / N).toFixed(0)} s`);
}
