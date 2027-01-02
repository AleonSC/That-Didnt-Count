"""Takes every picture of the shuffled house. python render.py <bath|bed|kitchen|hall> <room|death|outlines> [which, with commas] [samples] [size]: into $PRONE_WORK/house.
pack.py makes Assets/Resources/AccidentProne of them. What your hands do in each room, and Death's own hand, are the mockup's: Mockups/AccidentProne/play.py.

The room is taken without anything that can be somewhere else, and then a piece of it for each thing in each of its places, as it should be and nudged.
Needs: pip install bpy numpy scipy pillow OpenEXR scikit-image, and MODEL_STORAGE, where the Model-Storage repository is."""
from rooms import *
from PIL import Image, ImageDraw
DIR = os.path.join(OUT, 'house'); os.makedirs(DIR, exist_ok=True); play.DIR = DIR


def states(R):
    """What each picture has in it: name, objects, and how much further its light reaches."""
    for t, places in R.things.items():
        for i, (a, b, more) in enumerate(places): yield f'{t}{i}0', a, more; yield f'{t}{i}1', b, more
    for t, (a, b) in R.mess.items():
        for k, o in enumerate((a, b)):
            if o: yield f'{t}-{k}', o, .0


def take(name, kind, which, n, k, only=False):
    R = ROOMS[name](); all_ = list(states(R)); hide = lambda on: [setattr(o, 'hide_render', True) for _, o_, _ in all_ for o in o_ if not on] ; hide(False)
    if kind == 'death': [setattr(o, 'hide_render', True) for o in bpy.context.scene.objects if 'fridge' in o.name]; camera((.0, -2.26, 2.46), (0, .75, .98), 86, res=(1600, 900)); bpy.context.scene.camera.data.clip_start = .05; to, size_ = flatly, (1600, 900)
    else: eyes(); to, size_ = pano, (W, H)
    bpy.context.view_layer.update(); eye = np.array(bpy.context.scene.camera.matrix_world.translation); info = {}
    for q, objs, _ in all_:
        P = world(next(o for o in objs if o.type == 'MESH')); u, v = to(P); info[q] = [round(float(x)) for x in (u.min(), v.min(), u.max(), v.max())] + [round(float(np.median(np.linalg.norm(P - eye, axis=1))), 3)]
    json.dump(info, open(os.path.join(DIR, f'{name}-{kind}.json'), 'w')); want = lambda q: which is None or q in which
    if only: [outline(f'{name}-{kind}-{q}', objs, to) for q, objs, _ in all_]
    elif want('base'): shoot(f'{name}-{kind}', n, k)
    for q, objs, more in all_:
        if only or not want(q) and not (which and q.rstrip('01-') in which): continue
        [setattr(o, 'hide_render', False) for o in objs]; shoot(f'{name}-{kind}-{q}', n, k, around([o for o in objs if o.type == 'MESH'], to, more, size_)); outline(f'{name}-{kind}-{q}', objs, to); [setattr(o, 'hide_render', True) for o in objs]
    if kind == 'death' and want('you'):
        for q, a in {**LOOKS, 'work': 0}.items(): o = R.add(human(YOU_, 'toast' if q == 'work' else 'look'), np.array(move(0, EYE[1] + (1.0 if q == 'work' else 0), 0)) @ turn(180 + a), 'you'); bpy.context.view_layer.update(); only or shoot(f'{name}-death-you{q}', n, k, around([o], flatly, .1, (1600, 900))); outline(f'{name}-death-you{q}', [o], flatly); bpy.data.objects.remove(o)
    return R


def outline(name, objs, to):
    """Where the thing itself is in its piece, and not only its shadow or its light: pack.py lets nothing show through there."""
    f = os.path.join(DIR, name + '.json')
    if not os.path.exists(f): return
    x0, y0, x1, y1 = json.load(open(f)); im = Image.new('L', ((x1 - x0) * 2, (y1 - y0) * 2)); d = ImageDraw.Draw(im)
    for o in objs:
        if o.type != 'MESH': continue
        u, v = to(world(o)); q = np.stack([(u - x0) * 2, (v - y0) * 2], -1)
        for p in o.data.polygons: d.polygon([tuple(a) for a in q[list(p.vertices)]], fill=255)
    im.resize((x1 - x0, y1 - y0), Image.BOX).save(os.path.join(DIR, name + '.png'))


def check(name, n, k):
    """Everything at once, to look at while building: all first places, then all second ones, as they should be and nudged. Also says what gets into the picture of your hands."""
    R = ROOMS[name](); all_ = list(states(R)); eyes(); show = lambda f: [setattr(o, 'hide_render', not f(q)) for q, objs, _ in all_ for o in objs]; bpy.context.view_layer.update()
    for i, s in enumerate(('00', '01', '10', '11')): show(lambda q: q[-2:] == s or q.endswith('-' + s[1])); shoot(f'{name}-check{i}', n, k)
    cam, *_ = chore(name, play.Set()); camera(*cam); c = bpy.context.scene.camera; bpy.context.view_layer.update(); M = np.array(c.matrix_world.inverted())
    for q, objs, _ in all_:
        for o in objs:
            if o.type != 'MESH': continue
            P = world(o); z = -(P @ M[:3, :3].T + M[:3, 3])[:, 2]; u, v = flatly(P); inside = (z > .05) & (u > 0) & (u < 1920) & (v > 0) & (v < 1080)
            if inside.any(): print('IN VIEW at work:', name, q, o.name, f'{u[inside].min():.0f}-{u[inside].max():.0f}, {v[inside].min():.0f}-{v[inside].max():.0f}')


if __name__ == '__main__':
    a = sys.argv[1:]; which = None if len(a) < 3 or a[2] == 'all' else a[2].split(','); n = int(a[3]) if len(a) > 3 else 16; k = float(a[4]) if len(a) > 4 else 1; new(); sky('#1b2c3c', .30)
    if a[1] == 'check': check(a[0], n, k)
    elif a[1] == 'outlines': take(a[0], 'death', None, 1, 1, True); new(); take(a[0], 'room', None, 1, 1, True)
    else: take(a[0], a[1], which, n, k)
