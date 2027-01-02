"""The shuffled house: the four rooms of Mockups/AccidentProne/play.py, each with six things that can be out to get you instead of three, every one
of them in either of two places, and three harmless things that may be a mess from the start.

R.things[name]: two places, and for each what's there as it should be, what's there once it was nudged, and how much further its light reaches.
R.mess[name]: neat (nothing, if that's how the room is anyway) and crooked. What counts as where a thing is, is the first object of each list."""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, os.path.join(HERE, '../../Mockups/AccidentProne'))
import play
from play import *

def copy(o, D=None):
    """The same thing once more, moved by D."""
    q = o.copy(); bpy.context.scene.collection.objects.link(q); bpy.context.view_layer.update(); q.matrix_world = Matrix(np.asarray(np.eye(4) if D is None else D).tolist()) @ o.matrix_world; return q
def drop(*names): [bpy.data.objects.remove(o) for o in list(bpy.context.scene.objects) if o.name.split('.')[0] in names]
def part(name): p = globals()['thing'](name); return Part(*[getattr(p, q) for q in 'vfcms'])
def flame(h=.16, r=.03, x=.9):
    """A tongue of fire, a little crooked: orange, and yellow inside at the bottom."""
    q = h * 31 + r * 97; way = lambda t: (r * .7 * math.sin(t * 4 + q) * t, 0, h * t); w = lambda t: r * (1.9 * (t + .05) ** .6 * (1 - t) ** 1.15 + .02)
    return join([tube([way(t) for t in np.linspace(0, 1, 14)], [w(t) for t in np.linspace(0, 1, 14)], '#ff8a2a', 20, 14, (.5, 0, x, 0)), tube([V3(*way(t * .62)) + V3(0, -r * .9, 0) for t in np.linspace(0, 1, 10)], [w(t) * .55 for t in np.linspace(0, 1, 10)], '#ffe08a', 16, 10, (.5, 0, 1., 0))])
def glowing(P, p, c, soft=.06): return light('POINT', tuple(float(q) for q in P), p, c, shadow_soft_size=soft)
def pool(blobs, c='#2c4046', z=.003):
    """Spilt: a few flat rounds that run into each other."""
    k = Clay((-.6, -.45, -.02), (.6, .45, .02), .008); [k.egg((x, y, 0), (r, r * .8, .006), .03) for x, y, r in blobs]; return k.skin(c, (.03, 0, 0, 0)).at(move(0, 0, z))
def shard(r, n=5): a = np.sort(r.uniform(0, 6.28, n)); q = [(math.cos(t) * .035, math.sin(t) * .03, 0) for t in a]; return Part(q + [(x, y, .003) for x, y, _ in q], [(0, i, i + 1) for i in range(1, n - 1)] + [(n, n + i + 1, n + i) for i in range(1, n - 1)], rgb('#cfe0e0'), gl, False)


def start(name, *gone):
    R = play.ROOMS[name](); drop(*gone); old = R.things; R.things = {}; R.mess = {}; main = lambda a: sorted(a, key=lambda o: o.type != 'MESH')
    for t, (a, b, more) in old.items(): R.things[t] = [(main(a)[::-1] if a[-1].type == 'MESH' and len(a) == 2 and t in ('knives', 'skate', 'sword') else main(a), main(b), more)]
    R.old = old; return R


# ------------------------------------------------------------------ the kitchen
def kitchen():
    R = start('kitchen', 'grocery_cereal'); T, CT = R.things, .92; fl = [o for o in T['stove'][0][1] if o.name.startswith('flames')][0]; towel = T['stove'][0][0][0]; f = glowing((-1.43, .24, 1.10), 9, '#ff9a4a', .05)
    w = lambda M: (lambda o: (setattr(o, 'matrix_world', Matrix(np.asarray(M).tolist())), o)[1])(copy(towel)); bpy.context.view_layer.update()
    R.add(tube([(-1.225, .12, .835), (-1.20, .14, .835), (-1.20, .58, .835), (-1.225, .60, .835)], [.008] * 4, '#c9ced2', 10, 2, ch), None, 'handle'); T['stove'].append(([w(move(-1.20, .36, .835) @ turn(90) @ size(1, .7, 1))], [w(move(-1.50, .22, .990) @ rot('y', -82) @ turn(90) @ size(1, .7, 1)), copy(fl), f], .35))
    ba, bb = T['ball'][0][0][0], T['ball'][0][1][0]; T['ball'].append(([copy(ba, move(1.00, 0, 0))], [copy(bb, move(1.585, 0, 0))], 0))
    K = lambda y: move(-1.40, y, 0) @ turn(90) @ move(-1.62, -.36, 0); a, b, _ = T['knives'][0]; T['knives'].append(([copy(o, K(1.42)) for o in a], [copy(o, K(1.345)) for o in b], 0))
    # a kettle on the boil
    kt = part('kitchen_kettle'); ket = lambda M: R.add(kt, np.array(M) @ size(1.15), 'kettle'); steam = lambda x, y: R.add(join([ball((x + .03 * math.sin(i * 1.7), y + .02 * math.cos(i * 2.1), 1.20 + .056 * i), (.022, .030, .034, .027, .017)[i], '#dfe6e6', (1, 0, .10, 0), 14) for i in range(5)]), None, 'steam')
    T['kettle'] = [([ket(move(1.66, y, CT) @ turn(g))], [ket(move(1.335, y - .03, CT + .012) @ rot('y', -13) @ turn(g - 60)), steam(1.24, y - .10)], .02) for y, g in ((.90, 40), (-.20, 10))]
    # two heavy pans on a rail; only one of them is there
    R.add(join([tube([(-1.12, 1.0, 2.24), (-.34, 1.0, 2.24)], [.010, .010], '#20242a', 12, 2, ch)] + [tube([(x, 1.0, 2.24), (x, 1.0, TOP_)], [.006, .006], '#20242a', 8, 2, ch) for x in (-1.06, -.40)] + [tube([(x, 1.0, 2.255), (x, .985, 2.25), (x, .985, 2.20), (x, 1.0, 2.175), (x, 1.012, 2.19)], [.004] * 5, '#c9ced2', 8, 4, ch) for x in (-.94, -.73, -.52)]), None, 'rack')
    pan = join([lathe([(0, 0), (0, .135), (.045, .160), (.050, .160), (.050, .152), (.010, .130), (.009, 0)], '#22252a', 60, (.35, .5, 0, 0)).at(move(0, 0, -.40) @ rot('x', 90)), tube([(0, 0, -.25), (0, -.012, -.16), (0, -.006, -.03), (0, 0, 0)], [(.015, .008), (.011, .007), (.013, .007), (.010, .005)], '#22252a', 14, 6, (.35, .5, 0, 0)), tube([(.012 * math.cos(q), 0, .012 * math.sin(q) + .005) for q in np.linspace(0, 6.28, 14)], [.005] * 14, '#22252a', 8, 2, (.35, .5, 0, 0))])
    T['pan'] = [([R.add(pan, move(x, 1.0, 2.17), 'pan')], [R.add(pan, np.array(move(x - .01, .985, 2.185)) @ rot('y', 34 * s) @ rot('x', -24), 'pan')], .02) for x, s in ((-.94, 1), (-.52, -1))]
    # a banana, or what's left of one
    bn = part('fruit_bananas'); bun = lambda M: R.add(bn, np.array(M) @ size(1.35), 'bananas'); o = []
    for q in (20, 105, 195, 285):
        V = []; P = [(.012, .060, .016), (.035, .068, .022), (.070, .050, .026), (.110, .022, .024), (.150, .008, .017), (.185, .005, .006)]; 
        for lift, _ in ((0, 0), (-.004, 1)):
            for r_, z_, w_ in P: V += [(r_, -w_, z_ + lift - .004), (r_, 0, z_ + lift), (r_, w_, z_ + lift - .004)]
        n = len(P); F = []
        for s_ in (0, n * 3):
            for i in range(n - 1):
                for j in (0, 1): a_, b_, c_, d_ = s_ + i * 3 + j, s_ + i * 3 + j + 1, s_ + (i + 1) * 3 + j + 1, s_ + (i + 1) * 3 + j; F += [(a_, d_, c_), (a_, c_, b_)] if not s_ else [(a_, c_, d_), (a_, b_, c_)]
        col = np.stack(([rgb('#f2c62e')] * 16 + [rgb('#5b3d17')] * 4) + [rgb('#f4e6b0')] * 20); o.append(Part(np.array(V, float), F, col, (.4, 0, 0, 0), True).at(turn(q)))
    peel = join(o + [tube([(0, 0, .045), (.004, 0, .085), (.014, .004, .115)], [.017, .011, .008], '#d9a92a', 12, 5, (.4, 0, 0, 0)), ball((.015, .004, .117), .0085, '#4a3012', (.6, 0, 0, 0), 10)])
    T['banana'] = [([bun(move(1.60, 1.28, CT + .05) @ rot('x', 50) @ turn(200))], [R.add(peel, np.array(move(.93, .66, 0)) @ turn(30) @ size(1.5), 'peel')], .02), ([bun(move(-.98, 1.36, CT + .02) @ rot('x', 72) @ turn(150))], [R.add(peel, np.array(move(-.86, .62, 0)) @ turn(75) @ size(1.5), 'peel')], .02)]
    art = part('decor_painting_abstract'); pic = lambda g: R.add(art, np.array(move(1.925, .34, 2.16)) @ turn(-90) @ rot('y', g) @ move(0, 0, -.62) @ size(.78), 'picture'); R.mess['picture'] = ([pic(0)], [pic(11)])
    c = '#5a7a72'; R.mess['drawer'] = ([], [R.add(join([B(.58, 1.02, .86, .89, .67, .84, c, wd), B(.60, 1.00, .89, 1.04, .69, .70, '#3a2d26', wd), B(.60, .61, .89, 1.04, .69, .82, '#8a6a4a', wd), B(.99, 1.00, .89, 1.04, .69, .82, '#8a6a4a', wd), tube([(.73, .842, .755), (.87, .842, .755)], [.007, .007], '#c9ced2', 8, 2, ch), tube([(.68, .92, .80), (.84, 1.0, .84)], [.008, .014], '#c9ced2', 8, 3, ch), tube([(.92, .91, .80), (.86, 1.0, .83)], [.009, .009], '#b8342a', 8, 3, wd)]), None, 'drawer')])
    cer = part('grocery_cereal'); sz = 1.64; R.mess['cereal'] = ([R.add(cer, move(1.16, BK - .12, sz) @ turn(8) @ size(.9), 'cereal')], [R.add(cer, np.array(move(1.05, BK - .12, sz + .09)) @ rot('y', 90) @ size(.9), 'cereal')]); return R


# ------------------------------------------------------------------ the bathroom
def bath():
    R = start('bath', 'bath_towel_rack'); T, CT = R.things, .90; a, b, _ = T['soap'][0]; T['soap'] = [(a, [o for o in b if o.name.startswith('soap')] + [o for o in b if not o.name.startswith('soap')], .02), ([copy(a[0], move(1.82, .44, .825) @ turn(60) @ move(-1.10 * -1, -.70, -.972))], [copy(o, move(.78, .80, 0) @ turn(-65) @ move(.80, -.86, 0)) for o in sorted(b, key=lambda q: not q.name.startswith('soap'))], .02)]
    # the dryer: over the basin, but out of the way of the mirror
    dry = [o for o in T['dryer'][0][0] if o.name.startswith('dryer')][0]; K = 1.25; here = dry.matrix_world.copy(); hold = lambda M: tuple((np.array(M) @ np.array([.045, 0, -.17, 1]))[:3])
    def at(M): o = copy(dry); o.matrix_world = Matrix(np.asarray(M).tolist()); return o
    cord = lambda M, q: R.add(tube([hold(M)] + q, [.0045] * (len(q) + 1), '#1c1c1f', 8, 8, gl), None, 'cord'); R.add(join([B(-.745, -.655, BK - .022, BK - .010, 1.10, 1.24, '#e6e2d4', gl), B(-.722, -.678, BK - .055, BK - .02, 1.14, 1.18, '#1c1c1f', gl), tube([(-.70, BK, 1.86), (-.70, BK - .05, 1.855), (-.70, BK - .05, 1.88)], [.006] * 3, '#c9ced2', 10, 3, ch)]), None, 'hook')
    Z = np.array(move(-.13, 1.38, 1.50)) @ rot('z', 12) @ rot('y', 168) @ size(K); A1 = np.array(move(-.66, BK - .08, 1.58)) @ rot('y', 172) @ size(K); Z1 = np.array(move(-.36, 1.33, 1.49)) @ rot('z', 200) @ rot('y', 166) @ size(K)
    T['dryer'] = [(T['dryer'][0][0], [at(Z), cord(Z, [(-.06, 1.44, 1.86), (.16, BK - .12, 1.90), (.44, BK - .17, 1.60), (.50, BK - .17, 1.45), (.64, BK - .10, 1.25), (.746, BK - .065, 1.16)])], .03), ([at(A1), cord(A1, [(-.72, BK - .06, 1.90), (-.84, BK - .05, 1.70), (-.83, BK - .05, 1.30), (-.70, BK - .065, 1.16)])], [at(Z1), cord(Z1, [(-.44, 1.40, 1.86), (-.58, BK - .08, 1.74), (-.66, BK - .07, 1.40), (-.70, BK - .065, 1.16)])], .03)]
    cab = T['cabinet'][0][0][0]; Q = np.array(move(1.52, BK - .10, 1.40)) @ size(1.25)
    def put_(M): o = copy(cab); o.matrix_world = Matrix(np.asarray(M).tolist()); return o
    T['cabinet'].append(([put_(Q)], [put_(np.array(move(1.26, BK - .06, 2.13)) @ rot('y', 24) @ rot('x', 15) @ move(.26, -.06, -.73) @ size(1.25))], .03)); R.add(join([ball((1.26, BK - .02, 2.13), .010, '#c9ced2', ch, 12)]), None, 'screw')
    # a fire with two bars
    def heater(on=1): return join([B(-.23, .23, .035, .06, .03, .33, '#d9d2ba', (.3, 0, 0, 0)), B(-.23, .23, -.06, .06, .0, .045, '#d9d2ba', (.3, 0, 0, 0)), B(-.23, .23, -.05, .06, .315, .335, '#d9d2ba', (.3, 0, 0, 0)), B(-.23, -.21, -.055, .06, .03, .335, '#d9d2ba', (.3, 0, 0, 0)), B(.21, .23, -.055, .06, .03, .335, '#d9d2ba', (.3, 0, 0, 0)), B(-.21, .21, .028, .035, .05, .31, '#e8e8e2', (.12, 1, 0, 0))] + [tube([(-.205, -.005, z), (.205, -.005, z)], [.012, .012], '#ff5a1c', 14, 2, (.5, 0, 1., 0)) for z in (.125, .235)] + [tube([(x, -.055, .045), (x, -.060, .18), (x, -.050, .32)], [.0022] * 3, '#dfe4e6', 6, 4, ch) for x in np.linspace(-.20, .20, 13)] + [tube([(-.21, -.056, z), (.21, -.056, z)], [.0025] * 2, '#dfe4e6', 6, 2, ch) for z in (.11, .25)])
    ht = heater(); T['heater'] = []
    for (x, y, g), (bx, by, bg) in (((1.02, 1.36, 14), (.28, .93, 8)), ((1.60, 1.30, 38), (-.27, .93, -14))):
        m = np.array(move(x, y, 0)) @ turn(-g); back = np.array(move(x, y - .18, .18)); n = np.array(move(bx, by, .02)) @ turn(bg) @ rot('x', 62) @ size(1.05); T['heater'].append(([R.add(ht, m, 'heater'), glowing(back[:3, 3], 1.6, '#ff6a2a')], [R.add(ht, n, 'heater'), R.add(pool([(0, 0, .15), (-.17, .02, .11), (.18, -.03, .13), (.05, -.07, .10)]), move(bx, by + .02, 0), 'pool'), glowing((bx, by - .12, .20), 2.4, '#ff6a2a')], .10))
    # a candle
    jar = part('decor_candle_jar'); cj = lambda M: R.add(jar, np.array(M) @ size(1.5), 'candle'); lit = lambda x, y, z: [R.add(flame(.045, .010), move(x, y, z), 'flame'), glowing((x, y, z + .05), .9, '#ffb060', .02)]
    def burn(x, y, z, k=1.): return [R.add(join([flame(h * k, r * k).at(move(x + dx * k, y + dy, z) @ rot('y', g)) for dx, dy, h, r, g in ((0, 0, .30, .050, 3), (-.08, .01, .20, .036, -10), (.08, -.01, .23, .040, 12), (.15, .01, .13, .028, 16), (-.15, 0, .12, .026, -16))]), None, 'flames'), glowing((x, y - .10, z + .16), 7 * k, '#ff9a4a', .06)]
    T['candle'] = [([cj(move(-.645, 1.34, CT))] + lit(-.645, 1.34, CT + .14), [cj(move(-.66, 1.33, CT + .055) @ rot('y', -88))] + burn(-.80, 1.34, CT + .02, 1.1), .25), ([cj(move(.97, BK - .085, 1.522))] + lit(.97, BK - .085, 1.522 + .14), [cj(move(.90, BK - .085, 1.575) @ rot('y', 88))] + burn(.84, BK - .10, 1.535), .25)]
    # drain cleaner, where the mouthwash should be
    bl = join([lathe([(0, 0), (0, .050), (.012, .054), (.16, .054), (.20, .030), (.215, .017), (.235, .017)], '#2f6fb0', 36, (.25, 0, 0, 0)), lathe([(.045, .0546), (.150, .0546)], '#f2e24a', 36, (.5, 0, 0, 0)), lathe([(.070, .0552), (.125, .0552)], '#d8352c', 36, (.5, 0, 0, 0))]); cap = lathe([(0, 0), (0, .022), (.035, .020), (.036, 0)], '#d8352c', 24, (.3, 0, 0, 0)); shut = join([bl, cap.at(move(0, 0, .225))])
    T['bleach'] = [([R.add(shut, np.array(move(x, y, z)) @ turn(g) @ size(1.15), 'bleach')], [R.add(bl, np.array(move(bx, by, CT)) @ turn(bg) @ size(1.05), 'bleach'), R.add(cap, move(bx + cx, by - .05, CT), 'cap')], .02) for (x, y, z, g), (bx, by, bg, cx) in (((1.14, .92, 0, 30), (.585, 1.15, 20, -.0)), ((-1.02, 1.20, .0, 0), (-.645, 1.19, -20, .0)))]
    rk = part('bath_towel_rack'); rack = lambda g: R.add(rk, np.array(move(1.93, -.42, 1.62)) @ turn(-90) @ rot('y', g) @ move(0, 0, -.47), 'rack', ); R.mess['rack'] = ([rack(0)], [rack(13)])
    roll = part('bath_toilet_paper'); strip = Part([(x + .012 * math.sin(t * 9), .10 - t * .62, .004 + .010 * abs(math.sin(t * 7))) for t in np.linspace(0, 1, 24) for x in (-.055, .055)], [q for i in range(23) for q in ((i * 2, i * 2 + 1, i * 2 + 3), (i * 2, i * 2 + 3, i * 2 + 2))], rgb('#eceae2'), (.9, 0, 0, 0), True); R.mess['roll'] = ([R.add(roll, move(1.93, .96, .66) @ turn(-90), 'roll')], [R.add(lathe([(-.055, .020), (-.055, .058), (.055, .058), (.055, .020)], '#eceae2', 36, (.9, 0, 0, 0)).at(rot('y', 90)), np.array(move(1.02, .50, .058)) @ turn(-28), 'roll'), R.add(strip, np.array(move(1.02, .50, 0)) @ turn(-28) @ move(0, -.14, 0), 'strip')])
    mat = join([slab(.62, .40, .022, .2, .010)]); mat.c[:] = rgb('#7c9a86'); mat.m[:] = (.95, 0, 0, 0); R.mess['mat'] = ([R.add(mat, move(-.62, .42, 0) @ turn(90), 'mat')], [R.add(mat, move(-.66, .45, 0) @ turn(61), 'mat')]); return R


# ------------------------------------------------------------------ the bedroom
def bed():
    R = start('bed'); T, ct = R.things, .88; c = V3(-1.66, .36, 2.19); cs = T['case'][0][0][0]; T['case'].append(([copy(cs, move(-1.72, .36, 2.305) @ rot('y', 90) @ move(*-c))], [copy(cs, move(-1.30, .34, 2.27) @ rot('z', 8) @ rot('y', 52) @ move(*-c))], .03))
    D = move(.62, .02, 0); a, b, _ = T['fan'][0]; T['fan'].append(([copy(o, D) for o in a], [copy(o, D) for o in b], .05))
    # a stool for the lamp
    R.add(join([lathe([(.46, 0), (.46, .165), (.485, .175), (.50, .165), (.50, 0)], '#8a5f3a', 40, wd)] + [tube([(.11 * math.cos(q), .11 * math.sin(q), .46), (.15 * math.cos(q), .15 * math.sin(q), 0)], [.016, .013], '#8a5f3a', 12, 2, wd) for q in (.5, 2.6, 4.7)]), move(-.98, 1.36, 0), 'stool'); on = [o for o in T['lamp'][0][0] if o.type == 'MESH'][0]; sc = [o for o in T['lamp'][0][1] if o.name.startswith('scorch')][0]; lb = [o for o in T['lamp'][0][1] if o.name.startswith('lamp')][0]
    E_ = move(-.62, .86, 0) @ turn(-80) @ move(-1.30, -.36, -.615); T['lamp'].append(([copy(on, move(-.98 - 1.60, 1.36 - .78, .50 - .64)), glowing((-.98, 1.36, .86), 7, '#ffc07a', .10)], [copy(lb, E_), glowing((E_ @ np.array([1.27, .30, .88, 1]))[:3], 8, '#ff8a3a', .08), copy(sc, E_)], .40))
    # ironing: a board in front of the window, a shirt on it and the iron
    bo = part('decor_iron_board'); ok = bo.v[bo.f].mean(1)[:, 2] < .872; R.add(Part(bo.v, bo.f[ok], bo.c[ok] * V3(.62, .55, .62), bo.m[ok], bo.s[ok]), move(1.12, 1.33, 0) @ size(1, .95, 1.07), 'board'); top = .938;  # without the iron that comes with it
    sh = Clay((-.34, -.19, -.02), (.34, .19, .03), .008); sh.cone((-.20, 0, 0), (.20, 0, 0), .115, .125, .03); sh.cone((-.16, 0, 0), (-.28, .10, 0), .05, .045, .03); sh.cone((-.16, 0, 0), (-.28, -.10, 0), .05, .045, .03); R.add(sh.skin('#dfe6ee', (.9, 0, 0, 0), lambda p: .004 * np.sin(p[:, 0] * 30 + p[:, 1] * 22)).at(size(1, 1, .22)), move(1.12, 1.31, top + .008), 'shirt')
    prof = [(-.105, .050), (-.06, .056), (0, .054), (.05, .042), (.09, .020), (.105, .002)]
    def sol(z0, z1, k0, k1, c_='#dfe4e6', m=ch):
        q = [(x, w_) for x, w_ in prof] + [(x, -w_) for x, w_ in prof[::-1]]; n = len(q); return Part([(x * k, y * k, z) for z, k in ((z0, k0), (z1, k1)) for x, y in q], [(i, n + (i + 1) % n, (i + 1) % n) for i in range(n)] + [(i, n + i, n + (i + 1) % n) for i in range(n)] + [(0, i, i + 1) for i in range(1, n - 1)] + [(n, n + i + 1, n + i) for i in range(1, n - 1)], rgb(c_), m, False)
    iron = join([sol(0, .012, 1, 1), sol(.012, .060, .96, .70, c_='#c9452f', m=(.25, 0, 0, 0)), tube([(-.070, 0, .055), (-.080, 0, .105), (-.045, 0, .122), (.030, 0, .118), (.060, 0, .085), (.055, 0, .055)], [.013, .014, .015, .015, .012, .012], '#1c1c1f', 16, 8, gl), ball((.0, 0, .064), (.018, .018, .006), '#f2e2bd', gl, 16)]); I = 1.45; T['iron'] = []
    for x, s in ((1.52, 1), (.74, -1)):
        up = np.array(move(x, 1.33, top + .105 * I)) @ turn(90 - 90 * s) @ rot('y', -90) @ size(I); down = np.array(move(1.12 + .05 * s, 1.30, top + .020)) @ turn(-90 + 62 * s) @ size(I); T['iron'].append(([R.add(iron, up, 'iron')], [R.add(iron, down, 'iron'), R.add(spill(1.12 + .05 * s, 1.29, top + .0185, .15, .11, 7 + s, '#3a1c0c', flat), None, 'scorch'), R.add(join([ball((1.12 + .05 * s + .03 * math.sin(i * 1.9), 1.27 + .01 * i, top + .10 + .052 * i), (.018, .026, .031, .025, .016)[i - 1], '#9a9592', (1, 0, .03, 0), 14) for i in range(1, 6)]), None, 'smoke'), glowing((1.12, 1.16, top + .06), .5, '#ff6a2a', .03)], .04))
    # marbles
    hues = ['#d8352c', '#2f78d6', '#f2c62e', '#3aa05a', '#f4f4f4', '#8a4fc0', '#ff8a2a']; rs = random.Random(5); rd = .017
    full = join([tube([(.063 * math.cos(q), .063 * math.sin(q), .006) for q in np.linspace(0, TAU, 40)], [.004] * 40, '#bcd6da', 8, 2, (.05, 0, 0, 0)), tube([(.060 * math.cos(q), .060 * math.sin(q), .150) for q in np.linspace(0, TAU, 40)], [.003] * 40, '#bcd6da', 8, 2, (.05, 0, 0, 0))] + [tube([(.063 * math.cos(q), .063 * math.sin(q), .01), (.063 * math.cos(q), .063 * math.sin(q), .145), (.050 * math.cos(q), .050 * math.sin(q), .18)], [.0022] * 3, '#e8f4f4', 6, 6, (.05, 0, 0, 0)) for q in (.5, 1.2, 2.9, 3.8, 4.5, 5.5)] + [B(-.001, .001, -.001, .001, 0, .001, '#ffffff', gl), lathe([(.18, .051), (.195, .051), (.197, 0)], '#c9452f', 40, (.3, 0, 0, 0))]); inside = join([ball((r_ * math.cos(q), r_ * math.sin(q), z_), rd, hues[rs.randrange(7)], (.06, 0, 0, 0), 14) for z_, n in ((.026, 7), (.056, 7), (.086, 7), (.116, 6)) for r_, q in [(.040, 6.283 * i / n + z_ * 40) for i in range(n)] + [(0, 0)]])
    jars = lambda M, f=full: [R.add(inside, M, 'marbles'), R.add(f, M, 'jar', [material('all'), material('glass')])]; lidless = full; T['marbles'] = []
    for M, (x, y, g) in ((np.array(move(1.28, BK - .045, 1.10)) @ size(1.0), (.52, .88, 30)), (np.array(move(.20, 1.47, 1.408)), (.14, .84, -20))):
        loose_ = []; tries = 0
        while len(loose_) < 20 and tries < 900:
            tries += 1; q = (rs.gauss(0, .17), rs.gauss(0, .10)); 
            if all(math.hypot(q[0] - p[0], q[1] - p[1]) > 2.3 * rd for p in loose_) and not (.09 < q[0] < .34 and abs(q[1]) < .08): loose_.append(q)
        N_ = np.array(move(x, y, 0)) @ turn(g); T['marbles'].append((jars(M), [R.add(join([ball((*q, rd), rd, hues[i % 7], (.06, 0, 0, 0), 16) for i, q in enumerate(loose_)]), N_, 'marbles'), R.add(full, N_ @ np.array(move(.12, 0, .064)) @ rot('y', 90), 'jar')], .02))
    # a shelf, and something heavy on it
    sz = 1.74; R.add(join([B(-1.24, -.62, BK - .22, BK, sz - .025, sz, '#6d4a2e', wd)] + [B(x - .012, x + .012, BK - .18, BK, sz - .14, sz - .025, '#4b3220', wd) for x in (-1.14, -.72)]), None, 'shelf'); db = part('gym_dumbbell_hex'); db.c[db.c[:, 0] < .5] = rgb('#3f74b8'); dz = lambda M: R.add(db, np.array(M) @ size(1.25), 'dumbbell'); T['dumbbell'] = [([dz(move(x, BK - .10, sz))], [dz(move(x + .04, BK - .215, sz - .004) @ rot('x', 16) @ turn(78 * s))], .02) for x, s in ((-1.03, 1), (-.82, -1))]
    art = part('decor_painting'); pic = lambda g: R.add(art, np.array(move(1.925, .02, 1.93)) @ turn(-90) @ rot('y', g) @ move(0, 0, -.44) @ size(.68), 'picture'); R.mess['picture'] = ([pic(0)], [pic(-9)])
    td = part('decor_teddy'); R.mess['teddy'] = ([R.add(td, move(1.52, -.16, .58) @ turn(-68), 'teddy')], [R.add(td, np.array(move(1.50, -.24, .70)) @ turn(-50) @ rot('x', -84) @ move(0, 0, -.2), 'teddy')]); sl = part('shoe_bunny_slipper'); lo = float(sl.v[:, 2].min()); sl = sl.at(move(0, 0, -lo)); s2 = lambda *M: [R.add(sl, np.array(m) @ size(1.25), 'slipper') for m in M]
    R.mess['slippers'] = (s2(move(-1.10, .62, 0) @ turn(80), move(-1.10, .84, 0) @ turn(80)), s2(move(-1.08, .46, 0) @ turn(122), np.array(move(-1.13, .86, .08)) @ turn(30) @ rot('y', 95))); return R


# ------------------------------------------------------------------ the hall
def hall():
    R = start('hall', 'decor_door_mat'); T = R.things; s1, s2 = R.old['skate'][0]; b1 = R.old['skate'][1][1]; p0 = lambda o, *q, g=0: copy(o, move(*q) @ turn(g) @ move(*(-np.array(o.matrix_world.translation)))); bpy.context.view_layer.update()
    T['skate'] = [([s2, s1], [p0(b1, -.24, 1.04, .01), copy(s1)], .03), ([p0(s1, -1.28, .02, .372, g=-30), p0(s2, -1.56, .02, .372, g=-50)], [p0(b1, .36, 1.02, .01, g=-120), p0(s2, -1.56, .02, .372, g=-50)], .03)]
    sh = V3(-.02, BK - .05, 1.86); sw = [o for o in bpy.context.scene.objects if o.name.startswith('sword')][0]
    def blade(M): o = copy(sw); o.matrix_world = Matrix((np.array(M) @ size(.66)).tolist()); return o
    R.add(join([ball((sh[0] + .33, sh[1] + .02, sh[2] + .30), .014, '#c9a24a', ch, 14)] ), None, 'nail'); flat_ = lambda z, a: blade(np.array(move(sh[0], sh[1] + .005, z)) @ rot('y', a)); T['sword'].append(([flat_(2.11, 90), flat_(1.60, -90)], [blade(np.array(move(sh[0] + .33, sh[1] - .035, sh[2] - .045)) @ rot('y', -174)), flat_(1.60, -90)], .03))
    a, b, m = T['clock'][0]; D = move(-1.74, .74, 0) @ turn(180) @ move(-1.74, -.38, 0); T['clock'].append(([copy(a[0], D)], [copy(b[0], D)], m))
    # umbrellas: it's bad luck to open one indoors
    st = part('decor_umbrella_stand'); um = part('asian_umbrella'); cx = float(um.v[:, 2].max()); U = lambda x, y, g: np.array(move(x, y, .40)) @ turn(g) @ rot('x', 58) @ size(.84) @ move(0, 0, -.74)
    T['umbrella'] = [([R.add(st, move(x, y, 0), 'stand')], [R.add(um, U(bx, by, g), 'umbrella'), R.add(st, move(x, y, 0), 'stand')], .03) for x, y, bx, by, g in ((1.81, 1.44, 1.04, .78, 24), (-.88, 1.55, -.86, .90, -24))]
    # an extension lead
    oc = '#e8641e'; om = (.5, 0, 0, 0); plug = B(-.030, .030, -.022, .022, -.02, .03, oc, om)
    def coil(M, r, n, vert): rs = np.random.RandomState(2); o = [tube([((r + .012 * math.sin(3 * q + i) + .008 * i) * math.cos(q), .010 * i + .008 * math.sin(2 * q + i), (r + .012 * math.cos(2 * q + i) + .008 * i) * math.sin(q)) for q in np.linspace(0, TAU, 40)], [.0075] * 40, oc, 10, 2, om) for i in range(n)]; return R.add(join(o + [B(-.05, .05, -.03, .045, -r * 1.35, -r * 1.35 + .05, '#1c1c1f', gl)]), M, 'lead')
    def taut(p, q, seed): p, q = V3(*p), V3(*q); ln = [p + (q - p) * t + V3(0, .012 * math.sin(t * 9 + seed), -.030 * math.sin(math.pi * t) + .006 * math.sin(t * 23)) for t in np.linspace(0, 1, 40)]; k = ln[24]; knot = tube([k + V3(.03 * math.cos(w_), .016 * math.sin(w_ * 2), .03 * math.sin(w_)) for w_ in np.linspace(0, TAU * 1.6, 40)], [.0085] * 40, oc, 10, 2, om); return [R.add(join([tube(ln, [.0095] * 40, oc, 12, 2, om), knot, plug.at(move(*p)), plug.at(move(*q))]), None, 'lead')]
    T['lead'] = [([coil(np.array(move(-1.05, .285, .985)) @ turn(59) @ rot('x', 6), .115, 4, True)], taut((-1.03, 1.36, .155), (1.92, 1.06, .175), 0), .02), ([coil(np.array(move(.06, 1.49, .03)) @ rot('x', 90), .125, 4, False)], taut((-1.90, 1.12, .175), (1.66, 1.50, .155), 2), .02)]
    # the fuse box
    w_, h_ = .36, .50; gr = '#8d958f'; body = join([B(-w_ / 2, w_ / 2, -.10, 0, 0, h_, gr, (.45, .3, 0, 0)), B(-w_ / 2 - .008, w_ / 2 + .008, -.104, -.096, -.008, .006, '#6f7772', (.45, .3, 0, 0))]); bolt = Part([(x, y, z) for y in (-.0, -.003) for x, z in ((-.01, .05), (.018, .05), (.004, .012), (.020, .012), (-.014, -.05), (-.002, -.006), (-.018, -.006))], [(0, 1, 2), (0, 2, 5), (0, 5, 6), (2, 3, 4), (2, 4, 5), (7, 9, 8), (7, 12, 9), (7, 13, 12), (9, 11, 10), (9, 12, 11)], rgb('#16181a'), flat, False); sign = Part([(0, -.0012, .085), (-.075, -.0012, -.050), (.075, -.0012, -.050)], [(0, 1, 2), (0, 2, 1)], rgb('#f2c62e'), flat, False)
    door_ = join([B(0, w_ - .01, -.012, 0, .008, h_ - .008, '#a3aba4', (.45, .3, 0, 0)), sign.at(move(w_ / 2, -.013, h_ / 2)), bolt.at(move(w_ / 2, -.0145, h_ / 2 - .008) @ size(.8)), B(w_ - .045, w_ - .025, -.028, -.012, h_ / 2 - .03, h_ / 2 + .03, '#20242a', blk_)])
    guts = join([B(-w_ / 2 + .012, w_ / 2 - .012, -.1045, -.1005, .012, h_ - .012, '#15181a', flat)] + [B(-.135 + i * .046, -.100 + i * .046, -.122, -.104, .30, .38, '#e6e2d4', gl) for i in range(6)] + [B(-.128 + i * .046, -.107 + i * .046, -.138, -.122, .345 if i != 3 else .305, .370 if i != 3 else .33, '#16181a' if i != 3 else '#d8352c', gl) for i in range(6)] + [tube([(x, -.11, .29), (x + .01, -.19, .20), (x + dx, -.21 - .02 * k, .06 - .05 * k), (x + dx * 1.5, -.17, -.05 - .06 * k)], [.0055] * 4, c_, 8, 8, gl) for k, (x, dx, c_) in enumerate(((-.10, -.05, '#d8352c'), (-.02, .03, '#2f78d6'), (.06, -.02, '#f2c62e')))])
    r2 = random.Random(4); spark = join([tube([(0, 0, 0), (math.cos(q) * l * .5, -.02, math.sin(q) * l * .5 + .01), (math.cos(q) * l, -.03, math.sin(q) * l - .01)], [.004, .003, .001], '#bfe4ff', 6, 2, (.5, 0, 1., 0)) for q, l in [(r2.uniform(0, 6.28), r2.uniform(.05, .13)) for _ in range(11)]] + [ball((0, 0, 0), .017, '#f2fbff', (.5, 0, 1., 0), 12)]); T['fuses'] = []
    for M in (np.array(move(-1.46, BK, 1.46)), np.array(move(X1, 1.20, 1.40)) @ turn(-90)):
        G = M @ np.array([-.07, -.19, -.16, 1]); T['fuses'].append(([R.add(join([body, door_.at(move(-w_ / 2 + .005, -.101, 0))]), M, 'fuses')], [R.add(body, M, 'fuses'), R.add(guts, M, 'guts'), R.add(door_, M @ np.array(move(-w_ / 2 + .005, -.101, 0)) @ turn(-118), 'door_'), R.add(spark, M @ np.array(move(-.145, -.17, -.05)), 'spark'), glowing((M @ np.array([-.145, -.26, -.05, 1]))[:3], 3.2, '#9fd0ff', .02)], .12))
    mt = part('decor_door_mat'); R.mess['mat'] = ([R.add(mt, move(1.28, 1.14, .002), 'mat')], [R.add(mt, move(1.20, 1.10, .002) @ turn(24), 'mat')]); art = part('decor_painting_abstract'); pic = lambda g: R.add(art, np.array(move(-.80, BK - .025, 2.06)) @ rot('y', g) @ move(0, 0, -.46) @ size(.58), 'picture'); R.mess['picture'] = ([pic(0)], [pic(13)])
    bt = part('farm_tool_rubber_boots'); R.mess['boots'] = ([R.add(bt, move(1.78, -.06, 0) @ turn(-90) @ size(1.05), 'boots')], [R.add(bt, np.array(move(1.52, -.02, .13)) @ turn(-60) @ rot('y', 88) @ size(1.05), 'boots')]); return R


blk_ = (.35, 0, 0, 0)
ROOMS = {'bath': bath, 'bed': bed, 'kitchen': kitchen, 'hall': hall}
