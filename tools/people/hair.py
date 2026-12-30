"""Hair and beards for the sculpted heads: StreamingAssets/World3D/hair.bin and Resources/World3D/People/hair0..8.png.
  python hair.py <assets folder> <client/Assets folder> [preview.png]
The hair is MakeHuman's (CC0), fitted to each of the fourteen faces. The beards are grown here: sheets of hairs, each rooted in the skin, falling as hair falls. A picture holds how bright a hair is against
the mean (128) and alpha; which way the hair runs is told by every corner. Run after heads.py."""
from human import *
from concurrent.futures import ProcessPoolExecutor
STYLES = [('short02', 'men women'), ('short03', 'men women'), ('short04', 'men women'), ('ponytail01', 'men women'), ('bob02', 'women'), ('long01', 'men women'), ('braid01', 'women'), ('short01', 'men')] # the order of Sculptor.HairOf; the layer is the number here
BEARDS = ['short', 'full', 'long', 'goatee']; SHEET = len(STYLES); NM = len(MEN)

def fold(faces, t):
    """One corner for each pair of place and picture place."""
    loc, vs, uv, tris = {}, [], [], []
    for f in faces:
        c = []
        for k in f:
            if k not in loc: loc[k] = len(vs); vs.append(k[0]); uv.append(t[k[1]])
            c.append(loc[k])
        for i in range(1, len(c) - 1): tris.append((c[0], c[i], c[i + 1]))
    return np.array(vs), np.array(uv), np.array(tris)

def hair(n):
    name, who = STYLES[n]; fit, t, faces, ids = tied('hair', name); vs, uv, tris = fold(faces, t); looks = {}; first = None
    for k, look in enumerate(LOOKS):
        if ('women' if look['woman'] else 'men') not in who.split(): continue
        v = shape(look); f = frame(v); p = f(fit(v))[vs]
        if name == 'long01': y = p[:, 1]; p[:, 1] = np.where(y < -80, -80 + (y + 80) * .52, y)
        if name == 'braid01': y = p[:, 1]; p[:, 1] = np.where(y < -80, -80 + (y + 80) * .75, y)
        if name in ('short03', 'bob02'): front = step(20, 70, p[:, 2]); up_ = 46; y = p[:, 1]; low = np.clip(up_ - y, 0, None) * step(-75, -20, y); p[:, 1] = y + front * low * (.72 if name == 'short03' else .70) # a fringe that leaves the eyes free
        nn = normals(p, tris, vs); o = p - [0, 30, -12]; o = o / np.linalg.norm(o / [80, 90, 100], axis=1, keepdims=True); out = o / [80**2, 90**2, 100**2]; out /= np.linalg.norm(out, axis=1, keepdims=True); flat = p[:, 1] < -60; out[flat] = (p[flat] - [0, 0, -30]) * [1, 0, 1]; out /= np.maximum(1e-6, np.linalg.norm(out, axis=1, keepdims=True)); nn = np.where((nn * out).sum(1, keepdims=True) < 0, -nn, nn); nn = nn * .55 + out * .65; nn /= np.linalg.norm(nn, axis=1, keepdims=True); looks[k] = (p, nn)
        if first is None: first = (p, out)
    p, out = first; ao = np.clip(.25 + .75 * openness(p, out, tris, 26), 0, 1); y, z = p[:, 1], p[:, 2]; w = np.zeros((len(p), 5)) # Head, Jaw, Neck, Chest, Hood
    if name in ('ponytail01', 'braid01'): h = step(30, -60, y) * step(-88, -112, z); w[:, 4] = h; w[:, 0] = 1 - h
    elif name == 'long01': d = step(-20, -110, y); c = step(-120, -230, y) * .75; w[:, 0] = 1 - d; w[:, 2] = d * (1 - c) * .55; w[:, 4] = d * (1 - c) * .45; w[:, 3] = d * c
    else: d = step(-50, -120, y) * .7; w[:, 0] = 1 - d; w[:, 2] = d
    return n, uv, tris, ao, w, looks, flow(p, looks[min(looks)][1], tris, uv, way_of(n))

def way_of(n):
    """Which way the hairs run in a picture, as angles in u and v."""
    im = Image.open(os.path.join(S, 'hair', STYLES[n][0], STYLES[n][0] + '_diffuse.png')).convert('RGBA').resize((512, 512), Image.BOX); a = np.asarray(im).astype(float) / 255; al = a[..., 3]; lum = a[..., :3] @ [.3, .59, .11]; lum = np.where(al > .3, lum, np.median(lum[al > .6])); gy, gx = np.gradient(lum); w = al > .6; f0, f1 = np.fft.fftfreq(512)[:, None], np.fft.rfftfreq(512)[None]; blur = lambda q: np.fft.irfft2(np.fft.rfft2(q) * np.exp(-2 * np.pi**2 * 36 * (f0**2 + f1**2)), q.shape); return -(.5 * np.arctan2(2 * blur(gx * gy * w), blur(gx * gx * w) - blur(gy * gy * w)) + np.pi / 2)
def flow(p, n, tris, uv, way):
    """For each corner which way its hair runs, against the level line on the surface: the doubled angle's cosine and sine."""
    c = uv[tris].mean(1); th = np.full(len(tris), np.pi / 2) if way is None else way[np.clip(((1 - c[:, 1]) * 512).astype(int), 0, 511), np.clip((c[:, 0] * 512).astype(int), 0, 511)]; du, dv = uv[tris[:, 1]] - uv[tris[:, 0]], uv[tris[:, 2]] - uv[tris[:, 0]]; a, b = p[tris[:, 1]] - p[tris[:, 0]], p[tris[:, 2]] - p[tris[:, 0]]; det = du[:, 0] * dv[:, 1] - dv[:, 0] * du[:, 1]; det = np.where(np.abs(det) < 1e-12, 1e-12, det)[:, None]; pu, pv = (a * dv[:, 1:] - b * du[:, 1:]) / det, (b * du[:, :1] - a * dv[:, :1]) / det; T = np.cos(th)[:, None] * pu + np.sin(th)[:, None] * pv; T /= np.linalg.norm(T, axis=1, keepdims=True) + 1e-9; area = np.linalg.norm(np.cross(a, b), axis=1); o = np.zeros((len(p), 2)); same = np.unique(p.round(2), axis=0, return_inverse=True)[1].ravel(); m = np.zeros((same.max() + 1, 2))
    for i in range(3): q = tris[:, i]; ref = np.cross(n[q], [0, 1., 0]); ref /= np.linalg.norm(ref, axis=1, keepdims=True) + 1e-9; oth = np.cross(n[q], ref); al = np.arctan2((T * oth).sum(1), (T * ref).sum(1)); np.add.at(m, same[q], np.stack([np.cos(2 * al), np.sin(2 * al)], 1) * area[:, None])
    for _ in range(3): # neighbours agree
        g = m / (np.linalg.norm(m, axis=1, keepdims=True) + 1e-9); k = g.copy(); [np.add.at(k, same[tris[:, i]], g[same[tris[:, (i + 1) % 3]]] * .5) for i in range(3)]; m = k
    o = m[same]; return o / (np.linalg.norm(o, axis=1, keepdims=True) + 1e-9)
def picture(n):
    im = Image.open(os.path.join(S, 'hair', STYLES[n][0], ('afro' if False else STYLES[n][0]) + '_diffuse.png')).convert('RGBA'); a = np.asarray(im).astype(float) / 255; al = a[..., 3]; lum = a[..., :3] @ [.3, .59, .11]; mid = np.median(lum[al > .6]); lum = np.where(al > .05, lum, mid)
    fr, fc = np.fft.fftfreq(lum.shape[0])[:, None], np.fft.rfftfreq(lum.shape[1])[None]
    def blur(q, s): return np.fft.irfft2(np.fft.rfft2(q) * np.exp(-2 * np.pi**2 * s * s * (fr**2 + fc**2)), q.shape)
    soft = blur(lum, 1.2); gy, gx = np.gradient(soft)
    big = blur(lum, 60); rel = (lum / np.maximum(.02, big * .65 + mid * .35)) ** (.40 if STYLES[n][0] == 'bob02' else .85); rel = np.maximum(rel, .72 if STYLES[n][0] == 'bob02' else .2); al = np.where((al > .02) & (al < .75) & (blur(al, 14) > .8), .9, al); # no slits between its locks
    o = np.dstack([np.clip(rel * 128, 0, 255)] * 3 + [al * 255]).round().clip(0, 255).astype('u1'); Image.fromarray(o, 'RGBA').resize((1024, 1024), Image.BOX).save(os.path.join(OUT, 'Resources', 'World3D', 'People', f'hair{n}.png')); return STYLES[n][0], round(float(mid), 3)

def strands():
    """Eight sheets of single hairs side by side, root below, tip above."""
    r = np.random.default_rng(5); N = 1024; k = 2; W_ = 128; alpha = np.zeros((N, N)); lum = np.full((N, N), 1.0); v = np.arange(N) / (N - 1)
    for s in range(8):
        for i in range(15):
            x0 = W_ * (s + .10 + .80 * r.random()); bend, wave, ph, end = r.normal(0, 16), r.uniform(1, 5), r.random() * 6.3, 1 - .42 * r.random() ** 1.6; x = x0 + bend * v**1.7 + wave * np.sin(v * 5 + ph) * v; x = np.clip(x, W_ * s + 6, W_ * (s + 1) - 7); wide = r.uniform(1.7, 3.1) * np.clip((end - v) / .30, 0, 1) ** .7; b = r.uniform(.50, 1.55)
            for y in range(N):
                if wide[y] <= .1: continue
                a0, a1 = int(x[y] - 4), int(x[y] + 5); xs = np.arange(a0, a1); c = np.clip(wide[y] + .5 - np.abs(xs - x[y]), 0, 1); row = N - 1 - y; on = c > alpha[row, a0:a1] * .7; lum[row, a0:a1][on] = b * (1 - .10 * np.abs(xs - x[y]))[on]; alpha[row, a0:a1] = np.maximum(alpha[row, a0:a1], c)
    o = np.dstack([np.clip(lum * 128, 0, 255)] * 3 + [alpha * 255]).round().clip(0, 255).astype('u1'); Image.fromarray(o, 'RGBA').save(os.path.join(OUT, 'Resources', 'World3D', 'People', f'hair{SHEET}.png'))

def skin():
    """All corners of a face from outside, with bones, on the plain man."""
    keep = []; b = shape(LOOKS[0]); m = frame(b)(b)
    for f in FACES['body']:
        i = [q for q, _ in f]; t = UV[[q for _, q in f]].mean(0)
        if m[i][:, 1].min() > -150 and t[0] > .633 and t[1] > .145: keep += [(i[0], i[1], i[2])] + ([(i[0], i[2], i[3])] if len(i) > 3 else [])
    return np.array(keep), m
def beard(kind):
    tri, m = skin(); r = np.random.default_rng(11 + kind); style = BEARDS[kind]; c = m[tri]; area = np.linalg.norm(np.cross(c[:, 1] - c[:, 0], c[:, 2] - c[:, 0]), axis=1) / 2; mid = c.mean(1); g = where(mid)
    if style == 'goatee': g = g * np.maximum(step(30, 24, np.abs(mid[:, 0])) * step(-60, -80, mid[:, 1]), step(-68, -64, mid[:, 1]) * step(36, 30, np.abs(mid[:, 0])) + step(38, 28, np.abs(mid[:, 0])) * step(-60, -76, mid[:, 1]))
    many = {'short': 760, 'full': 780, 'long': 760, 'goatee': 400}[style]; chance = area * g * (1 + .8 * step(-84, -100, mid[:, 1]) + 3.2 * step(-65, -61, mid[:, 1]) * step(34, 28, np.abs(mid[:, 0]))); pick = r.choice(len(tri), many, p=chance / chance.sum()); u, v = r.random(many), r.random(many); s = u + v > 1; u[s], v[s] = 1 - u[s], 1 - v[s]; bar = np.stack([1 - u - v, u, v], 1); root = (m[tri[pick]] * bar[..., None]).sum(1); x, y = np.abs(root[:, 0]), root[:, 1]; lip = (y > -64) & (x < 34); chin = step(46, 8, x) * step(-74, -100, y); side = step(40, 66, x)
    long_ = {'short': 11 + 7 * chin, 'full': 19 + 34 * chin - 5 * side, 'long': 34 + 112 * chin - 12 * side, 'goatee': 15 + 30 * chin}[style] * r.uniform(.80, 1.18, many); long_ = np.where(lip, {'short': 11, 'full': 17, 'long': 30, 'goatee': 15}[style] * r.uniform(.85, 1.15, many), long_); wide = np.where(lip, 6.5, 9.5) * r.uniform(.8, 1.25, many) * (1.25 if style == 'long' else 1); sheet = r.integers(0, 8, many); turn = r.normal(0, .28, many); lift = r.uniform(.25, .75, many); segs = 5 if style == 'long' else 4 if style in ('full', 'goatee') else 3; n = segs + 1
    uv = np.zeros((many, n, 2, 2)); uv[..., 0] = (sheet[:, None, None] + np.array([.04, .96])) / 8; uv[..., 1] = (np.arange(n) / segs)[None, :, None] * .985 + .008; base = np.arange(many)[:, None, None] * n * 2; quad = np.array([[2 * i, 2 * i + 2, 2 * i + 3, 2 * i, 2 * i + 3, 2 * i + 1] for i in range(segs)]).reshape(1, -1, 3); tris = (base + quad).reshape(-1, 3); looks = {}; bones = None
    solid = None
    for k in range(NM):
        q = shape(LOOKS[k]); f = frame(q); p = f(q); used = np.unique(tri); nn = np.zeros_like(p); fn = np.cross(p[tri[:, 1]] - p[tri[:, 0]], p[tri[:, 2]] - p[tri[:, 0]]); [np.add.at(nn, tri[:, i], fn) for i in range(3)]; nn /= np.maximum(1e-9, np.linalg.norm(nn, axis=1, keepdims=True)); o = (p[tri[pick]] * bar[..., None]).sum(1); no = (nn[tri[pick]] * bar[..., None]).sum(1); no /= np.linalg.norm(no, axis=1, keepdims=True); sx = np.sign(o[:, 0] + .01)
        want = np.stack([np.where(lip, sx * .9, sx * .10 * (1 - chin)) + turn * .5, np.full(many, -1.), np.where(lip, .05, .20 * chin)], 1); d = want - no * (want * no).sum(1, keepdims=True); d /= np.linalg.norm(d, axis=1, keepdims=True); d = d + no * lift[:, None] * np.where(lip, .5, .8)[:, None]; at = o - no * .8; line = [at]; seen = [no]
        for i in range(segs):
            t = (i + 1) / segs; fall = np.array([0, -1., 0]) * (.35 + .5 * t); fall = fall[None] * np.where(lip, .45, 1)[:, None]; e = d + fall * (np.minimum(1.6, long_ / 40))[:, None]; e[:, 0] -= (o[:, 0] * .012 * chin * (1 if style != 'short' else .3)); e /= np.linalg.norm(e, axis=1, keepdims=True); d = e; at = at + d * (long_ / segs)[:, None]
            # not back into the face: away from the nearest place of the skin
            near = used[np.argmin(((at[:, None] - p[used][None]) ** 2).sum(2), 1)]; deep = ((at - p[near]) * nn[near]).sum(1); push = np.maximum(0, (1.2 + 2.2 * t) - deep) * (np.linalg.norm(at - p[near], axis=1) < 26); at = at + nn[near] * push[:, None]; line.append(at); seen.append(no * (1 - .35 * t) + np.array([0, .1, .45]) * .35 * t)
        line, seen = np.stack(line, 1), np.stack(seen, 1); seen /= np.linalg.norm(seen, axis=2, keepdims=True); way = np.gradient(line, axis=1); way /= np.linalg.norm(way, axis=2, keepdims=True); side_ = np.cross(way, seen); side_ /= np.maximum(1e-6, np.linalg.norm(side_, axis=2, keepdims=True)); grow = np.array([.8, 1, 1, .95, .8, .55])[np.round(np.linspace(0, 5, n)).astype(int)]; half = side_ * (wide[:, None] * grow[None] / 2)[..., None]; pos = np.stack([line - half, line + half], 2).reshape(-1, 3); nor = np.stack([seen - side_ * .45, seen + side_ * .45], 2).reshape(-1, 3); nor /= np.linalg.norm(nor, axis=1, keepdims=True); looks[k] = (pos, nor)
        if bones is None:
            w = (B[tri[pick]] * bar[..., None]).sum(1); w5 = np.zeros((many, 5)); w5[:, 0] = w[:, 0]; w5[:, 1] = w[:, 1]; w5[:, 2] = w[:, 2] + w[:, 3]; w5 /= w5.sum(1, keepdims=True); bones = np.repeat(w5[:, None], n * 2, 1).reshape(-1, 5)
            if style == 'long': low = step(-150, -240, pos[:, 1])[:, None] * .5; bones = bones * (1 - low); bones[:, 3:4] += low
    t = np.repeat(np.arange(n) / segs, 2); ao = np.tile(.42 + .58 * t ** .7, many) * np.repeat(r.uniform(.82, 1, many), n * 2); return SHEET + 0, uv.reshape(-1, 2), tris, ao, bones, looks, flow(looks[0][0], looks[0][1], tris, uv.reshape(-1, 2), None)

def pack(layer, uv, tris, ao, w, looks, way):
    o = struct.pack('<3i', layer, len(uv), len(tris)) + (np.clip(uv, 0, 1) * 65535).round().astype('<u2').tobytes() + tris.astype('<u2').tobytes() + (ao * 255).round().clip(0, 255).astype('u1').tobytes() + (w / w.sum(1, keepdims=True) * 255).round().astype('u1').tobytes()
    o += (way * 127 + 128).round().clip(0, 255).astype('u1').tobytes()
    for k in range(len(LOOKS)): o += struct.pack('B', k in looks) + ((looks[k][0] * 50).round().clip(-32767, 32767).astype('<i2').tobytes() + (looks[k][1] * 127).round().astype('i1').tobytes() if k in looks else b'')
    return o
def job(a): return a[0](*a[1:])
def draw(k, parts, yaw, colour, size=430):
    """A look at a head from heads.bin with hair on it."""
    raw = open(os.path.join(OUT, 'StreamingAssets', 'World3D', 'heads.bin'), 'rb').read(); heads, n, t = struct.unpack('<3i', raw[4:16]); q = 16; kind = np.frombuffer(raw, 'u1', n, q); q += n; uv = np.frombuffer(raw, '<u2', n * 2, q).reshape(-1, 2) / 65535.; q += n * 4; tris = np.frombuffer(raw, '<u2', t * 3, q).reshape(-1, 3); q += t * 6 + n; q += k * (24 + n * 16); eye = struct.unpack('<6f', raw[q:q + 24]); q += 24; p = np.frombuffer(raw, '<i2', n * 3, q).reshape(-1, 3) / 100.; q += n * 6; nn = np.frombuffer(raw, 'i1', n * 3, q).reshape(-1, 3) / 127.; q += n * 3; ao = np.frombuffer(raw, 'u1', n, q) / 255.; pics = os.path.join(OUT, 'Resources', 'World3D', 'People'); tex = lambda f: np.asarray(Image.open(os.path.join(pics, f)).convert('RGBA')) / 255.
    c, s = math.cos(yaw), math.sin(yaw); R = np.array([[c, 0, s], [0, 1, 0], [-s, 0, c]]); z = np.full((size, size), -1e9); im = np.zeros((size, size, 3)) + .10; e = size / 420; L = np.array([.5, .55, .67]); H = L + [0, 0, 1]; H /= np.linalg.norm(H)
    skins = tex('skin%d.png' % int(eye[5])); sets = [(p, nn, tris[(kind[tris] == 0).all(1)], uv, ao, skins, 'skin', None), (p, nn, tris[(kind[tris] == 1).all(1)], uv, ao, tex('card0.png'), 'card', None)] + [(a[5][k][0], a[5][k][1], a[2], a[1], a[3], tex('hair%d.png' % a[0]), 'hair', a[6]) for a in parts if k in a[5]]
    for m in (-1, 1):
        c0 = np.array([m * eye[0], eye[1], eye[2]]) @ R.T; GX, GY = np.meshgrid(np.arange(size), np.arange(size)); dx, dy = (GX - size / 2) / e - c0[0], (size * .33 - GY) / e - c0[1]; g = eye[3] ** 2 - dx * dx - dy * dy; ok = g > 0; dz = np.sqrt(np.maximum(g, 0)); fw = R @ [0, 0, 1.]; an = np.arccos(np.clip((dx * fw[0] + dy * fw[1] + dz * fw[2]) / eye[3], -1, 1)); im[ok] = np.where(an < .17, .01, np.where(an < .47, .09, .5))[ok][:, None]; z[ok] = (dz + c0[2])[ok]
    for P_, N_, T_, U_, A_, X_, what, F_ in sets:
        P_ = P_ @ R.T; N_ = N_ @ R.T; X, Y = P_[:, 0] * e + size / 2, size * .33 - P_[:, 1] * e
        for t in T_:
            xs, ys = X[t], Y[t]; d = (xs[1] - xs[0]) * (ys[2] - ys[0]) - (ys[1] - ys[0]) * (xs[2] - xs[0]); x0, x1, y0, y1 = int(max(0, xs.min())), int(min(size - 1, xs.max() + 1)), int(max(0, ys.min())), int(min(size - 1, ys.max() + 1))
            if abs(d) < 1e-9 or x1 < x0 or y1 < y0: continue
            GX, GY = np.meshgrid(np.arange(x0, x1 + 1), np.arange(y0, y1 + 1)); u = ((GX - xs[0]) * (ys[2] - ys[0]) - (GY - ys[0]) * (xs[2] - xs[0])) / d; v = ((xs[1] - xs[0]) * (GY - ys[0]) - (ys[1] - ys[0]) * (GX - xs[0])) / d; w = 1 - u - v; zz = w * P_[t[0], 2] + u * P_[t[1], 2] + v * P_[t[2], 2]; ok = (u >= -1e-3) & (v >= -1e-3) & (w >= -1e-3) & (zz > z[y0:y1 + 1, x0:x1 + 1])
            if not ok.any(): continue
            uu = w[..., None] * U_[t[0]] + u[..., None] * U_[t[1]] + v[..., None] * U_[t[2]]; tx = X_[np.clip(((1 - uu[..., 1]) * X_.shape[0]).astype(int), 0, X_.shape[0] - 1), np.clip((uu[..., 0] * X_.shape[1]).astype(int), 0, X_.shape[1] - 1)]
            if what != 'skin': ok &= tx[..., 3] > .42
            nq = w[..., None] * N_[t[0]] + u[..., None] * N_[t[1]] + v[..., None] * N_[t[2]]; lit = (np.clip(nq @ L, 0, 1) * .85 + .22) * (.25 + .75 * (w * A_[t[0]] + u * A_[t[1]] + v * A_[t[2]])); base = np.array((.55, .33, .23)) * 2 * tx[..., :3] ** 2.2 if what == 'skin' else np.array(colour) * (.4 if what == 'card' else 1) * (tx[..., :1] * 2 if what == 'hair' else 1); cc = np.broadcast_to(base * lit[..., None], ok.shape + (3,))
            if what == 'hair': wy = w[..., None] * F_[t[0]] + u[..., None] * F_[t[1]] + v[..., None] * F_[t[2]]; al = .5 * np.arctan2(wy[..., 1], wy[..., 0]); nq = nq / np.linalg.norm(nq, axis=-1, keepdims=True); ref = np.cross(nq, [0, 1., 0]); ref /= np.linalg.norm(ref, axis=-1, keepdims=True) + 1e-9; T = np.cos(al)[..., None] * ref + np.sin(al)[..., None] * np.cross(nq, ref); sp = (1 - (T @ H) ** 2).clip(0) ** 40; cc = cc + (sp * lit * .35 * (tx[..., 0] * 2))[..., None] * (np.array(colour) + .05)
            win = im[y0:y1 + 1, x0:x1 + 1]; win[ok] = cc[ok]; zb = z[y0:y1 + 1, x0:x1 + 1]; zb[ok] = zz[ok]
    return (np.clip(im, 0, 1) ** (1 / 2.2) * 255).astype('u1')
def main():
    with ProcessPoolExecutor(10) as pool:
        made = [pool.submit(hair, i) for i in range(len(STYLES))]; grown = [pool.submit(beard, i) for i in range(len(BEARDS))]; pics = [pool.submit(picture, i) for i in range(len(STYLES))] + [pool.submit(strands)]; made = [m.result() for m in made]; grown = [m.result() for m in grown]; print([p.result() for p in pics])
        o = struct.pack('<4i', 0x32524148, len(STYLES), len(BEARDS), len(LOOKS))
        for a in made + grown: o += pack(*a); print(STYLES[a[0]][0] if a[0] < SHEET else 'beard', len(a[1]), 'corners', len(a[2]), 'triangles')
        open(os.path.join(OUT, 'StreamingAssets', 'World3D', 'hair.bin'), 'wb').write(o); print(len(o) // 1024, 'KB')
        if PREVIEW:
            brown, grey, dark, red = (.10, .055, .03), (.42, .40, .37), (.022, .016, .014), (.28, .09, .03); jobs = [(0, [made[0], grown[0]], brown), (1, [made[1], grown[1]], red), (2, [made[2], grown[2]], grey), (3, [made[7], grown[3]], dark), (6, [made[3], grown[1]], dark), (9, [made[4]], red), (10, [made[5]], brown), (12, [made[6]], dark)]
            r = [[pool.submit(draw, k, parts, y, c) for k, parts, c in half] for half in (jobs[:4], jobs[4:]) for y in (.15, 1.1)]; Image.fromarray(np.vstack([np.hstack([q.result() for q in row]) for row in r])).save(PREVIEW)
if __name__ == '__main__': main()
