// Puts it together: your mouse, the rounds, and what's written on the screen. ?still: nothing moves unless shot.js says so.
(() => {
  const { R, Game, Bot, turn, clamp } = WELL, $ = id => document.getElementById(id), still = /still/.test(location.search), view = new View($('c')), sound = new Sound(), HUD = $('hud'), aim = { x: 0, y: 0 }, LEVEL = [{ slow: .9, sharp: .6, mean: .4 }, { slow: .5, sharp: .7, mean: .6 }, { slow: .25, sharp: .8, mean: .8 }];
  let g, bot, me, mode = 'title', round = 0, score = [0, 0], held = false, want = 0, push = 0, lamp = true, target = null, heard = 0, over = 0, wide = 1920, said = 0, last = 0, slow = 0, tried = 0;

  const near = (a, z) => { const p = g.p[0], d = Math.hypot(turn(a - p.a), z - p.z); return [1 / (1 + d * .45), Math.sin(turn(a - p.a - view.look.yaw)) * .7, 9000 / (1 + d * .6)]; }, say = (t, s = 1.6) => { $('say').textContent = t; $('say').className = 'on'; said = s; };
  function listen() {
    for (; heard < g.events.length; heard++) {
      const e = g.events[heard], p = e.h || g.p[e.by] || (e.a !== undefined ? { a: e.a, z: e.z ?? g.water } : g.it), [v, pan, cut] = near(p.a, p.z), mine = e.by === 0; let k = e.kind, x = 1; if (k === 'lamp') k = e.on ? 'lampon' : 'lampoff'; if (k === 'slip' && e.why === 'stone') sound.play('stone', v, pan, cut); if (k === 'letgo') k = 'splash'; if (k === 'reach') x = .35; if (k === 'grip') x = mine ? .35 : .5; if (k === 'turn' || k === 'touch') { if (e.to !== 0) continue; x = .8; }
      if (k === 'over') continue; sound.play(k, v * x, mine ? 0 : pan, cut);
      if (e.kind === 'turn' && e.to === 0 && mode === 'play' && tried++ < 2) say('It’s after you'); if (e.kind === 'grab' && e.by === 1) say('It has your rival'); if (e.kind === 'slip' && e.by === 0 && e.why === 'push') say('Pushed'); if (e.kind === 'slip' && e.by === 1 && e.why === 'stone') say('Hit your rival'); if (e.kind === 'ouch') say('Hit it');
    }
  }
  view.slap = s => { const [v, pan, cut] = near(s.a, s.z); sound.play('slap', v, pan, cut); };

  function well(seed, foe) { g = new Game(seed); me = g.p[0]; bot = foe || new Bot(1, seed, LEVEL[Math.min(round, 2)]); lamp = true; target = null; heard = 0; over = 0; held = false; want = push = 0; view.enter(g); view.look.yaw = 0; view.look.pitch = 1.1; $('say').className = ''; }
  function begin(seed = Math.random() * 1e9 | 0, foe) { well(seed, foe); mode = 'play'; $('card').className = ''; document.body.className = 'play'; HUD.hidden = false; show(); }
  function card(h, p, b, go) { const c = $('card'); c.innerHTML = '<h1></h1><p></p><button id="go"></button>'; c.children[0].textContent = h; c.children[1].textContent = p; c.children[2].textContent = b; c.className = 'on'; document.body.className = ''; $('go').onclick = e => { e.stopPropagation(); sound.start(); go(); }; held = false; }
  function title() { round = 0; score = [0, 0]; mode = 'title'; well(7, { think: () => ({}) }); g.cling(g.p[1], -.55, 3.4); g.p[1].a = -.55; g.p[1].z = 3.4; HUD.hidden = false; card('Well, Well, Well', 'Be higher than your rival when the lid shuts. Something in the water goes after whoever is higher, and a lit lamp makes you look higher than you are.', 'Climb', () => begin()); show(); }
  function done() {
    const { winner, how } = g.over, z = g.p.map(p => Math.max(0, p.z).toFixed(1) + ' m'); mode = 'card'; if (winner >= 0) score[winner]++; round++; const w = winner === 0, end = score[0] > 1 || score[1] > 1; sound.play(w ? 'win' : 'lose');
    card(winner < 0 ? 'Level' : end ? w ? 'You got out' : 'They got out' : w ? 'You were higher' : 'They were higher', (how === 'out' ? (w ? 'You' : 'Your rival') + ' climbed out of the well. ' : `You ${z[0]}, your rival ${z[1]}. `) + (end ? `${score[0]} wells to ${score[1]}.` : `Best of three: ${score[0]}–${score[1]}.`), end ? 'Play again' : 'Next well', end ? () => { round = 0; score = [0, 0]; begin(); } : () => begin());
  }

  function pick() { let b = null, n = 9; for (const h of g.reachable(me)) { const v = view.spot(h); if (!v) continue; const d = Math.hypot((v.x - aim.x) * view.cam.aspect, v.y + aim.y) - (h === target ? .05 : 0); if (d < n) { n = d; b = h; } } return b; }
  function step(dt) {
    if (mode === 'play') {
      if (!g.over) { target = pick(); want = Math.max(0, want - dt); push = Math.max(0, push - dt); const go = target && (held || want > 0); g.step(dt, [{ to: go ? target : null, lamp, push: push > 0 }, bot.think(g)]); if (go) want = 0; if (push && me.busy) push = 0; listen(); if (g.over) { target = null; if (g.over.how === 'lid') sound.play('shut', 1); } }
      else { const was = over; over += dt; view.dark = clamp(over / (g.over.how === 'lid' ? .9 : 1.6), 0, 1); if (g.over.winner === 1 && was < 1.1 && over >= 1.1) { sound.play('grab', .8); view.red = 1; } if (over > 2.2) done(); }
    }
    if (said > 0 && (said -= dt) <= 0) $('say').className = ''; view.show(g, mode === 'play' || mode === 'title' ? dt : 0, mode === 'play' ? aim : { x: -.35, y: .1 }); const on = mode === 'play' && !g.over; sound.feel(on ? view.close : 0, g.left / R.TIME, on);
  }

  const T = (x, y, t, z, a = 'start', e = '') => `<text x="${x}" y="${y}" font-size="${z}" text-anchor="${a}" ${e}>${t}</text>`;
  function show() {
    const k = innerHeight / 1080; wide = innerWidth / k; HUD.style.width = wide + 'px'; HUD.style.height = '1080px'; HUD.style.transform = `scale(${k})`; const on = mode === 'play' && !g.over; for (const id of ['ring', 'aim', 'rope', 'keys', 'score']) $(id).style.visibility = on ? '' : 'hidden'; if (!on) return;
    const put = (id, x, y) => $(id).style.transform = `translate(${(x + 1) / 2 * wide}px,${(1 - y) / 2 * 1080}px)`, v = target && view.spot(target); $('ring').style.visibility = v ? '' : 'hidden'; if (v) put('ring', v.x, v.y); put('aim', aim.x, -aim.y);
    // a knotted rope: the lid at the top, the water at the bottom, and who hangs where
    const x = 440, a = 110, b = 930, y = m => b - clamp(m / R.DEPTH, 0, 1) * (b - a), knot = (m, c) => `<ellipse cx="${x}" cy="${y(m)}" rx="17" ry="21" fill="${c}" stroke="#0b0d10" stroke-width="4"/><path d="M${x - 15} ${y(m) - 5}q15 10 30 0M${x - 15} ${y(m) + 6}q15 10 30 0" stroke="#0006" stroke-width="3" fill="none"/>`, s = Math.ceil(g.left), f = 1 - g.left / R.TIME; if (!show.twist) { show.twist = ''; for (let i = a + 12; i < b - 4; i += 13) show.twist += `<path d="M${x - 5} ${i}l10 7" stroke="#5d4a31" stroke-width="3"/>`; }
    let y0 = y(g.p[0].z), y1 = y(g.p[1].z); const gap = 40 - Math.abs(y0 - y1); if (gap > 0) { const d = y0 <= y1 ? 1 : -1; y0 -= d * gap / 2; y1 += d * gap / 2; } const w = y(g.water);
    $('rope').innerHTML = `<defs><clipPath id="m"><circle cx="${x}" cy="${a - 28}" r="42"/></clipPath></defs><path d="M${x} ${a}V${b}" stroke="#0b0d10" stroke-width="17"/><path d="M${x} ${a}V${b}" stroke="#b89a68" stroke-width="10"/>${show.twist}<circle cx="${x}" cy="${a - 28}" r="42" fill="#f4efdc"/><rect x="${x - 42 - 84 * (1 - f)}" y="${a - 72}" width="84" height="88" fill="#4a3422" clip-path="url(#m)"/><circle cx="${x}" cy="${a - 28}" r="42" fill="none" stroke="#0b0d10" stroke-width="5"/>${T(x - 62, a - 12, `${s / 60 | 0}:${String(s % 60).padStart(2, 0)}`, 50, 'end', s <= 10 ? 'style="fill:#ff9a7a"' : '')}
${g.it.mode === 'rest' ? '' : `<path d="M${x} ${b}V${y(Math.max(0, g.it.z))}" stroke="#dfe6e2" stroke-width="12" stroke-linecap="round"/>`}${knot(g.p[1].z, '#d8322c')}${knot(g.p[0].z, '#2f78d6')}${T(x - 34, y1 + 12, `Rival ${Math.max(0, g.p[1].z).toFixed(0)} m`, 38, 'end')}${T(x - 34, y0 + 12, `You ${Math.max(0, g.p[0].z).toFixed(0)} m`, 38, 'end')}<g transform="translate(0 ${w - b})"><path d="M${x - 52} ${b + 4}q13 -13 26 0t26 0t26 0t26 0" stroke="#0b0d10" stroke-width="14" fill="none"/><path d="M${x - 52} ${b + 4}q13 -13 26 0t26 0t26 0t26 0" stroke="#7fb4c8" stroke-width="7" fill="none"/></g>`;
    $('k1').lastElementChild.textContent = me.lamp ? 'put out your lamp' : 'light your lamp'; $('k2').className = g.canPush(me) ? '' : 'no'; $('score').textContent = `Well ${round + 1} of 3`;
  }

  const point = e => { aim.x = clamp(e.clientX / innerWidth * 2 - 1, -1, 1); aim.y = clamp(e.clientY / innerHeight * 2 - 1, -1, 1); };
  addEventListener('pointermove', point); addEventListener('pointerdown', e => { point(e); if (mode !== 'play') return; if (e.button === 2) push = .3; else if (e.button === 0) { held = true; want = .35; } }); addEventListener('pointerup', e => { if (e.button === 0) held = false; }); addEventListener('contextmenu', e => e.preventDefault()); addEventListener('blur', () => { held = false; if (mode === 'play' && !still) pause(); });
  addEventListener('keydown', e => { if (e.repeat) return; if (mode !== 'play') return; if (e.code === 'Space') { held = true; want = .35; e.preventDefault(); } if (e.code === 'KeyF') lamp = !lamp; if (e.code === 'KeyE') push = .3; if (e.code === 'Escape') pause(); }); addEventListener('keyup', e => { if (e.code === 'Space') held = false; });
  function pause() { if (g.over) return; mode = 'pause'; card('Paused', 'Hold on.', 'Carry on', () => { mode = 'play'; $('card').className = ''; document.body.className = 'play'; last = 0; }); show(); }
  addEventListener('resize', () => { view.fit(); if (still) { view.show(g, 0, aim); show(); } });
  // fewer pixels on a slow computer
  function frame(now) { requestAnimationFrame(frame); const dt = last ? Math.min(.05, (now - last) / 1000) : 1 / 60, real = last ? now - last : 16; last = now; step(dt); show(); if (real < 200) slow += (real - slow) * .03; if (slow > 27 && view.scale > .45 && now > (frame.at || 0)) { if (view.full.samples > 2) { view.full.samples = 2; view.full.dispose(); } else view.scale *= .82; view.fit(); frame.at = now + 2500; } }

  window.PLAY = { begin, title, step, aim: (x, y) => { aim.x = x; aim.y = y; }, hold: h => held = h, lamp: l => lamp = l, push: () => push = .3, run(s) { const n = Math.max(1, Math.round(s * 60)); for (let i = 0; i < n; i++) { view.quiet = i < n - 1; step(1 / 60); } view.quiet = false; show(); }, get g() { return g; }, get mode() { return mode; }, get target() { return target; }, get score() { return score; }, get round() { return round; }, view, done };
  (document.fonts ? document.fonts.load('40px Fell') : Promise.resolve()).catch(() => {}).then(() => { $('load').remove(); title(); if (!still) requestAnimationFrame(frame); });
})();
