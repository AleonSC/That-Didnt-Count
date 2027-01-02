// node Art/AccidentProne/hud.js: what is drawn on the screen of Accident Prone, into Assets/Resources/AccidentProne/Hud. Twice as large as it's shown. Needs Playwright.
'use strict';
const fs = require('fs'), path = require('path'), { chromium } = require('playwright'), OUT = path.join(__dirname, '../../Assets/Resources/AccidentProne/Hud'), W = '#fff';
const bone = 'M8 22C3 16 4 6 15 4C26 6 27 16 22 22C20 30 20 34 22 40C26 46 26 48 22 52C20 60 20 66 23 72C29 80 24 88 15 88C6 88 1 80 7 72C10 66 10 60 8 52C4 48 4 46 8 40C10 34 10 30 8 22Z', arrow = d => `<path transform="rotate(${d} 12 12)" d="M12 4L20 18H4Z" fill="${W}"/>`;
const all = {
  // a key: its two ends, and the middle is filled in
  KeyLeft: [12, 40, `<path d="M12 1.5H9Q1.5 1.5 1.5 9V31Q1.5 38.5 9 38.5H12" fill="none" stroke="${W}" stroke-width="3"/>`], KeyRight: [12, 40, `<path d="M0 1.5H3Q10.5 1.5 10.5 9V31Q10.5 38.5 3 38.5H0" fill="none" stroke="${W}" stroke-width="3"/>`], KeyMiddle: [4, 40, `<path d="M0 1.5H4M0 38.5H4" stroke="${W}" stroke-width="3"/>`],
  Arrow0: [24, 24, arrow(-90)], Arrow1: [24, 24, arrow(0)], Arrow2: [24, 24, arrow(90)], Arrow3: [24, 24, arrow(180)],
  Bone: [30, 92, `<path d="${bone}" fill="${W}"/>`], Bone0: [30, 92, `<path d="${bone}" fill="none" stroke="${W}" stroke-width="3"/>`],
  Eye: [56, 40, '<path transform="translate(28 20)" d="M-25 0Q0 -30 25 0Q0 30 -25 0Z" fill="#06080a90" stroke="#8fc4ff" stroke-width="4.5"/><circle cx="28" cy="20" r="8" fill="#8fc4ff"/>'],
  Dot: [32, 32, '<circle cx="16" cy="16" r="9" fill="none" stroke="#000" stroke-opacity=".45" stroke-width="9"/><circle cx="16" cy="16" r="9" fill="none" stroke="#f4efe2" stroke-width="4"/>'],
  Aim: [22, 22, '<circle cx="11" cy="11" r="8" fill="#000" fill-opacity=".4"/><circle cx="11" cy="11" r="5" fill="#f4efe2"/>'],
  Ball: [26, 26, '<defs><radialGradient id="g"><stop offset=".5" stop-color="#4f9df0"/><stop offset="1" stop-color="#4f9df0" stop-opacity="0"/></radialGradient></defs><circle cx="13" cy="13" r="13" fill="url(#g)"/><circle cx="13" cy="13" r="8.5" fill="#4f9df0"/>'],
  RingBack: [110, 110, '<circle cx="55" cy="55" r="46" fill="none" stroke="#06080a" stroke-opacity=".5" stroke-width="10"/>'], Notch: [8, 10, `<rect width="8" height="10" rx="2" fill="${W}"/>`], Paint: [4, 4, `<rect width="4" height="4" fill="${W}"/>`],
};
(async () => {
  fs.mkdirSync(OUT, { recursive: true }); const b = await chromium.launch(), p = await b.newPage({ deviceScaleFactor: 2, viewport: { width: 400, height: 300 } });
  for (const [n, [w, h, s]] of Object.entries(all)) { await p.setContent(`<style>body{margin:0}svg{display:block}</style><svg width="${w}" height="${h}" viewBox="0 0 ${w} ${h}">${s}</svg>`); await p.screenshot({ path: path.join(OUT, n + '.png'), omitBackground: true, clip: { x: 0, y: 0, width: w, height: h } }); }
  await b.close(); console.log(Object.keys(all).length, 'pictures');
})();
