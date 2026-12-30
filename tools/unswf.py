import sys,lzma,struct,collections
src,out=sys.argv[1:3]
d=open(src,'rb').read()
ver=d[3]; flen=struct.unpack('<I',d[4:8])[0]; props=d[12:17]
dec=lzma.LZMADecompressor(format=lzma.FORMAT_RAW,filters=[{'id':lzma.FILTER_LZMA1,'dict_size':struct.unpack('<I',props[1:])[0],'lc':props[0]%9,'lp':props[0]//9%5,'pb':props[0]//45}])
b=dec.decompress(d[17:],flen-8)
print('sig',d[:3],'ver',ver,'declared',flen,'got',len(b)+8,'compressed file size',len(d))
open(out+'/client.swf','wb').write(b'FWS'+d[3:8]+b)
nb=b[0]>>3; p=(5+4*nb+7)//8+4
c=collections.Counter(); names=[]
while p<len(b):
    h=struct.unpack_from('<H',b,p)[0]; p+=2; t=h>>6; l=h&63
    if l==63: l=struct.unpack_from('<I',b,p)[0]; p+=4
    x=b[p:p+l]; p+=l; c[t]+=1
    if t==82:
        e=x.index(b'\0',4); n=x[4:e].decode('latin1'); open(f'{out}/abc_{c[t]}.abc','wb').write(x[e+1:]); print('ABC',n,len(x))
    elif t==76:
        k=struct.unpack_from('<H',x)[0]; q=2
        for _ in range(k):
            i=struct.unpack_from('<H',x,q)[0]; e=x.index(b'\0',q+2); names.append((i,x[q+2:e].decode('latin1'))); q=e+1
    elif t==87: open(f'{out}/bin_{struct.unpack_from("<H",x)[0]}.bin','wb').write(x[6:])
    if t==0: break
print(c); open(out+'/symbols.txt','w',encoding='utf8').write('\n'.join(f'{i} {n}' for i,n in names)); print(len(names),names[:25])
