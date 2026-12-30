# Makes the landscapes on the horizon of Exalted's first person view: three heightfields worn down by water, seen once all round from their middle.
# python -I tools/horizon.py alps|hills|mesas out.png [preview.png]
# Picture: across the way we look (0 to 360 degrees), up the height (tangent 0 to 0.5). R light of the sun with shadows, G snow, B how far, A land or sky.
import sys, numpy as np
from PIL import Image

kind, out = sys.argv[1], sys.argv[2]
N, SIZE = 1024, 48.0                      # cells, and how wide the land is
rng = np.random.default_rng({'alps': 11, 'hills': 5, 'mesas': 23}[kind])
W, H, TOP = 8192, 768, 0.5
SUN = np.array([-0.966, -0.259])          # Scene3D's sun, seen on the map (x, z)

def octave(n, f, seed):
    """Smooth noise that repeats, f waves across."""
    r = np.random.default_rng(seed); a = r.random((f, f)) * 2 * np.pi; g = np.stack([np.cos(a), np.sin(a)], -1)
    t = np.arange(n) * f / n; i = t.astype(int); q = t - i; u = q * q * q * (q * (q * 6 - 15) + 10)
    def dot(oy, ox): return g[(i[:, None] + oy) % f, (i[None, :] + ox) % f, 0] * (q[None, :] - ox) + g[(i[:, None] + oy) % f, (i[None, :] + ox) % f, 1] * (q[:, None] - oy)
    a, b, c, d = dot(0, 0), dot(0, 1), dot(1, 0), dot(1, 1); x, y = u[None, :], u[:, None]; return ((a + (b - a) * x) * (1 - y) + (c + (d - c) * x) * y) * 1.5

def fbm(n, f, octaves, seed, ridged=False, gain=0.5):
    h, amp, w = np.zeros((n, n)), 1.0, np.ones((n, n))
    for k in range(octaves):
        if f * 2 ** k > n // 2: break
        o = octave(n, f * 2 ** k, seed + k)
        if ridged: o = (1 - np.abs(o) * 1.6); o = np.clip(o, 0, 1) ** 2 * w; w = np.clip(o * 1.8, 0, 1)
        h += o * amp; amp *= gain
    return h

def wear(h, rounds, rain=0.012, bite=0.05, slope_min=0.01):
    """Water runs down the grid, takes earth along where it is fast and drops it where it slows."""
    water = np.zeros_like(h); mud = np.zeros_like(h); ways = [(0, 1), (0, -1), (1, 0), (-1, 0), (1, 1), (1, -1), (-1, 1), (-1, -1)]
    for r in range(rounds):
        water += rain * (0.6 + 0.8 * rng.random(h.shape)); level = h + water; drops = [np.maximum(0, level - np.roll(level, w, (0, 1))) / (1.414 if w[0] and w[1] else 1) for w in ways]; total = sum(drops) + 1e-9
        flow = np.minimum(water, total * 0.5); speed = flow * np.minimum(total, 0.4); room = 8 * speed * bite; d = np.where(room > mud, (room - mud) * 0.35, (room - mud) * 0.25); d = np.minimum(d, total * 0.12); h = h - d; mud = mud + d
        share = flow / np.maximum(water, 1e-9); gone_w, gone_m = np.zeros_like(h), np.zeros_like(h)
        for w, q in zip(ways, drops): p = q / total; gone_w += np.roll(flow * p, (-w[0], -w[1]), (0, 1)); gone_m += np.roll(mud * share * p, (-w[0], -w[1]), (0, 1))
        water = (water - flow + gone_w) * 0.93; mud = mud * (1 - share) + gone_m
        if r % 6 == 0:  # loose stones slide where it is too steep
            for w in ways[:4]: s = h - np.roll(h, w, (0, 1)); m = np.clip(s - TALUS, 0, None) * 0.22; h = h - m + np.roll(m, (-w[0], -w[1]), (0, 1))
    return h + mud

def warp(a, far, f):
    """Pushes a picture about, so that nobody sees the grid it was made on."""
    n = a.shape[0]; i, j = np.mgrid[0:n, 0:n]; return sample(a, i + fbm(n, f, 5, 700) * far, j + fbm(n, f, 5, 800) * far)

def sample(a, u, v):
    n = a.shape[0]; i, j = np.floor(u).astype(int), np.floor(v).astype(int); fu, fv = (u - i).astype(np.float32), (v - j).astype(np.float32); i %= n; j %= n; i1, j1 = (i + 1) % n, (j + 1) % n
    return (a[i, j] * (1 - fv) + a[i, j1] * fv) * (1 - fu) + (a[i1, j] * (1 - fv) + a[i1, j1] * fv) * fu

y, x = np.mgrid[0:N, 0:N]; X, Y = (x / N - 0.5) * SIZE, (y / N - 0.5) * SIZE; R = np.hypot(X, Y)
if kind == 'alps':
    TALUS = 0.075; base = warp(fbm(N, 4, 9, 100, True, 0.50), 26, 3); base = base ** 1.25; ring = np.clip((R - 5.5) / 9, 0, 1); ring = ring * ring * (3 - 2 * ring); big = 0.55 + 0.45 * fbm(N, 3, 2, 300)
    h = base * 3.3 * big * ring + fbm(N, 8, 5, 200) * 0.22 * np.clip((R - 2.5) / 5, 0, 1); h = wear(h, 170)
elif kind == 'hills':
    TALUS = 0.03; ring = np.clip((R - 3.5) / 12, 0, 1); h = (fbm(N, 6, 6, 100, False, 0.45) + 0.55) * 1.25 * ring + fbm(N, 4, 9, 400, True, 0.5) * 1.5 * np.clip((R - 13) / 8, 0, 1) ** 1.5; h = wear(h, 90, bite=0.03)
else:
    TALUS = 0.2; ring = np.clip((R - 4.5) / 8, 0, 1); f = fbm(N, 6, 6, 100, False, 0.5) + 0.25; step = np.clip((f - 0.05) * 7, 0, 1) * 0.75 + np.clip((f - 0.42) * 9, 0, 1) * 0.55; h = (step + f * 0.30) * 1.45 * ring + np.maximum(0, fbm(N, 7, 3, 500) + 0.2) * 0.30 * np.clip((R - 2.5) / 3, 0, 1); h = wear(h, 80, bite=0.05)
f = np.fft.rfft2(h); fy, fx = np.fft.fftfreq(N)[:, None], np.fft.rfftfreq(N)[None, :]; h = np.fft.irfft2(f * np.exp(-2 * (np.pi * 1.5) ** 2 * (fx * fx + fy * fy)), (N, N)); print('worn', h.min(), h.max())  # the grid of the water smoothed away

M = 4096; q = (np.arange(M) + 0.5) * N / M - 0.5  # finer, with small ridges of its own
h = sample(h.astype(np.float32), q[:, None].repeat(M, 1), q[None, :].repeat(M, 0)); r2 = np.hypot((np.arange(M) / M - 0.5)[:, None] * SIZE, (np.arange(M) / M - 0.5)[None, :] * SIZE)
fine = warp((fbm(M, 20, 7, 900, True, 0.58) * 0.55 + fbm(M, 31, 6, 950, False, 0.6)).astype(np.float32), 110, 9); h += (fine - fine.mean()) * {'alps': 0.10, 'hills': 0.022, 'mesas': 0.030}[kind] * np.clip((r2 - 4) / 5, 0, 1) * np.clip(0.25 + h * 0.9, 0, 1.4)
cell = SIZE / M; gy, gx = np.gradient(h, cell); steep = np.hypot(gx, gy); inv = 1 / np.sqrt(1 + steep * steep)
low = {'alps': 0.42, 'hills': 0.50, 'mesas': 0.55}[kind]; nl = np.clip((-gx * SUN[0] - gy * SUN[1]) * np.cos(low) + np.sin(low), 0, None) * inv
shade = np.zeros_like(h) - 9  # the sun's shadow: walk away from every cell toward the sun
for k in range(1, 150): d = k * (1 + k * 0.02); shade = np.maximum(shade, np.roll(h, (-int(round(SUN[1] * d)), -int(round(SUN[0] * d))), (0, 1)) - d * cell * np.tan(low) - h)
light = nl * np.clip(1 - shade / 0.05, 0, 1)
def soften(a, s): f = np.fft.rfft2(a); fy, fx = np.fft.fftfreq(M)[:, None], np.fft.rfftfreq(M)[None, :]; return np.fft.irfft2(f * np.exp(-2 * (np.pi * s) ** 2 * (fx * fx + fy * fy)), (M, M)).astype(np.float32)
hollow = np.clip(0.5 + (h - soften(h, 14)) * 3.5, 0.15, 1); light = light * 0.86 + 0.14 * hollow * inv
if kind == 'alps': snow = np.clip((1.45 - steep) * 1.7, 0, 1) * np.clip((h - 0.35) * 1.3 + (fine - fine.mean()) * 0.5, 0, 1)
elif kind == 'hills': snow = np.clip((0.9 - steep) * 1.6, 0, 1) * np.clip((h - 1.6) * 1.2, 0, 1)
else: snow = 0.5 + 0.5 * np.sin((h + (fine - fine.mean()) * 0.12) * 34)  # here: the bands of its rock

# all round from the middle: what every column of the picture meets first
eye = 0.10 + float(h[M // 2 - 8:M // 2 + 8, M // 2 - 8:M // 2 + 8].mean()); t = np.concatenate([np.linspace(1.2, 9, 700), np.linspace(9.01, SIZE * 0.495, 1100)]); az = (np.arange(W) + 0.5) / W * 2 * np.pi; pic = np.zeros((H, W, 4), np.float32); v = (np.arange(H) + 0.5) / H * TOP
trees = np.random.default_rng(77)
for c0 in range(0, W, 512):
    a = az[c0:c0 + 512]; u = (np.sin(a)[:, None] * t[None, :] / SIZE + 0.5) * M - 0.5; w = (np.cos(a)[:, None] * t[None, :] / SIZE + 0.5) * M - 0.5; hh = sample(h, u, w); tan = np.maximum.accumulate((hh - eye) / t[None, :], 1); L, S = sample(light.astype(np.float32), u, w), sample(snow.astype(np.float32), u, w)
    for k in range(len(a)):
        i = np.searchsorted(tan[k], v); hit = i < len(t); i = np.minimum(i, len(t) - 1); pic[:, c0 + k, 0] = L[k, i]; pic[:, c0 + k, 1] = S[k, i]; pic[:, c0 + k, 2] = np.clip((t[i] - 1.2) / (SIZE * 0.495 - 1.2), 0, 1); pic[:, c0 + k, 3] = hit
# softer edge against the sky
pic[..., 3] = (np.roll(pic[..., 3], 1, 1) + pic[..., 3] * 2 + np.roll(pic[..., 3], -1, 1)) / 4
img = (np.clip(pic, 0, 1) * 255 + 0.5).astype(np.uint8)[::-1]; Image.fromarray(img, 'RGBA').save(out)
if len(sys.argv) > 3:
    p = pic[::-1]; hazy = np.array([.55, .60, .68]); rock = np.array({'alps': [.17, .165, .18], 'hills': [.10, .15, .07], 'mesas': [.42, .24, .13]}[kind]); s = p[..., 1:2]
    body = rock * (1 - s) + 0.75 * s if kind != 'mesas' else rock * (0.75 + 0.5 * s); body = body * (p[..., 0:1] * np.array([2.2, 1.6, 1.05]) + np.array([.26, .36, .56]) * .8); air = 1 - np.exp(-p[..., 2:3] ** 1.5 * 1.3); c = body * (1 - air) + hazy * air; c = np.where(p[..., 3:4] > .5, c, np.array([.30, .42, .62])); c = np.clip(c * 1.0, 0, None); c = c * (2.51 * c + .03) / (c * (2.43 * c + .59) + .14); Image.fromarray((np.clip(c, 0, 1) ** (1 / 2.2) * 255).astype(np.uint8)).resize((4096, 384)).crop((0, 0, 2048, 384)).save(sys.argv[3])
print('done')
