# Well, Well, Well

A mockup for a new horror game, one against one. You're both at the bottom of an old well, and something lives down there. Climb. Somebody up top is pushing the lid shut, and when it's closed, whoever is higher has won.

**The first look can be played:** open `index.html` in a browser, against the computer.

| | |
|---|---|
| **Mouse** | look and point |
| **Hold click** (or Space) | climb, hand over hand, to the stone with the ring |
| **F** | your lamp |
| **E** (or right click) | push your rival when they're close: 2 m down |

- **It goes after whoever is higher.** A lit lamp counts as 2 m. When it has you, it drags you 6 m down, and then it's gone for 5 seconds.
- **Cracked stones** come off in your hand: you drop 0.8 m, and the stone hits whoever hangs below. That works on it, too.
- **Without your lamp** you can't see the cracks, and you need half as long again for every stone.
- **The water rises,** and in it you climb half as fast.
- After 75 seconds the lid is shut and the higher one wins. Or you climb out, all 20 m, before that. Best of three wells, and your rival gets quicker.

![](pictures/play-rival.jpg)

| | |
|---|---|
| ![](pictures/play-it.jpg) | ![](pictures/play-eyes.jpg) |
| ![](pictures/play-climb.jpg) | ![](pictures/play-dark.jpg) |

`sim.js` has the rules and your rival without any pictures, and `node check.js` lets it play against itself and against people with one habit each. No habit won more than 54% of the time.

## The two looks

Both show the same moment: 41 seconds left, the lid is halfway across, and your rival (red) is two metres ahead of you (blue). So it's after them.

| | |
|---|---|
| ![](pictures/1-eye.jpg) | ![](pictures/2-paper.jpg) |

- **`1-eye`**: through your own eyes, looking up. Its arm goes past you to your rival. The rope on the right shows who hangs where, and the water.
- **`2-paper`**: cut out of paper, with a lamp behind it, from the side. You see everything at once: both of you, the lid, and it.

## The idea

- **It goes after whoever is higher.** So you'd rather hang just below your rival, and pass at the last second.
- **The water rises,** so you can't both wait at the bottom.
- **If it gets you,** it drags you down a good stretch. Nobody is out before the lid is shut.
- **Your light** shows which stones are loose, but it also draws it to you. Put it out and you climb blind.
- **Your rival:** grab their ankle, kick them, or drop stones on them.
- Best of three wells.

Your hands and your rival's body in the first look are borrowed from You Watch It and Hush. Everything else is made here.

```
pip install bpy==5.3.1 numpy scipy pillow scikit-image shapely OpenEXR
export WELL_WORK=/tmp/well
python3 eye.py 1 40                # .5 16 for a quick look
python3 paper.py 1 48
python3 finish.py                  # moonlight, glow, grain
node hud.js /tmp/well              # what's on the screen, into pictures/

python3 figure.py                  # the playable one: every shape -> shapes.js
node shot.js                       # pictures of it -> pictures/play-*.jpg, then whole matches, then a real mouse
```
