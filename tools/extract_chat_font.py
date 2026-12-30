"""MyriadProBoldCFF, the font of the AIR client's chat lines (ElementFormats; narrower than the MyriadProBold of its other texts, and kerned):
python -I tools/extract_chat_font.py C:/temp/rotf-reborn-port/_local/client.swf client/Assets/StreamingAssets/Fonts/MyriadProBoldCFF.bin
The file is that of extract_fonts.py, then 'KERN', i32 count, and per pair u16 left, u16 right, i16 advance change."""
import struct, sys
U16 = lambda b, o: struct.unpack_from('>H', b, o)[0]
S16 = lambda b, o: struct.unpack_from('>h', b, o)[0]
SCALE = 10  # font units are 1000 per em; the outlines keep a tenth of one

def swf_font(path, name):
    d = open(path, 'rb').read(); o = 8 + (5 + (d[8] >> 3) * 4 + 7) // 8 + 4
    while o < len(d):
        h = struct.unpack_from('<H', d, o)[0]; o += 2; t = h >> 6; l = h & 63
        if l == 63: l = struct.unpack_from('<I', d, o)[0]; o += 4
        if t == 91:  # DefineFont4: id, flags, name, an OpenType font
            e = d.index(b'\0', o + 3)
            if d[o + 3:e] == name: return d[e + 1:o + l]
        o += l
    raise SystemExit('font not found')

def tables(f): return {f[12 + 16 * i:16 + 16 * i].decode(): f[(p := struct.unpack_from('>II', f, 20 + 16 * i))[0]:p[0] + p[1]] for i in range(U16(f, 4))}

def cmap(b):
    r = {}; o = struct.unpack_from('>I', b, 8)[0]; n = U16(b, o + 6) // 2
    assert U16(b, o) == 4
    for k in range(n):
        end, start, delta, at = U16(b, o + 14 + 2 * k), U16(b, o + 16 + 2 * n + 2 * k), U16(b, o + 16 + 4 * n + 2 * k), o + 16 + 6 * n + 2 * k
        for c in range(start, end + 1):
            if c == 0xffff: continue
            g = c if U16(b, at) == 0 else U16(b, at + U16(b, at) + 2 * (c - start))
            if g: r[c] = g + delta & 0xffff
    return r

# ---- CFF
def index(b, o):
    n = U16(b, o)
    if n == 0: return [], o + 2
    s = b[o + 2]; off = [int.from_bytes(b[o + 3 + i * s:o + 3 + i * s + s], 'big') for i in range(n + 1)]; base = o + 2 + (n + 1) * s
    return [b[base + off[i]:base + off[i + 1]] for i in range(n)], base + off[n]

def dictionary(b):
    r = {}; st = []; i = 0
    while i < len(b):
        v = b[i]; i += 1
        if v <= 21:
            if v == 12: v = 1200 + b[i]; i += 1
            r[v] = st; st = []
        elif v == 28: st.append(S16(b, i)); i += 2
        elif v == 29: st.append(struct.unpack_from('>i', b, i)[0]); i += 4
        elif v == 30:
            while b[i] & 15 != 15: i += 1
            i += 1; st.append(0)
        elif v < 247: st.append(v - 139)
        elif v < 251: st.append((v - 247) * 256 + b[i] + 108); i += 1
        else: st.append(-(v - 251) * 256 - b[i] - 108); i += 1
    return r

def outline(code, gsubrs, subrs):
    """A Type 2 charstring as contours of ('L', x, y) and ('C', six numbers)."""
    out = []; st = []; pos = [0, 0]; hints = [0]; bias = lambda s: 107 if len(s) < 1240 else 1131 if len(s) < 33900 else 32768
    def move(dx, dy): pos[0] += dx; pos[1] += dy; out.append([('L', *pos)])
    def line(dx, dy): pos[0] += dx; pos[1] += dy; out[-1].append(('L', *pos))
    def curve(a, b, c, d, e, f):
        x1, y1 = pos[0] + a, pos[1] + b; x2, y2 = x1 + c, y1 + d; pos[0], pos[1] = x2 + e, y2 + f; out[-1].append(('C', x1, y1, x2, y2, *pos))
    def run(b):
        i = 0
        while i < len(b):
            v = b[i]; i += 1
            if v == 28: st.append(S16(b, i)); i += 2
            elif v == 255: st.append(struct.unpack_from('>i', b, i)[0] / 65536); i += 4
            elif v >= 251: st.append(-(v - 251) * 256 - b[i] - 108); i += 1
            elif v >= 247: st.append((v - 247) * 256 + b[i] + 108); i += 1
            elif v >= 32: st.append(v - 139)
            elif v in (1, 3, 18, 23): hints[0] += len(st) // 2; st.clear()
            elif v in (19, 20): hints[0] += len(st) // 2; st.clear(); i += (hints[0] + 7) // 8
            elif v == 10:
                if run(subrs[int(st.pop()) + bias(subrs)]): return True
            elif v == 29:
                if run(gsubrs[int(st.pop()) + bias(gsubrs)]): return True
            elif v == 11: return False
            elif v == 14: return True
            else:
                a = st[:]; st.clear()
                if v == 21: move(*a[-2:])
                elif v == 22: move(a[-1], 0)
                elif v == 4: move(0, a[-1])
                elif v == 5:
                    for k in range(0, len(a), 2): line(a[k], a[k + 1])
                elif v in (6, 7):
                    for k, d in enumerate(a): line(d, 0) if (v == 6) == (k % 2 == 0) else line(0, d)
                elif v in (8, 24):
                    n = len(a) - len(a) % 6
                    for k in range(0, n, 6): curve(*a[k:k + 6])
                    if v == 24: line(*a[n:n + 2])
                elif v == 25:
                    n = len(a) - 6
                    for k in range(0, n, 2): line(a[k], a[k + 1])
                    curve(*a[n:])
                elif v == 26:  # vvcurveto
                    x = a.pop(0) if len(a) % 4 else 0
                    for k in range(0, len(a), 4): curve(x, a[k], a[k + 1], a[k + 2], 0, a[k + 3]); x = 0
                elif v == 27:  # hhcurveto
                    y = a.pop(0) if len(a) % 4 else 0
                    for k in range(0, len(a), 4): curve(a[k], y, a[k + 1], a[k + 2], a[k + 3], 0); y = 0
                elif v in (30, 31):  # vhcurveto, hvcurveto
                    flat = v == 31; last = a.pop() if len(a) % 4 else 0
                    for k in range(0, len(a), 4):
                        z = last if k + 4 == len(a) else 0
                        curve(a[k], 0, a[k + 1], a[k + 2], z, a[k + 3]) if flat else curve(0, a[k], a[k + 1], a[k + 2], a[k + 3], z)
                        flat = not flat
                elif v == 12:
                    op = b[i]; i += 1
                    if op == 34: curve(a[0], 0, a[1], a[2], a[3], 0); curve(a[4], 0, a[5], -a[2], a[6], 0)
                    elif op == 35: curve(*a[:6]); curve(*a[6:12])
                    elif op == 36: curve(*a[:4], a[4], 0); curve(a[5], 0, a[6], a[7], a[8], -(a[1] + a[3] + a[7]))
                    elif op == 37:
                        dx, dy = sum(a[:10:2]), sum(a[1:10:2]); curve(*a[:6]); curve(*a[6:10], *((a[10], -dy) if abs(dx) > abs(dy) else (-dx, a[10])))
                    else: raise ValueError('escape %d' % op)
                else: raise ValueError('operator %d' % v)
        return False
    run(code); return out

def quadratic(contour):
    """Cubic curves as pairs of quadratic ones: points (x, y, on)."""
    pts = []; q = lambda x, y, on: pts.append((round(x * SCALE), round(-y * SCALE), on)); x = y = 0
    for s in contour:
        if s[0] == 'L': x, y = s[1:]; q(x, y, 1); continue
        p = [(x, y), s[1:3], s[3:5], s[5:7]]; n = 3
        for k in range(n):
            a, b = k / n, (k + 1) / n
            def at(t): return [((1 - t) ** 3 * p[0][i] + 3 * (1 - t) ** 2 * t * p[1][i] + 3 * (1 - t) * t * t * p[2][i] + t ** 3 * p[3][i]) for i in (0, 1)]
            def slope(t): return [3 * ((1 - t) ** 2 * (p[1][i] - p[0][i]) + 2 * (1 - t) * t * (p[2][i] - p[1][i]) + t * t * (p[3][i] - p[2][i])) for i in (0, 1)]
            A, B, da, db = at(a), at(b), slope(a), slope(b); h = (b - a) / 4  # the mean of the two ends' controls
            q(*[(A[i] + B[i]) / 2 + h * (da[i] - db[i]) for i in (0, 1)], 0); q(*B, 1)
        x, y = p[3]
    return pts

# ---- kerning
def coverage(b, o):
    n = U16(b, o + 2)
    if U16(b, o) == 1: return [U16(b, o + 4 + 2 * i) for i in range(n)]
    return [g for i in range(n) for g in range(U16(b, o + 4 + 6 * i), U16(b, o + 6 + 6 * i) + 1)]

def classes(b, o):
    r = {}
    if U16(b, o) == 1:
        for i in range(U16(b, o + 4)): r[U16(b, o + 2) + i] = U16(b, o + 6 + 2 * i)
    else:
        for i in range(U16(b, o + 2)):
            for g in range(U16(b, o + 4 + 6 * i), U16(b, o + 6 + 6 * i) + 1): r[g] = U16(b, o + 8 + 6 * i)
    return r

def kerning(b, glyphs):
    features, lookups = U16(b, 6), U16(b, 8); use = set()
    for i in range(U16(b, features)):
        if b[features + 2 + 6 * i:features + 6 + 6 * i] == b'kern':
            f = features + U16(b, features + 6 + 6 * i); use |= {U16(b, f + 4 + 2 * k) for k in range(U16(b, f + 2))}
    r = {}
    for l in sorted(use):
        o = lookups + U16(b, lookups + 2 + 2 * l); done = set()
        for k in range(U16(b, o + 4)):
            s = o + U16(b, o + 6 + 2 * k); kind = U16(b, o)
            if kind == 9: kind = U16(b, s + 2); s += struct.unpack_from('>I', b, s + 4)[0]
            if kind != 2: continue
            f1, f2 = U16(b, s + 4), U16(b, s + 6); size = 2 * (bin(f1).count('1') + bin(f2).count('1')); adv = 2 * bin(f1 & 3).count('1'); assert f1 & 4
            first = [g for g in coverage(b, s + U16(b, s + 2))]
            if U16(b, s) == 1:
                for i, g in enumerate(first):
                    if g not in glyphs: continue
                    p = s + U16(b, s + 10 + 2 * i)
                    for j in range(U16(b, p)):
                        e = p + 2 + j * (2 + size); pair = (g, U16(b, e))
                        if pair[1] in glyphs and pair not in done: done.add(pair); r[pair] = r.get(pair, 0) + S16(b, e + 2 + adv)
            else:
                c1, c2, n2 = classes(b, s + U16(b, s + 8)), classes(b, s + U16(b, s + 10)), U16(b, s + 14)
                for g in first:
                    if g not in glyphs: continue
                    for h in glyphs:
                        if (g, h) in done: continue
                        done.add((g, h)); v = S16(b, s + 16 + (c1.get(g, 0) * n2 + c2.get(h, 0)) * size + adv)
                        if v: r[g, h] = r.get((g, h), 0) + v
    return r

if __name__ == '__main__':
    T = tables(swf_font(sys.argv[1], b'MyriadProBoldCFF')); cff = T['CFF ']; assert U16(T['head'], 18) == 1000
    _, o = index(cff, cff[2]); tops, o = index(cff, o); _, o = index(cff, o); gsubrs, _ = index(cff, o); top = dictionary(tops[0]); assert 1230 not in top  # not a CID font
    codes, _ = index(cff, top[17][0]); size, at = top[18]; private = dictionary(cff[at:at + size]); subrs = index(cff, at + private[19][0])[0] if 19 in private else []
    chars = cmap(T['cmap']); metrics = U16(T['hhea'], 34); asc, desc, gap = struct.unpack_from('>hhh', T['hhea'], 4)
    advance = lambda g: U16(T['hmtx'], 4 * min(g, metrics - 1))
    out = [b'RFNT', struct.pack('<5i', 1000 * SCALE, asc * SCALE, -desc * SCALE, gap * SCALE, len(chars))]
    for c, g in sorted(chars.items()):
        cs = [q for q in map(quadratic, outline(codes[g], gsubrs, subrs)) if len(q) > 2]; out.append(struct.pack('<HhH', c, advance(g) * SCALE, len(cs)))
        for q in cs: out.append(struct.pack('<H', len(q))); out += [struct.pack('<hhB', *p) for p in q]
    latin = {g: [c for c in range(32, 0x180) if chars.get(c) == g] for g in {chars[c] for c in range(32, 0x180) if c in chars}}
    pairs = [(a, b, v * SCALE) for (g, h), v in kerning(T['GPOS'], latin).items() if v for a in latin[g] for b in latin[h]]
    out += [b'KERN', struct.pack('<i', len(pairs))] + [struct.pack('<HHh', *p) for p in sorted(pairs)]
    open(sys.argv[2], 'wb').write(b''.join(out)); print(len(chars), 'glyphs', len(pairs), 'pairs')
    k = {(a, b): v for a, b, v in pairs}; s = 'Welcome to Revenge of the Fallen.'
    print('width at 14:', sum(advance(chars[ord(c)]) for c in s) * .014, 'kerned', (sum(advance(chars[ord(c)]) for c in s) + sum(k.get((ord(a), ord(b)), 0) for a, b in zip(s, s[1:])) / SCALE) * .014)
