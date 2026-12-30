"""Turns MakeHuman's head (CC0) into the figures' heads: StreamingAssets/World3D/heads.bin and the pictures of skin, brows and lashes in Resources/World3D/People.
  python heads.py <assets folder> <client/Assets folder> [preview.png]
Places are in millimetres from between the eyes, as in FiguresHead.cs. Needs numpy and Pillow; the game does not need this tool."""
from human import *
# which faces: all of the head and neck that is seen from outside
b0 = shape(LOOKS[0]); mm0 = frame(b0)(b0); keep = []
for f in FACES['body']:
    ids = [v for v, _ in f]; t = UV[[t for _, t in f]].mean(0); y = mm0[ids][:, 1]
    if y.min() < -236: continue
    if t[0] > .633 and t[1] > .145: keep.append((f, 0))
    elif t[1] > .80 and t[0] < .60: keep.append((f, 1))
CROP = (1288, 352, 2048, 1760); W, H = CROP[2] - CROP[0], CROP[3] - CROP[1]
def place(t): return ((t[0] * 2048 - CROP[0]) / W, 1 - ((1 - t[1]) * 2048 - CROP[1]) / H)

verts, index, uvs, kind = [], {}, [], []; tris = []
def corner(v, t, what, uv):
    k = (v, t, what)
    if k not in index: index[k] = len(verts); verts.append(v); uvs.append(uv); kind.append(what)
    return index[k]
neckuv = None
for f, part in keep:
    c = [corner(v, t if part == 0 else -1, 0, place(UV[t]) if part == 0 else None) for v, t in f]
    for i in range(1, len(c) - 1): tris.append((c[0], c[i], c[i + 1]))
near = [i for i in range(len(verts)) if uvs[i] is not None and mm0[verts[i]][1] < -110 and mm0[verts[i]][2] > 0]; pts = mm0[[verts[i] for i in near]]
for i in range(len(verts)):
    if uvs[i] is None: uvs[i] = tuple(np.mean([uvs[j] for j in near if abs(mm0[verts[j]][0]) < 45 and mm0[verts[j]][1] > -135], 0)) # one quiet place below the chin, not a smear of the picture's edge
SKIN = len(verts); print('skin', SKIN, 'corners', len(tris), 'triangles')

CLOTH = [('eyebrows', 'eyebrow001', 1), ('eyelashes', 'eyelashes01', 2)]; pieces = []
for folder, name, what in CLOTH:
    fit, t, faces, ids = tied(folder, name); start = len(verts); loc = {}
    for f in faces:
        c = []
        for v, q in f:
            if (v, q) not in loc: loc[(v, q)] = len(verts); verts.append(v); uvs.append(tuple(t[q])); kind.append(what)
            c.append(loc[(v, q)])
        for i in range(1, len(c) - 1): tris.append((c[0], c[i], c[i + 1]))
    pieces.append((what, start, len(verts), fit, ids))
verts = np.array(verts); tris = np.array(tris); kind = np.array(kind); uvs = np.array(uvs); print('all', len(verts), len(tris))

close = target('expression/units/caucasian/eye-left-closure'), target('expression/units/caucasian/eye-right-closure')
def lids(v):
    o = np.zeros((len(v), 2)); turn = [0, 0]
    for k, (ids, t) in enumerate(((LEYE, close[0]), (REYE, close[1]))):
        c, r = ball(v, ids); a, q = v - c, v + t - c; an = np.arctan2(a[:, 1], a[:, 2]) - np.arctan2(q[:, 1], q[:, 2]); on = (t[:, 1] < -1e-4) & (np.abs(t).sum(1) > 1e-4) & (a[:, 2] > 0); an[~on] = 0; an = np.clip(an, 0, None); turn[k] = float(np.percentile(an[an > 0], 97)); o[:, k] = np.clip(an / turn[k], 0, 1)
    return o, turn
def weights(v):
    o, turn = lids(v); w = B.copy(); w[:, 4:6] = o; w[:, :4] *= (1 - o.sum(1, keepdims=True)); w /= np.maximum(1e-6, w.sum(1, keepdims=True)); return w, turn

same = np.where(kind == 0, verts, verts + 100000 * (kind + 1)); same = np.unique(same, return_inverse=True)[1]

os.makedirs(os.path.join(OUT, 'StreamingAssets', 'World3D'), exist_ok=True); pics = os.path.join(OUT, 'Resources', 'World3D', 'People'); os.makedirs(pics, exist_ok=True)
flat = {}; heads = []
for n, look in enumerate(LOOKS):
    v = shape(look); f = frame(v); p = np.zeros((len(verts), 3)); p[kind == 0] = f(v)[verts[kind == 0]]
    w6, turn = weights(v); w = np.zeros((len(verts), 6)); w[kind == 0] = w6[verts[kind == 0]]
    for what, a, b, fit, ids in pieces: q = f(fit(v)); p[a:b] = q[verts[a:b]]; w[a:b] = w6[ids].mean(1)[verts[a:b]] if what == 2 else [1, 0, 0, 0, 0, 0]
    nn = normals(p, tris, same); key = look['woman']
    if key not in flat: solid = tris[(kind[tris] == 0).all(1)]; flat[key] = np.where(kind == 0, openness(p, nn, solid), 1.0)
    l, r = ball(v, LEYE), ball(v, REYE); heads.append(dict(p=p, n=nn, w=w, ao=flat[key], eye=f(l[0]), r=l[1] * 100, turn=max(turn), skin=look['skin'])); print(n, 'eye', np.round(f(l[0]), 1), 'r %.1f' % (l[1] * 100), 'lid %.2f' % max(turn), 'y %.0f..%.0f z %.0f..%.0f x %.0f' % (p[:, 1].min(), p[:, 1].max(), p[:, 2].min(), p[kind == 0][:, 2].max(), np.abs(p[p[:, 1] > -60][:, 0]).max()))
w = heads[0]['w']; o = bytearray(struct.pack('<4i', 0x32444548, len(heads), len(verts), len(tris))); o += kind.astype('u1').tobytes() + (np.clip(uvs, 0, 1) * 65535).round().astype('<u2').tobytes() + tris.astype('<u2').tobytes() + (np.where(kind == 0, where(heads[0]['p']), 0) * 255).round().astype('u1').tobytes()
for h in heads: o += struct.pack('<6f', *h['eye'], h['r'], h['turn'], h['skin']); o += (h['p'] * 100).round().clip(-32767, 32767).astype('<i2').tobytes() + (h['n'] * 127).round().astype('i1').tobytes() + (h['ao'] * 255).round().clip(0, 255).astype('u1').tobytes() + (h['w'] * 255).round().astype('u1').tobytes()
open(os.path.join(OUT, 'StreamingAssets', 'World3D', 'heads.bin'), 'wb').write(o); print('heads.bin', len(o) // 1024, 'KB')

# the pictures: colour against its own mean (128 is the mean), and in alpha how high the skin stands
SRC = [f'{S}/skins/young_caucasian_male/young_lightskinned_male_diffuse.png', f'{S}/skins/middleage_caucasian_male/middleage_lightskinned_male_diffuse.png', f'{K}/onlytheghosts_old_eurasian_male/old_eurasian_male_diffuse.png', f'{S}/skins/young_caucasian_male2/young_lightskinned_male_diffuse2.png', f'{S}/skins/young_caucasian_female/young_lightskinned_female_diffuse.png', f'{S}/skins/old_caucasian_female/old_lightskinned_female_diffuse.png']
import glob
for i, q in enumerate(SRC):
    if not os.path.exists(q): q = glob.glob(os.path.join(os.path.dirname(q), '*.png'))[0]
    im = Image.open(q).convert('RGB').crop(CROP); a = np.asarray(im).astype(float) / 255; lin = a ** 2.2; face = lin[380:1030, 250:640]; mean = np.median(face.reshape(-1, 3), 0); rel = np.clip(lin / mean, 0, 4)
    lum = Image.fromarray((np.clip(a @ [.3, .59, .11], 0, 1) * 255).astype('u1')); hi = np.asarray(lum).astype(float); high = (hi - np.asarray(lum.filter(ImageFilter.GaussianBlur(9))).astype(float)) * 2.6 + (hi - np.asarray(lum.filter(ImageFilter.GaussianBlur(2.2))).astype(float)) * 2.0
    out = np.dstack([np.clip((rel / 2) ** (1 / 2.2), 0, 1) * 255, np.clip(128 + high, 0, 255)]).round().astype('u1'); Image.fromarray(out, 'RGBA').save(os.path.join(pics, f'skin{i}.png')); print(os.path.basename(q), np.round(mean, 3))
for i, (folder, name, what) in enumerate(CLOTH): Image.open(os.path.join(S, folder, name, name + '.png')).convert('RGBA').resize((512, 512)).save(os.path.join(pics, f'card{i}.png'))

if PREVIEW:
    def draw(h, yaw, size=460):
        c, s = math.cos(yaw), math.sin(yaw); R = np.array([[c, 0, s], [0, 1, 0], [-s, 0, c]]); p = h['p'] @ R.T; n = h['n'] @ R.T; k = size / 330; X = p[:, 0] * k + size / 2; Y = size * .42 - p[:, 1] * k; z = np.full((size, size), -1e9); im = np.zeros((size, size, 3)) + .12; tex = np.asarray(Image.open(os.path.join(pics, 'skin%d.png' % h['skin'])).convert('RGBA')) / 255.; L = np.array([.5, .55, .67])
        th, tw = tex.shape[:2]; cards = [np.asarray(Image.open(os.path.join(pics, f'card{i}.png'))) / 255. for i in range(2)]
        def one(xs, ys, zs, ns, us, col, ao, tx):
            x0, x1 = int(max(0, xs.min())), int(min(size - 1, xs.max() + 1)); y0, y1 = int(max(0, ys.min())), int(min(size - 1, ys.max() + 1)); e = (xs[1] - xs[0]) * (ys[2] - ys[0]) - (ys[1] - ys[0]) * (xs[2] - xs[0])
            if x1 < x0 or y1 < y0 or abs(e) < 1e-9: return
            GX, GY = np.meshgrid(np.arange(x0, x1 + 1), np.arange(y0, y1 + 1)); u = ((GX - xs[0]) * (ys[2] - ys[0]) - (GY - ys[0]) * (xs[2] - xs[0])) / e; v = ((xs[1] - xs[0]) * (GY - ys[0]) - (ys[1] - ys[0]) * (GX - xs[0])) / e; q = 1 - u - v; zz = q * zs[0] + u * zs[1] + v * zs[2]; ok = (u >= -1e-3) & (v >= -1e-3) & (q >= -1e-3) & (zz > z[y0:y1 + 1, x0:x1 + 1])
            if not ok.any(): return
            nn = q[..., None] * ns[0] + u[..., None] * ns[1] + v[..., None] * ns[2]; lit = np.clip(nn @ L, 0, 1) * .85 + .22; a_ = q * ao[0] + u * ao[1] + v * ao[2]; base = np.array(col)
            if tx is not None: uu = q[..., None] * us[0] + u[..., None] * us[1] + v[..., None] * us[2]; s_ = tx[np.clip(((1 - uu[..., 1]) * tx.shape[0]).astype(int), 0, tx.shape[0] - 1), np.clip((uu[..., 0] * tx.shape[1]).astype(int), 0, tx.shape[1] - 1)]; base = s_[..., :3] ** 2.2 * 2 * np.array(col) if tx is tex else np.broadcast_to(np.array(col), s_[..., :3].shape); ok &= True if tx is tex else s_[..., 3] > .45
            c_ = np.broadcast_to(base * (lit * (.25 + .75 * a_))[..., None], ok.shape + (3,)); w_ = im[y0:y1 + 1, x0:x1 + 1]; w_[ok] = c_[ok]; zb = z[y0:y1 + 1, x0:x1 + 1]; zb[ok] = zz[ok]
        for m in (-1, 1):
            c0 = np.array([m * abs(h['eye'][0]), h['eye'][1], h['eye'][2]]) @ R.T; r = h['r']; GX, GY = np.meshgrid(np.arange(size), np.arange(size)); dx, dy = (GX - (c0[0] * k + size / 2)) / k, (size * .42 - c0[1] * k - GY) / k; q = r * r - dx * dx - dy * dy; ok = q > 0; dz = np.sqrt(np.maximum(q, 0)); fw = np.array([0, 0, 1.]) @ R.T; co = (dx * fw[0] + dy * fw[1] + dz * fw[2]) / r; an = np.arccos(np.clip(co, -1, 1)); im[ok] = np.where(an < .16, .01, np.where(an < .46, .10, .62))[ok][:, None]; z[ok] = (dz + c0[2])[ok]
        for a, b, c_ in tris:
            t = [a, b, c_]; g = kind[a]; one(X[t], Y[t], p[t, 2], n[t], uvs[t], (.62, .40, .29) if g == 0 else (.05, .035, .025), h['ao'][t], tex if g == 0 else cards[g - 1])
        return (np.clip(im, 0, 1) ** (1 / 2.2) * 255).astype('u1')
    which = [0, 2, 3, 6, 8, 9, 11]; sheet = np.vstack([np.hstack([draw(heads[i], y) for i in which[:4]]) for y in (.0, .7)] + [np.hstack([draw(heads[i], .25) for i in which[3:]])]); Image.fromarray(sheet).save(PREVIEW)
