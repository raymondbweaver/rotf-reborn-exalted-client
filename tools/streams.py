# rebuild game TCP streams (port 3250) from pcapng -> per connection list of (t, dir, id, payload)
import struct
def load(path):
    d=open(path,'rb').read(); p=0; conns={}; t0=None
    while p<len(d):
        ty,l=struct.unpack_from('<II',d,p); b=d[p+8:p+l-4]; p+=l
        if ty!=6: continue
        i,hi,lo,cl,ol=struct.unpack_from('<IIIII',b); x=b[20:20+cl]; ts=((hi<<32)|lo); t0=t0 or ts
        if x[12:14]!=b'\x08\x00' or x[23]!=6: continue
        x=x[14:]; ih=(x[0]&15)*4; tl=struct.unpack_from('>H',x,2)[0]; sp,dp,seq=struct.unpack_from('>HHI',x,ih); h=(x[ih+12]>>4)*4; pay=x[ih+h:tl]
        if 3250 not in(sp,dp): continue
        c=conns.setdefault(dp if sp==3250 else sp,{'S':[],'C':[],'isn':{}}); k='S' if sp==3250 else 'C'
        if x[ih+13]&2: c['isn'][k]=seq+1
        if pay: c[k].append((seq,(ts-t0)/1e9,pay))
    out={}
    for port,c in conns.items():
        ev=[]
        for k in 'SC':
            segs=sorted(c[k]); 
            if not segs: continue
            nxt=c['isn'].get(k,segs[0][0]); buf=b''; tm=[]; gap=False
            for s,t,pl in segs:
                if s>nxt: gap=True; print('GAP',port,k,s-nxt); break
                if s+len(pl)<=nxt: continue
                pl=pl[nxt-s:]; tm.append((len(buf),t)); buf+=pl; nxt+=len(pl)
            o=0; ti=0
            while o+5<=len(buf):
                n=struct.unpack_from('>i',buf,o)[0]
                if n<5 or o+n>len(buf): 
                    print('stop',port,k,o,n,len(buf)); break
                while ti+1<len(tm) and tm[ti+1][0]<=o: ti+=1
                ev.append((tm[ti][1],k,buf[o+4],buf[o+5:o+n])); o+=n
        ev.sort(key=lambda e:e[0]); out[port]=ev
    return out
