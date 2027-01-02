"""python pack.py [rooms]: the pictures of render.py, and the mockup's of your hands (Mockups/AccidentProne/play.py), with the film look on them, into Assets/Resources/AccidentProne.
Where they belong goes into ProneBoxes.cs.

Everything that can be somewhere else is kept as what it does to the picture without it: picture * a + rgb. So things go in front of each other and their
shadows and lights add up. Those are two pictures in one: rgb on top, GAP rows, and a below."""
import collections, sys, os, json, glob, re
from multiprocessing import Pool
import numpy as np, OpenEXR
from scipy import ndimage as nd
from PIL import Image
from places import ROOMS, THINGS, MESS
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.join(HERE, '..', '..'); WORK = os.environ.get('PRONE_WORK', os.path.join(HERE, 'work')); OUT = os.path.join(ROOT, 'Assets/Resources/AccidentProne'); CODE = os.path.join(ROOT, 'Assets/Scripts/Scenarios/AccidentProne/ProneBoxes.cs')
GAIN = {'bath': 1.35, 'bed': 2.0, 'kitchen': 1.6, 'hall': 2.1}; GAP, MORE = 16, 130  # rows between the two halves; how far round a piece its glow is worked out
POSES = ['-1', '0', '1', 'work']


def load(path, r): c = OpenEXR.File(path + '.exr').parts[0].channels; k = [q for q in c if c[q].pixels.ndim == 3]; return (c[k[0]].pixels if k else np.stack([c[q].pixels for q in 'RGB'], -1))[..., :3].astype(np.float32) * GAIN[r]


def blur(a, s):
    """Wide ones on a small copy."""
    f = max(1, int(s / 5)); h, w = a.shape[0] // f * f, a.shape[1] // f * f; b = a[:h, :w].reshape(h // f, f, w // f, f, 3).mean((1, 3)) if f > 1 else a; b = nd.gaussian_filter(b, (s / f, s / f, 0))
    return np.stack([np.asarray(Image.fromarray(b[..., i]).resize((a.shape[1], a.shape[0]), Image.BICUBIC)) for i in range(3)], -1) if f > 1 else b


def look(c):
    """A little glow, soft lights, blue in the dark."""
    c = np.maximum(np.nan_to_num(c, posinf=50.), 0); hot = np.clip(c - .7, 0, 1.6); c = np.maximum(c + sum(blur(hot, r) * a for r, a in ((4, .25), (22, .22), (90, .30))), 0); c = (c / (1 + c * .30)) ** (1 / 2.2); g = (c @ np.array([.3, .59, .11], np.float32))[..., None]
    c = np.clip(c + np.array([-.012, .006, .016], np.float32) * (1 - np.clip(g * 2.4, 0, 1)), 0, 1); return c + .20 * c * (1 - c) * (2 * c - 1) * 2


def save(r, n, c, q=90):
    os.makedirs(os.path.join(OUT, r), exist_ok=True); d = np.random.RandomState(1).random(c.shape[:2])[..., None]; Image.fromarray((c * 255 + d).clip(0, 255).astype(np.uint8)).save(os.path.join(OUT, r, n + '.jpg'), quality=q, subsampling=0, optimize=True)


def piece(r, n, path, raw, plain, shape=None, whole=False):
    """What one thing does to the picture without it. whole: it just takes the place of what was there."""
    x0, y0, x1, y1 = json.load(open(path + '.json')); p = load(path, r); assert p.shape[:2] == (y1 - y0, x1 - x0), (n, p.shape); H, W = raw.shape[:2]; m = np.ones(p.shape[:2], np.float32); w = [34] * 4; s = None
    if shape is not None:
        s = np.asarray(Image.open(shape), np.float32) / 255; ys, xs = np.nonzero(s > .3); w = [int(np.clip(v * .9, 34, 170)) for v in (xs.min(), x1 - x0 - xs.max(), ys.min(), y1 - y0 - ys.max())]  # its light reaches further than the thing itself
    up = lambda e: (lambda q: q * q * (3 - 2 * q))(np.arange(e) / e)
    if x0 > 0: m[:, :w[0]] *= up(w[0])
    if x1 < W: m[:, -w[1]:] *= up(w[1])[::-1]
    if y0 > 0: m[:w[2]] *= up(w[2])[:, None]
    if y1 < H: m[-w[3]:] *= up(w[3])[::-1][:, None]
    X0, Y0, X1, Y1 = max(0, x0 - MORE), max(0, y0 - MORE), min(W, x1 + MORE), min(H, y1 + MORE); c = raw[Y0:Y1, X0:X1].copy(); at = (slice(y0 - Y0, y1 - Y0), slice(x0 - X0, x1 - X0)); c[at] = c[at] * (1 - m[..., None]) + p * m[..., None]; new = look(c)[at]; old = plain[y0:y1, x0:x1]
    d = np.abs(new - old).max(-1); d = nd.gaussian_filter(nd.maximum_filter(nd.gaussian_filter(d, 1.2), 7), 3); m = np.clip((d - .012) / .030, 0, 1) * np.clip(m * 1.5, 0, 1); ys, xs = np.where(m > .02)
    a, z = [int(xs.min()) // 4 * 4, int(ys.min()) // 4 * 4], [min(x1 - x0, int(xs.max()) + 4) // 4 * 4, min(y1 - y0, int(ys.max()) + 4) // 4 * 4]; cut = (slice(a[1], z[1]), slice(a[0], z[0])); new, old, m = new[cut], old[cut], m[cut][..., None]
    left = np.zeros_like(m) if whole else np.clip(((new + .004) / (old + .004)).min(-1, keepdims=True), 0, 1) * (1 - s[cut][..., None]); left = 1 - (1 - left) * m; rgb = np.clip(new * m + old * (1 - m) - old * left, 0, 1)
    save(r, n, np.concatenate([rgb, np.repeat(rgb[-1:], GAP // 2, 0), np.repeat(left[:1], GAP // 2, 0).repeat(3, 2), left.repeat(3, 2)])); return n, [x0 + a[0], y0 + a[1], z[0] - a[0], z[1] - a[1]]


def room(job):
    r, kind = job; boxes = {}; H_, M_ = os.path.join(WORK, 'house', f'{r}-'), os.path.join(WORK, 'play', f'{r}-')
    if kind == 'close':
        raw = load(M_ + 'close', r); plain = look(raw); save(r, 'close', plain); n = 1
        while os.path.exists(f'{M_}close-{n}.exr'): n += 1
        for i in range(n):
            if i: k, b = piece(r, f'close-{i}', f'{M_}close-{i}', raw, plain, whole=True); boxes[k] = b
            f = f'{M_}close-death{i}'
            if os.path.exists(f + '.exr') or i == 0:
                mine = raw.copy()
                if i: x0, y0, x1, y1 = json.load(open(f'{M_}close-{i}.json')); mine[y0:y1, x0:x1] = load(f'{M_}close-{i}', r)
                k, b = piece(r, f'close-death{i}', f if os.path.exists(f + '.exr') else M_ + 'close-death', mine, look(mine), whole=True); boxes[k] = b
    else:
        raw = load(H_ + kind, r); plain = look(raw); save(r, kind, plain, 91)
        for f in sorted(glob.glob(f'{H_}{kind}-*.exr')): n = os.path.basename(f)[len(r) + 1:-4]; k, b = piece(r, n, f[:-4], raw, plain, f[:-4] + '.png'); boxes[k] = b
    json.dump(boxes, open(os.path.join(WORK, f'boxes-{r}-{kind}.json'), 'w')); print(r, kind, len(boxes), flush=True)


def hands():
    """Death's own hand, cut out, and how far up the sleeve it goes."""
    os.makedirs(os.path.join(OUT, 'Hud'), exist_ok=True)
    for i in (0, 1):
        a = np.asarray(Image.open(os.path.join(WORK, 'play', f'hand{i}.png')), np.float32) / 255; u, v = json.load(open(os.path.join(WORK, 'play', f'hand{i}.json'))); y, x = np.mgrid[0:900, 0:900]; d = np.hypot(x - u, y - v); a = a.copy()
        a[..., 3] *= np.clip((690 - d) / 260, 0, 1) ** .8 * np.clip(np.minimum(899 - x, 899 - y) / 90, 0, 1); a[..., :3] *= 1.05; Image.fromarray((a.clip(0, 1) * 255).astype(np.uint8)).resize((600, 600), Image.LANCZOS).save(os.path.join(OUT, 'Hud', f'Hand{i}.png'), optimize=True)
    return [[round(q / 900, 4) for q in json.load(open(os.path.join(WORK, 'play', f'hand{i}.json')))] for i in (0, 1)]


def known(r, k):
    """What render.py wrote about a room, or nothing yet."""
    f = os.path.join(WORK, 'house', f'{r}-{k}.json')
    return json.load(open(f)) if os.path.exists(f) else collections.defaultdict(lambda: [0, 0, 0, 0, 0])


def code():
    """Where everything is, for ProneView.cs and Hands.cs."""
    at = hands(); rows = []; far = []; spots = []; messy = []; frames = []
    for r in ROOMS:
        for k in ('room', 'death', 'close'):
            f = os.path.join(WORK, f'boxes-{r}-{k}.json')
            if os.path.exists(f): rows += [f'            {{ "{r}/{n}", new RectInt({b[0]}, {b[1]}, {b[2]}, {b[3]}) }},\n' for n, b in sorted(json.load(open(f)).items())]
        R, D = [known(r, k) for k in ('room', 'death')]
        for t in THINGS[r]: q = [f'{t}{i}{k}' for i in (0, 1) for k in (0, 1)]; far.append('            { ' + ', '.join(f'{J[s][4]:.2f}f' for J in (R, D) for s in q) + f' }}, // {r}: {t}\n'); spots.append('            ' + ', '.join('new Rect({}f, {}f, {}f, {}f)'.format(D[s][0], D[s][1], D[s][2] - D[s][0], D[s][3] - D[s][1]) for s in q) + f', // {r}: {t}\n')
        for t in MESS[r]: q = [f'{t}-{k}' if f'{t}-{k}' in R else f'{t}-1' for k in (0, 1)]; messy.append('            { ' + ', '.join(f'{J[s][4]:.2f}f' for J in (R, D) for s in q) + f' }}, // {r}: {t}\n')
        frames.append(len(glob.glob(os.path.join(WORK, 'play', f'{r}-close-[0-9]*.exr'))) + 1)
    names = lambda d: ', '.join('"' + t + '"' for r in ROOMS for t in d[r])
    open(CODE, 'w').write(f'''using System.Collections.Generic;
using UnityEngine;

namespace Prone
{{
    /// <summary>Where the pieces of the pictures belong. Written by Art/AccidentProne/pack.py.</summary>
    public static class ProneBoxes
    {{
        /// <summary>The room all round you: so many dots, this many degrees to either side, and from so far down to so far up. Then Death's picture and the one of your hands.</summary>
        public const int Wide = 3600, High = 1728, Gap = {GAP}, DeathWide = 1600, DeathHigh = 900, CloseWide = 1920, CloseHigh = 1080;
        public const float Side = 100f, Low = -58f, Top = 38f;

        /// <summary>What the files are called, in the order of Room, of Thing and of Match.Mess.</summary>
        public static readonly string[] Rooms = {{ {', '.join('"' + r + '"' for r in ROOMS)} }};
        public static readonly string[] Things = {{ {names(THINGS)} }};
        public static readonly string[] Mess = {{ {names(MESS)} }};
        /// <summary>How many pictures there are of your hands at work in each room.</summary>
        public static readonly int[] Frames = {{ {', '.join(map(str, frames))} }};
        /// <summary>Where Death's hand touches, in its two pictures: 0 to 1 from the top left.</summary>
        public static readonly Vector2[] Touch = {{ {', '.join(f'new Vector2({u}f, {v}f)' for u, v in at)} }};

        /// <summary>Metres from you, and then from where Death looks: as it should be and nudged in its first place, and the same in its second.</summary>
        public static readonly float[,] Far =
        {{
{''.join(far)}        }};
        /// <summary>The same for what's harmless: neat and crooked.</summary>
        public static readonly float[,] MessFar =
        {{
{''.join(messy)}        }};

        /// <summary>Where each thing is in Death's picture. In the order of Places.Things.</summary>
        public static readonly Rect[] Spots =
        {{
{''.join(spots)}        }};

        /// <summary>From the top left corner.</summary>
        public static readonly Dictionary<string, RectInt> All = new Dictionary<string, RectInt>
        {{
{''.join(rows)}        }};
    }}
}}
''')


if __name__ == '__main__':
    jobs = [(r, k) for r in ROOMS for k in ('room', 'death', 'close') if not sys.argv[1:] or r in sys.argv[1:] or f'{r}-{k}' in sys.argv[1:]]
    with Pool(int(os.environ.get('JOBS', 3))) as p: p.map(room, jobs, 1)
    code()
