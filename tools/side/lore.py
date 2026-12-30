"""What the wiki says about enemies and items, boiled down to the words the shot rules know: python lore.py <client/Assets> <wiki_cleaned folder>"""
import sys, os, re, glob, html, collections
import xml.etree.ElementTree as E
A, W = sys.argv[1:3]; src = open(os.path.join(A, 'Scripts/World3D/RelicsShotDesign.cs'), encoding='utf8').read(); known = set(w for m in re.findall(r'\(Theme\.\w+, "([^"]+)"\)', src) for w in m.split()); dull = set('gods god king royal light lost deep black silver weapon armor shield metal blade edge sword knight warrior soldier hunter wild machine beam sound book scroll ancient seer fly wing wings heart cold heat burn burns bomb star stars wave waves key eggs egg'.split())
pages = {f[:-5]: f for f in os.listdir(W)}; out = {}
def text(*names):
    for n in names:
        if not n: continue
        n = re.sub(r"^(LH|TN|DS|NM|ASG|MV|OA|LOD|TH|EH|SoB|CC|O3|AI|GC|epic|Epic|Actual) ", '', n.strip()); s = re.sub(r"[^a-z0-9]+", '-', n.lower().replace("'", '')).strip('-')
        for q in (s, re.sub(r'-?\d+$', '', s), s + '-1'):
            if q in pages:
                x = open(os.path.join(W, pages[q]), encoding='utf8', errors='replace').read(); x = re.sub(r'(?s)<(script|style).*?</\1>', '', x); x = re.sub(r'<(br|/p|/tr|/h\d|/li|/td|/a)[^>]*>', '\n', x); return '\n'.join(l for l in lines(html.unescape(re.sub(r'<[^>]+>', ' ', x))) if l not in often)
    return ''
# lines that stand on many pages (menus, lists of dungeons) say nothing about this one
def lines(x): return [re.sub(r'\s+', ' ', l).strip() for l in x.split('\n') if l.strip()]
often = collections.Counter(); some = list(pages)[::9]
for q in some:
    x = open(os.path.join(W, pages[q]), encoding='utf8', errors='replace').read(); x = re.sub(r'(?s)<(script|style).*?</\1>', '', x); x = re.sub(r'<(br|/p|/tr|/h\d|/li|/td|/a)[^>]*>', '\n', x); often.update(set(lines(html.unescape(re.sub(r'<[^>]+>', ' ', x)))))
often = {l for l, k in often.items() if k > max(6, len(some) * 0.03)}
n = 0
for f in sorted(glob.glob(os.path.join(A, 'StreamingAssets/Data/*.xml'))):
    try: r = E.parse(f).getroot()
    except E.ParseError: continue
    for o in r.iter('Object'):
        i = o.get('id'); shoots = o.find('.//Projectile') is not None
        if not shoots or i in out or (o.find('Enemy') is None and o.find('Item') is None): continue
        n += 1; t = text(o.findtext('DisplayId'), i)
        if not t: continue
        t = re.split(r'\n\s*(?:Drops|Item Drops|Possible drops|Loot)\b', t, maxsplit=1); head = t[0][:2600]; tail = re.search(r'(?s)(?:Tips and Strategy|Behavior|Attacks|Combat|History|Trivia|Lore)(.{0,2200})', t[1]) if len(t) > 1 else None
        words = re.findall(r"[a-z]+", (head + ' ' + (tail.group(1) if tail else '')).lower()); c = collections.Counter(w for w in words if w in known and w not in dull); best = [w for w, k in c.most_common(6) for _ in range(min(2, k))]
        if best: out[i] = ' '.join(best)
open(os.path.join(A, 'StreamingAssets/Data/Lore.tsv'), 'w', encoding='utf8', newline='\n').write(''.join(f'{k}\t{v}\n' for k, v in sorted(out.items()))); print(n, 'shooters,', len(out), 'with something to say'); [print(' ', k, ':', out[k]) for k in list(out)[::max(1, len(out) // 14)]]
