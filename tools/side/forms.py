"""Pictures of every enemy whose texture changes, form by form: python forms.py <forms.tsv of Figures.Tests forms> <plans.tsv> <out folder>"""
import sys, collections, os
from PIL import Image, ImageDraw
rows = [l.rstrip('\n').split('\t') for l in open(sys.argv[1], encoding='utf8')]; plan = dict(l.rstrip('\n').split('\t')[:2] for l in open(sys.argv[2], encoding='utf8') if '\t' in l); out = sys.argv[3]; os.makedirs(out, exist_ok=True)
by = collections.OrderedDict(); [by.setdefault(r[0], []).append(r) for r in rows]
def pic(r, k):
    w, h = map(int, r[8].split('x')); im = Image.new('RGBA', (w, h)); s = r[9]; im.putdata([(0, 0, 0, 0) if s[i] == '.' else (int(s[i:i + 2], 16), int(s[i + 2:i + 4], 16), int(s[i + 4:i + 6], 16), 255) for i in range(0, len(s), 6)]); return im.resize((w * k, h * k), Image.NEAREST)
text = ['# Enemies with more than one form', '', 'id | HP | kind | forms (the picture each begins with) and the pictures that are steps of it | pictures where it is gone', '']; many = []
for name, rs in by.items():
    forms = collections.OrderedDict(); gone = []
    for r in rs:
        if r[3] == '-1': gone.append(r[2])
        else: forms.setdefault(int(r[3]), []).append(r)
    if len(forms) > 1: many.append((name, rs[0][1], forms)); text.append(f"{name} | {rs[0][1]} | {plan.get(name, '?')} | " + '; '.join(f"form {k}: {', '.join(r[2] for r in v)}" for k, v in forms.items()) + ' | ' + ', '.join(gone))
open(os.path.join(out, 'FORMS.md'), 'w', encoding='utf8').write('\n'.join(text) + '\n'); K = 96; cols = 12; page = []
def save(n, items):
    im = Image.new('RGB', (cols * K + 220, sum(e[2] for e in items) + 4), (44, 46, 54)); d = ImageDraw.Draw(im); y = 2
    for name, forms, high in items:
        d.text((4, y + 6), f"{name}\n{plan.get(name, '?')}", fill=(255, 226, 150)); 
        for i, (k, v) in enumerate(forms.items()):
            a, b = i % cols, i // cols; s = pic(v[0], max(1, 80 // max(map(int, v[0][8].split('x'))))); im.paste(s, (220 + a * K + 4, y + b * (K + 6) + 12), s); d.text((222 + a * K, y + b * (K + 6)), f"form {k} ({len(v)})", fill=(190, 200, 210))
        y += high; d.line((0, y - 2, im.width, y - 2), fill=(70, 74, 84))
    im.save(os.path.join(out, f'forms{n}.png'))
n, room = 1, 0
for name, hp, forms in many:
    high = ((len(forms) - 1) // cols + 1) * (K + 6)
    if room + high > 1500: save(n, page); n += 1; page = []; room = 0
    page.append((name, forms, high)); room += high
if page: save(n, page)
print(len(by), 'change their picture,', len(many), 'have more than one form,', sum(len(f) for _, _, f in many), 'forms;', n, 'sheets')
