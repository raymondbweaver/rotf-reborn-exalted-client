"""What heads.py and hair.py share: MakeHuman's body and shapes, the fourteen faces, clothes tied to the body, and how open to the sky a place is."""
import sys, os, json, struct, math
import numpy as np
from PIL import Image, ImageFilter
A, OUT = sys.argv[1], sys.argv[2]; PREVIEW = sys.argv[3] if len(sys.argv) > 3 else None
D = os.path.join(A, 'makehuman', 'makehuman', 'data'); S = os.path.join(A, 'mh_system', 'x'); K = os.path.join(A, 'mh_skins', 'x', 'skins')

def obj(path):
    v, t, f, g = [], [], {}, ''
    for l in open(path, encoding='utf8'):
        p = l.split()
        if not p: continue
        if p[0] == 'v': v.append([float(x) for x in p[1:4]])
        elif p[0] == 'vt': t.append([float(x) for x in p[1:3]])
        elif p[0] == 'g': g = p[1]
        elif p[0] == 'f': f.setdefault(g, []).append([tuple(int(y) - 1 for y in x.split('/')[:2]) for x in p[1:]])
    return np.array(v), np.array(t), f
BASE, UV, FACES = obj(os.path.join(D, '3dobjs', 'base.obj'))
cache = {}
def target(name):
    if name not in cache:
        o = np.zeros_like(BASE)
        for l in open(os.path.join(D, 'targets', name + '.target'), encoding='utf8'):
            p = l.split()
            if len(p) == 4 and p[0][0] != '#': o[int(p[0])] = [float(x) for x in p[1:]]
        cache[name] = o
    return cache[name]

def shape(look):
    s = 'female' if look['woman'] else 'male'; v = BASE.copy(); a = look['age']
    for race, w in look.get('race', {'caucasian': 1}).items(): v += w * ((1 - a) * target(f'macrodetails/{race}-{s}-young') + a * target(f'macrodetails/{race}-{s}-old'))
    for age, wa in (('young', 1 - a), ('old', a)):
        m, k = look.get('muscle', 0), look.get('weight', 0)
        for mu, wm in ((('maxmuscle' if m > 0 else 'minmuscle'), abs(m)), ('averagemuscle', 1 - abs(m))):
            for we, ww in ((('maxweight' if k > 0 else 'minweight'), abs(k)), ('averageweight', 1 - abs(k))):
                if wa * wm * ww > 0: v += wa * wm * ww * target(f'macrodetails/universal-{s}-{age}-{mu}-{we}')
    for n, w in look.get('with', {}).items():
        folder, name = n.split('/')
        for q in ([name] if os.path.exists(os.path.join(D, 'targets', folder, name + '.target')) else ['l-' + name, 'r-' + name]): v += w * target(folder + '/' + q)
    return v

# the same order as men[] and women[] in FiguresHead.cs; the picture of the skin last
YOUNG, MIDDLE, OLD, LEAN, WOMAN, OLDWOMAN = range(6)
MEN = [
    dict(age=.12, skin=YOUNG, **{'with': {'chin/chin-prominent-incr': .3, 'mouth/mouth-scale-horiz-incr': .15}}),
    dict(age=.32, muscle=.7, skin=MIDDLE, **{'with': {'head/head-square': .5, 'chin/chin-width-incr': .4, 'nose/nose-hump-incr': .4, 'nose/nose-width1-incr': .4, 'eyebrows/eyebrows-trans-down': .4, 'neck/neck-scale-horiz-incr': .3}}),
    dict(age=.80, weight=-.5, skin=OLD, **{'with': {'nose/nose-hump-incr': .55, 'nose/nose-scale-depth-incr': .3, 'nose/nose-point-down': .3, 'cheek/cheek-bones-incr': .5, 'cheek/cheek-volume-decr': .7, 'mouth/mouth-scale-vert-decr': .3, 'eyebrows/eyebrows-trans-down': .25, 'ears/ear-scale-incr': .25, 'eyes/eye-bag-incr': .4}}),
    dict(age=.55, skin=MIDDLE, **{'with': {'nose/nose-hump-incr': .35, 'cheek/cheek-bones-incr': .35, 'cheek/cheek-volume-decr': .3, 'chin/chin-prominent-incr': .2, 'eyebrows/eyebrows-trans-down': .3}}),
    dict(age=.10, weight=-.5, skin=LEAN, **{'with': {'head/head-oval': .5, 'cheek/cheek-volume-decr': .5, 'nose/nose-scale-horiz-decr': .3, 'eyes/eye-scale-incr': .15}}),
    dict(age=.32, weight=.8, skin=MIDDLE, **{'with': {'head/head-round': .7, 'head/head-fat-incr': .4, 'nose/nose-width3-incr': .5, 'nose/nose-volume-incr': .4, 'neck/neck-double-incr': .4}}),
    dict(age=.42, weight=-.4, skin=LEAN, **{'with': {'head/head-rectangular': .5, 'nose/nose-scale-depth-incr': .5, 'nose/nose-width1-decr': .4, 'nose/nose-hump-incr': .3, 'chin/chin-prominent-incr': .5, 'mouth/mouth-scale-vert-decr': .4, 'cheek/cheek-bones-incr': .5}}),
    dict(age=.0, weight=-.2, skin=YOUNG, **{'with': {'head/head-oval': .4, 'nose/nose-scale-depth-decr': .4, 'nose/nose-base-up': .3, 'eyes/eye-scale-incr': .3, 'chin/chin-prominent-decr': .2, 'ears/ear-wing-incr': .2}}),
    dict(age=.62, muscle=.6, skin=OLD, **{'with': {'head/head-square': .6, 'chin/chin-width-incr': .5, 'nose/nose-width1-incr': .5, 'nose/nose-hump-incr': .5, 'eyebrows/eyebrows-trans-down': .5, 'neck/neck-scale-horiz-incr': .3}}),
]
WOMEN = [
    dict(age=.05, skin=WOMAN, **{'with': {'eyes/eye-scale-incr': .15, 'mouth/mouth-upperlip-volume-incr': .2}}),
    dict(age=.22, weight=-.3, skin=WOMAN, **{'with': {'cheek/cheek-bones-incr': .5, 'nose/nose-hump-incr': .15, 'head/head-oval': .4}}),
    dict(age=.72, weight=-.2, skin=OLDWOMAN, **{'with': {'cheek/cheek-bones-incr': .4, 'cheek/cheek-volume-decr': .4, 'eyes/eye-bag-incr': .3}}),
    dict(age=.05, weight=.3, race={'caucasian': .5, 'asian': .5}, skin=WOMAN, **{'with': {'head/head-round': .3, 'mouth/mouth-lowerlip-volume-incr': .4, 'mouth/mouth-upperlip-volume-incr': .3}}),
    dict(age=.25, muscle=.4, skin=WOMAN, **{'with': {'cheek/cheek-bones-incr': .5, 'chin/chin-prominent-incr': .3, 'eyebrows/eyebrows-trans-down': .2}}),
]
LOOKS = [dict(l, woman=False) for l in MEN] + [dict(l, woman=True) for l in WOMEN]

LEYE = sorted({v for f in FACES['helper-l-eye'] for v, _ in f}); REYE = sorted({v for f in FACES['helper-r-eye'] for v, _ in f})
def ball(v, ids): p = v[ids]; lo, hi = p.min(0), p.max(0); return (lo + hi) / 2, float((hi - lo)[1] / 2)
AHEAD, UP = 70.0, -1.0
def frame(v):
    l, r = ball(v, LEYE), ball(v, REYE); mid = (l[0] + r[0]) / 2; return lambda p: (p - [0, mid[1], mid[2]]) * 100 + [0, UP, AHEAD]

# clothes of MakeHuman, each corner tied to three of the body's
def tied(folder, name):
    v, t, f = obj(os.path.join(S, folder, name, name + '.obj')); rows, scale, on = [], {}, False
    for l in open(os.path.join(S, folder, name, name + '.mhclo'), encoding='utf8'):
        p = l.split()
        if not p or p[0][0] == '#': continue
        if p[0] in ('x_scale', 'y_scale', 'z_scale'): scale[p[0][0]] = (int(p[1]), int(p[2]), float(p[3]))
        elif p[0] == 'verts': on = True
        elif on and len(p) == 9: rows.append([float(x) for x in p])
        elif on and len(p) == 1 and p[0].isdigit(): rows.append([int(p[0])] * 3 + [1, 0, 0, 0, 0, 0])
        elif on and p[0] in ('delete_verts', 'weights'): on = False
    r = np.array(rows); ids = r[:, :3].astype(int)
    def fit(b): s = np.array([abs(b[scale[a][0]][i] - b[scale[a][1]][i]) / scale[a][2] for i, a in enumerate('xyz')]); return (b[ids] * r[:, 3:6, None]).sum(1) + r[:, 6:9] * s
    return fit, t, [q for g in f.values() for q in g], ids
# bones: Head, Jaw, Neck, Chest, LidR, LidL. Ours looks along +z with its own right at +x
wt = json.load(open(os.path.join(D, 'rigs', 'default_weights.mhw')))['weights']; B = np.zeros((len(BASE), 6))
for bone, l in wt.items():
    k = 1 if bone == 'jaw' or bone in ('oris01', 'oris02', 'oris07.L', 'oris07.R', 'special04') else 2 if bone.startswith('neck') else 3 if bone.split('.')[0] in ('spine01', 'spine02', 'clavicle', 'shoulder01', 'upperarm01', 'upperarm02', 'breast', 'spine03') else 0
    for v, w in l: B[v, k] += w
def normals(p, t, same):
    n = np.zeros((same.max() + 1, 3)); a, b, c = p[t[:, 0]], p[t[:, 1]], p[t[:, 2]]; f = np.cross(b - a, c - a)
    for i in range(3): np.add.at(n, same[t[:, i]], f)
    n = n[same]; return n / np.maximum(1e-9, np.linalg.norm(n, axis=1, keepdims=True))
def depth(p, t, d, size=260):
    d = d / np.linalg.norm(d); x = np.cross([0, 1, 0] if abs(d[1]) < .9 else [1, 0, 0], d); x /= np.linalg.norm(x); y = np.cross(d, x); q = np.stack([p @ x, p @ y, p @ d], 1); lo, hi = q[:, :2].min(0), q[:, :2].max(0); k = (size - 4) / (hi - lo).max(); s = (q[:, :2] - lo) * k + 2; z = np.full((size, size), -1e9)
    for a, b, c in t:
        A2, B2, C2 = s[a], s[b], s[c]; x0, y0 = np.floor(np.minimum(np.minimum(A2, B2), C2)).astype(int); x1, y1 = np.ceil(np.maximum(np.maximum(A2, B2), C2)).astype(int); e = (B2[0] - A2[0]) * (C2[1] - A2[1]) - (B2[1] - A2[1]) * (C2[0] - A2[0])
        if abs(e) < 1e-9: continue
        X, Y = np.meshgrid(np.arange(x0, x1 + 1), np.arange(y0, y1 + 1)); u = ((X - A2[0]) * (C2[1] - A2[1]) - (Y - A2[1]) * (C2[0] - A2[0])) / e; v = ((B2[0] - A2[0]) * (Y - A2[1]) - (B2[1] - A2[1]) * (X - A2[0])) / e; ok = (u >= -.02) & (v >= -.02) & (u + v <= 1.02); zz = q[a, 2] + u * (q[b, 2] - q[a, 2]) + v * (q[c, 2] - q[a, 2]); w = z[y0:y1 + 1, x0:x1 + 1]; np.maximum(w, np.where(ok, zz, -1e9), out=w)
    ij = np.round(s).astype(int); return z[ij[:, 1], ij[:, 0]] - q[:, 2]
def openness(p, n, t, many=56):
    sky, all_ = np.zeros(len(p)), np.zeros(len(p))
    for i in range(many):
        h = 1 - 2 * (i + .5) / many; a = i * 2.39996; d = np.array([math.cos(a) * math.sqrt(1 - h * h), h, math.sin(a) * math.sqrt(1 - h * h)]); c = np.clip(n @ d, 0, None); far = depth(p + n * 1.2, t, d); lit = np.where(far < 2.2, 1, 1 - np.exp(-(far) / 55) if False else 0); sky += c * lit; all_ += c
    return sky / np.maximum(1e-6, all_)

step = lambda a, b, x: (lambda t: t * t * (3 - 2 * t))(np.clip((x - a) / (b - a), 0, 1))
def where(m):
    """How much beard grows at a place of the face, 0 to 1."""
    x, y, z = np.abs(m[..., 0]), m[..., 1], m[..., 2]; line = np.interp(x, [0, 24, 34, 48, 60, 72, 80], [-56, -58, -66, -60, -40, -12, -4]); full = step(line + 5, line - 7, y) * step(-128, -112, y) * step(-14, 6, z); lips = step(31, 26, x) * step(-86, -81, y) * step(-61, -64, y) * step(70, 80, z); nose = step(-47, -53, y); return full * (1 - lips) * nose
