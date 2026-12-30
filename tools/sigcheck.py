import sys,struct,hashlib,collections
sys.path.insert(0,sys.argv[1]); from streams import load
swf=open(sys.argv[2],'rb').read(); C=load(sys.argv[3])
def i32(v): v=int(v)&0xffffffff; return v-(1<<32) if v>>31 else v
def sig(b,s):
    o=bytearray()
    for _ in range(64):
        hi=65535*(i32(s)>>16); lo=65535*(i32(s)&65535)
        s=(lo+i32((i32(hi)&65535)<<16)+(i32(hi)>>16))&0xffffffff
        o.append(b[s%len(b)])
    return hashlib.md5(o).hexdigest()
def utf(b,o): n=struct.unpack_from('>H',b,o)[0]; return b[o+2:o+2+n],o+2+n
var={'FWS':swf,'ZWS hdr':b'ZWS'+swf[3:],'CWS':b'CWS'+swf[3:]}
print('uncompressed',len(swf))
for port,ev in C.items():
    seed=None; print('conn',port,'msgs',len(ev))
    for t,k,i,b in ev:
        if k=='C' and i==16:
            v,o=utf(b,0); gid=struct.unpack_from('>i',b,o)[0]; g,o=utf(b,o+4); pw,o=utf(b,o); sg,o=utf(b,o); cs,kt=struct.unpack_from('>ii',b,o); print('  HELLO',v.decode(),'game',gid,'guidlen',len(g),'pwlen',len(pw),'sig',sg,'clientSize',cs,'keyTime',kt,'rest',len(b)-o-8)
        if k=='S' and i==23:
            o=8; n,o=utf(b,o); n2,o=utf(b,o); seed=struct.unpack_from('>I',b,o)[0]; print('  MAPINFO',n,'seed',seed)
        if k=='C' and i in(2,24):
            s=utf(b,4)[0].decode(); print('  ','CREATE' if i==2 else 'LOAD','sent',s,{n:sig(x,seed)==s for n,x in var.items()})
    print('  C',dict(collections.Counter(i for _,k,i,_ in ev if k=='C'))); print('  S',dict(collections.Counter(i for _,k,i,_ in ev if k=='S')))
