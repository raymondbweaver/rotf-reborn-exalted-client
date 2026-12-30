"""Everything the game and the wiki say about enemies, one file a kind of body: python bestiary.py <client/Assets> <wiki_cleaned folder> <plans.tsv of Figures.Tests plans> <out folder>"""
import sys, os, re, glob, html, collections
import xml.etree.ElementTree as E
A, W, P, OUT = sys.argv[1:5]; os.makedirs(OUT, exist_ok=True); plan = {}
for l in open(P, encoding='utf8'): q = l.rstrip('\n').split('\t'); plan[q[0]] = q[1]
pages = {f[:-5]: f for f in os.listdir(W)}
def wiki(*tries):
    for n in tries:
        if not n: continue
        n = re.sub(r"^(LH|TN|DS|NM|ASG|MV|OA|LOD|TH|EH|SoB|CC|epic|Epic|Actual) ", '', n.strip()); s = re.sub(r"[^a-z0-9]+", '-', n.lower().replace("'", '')).strip('-')
        for q in (s, re.sub(r'-?\d+$', '', s), s + '-1', s.replace('-the-', '-')):
            if q in pages:
                x = open(os.path.join(W, pages[q]), encoding='utf8', errors='replace').read(); x = re.sub(r'(?s)<(script|style).*?</\1>', '', x); x = re.sub(r'<(br|/p|/tr|/h\d|/li)[^>]*>', '\n', x); x = html.unescape(re.sub(r'<[^>]+>', ' ', x)); x = '\n'.join(re.sub(r'\s+', ' ', l).strip() for l in x.split('\n')); return q + '.html', re.sub(r'\n{2,}', '\n', x)[:1800]
    return None, ''
out = collections.defaultdict(list); seen, told = set(), 0
for f in sorted(glob.glob(os.path.join(A, 'StreamingAssets', 'Data', '*.xml'))):
    try: r = E.parse(f).getroot()
    except E.ParseError: continue
    for o in r.iter('Object'):
        i = o.get('id')
        if i not in plan or i in seen or o.find('Enemy') is None: continue
        seen.add(i); hp = int(float(o.findtext('MaxHitPoints') or 0)); marks = [c for c in ('God', 'Hero', 'Quest', 'Oryx', 'Cube', 'Boss', 'Flying', 'StasisImmune', 'Encounter') if o.find(c) is not None]; page, text = wiki(o.findtext('DisplayId'), i); told += page is not None; e = [f"## {i}", ' | '.join(filter(None, [f"type {o.get('type')}", f"kind {plan[i]}", f"class {o.findtext('Class')}", 'shown as ' + o.findtext('DisplayId') if o.findtext('DisplayId') and o.findtext('DisplayId') != i else '', 'group ' + o.findtext('Group') if o.findtext('Group') else '', f'{hp} HP', f"defence {o.findtext('Defense')}" if o.findtext('Defense') else '', f"size {o.findtext('Size') or o.findtext('MinSize') or 100}", ', '.join(marks), f]))]
        if o.findtext('Description'): e.append('description: ' + re.sub(r'\s+', ' ', o.findtext('Description')))
        shots = [f"{p.findtext('ObjectId')} ({p.findtext('Damage') or (p.findtext('MinDamage') or '?') + '-' + (p.findtext('MaxDamage') or '?')}{''.join(', ' + (c.text or '') for c in p.iter('ConditionEffect'))})" for p in o.iter('Projectile')]
        if shots: e.append('shoots: ' + '; '.join(dict.fromkeys(shots)))
        if page: e.append(f'wiki ({page}): ' + text.replace('\n', ' / '))
        out[plan[i]].append((0 if marks else 1, -hp, '\n'.join(e) + '\n'))
for k, v in out.items(): v.sort(key=lambda q: q[:2]); open(os.path.join(OUT, re.sub(r'\W', '', k) + '.md'), 'w', encoding='utf8').write(f'# {k}: {len(v)} enemies, the most important first\n\n' + '\n'.join(q[2] for q in v))
print(len(seen), 'enemies,', told, 'with a wiki page;', ', '.join(f'{k} {len(v)}' for k, v in sorted(out.items(), key=lambda q: -len(q[1]))))
