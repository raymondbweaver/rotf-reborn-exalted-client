"""Build Sheets/sheets.json from the AIR client's AssetLoader pseudo-source.
usage: make_sheets.py docs/air embedded.json out.json"""
import re,sys,json,os
src=open(os.path.join(sys.argv[1],'com/company/assembleegameclient/util/AssetLoader.txt'),encoding='utf8').read()
man=json.load(open(sys.argv[2])); short={}
for k,v in man.items(): short.setdefault(re.sub(r'^(Embedded|Custom)(Assets|Data)_','',k.split('.')[-1]),v)
low={k.lower().rstrip('_'):v for k,v in short.items()}
def f(e):
    m=re.search(r'new (?:\w+\.)*(\w+)\(\)',e)
    if not m: return None
    return short.get(m[1]) or low.get(m[1].lower().rstrip('_')) or low.get(m[1].lower()+'embed') or low.get({'customspecial8x8':'specialcustom8x8','skilltreenodes8x8':'skilltree8x8'}.get(m[1].lower())) or '?'+m[1]
out=[]; bad=[]; lines=src.split('\n')
for l in lines:
    l=l.strip()
    m=re.match(r"AssetLibrary\.addImageSet\('([^']+)', (.+), (\d+), (\d+)\);",l)
    if m: 
        r=dict(name=m[1],kind='static',file=f(m[2]),mask=None,cellW=int(m[3]),cellH=int(m[4]))
        (bad if not r['file'] or r['file'][0]=='?' else out).append(r); continue
    m=re.match(r"AnimatedChars\.add\('([^']+)', (.+?), (null|new .+?), (\d+), (\d+), (\d+), (\d+), (.+?)\);",l)
    if m:
        r=dict(name=m[1],kind='animated',file=f(m[2]),mask=f(m[3]),cellW=int(m[4]),cellH=int(m[5]),sheetW=int(m[6]),sheetH=int(m[7]),facing=m[8].split('.')[-1].lower())
        (bad if not r['file'] or r['file'][0]=='?' else out).append(r); continue
    if re.match(r'(AssetLibrary|AnimatedChars)\.',l): bad.append(l[:220])
json.dump(out,open(sys.argv[3],'w'),indent=1); print(len(out),'sheets; not mapped:'); [print('  ',b) for b in bad]
