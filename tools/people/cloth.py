"""Wrinkles of cloth for the figures' shader: a thin sheet, pressed together, buckles (Foeppl and von Karman's equations, solved with Fourier transforms, so the picture repeats).
  python cloth.py <client/Assets folder> [preview.png]
Resources/World3D/People/cloth.png: the slope of folds that hang (red across, green up) and of a crumple (blue, alpha); clothdeep.png: how deep each place lies, red and green (128 is the middle everywhere). Needs numpy and Pillow."""
import sys, os
import numpy as np
from PIL import Image, ImageFilter
N = 256
def sheet(ex, ey, seed, bend, steps, hold):
    r = np.random.default_rng(seed); k = np.fft.fftfreq(N, 1 / N); kx, ky = np.meshgrid(k, k); k2 = kx**2 + ky**2; k4 = k2**2; k4i = np.where(k4 > 0, 1 / np.maximum(k4, 1e-9), 0); cut = (np.abs(kx) < N / 3) & (np.abs(ky) < N / 3)
    h = np.fft.fft2(r.normal(size=(N, N))) * np.exp(-k2 / 24**2) ; h *= .002 / np.abs(np.fft.ifft2(h).real).max(); F, G = np.fft.fft2, lambda q: np.fft.ifft2(q).real; Y = 1.0; dt = .08
    def second(a): return G(-kx * kx * a), G(-ky * ky * a), G(-kx * ky * a)
    for i in range(steps):
        xx, yy, xy = second(h); chi = -Y * k4i * F(xx * yy - xy * xy); hx, hy = G(1j * kx * h), G(1j * ky * h); sx, sy = -Y * (ex - (hx * hx).mean() / 2), -Y * (ey - (hy * hy).mean() / 2); cx, cy, cxy = second(chi); force = xx * (cy + sx) + yy * (cx + sy) - 2 * xy * cxy
        f = cut * F(force); L = bend * k4 + hold; top = np.abs(G(f - L * h)).max(); d = min(dt, .003 / (1e-9 + top)); h = (h + d * f) / (1 + d * L); h[0, 0] = 0
        if i % 100 == 99 and not np.abs(G(h)).max() < 10: raise SystemExit('blew up')
    return G(h)
def even(h): h = h - h.mean(); return h / np.percentile(np.abs(h), 99.3)
def job(a): return even(sheet(*a))
def main():
    from concurrent.futures import ProcessPoolExecutor
    with ProcessPoolExecutor(2) as pool: hang, crumple = pool.map(job, [(.075, .012, 3, 6e-5, 1000, .02), (.045, .045, 8, 2.2e-5, 1000, .02)])
    def wide(h, s): f = np.fft.fft2(h); k = np.fft.fftfreq(N); return np.fft.ifft2(f * np.exp(-2 * np.pi**2 * s * s * (k[None]**2 + k[:, None]**2))).real
    deep = [np.clip((h - wide(h, 14)) * .75 + .15 * h, -1, 1) for h in (hang, crumple)]
    def finer(h, n=512): f = np.fft.fftshift(np.fft.fft2(h)); o = np.zeros((n, n), complex); a = (n - N) // 2; o[a:a + N, a:a + N] = f; return np.fft.ifft2(np.fft.ifftshift(o)).real * (n / N) ** 2
    def slope(h): f = np.fft.fft2(h); k = np.fft.fftfreq(len(h), 1 / len(h)) * 2 * np.pi; return np.fft.ifft2(f * 1j * k[None]).real, -np.fft.ifft2(f * 1j * k[:, None]).real # over one picture's width; up is up
    folder = os.path.join(sys.argv[1], 'Resources', 'World3D', 'People'); parts = []
    for h in (hang, crumple): parts += [np.clip(q / 100, -1, 1) for q in slope(finer(h))]
    print('steepest', [round(float(np.abs(q).max() * 100)) for q in parts]); Image.fromarray(np.dstack([q * 127 + 128 for q in parts]).round().astype('u1'), 'RGBA').save(os.path.join(folder, 'cloth.png')); zero = np.zeros((512, 512)); Image.fromarray(np.dstack([np.clip(finer(q), -1, 1) * 127 + 128 for q in deep] + [zero]).round().astype('u1'), 'RGB').save(os.path.join(folder, 'clothdeep.png'))
    if len(sys.argv) > 2:
        def lit(h, d, a): gy, gx = np.gradient(np.tile(h, (2, 2))); n = np.dstack([-gx * a, gy * a, np.ones_like(gx)]); n /= np.linalg.norm(n, axis=2, keepdims=True); return np.clip(n @ [.5, .45, .74], 0, 1) * (.75 + .25 * np.tile(d, (2, 2)))
        Image.fromarray((np.hstack([lit(hang, deep[0], 5), lit(crumple, deep[1], 5)]) * 235).astype('u1')).save(sys.argv[2])
if __name__ == '__main__': main()
