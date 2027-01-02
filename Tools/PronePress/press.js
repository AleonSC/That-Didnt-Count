// Pictures of Accident Prone without Unity: the game's own rules, view, shaders and words on the screen.
//   node press.js <name> <width> <height> <who looks: 0, 1, -1 somebody who only watches> <seed> <seconds, or an event: Nudge:2+0.4 (0.4 s after the 2nd)> ...
//     [--out folder] [--hud]
// Two bots play. PRONE_SHOW="bath|bed|kitchen|hall" stands still in that room instead: PRONE_OFF="soap,kettle" nudges those, PRONE_LOOK="degrees right,up" is where
// they look, PRONE_WORK=1 works, PRONE_BEHIND=1 puts Death there too, PRONE_OVER="thing" aims at that. Needs what draw.js of ApexPress says.
'use strict';
require('../ApexPress/draw.js').press(__dirname, 'PronePress', process.argv.slice(2), 40);
