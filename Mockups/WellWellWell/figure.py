"""python figure.py: everything in the playable well that has a shape, without rendering anything -> shapes.js

Three.js' axes: y is up, -z is ahead. Places are 16 bits over the box round each shape, so it stays small."""
import base64, json
from eye import *
os.makedirs(OUT, exist_ok=True); A = {}
TO = np.array([[1, 0, 0], [0, 0, 1], [0, -1, 0.]])  # Blender's axes to three.js'


def put_(name, p, colour=True, turn=True, rough=False, extra=None):
    """Corners are shared, so it's smooth, unless a part says it's flat."""
    v = np.asarray(p.v, float) @ (TO.T if turn else np.eye(3)); f = np.asarray(p.f); c = np.asarray(p.c); fn = np.cross(v[f[:, 1]] - v[f[:, 0]], v[f[:, 2]] - v[f[:, 0]])
    key = np.rint(v * 2e4).astype(np.int64); _, inv = np.unique(key, axis=0, return_inverse=True); inv = inv.ravel(); N = np.zeros((inv.max() + 1, 3))
    for j in range(3): np.add.at(N, inv[f[:, j]], fn)
    N /= np.linalg.norm(N, axis=1, keepdims=True) + 1e-12; flat = fn / (np.linalg.norm(fn, axis=1, keepdims=True) + 1e-12); cn = np.where(p.s[:, None, None], N[inv[f]], flat[:, None]); cv, cc = f.ravel(), np.repeat(c, 3, 0); cn = cn.reshape(-1, 3)
    lo, hi = v.min(0), v.max(0); q = np.rint((v[cv] - lo) / np.maximum(hi - lo, 1e-9) * 65535).astype(np.uint16); n8 = np.rint(cn * 127).astype(np.int8); c8 = np.rint(np.clip(cc, 0, 1) * 255).astype(np.uint8)
    row = np.concatenate([q.astype(np.int32), n8.astype(np.int32), c8.astype(np.int32)] + ([extra[cv].astype(np.int32)] if extra is not None else []), 1); u, first, ix = np.unique(row, axis=0, return_index=True, return_inverse=True); ix = ix.ravel(); enc = lambda a: base64.b64encode(a.tobytes()).decode()
    o = dict(n=len(u), t=len(f), lo=lo.round(5).tolist(), hi=hi.round(5).tolist(), p=enc(u[:, :3].astype(np.uint16)), m=enc(u[:, 3:6].astype(np.int8)), i=enc(ix.astype(np.uint16 if len(u) < 65536 else np.uint32)))
    if colour: o['c'] = enc(u[:, 6:9].astype(np.uint8))
    if extra is not None: o['x'] = enc(u[:, 9:].astype(np.uint8))
    A[name] = o; print(name.ljust(10), len(u), 'corners', len(f), 'triangles', flush=True)


def rough_block(i, step, rs, box=(.36, .36, .36), k=.13):
    c = Clay((-.72,) * 3, (.72,) * 3, step); q = np.abs(c.P) - np.array(box); c.d = np.linalg.norm(np.maximum(q, 0), axis=-1) + np.minimum(q.max(-1), 0) - k
    for _ in range(5): n = rs.normal(size=3); n /= np.linalg.norm(n); c.d = smax(c.d, c.P @ n - rs.uniform(.50, .66), .06)
    return c.skin('#ffffff', bump=lambda p: .030 * wob(p, 5, i) + (.012 * wob(p, 17, i + 50) if step < .2 else 0))


if __name__ == '__main__':
    for i in range(6): put_(f'stone{i}', rough_block(i, .12, np.random.RandomState(20 + i)), False); put_(f'far{i}', rough_block(i, .34, np.random.RandomState(20 + i)), False)
    for i in range(3):  # what you hold on to: a ledge, flat on top, that sticks out of the wall (which is towards -y)
      for name, step in (('hold', .021), ('away', .05)):
        c, rs = Clay((-.24,) * 3, (.24,) * 3, step).egg((0, 0, 0), ((.175, .15, .078), (.150, .155, .095), (.190, .145, .070))[i], 0), np.random.RandomState(70 + i); c.d = smax(c.d, c.P @ np.array([0, .12, .99]) - .050, .02); c.d = smax(c.d, c.P @ np.array([0, .95, -.3]) - .118, .03)
        for _ in range(5): n = rs.normal(size=3); n /= np.linalg.norm(n); c.d = smax(c.d, c.P @ n - rs.uniform(.085, .12), .025)
        put_(f'{name}{i}', c.skin('#ffffff', bump=lambda p: .009 * wob(p, 17, 9 + i) + .004 * wob(p, 50, 3 + i)), False)
    # your right hand, its wrist in the origin, fingers along z, its back towards you: from open to closed
    skin, m = '#d9a27e', (.46, 0, 0, 0); CL = [((.02, .10, .10),) * 4, ((.10, .32, .28),) * 4, ((.20, .62, .55), (.16, .64, .55), (.14, .64, .55), (.16, .58, .50)), ((.55, .85, .6),) * 4]
    for i, cu in enumerate(CL): put_(f'hand{i}', hand((0, 0, 0), (0, 0, 1), (0, -1, 0), False, cu, (.55, .15 + .05 * i, .15 + .1 * i), (.22, .18, .14, .05)[i], 1.25, skin, m, step=.0040, nails='#ecc3a6'))
    # its hand, the same way, but there's more of it
    IT = [((.02, .10, .08), (-.02, .12, .10), (-.05, .12, .10), (.02, .10, .08)), ((.10, .30, .25), (.06, .32, .28), (.04, .32, .28), (.08, .28, .25)), ((.30, .55, .45), (.28, .58, .48), (.26, .58, .48), (.28, .5, .45))]
    for i, cu in enumerate(IT): put_(f'claw{i}', hand((0, 0, 0), (0, 0, 1), (0, -1, 0), False, cu, (.6, .2 + .15 * i, .2 + .1 * i), (.30, .22, .12)[i], 2.1, '#dfe6e2', (.3, 0, 0, 0), slim=.90, long=1.6, step=.0038, nails='#4a4538'))
    # your rival, with bones
    d = hush('Hoodie'); tab = np.ones((6, 3)); [tab.__setitem__(i + 1, rgb(RED[k])) for i, k in enumerate(('coat', 'legs', 'hair', 'skin', 'extra'))]; W_ = d['W']; best = np.argsort(-W_, 1)[:, :3]; w = np.take_along_axis(W_, best, 1); w = np.rint(w / w.sum(1, keepdims=True) * 255); col = d['col'] * tab[d['slot']]; pack = (d['slot'] == 5) & (W_[d['f'][:, 0]].argmax(1) < 3); col[pack] = rgb('#4a3524'); put_('rival', Part(d['v'], d['f'], col, None, d['sm']), extra=np.c_[best, w])
    A['rival'].update(bones=[str(n) for n in d['names']], up=d['par'].tolist(), at=(d['H'] @ TO.T).round(4).tolist())
    # up top: the lid and somebody who'd rather not have you back. Its middle is the middle of the well, y = 0 its mouth
    o = []; rr = 1.16
    for i in range(9): y0 = -rr + i * 2 * rr / 9; mid = y0 + rr / 9; half = math.sqrt(max(rr * rr - mid * mid, .02)); o.append(B(-half, half, y0 + .006, y0 + 2 * rr / 9 - .006, .06, .14, ('#6b4d33', '#5d422b', '#765639')[i % 3]))
    o += [B(-.78, -.62, -.95, .95, 0, .06, '#4b3523'), B(.62, .78, -.85, .85, 0, .06, '#4b3523')]; put_('lid', join(o))
    k = Clay((-1.5, -.8, .02), (.6, .9, 1.3), .05); hx = 0; k.egg((hx - .10, .09, .55), (.16, .17, .16), 0); k.cone((hx - .20, .08, .48), (hx - .95, .05, .55), .17, .24, .08)
    for s_ in (-1, 1): k.cone((hx - .32, .08 + s_ * .17, .46), (hx - .02, .08 + s_ * .42, .36), .07, .055, .05); k.cone((hx - .02, .08 + s_ * .42, .36), (hx + .22, .08 + s_ * .34, .17), .055, .035, .03)
    put_('somebody', k.skin('#08080a')); put_('rim', lathe([(-.02, R + .02), (0, R - .02), (.05, R - .03), (.05, R + 1.5)], '#55524c', 48))
    s = json.dumps(A, separators=(',', ':')); open(os.path.join(HERE, 'shapes.js'), 'w').write('// made by figure.py\nwindow.SHAPES=' + s + ';\n'); print(len(s) // 1024, 'kB')
