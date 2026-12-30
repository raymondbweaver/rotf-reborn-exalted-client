"""Extract embedded pictures, XML, models from the unpacked client.swf by symbol name.
usage: extract_assets.py client.swf outdir"""
import sys,struct,zlib,os,json,collections
d=open(sys.argv[1],'rb').read(); out=sys.argv[2]
def png(w,h,rgba):
    raw=b''.join(b'\0'+rgba[y*w*4:(y+1)*w*4] for y in range(h))
    c=lambda t,x:struct.pack('>I',len(x))+t+x+struct.pack('>I',zlib.crc32(t+x))
    return b'\x89PNG\r\n\x1a\n'+c(b'IHDR',struct.pack('>IIBBBBB',w,h,8,6,0,0,0))+c(b'IDAT',zlib.compress(raw,9))+c(b'IEND',b'')
p=8; nb=d[p]>>3; p+=(5+4*nb+7)//8+4; T={}; sym={}
while p<len(d):
    h=struct.unpack_from('<H',d,p)[0]; p+=2; t=h>>6; l=h&63
    if l==63: l=struct.unpack_from('<I',d,p)[0]; p+=4
    x=d[p:p+l]; p+=l
    if t in(21,87,20,36,35,90,14,75): T[struct.unpack_from('<H',x)[0]]=(t,x)
    if t==76:
        q=2
        for _ in range(struct.unpack_from('<H',x)[0]):
            i=struct.unpack_from('<H',x,q)[0]; e=x.index(b'\0',q+2); sym[i]=x[q+2:e].decode(); q=e+1
    if t==0: break
n=collections.Counter(); man={}
for i,name in sorted(sym.items()):
    if i not in T: continue
    t,x=T[i]; short=name.split('.')[-1]
    for pre in('EmbeddedAssets_','EmbeddedData_'):
        if short.startswith(pre): short=short[len(pre):]
    if t==87: b=x[6:]
    elif t==21: b=x[2:]
    elif t in(20,36):
        f=x[2]; w,hh=struct.unpack_from('<HH',x,3)
        if f!=5: print('fmt',name,f); continue
        a=zlib.decompress(x[7:]); o=bytearray()
        for k in range(0,w*hh*4,4):
            A,r,g,bb=a[k:k+4]
            if t==20: A=255
            if A and A<255: r,g,bb=(min(255,v*255//A) for v in(r,g,bb))
            o+=bytes((r,g,bb,A))
        b=png(w,hh,bytes(o))
    elif t==14: b=x[7:]; b=b[2:] if (x[2]>>4)==2 else b
    else: n['skip%d'%t]+=1; continue
    hd=b[:64].lstrip(b'\xef\xbb\xbf \r\n\t')
    if b[:4]==b'\x89PNG': dr,ext='Sheets','.png'
    elif b[:2]==b'\xff\xd8': dr,ext='Sheets','.jpg'
    elif hd[:1]==b'<': dr,ext='Data','.xml'
    elif b[:3]==b'ID3' or b[:1]==b'\xff': dr,ext='Misc','.mp3'
    elif b'\nv ' in b or hd[:2] in(b'v ',b'# ',b'o ',b'g '): dr,ext='Models','.obj'
    else: dr,ext='Misc','.bin'
    os.makedirs(f'{out}/{dr}',exist_ok=True); fn=f'{dr}/{short}{ext}'
    if fn in man.values(): fn=f"{dr}/{name.split('.')[-1]}{ext}"
    open(f'{out}/{fn}','wb').write(b); man[name]=fn; n[dr+ext]+=1
json.dump(man,open(f'{out}/embedded.json','w'),indent=1); print(dict(n))
