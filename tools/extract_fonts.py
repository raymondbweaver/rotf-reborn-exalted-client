"""Myriad Pro as the AIR client embeds it (DefineFont3), for the client's own text (Scripts/Hud/UiFont.cs):
python -I tools/extract_fonts.py C:/temp/rotf-reborn-port/_local/client.swf client/Assets/StreamingAssets/Fonts
File, little endian: 'RFNT', i32 units per em, i32 ascent, descent, leading, count; per glyph u16 code, i16 advance, u16 contours;
per contour u16 points, then i16 x, y, u8 on. Points are quadratic: an off point (on 0) lies between two on points. y goes down."""
import os, struct, sys

def tags(b, p):
    while p < len(b):
        h = struct.unpack_from('<H', b, p)[0]; p += 2; t = h >> 6; l = h & 63
        if l == 63: l = struct.unpack_from('<I', b, p)[0]; p += 4
        yield t, b[p:p + l]; p += l
        if t == 0: return

class Bits:
    def __init__(s, b): s.b = b; s.p = 0
    def u(s, n):
        v = 0
        for _ in range(n): v = v << 1 | s.b[s.p >> 3] >> (7 - (s.p & 7)) & 1; s.p += 1
        return v
    def s_(s, n): v = s.u(n); return v - (1 << n) if n and v >> (n - 1) else v

def shape(b):
    r = Bits(b); fb, lb = r.u(4), r.u(4); x = y = 0; out = []; cur = None
    while True:
        if r.u(1) == 0:
            f = r.u(5)
            if f == 0: break
            if f & 1:
                n = r.u(5); x, y = r.s_(n), r.s_(n); cur = [(x, y, 1)]; out.append(cur)
            if f & 2: r.u(fb)
            if f & 4: r.u(fb)
            if f & 8: r.u(lb)
            assert not f & 16
        elif r.u(1):  # straight
            n = r.u(4) + 2
            if r.u(1): x += r.s_(n); y += r.s_(n)
            elif r.u(1): y += r.s_(n)
            else: x += r.s_(n)
            cur.append((x, y, 1))
        else:
            n = r.u(4) + 2; x += r.s_(n); y += r.s_(n); cur.append((x, y, 0)); x += r.s_(n); y += r.s_(n); cur.append((x, y, 1))
    return [c for c in out if len(c) > 2]

def font(x):
    flags, nl = x[2], x[4]; p = 5 + nl; n = struct.unpack_from('<H', x, p)[0]; p += 2; at = p; w = 4 if flags & 8 else 2; f = '<%d%s' % (n + 1, 'I' if w == 4 else 'H')
    off = struct.unpack_from(f, x, p); assert flags & 0x80 and flags & 4
    q = at + off[n]; codes = struct.unpack_from('<%dH' % n, x, q); q += 2 * n
    asc, desc, lead = struct.unpack_from('<HHh', x, q); q += 6; adv = struct.unpack_from('<%dh' % n, x, q)
    return dict(bold=flags & 1, asc=asc, desc=desc, lead=lead, glyphs=[(codes[i], adv[i], shape(x[at + off[i]:at + off[i + 1]])) for i in range(n)])

if __name__ == '__main__':
    b = open(sys.argv[1], 'rb').read(); names = {}; fonts = {}
    for t, x in tags(b, 8 + (5 + 4 * (b[8] >> 3) + 7) // 8 + 4):
        if t == 75: fonts[struct.unpack_from('<H', x)[0]] = x
        if t == 76:
            q = 2
            for _ in range(struct.unpack_from('<H', x)[0]):
                i = struct.unpack_from('<H', x, q)[0]; e = x.index(b'\0', q + 2); names[x[q + 2:e].decode()] = i; q = e + 1
    os.makedirs(sys.argv[2], exist_ok=True)
    for i, x in sorted(fonts.items()): g = font(x); print(i, 'bold' if g['bold'] else 'regular', len(g['glyphs']), g['asc'], g['desc'], g['lead'], [k for k, v in names.items() if v == i])
    # five fonts share the name. The video's baselines and line distances fit these two metrics (ascent 0.952 em regular, 0.75 bold), and Flash's
    # text fields leave the font's own leading out, so 0 is written for it. The big bold set lends the glyphs the small one lacks
    for cls, more, out in (('com.company.ui.fonts.MyriadPro', 'com.company.ui.fonts.MyriadPro', 'MyriadPro.bin'),
                           ('kabam.rotmg.text.model.FontModel_MyriadPro_Bold', 'com.company.ui.fonts.MyriadProBold', 'MyriadProBold.bin')):
        g = font(fonts[names[cls]]); have = {c for c, _, _ in g['glyphs']}; g['glyphs'] += [z for z in font(fonts[names[more]])['glyphs'] if z[0] not in have]; o = [b'RFNT', struct.pack('<5i', 20480, g['asc'], g['desc'], 0, len(g['glyphs']))]
        for code, adv, cs in g['glyphs']:
            o.append(struct.pack('<HhH', code, adv, len(cs)))
            for c in cs:
                o.append(struct.pack('<H', len(c))); o += [struct.pack('<hhB', *p) for p in c]
        open(os.path.join(sys.argv[2], out), 'wb').write(b''.join(o))
