"""Everything the game and the wiki say about items, one file a slot: python dossier.py <client/Assets> <wiki_cleaned folder> <out folder>
Each entry: id, tier or UT or ST with its set and the other pieces, rarity marks, the description, what it shoots, its bonuses and what the wiki tells."""
import sys, os, re, glob, html
import xml.etree.ElementTree as E
A, W, OUT = sys.argv[1:4]; os.makedirs(OUT, exist_ok=True); D = os.path.join(A, 'StreamingAssets', 'Data'); items, sets, names = {}, {}, {}
SLOTS = {1: 'sword', 2: 'dagger', 3: 'bow', 4: 'tome', 5: 'shield', 6: 'leather', 7: 'heavy', 8: 'wand', 9: 'ring', 11: 'spell', 12: 'seal', 13: 'cloak', 14: 'robe', 15: 'quiver', 16: 'helm', 17: 'staff', 18: 'poison', 19: 'skull', 20: 'trap', 21: 'orb', 22: 'prism', 23: 'scepter', 24: 'katana', 25: 'star', 27: 'wakizashi', 28: 'lute'}
for f in sorted(glob.glob(D + '/*.xml')):
    try: r = E.parse(f).getroot()
    except E.ParseError: continue
    for o in r.iter('Object'):
        s = o.findtext('SlotType')
        if o.find('Item') is None or not s or int(s) not in SLOTS: continue
        t = int(o.get('type'), 16); items[t] = (o, int(s), os.path.basename(f)); names[t] = o.get('id')
    for s in r.iter('EquipmentSet'):
        p = [int(q.get('itemtype'), 16) for q in s.iter('Setpiece')]
        for q in p: sets.setdefault(q, []).append((s.get('id'), p))
def wiki(*tries):
    for n in tries:
        if not n: continue
        s = re.sub(r"[^a-z0-9]+", '-', n.lower().replace("'", '')).strip('-')
        for q in (s, s.replace('-s-', 's-')):
            p = os.path.join(W, q + '.html')
            if os.path.exists(p):
                x = open(p, encoding='utf8', errors='replace').read(); x = re.sub(r'(?s)<(script|style).*?</\1>', '', x); x = re.sub(r'<(br|/p|/tr|/h\d|/li)[^>]*>', '\n', x); x = html.unescape(re.sub(r'<[^>]+>', ' ', x)); x = '\n'.join(re.sub(r'\s+', ' ', l).strip() for l in x.split('\n')); x = re.sub(r'\n{2,}', '\n', x); return q + '.html', x[:1500]
    return None, ''
count = {}
for slot, label in SLOTS.items():
    o_ = [(t, o, f) for t, (o, s, f) in items.items() if s == slot]; o_.sort(key=lambda q: (0 if q[1].findtext('Tier') else 1, int(q[1].findtext('Tier') or 0), q[1].get('id'))); out = [f'# {label} (slot {slot}): {len(o_)} items', '']; n = [0, 0, 0]
    for t, o, f in o_:
        tier = o.findtext('Tier'); st = sets.get(t, []); kind = f'tier {tier}' if tier is not None and tier != '-1' else 'ST' if st else 'UT'; n[0 if kind[0] == 't' else 1 if kind == 'ST' else 2] += 1; page, text = wiki(o.findtext('DisplayId'), o.get('id')) if kind[0] != 't' else (None, '')
        marks = [c.tag for c in o if c.tag in ('Legendary', 'Primal', 'Unique', 'Galactic', 'Throwback', 'Timed', 'Bleed')] + ([f"Rarity {o.findtext('Rarity')}"] if o.findtext('Rarity') else []); glow = o.findtext('ItemGlow'); out.append(f"## {o.get('id')}"); out.append(f"{kind}{' | ' + ', '.join(marks) if marks else ''}{' | shown as ' + o.findtext('DisplayId') if o.findtext('DisplayId') and o.findtext('DisplayId') != o.get('id') else ''}{' | glows ' + glow if glow else ''} | {f}")
        for name, p in st[:2]: out.append(f"set: {name}: " + ', '.join(f"{names.get(q, '?')} ({SLOTS.get(items[q][1]) if q in items else '?'})" for q in p))
        if o.findtext('Description'): out.append('description: ' + re.sub(r'\s+', ' ', o.findtext('Description')).strip())
        shots = [(p.findtext('ObjectId') or '') for p in o.iter('Projectile')]; act = [re.sub(r'\s+', ' ', (a.text or '')) for a in o.iter('Activate')]
        if any(shots) or act: out.append('does: ' + ', '.join(filter(None, ['shoots ' + '/'.join(sorted(set(filter(None, shots)))) if any(shots) else '', ', '.join(sorted(set(act)))])))
        extra = [q.get('name', '') + ' ' + q.get('description', '') for q in o.iter('EffectInfo')]
        if any(extra): out.append('effect: ' + ' | '.join(e.strip() for e in extra)[:400])
        if page: out.append(f'wiki ({page}): ' + text.replace('\n', ' / '))
        out.append('')
    open(os.path.join(OUT, f'{label}.md'), 'w', encoding='utf8').write('\n'.join(out)); count[label] = n
for k, v in count.items(): print(f'{k:10} {v[0]:3} tiered {v[1]:3} ST {v[2]:3} UT')
