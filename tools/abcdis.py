import sys,struct,os,re
d=open(sys.argv[1],'rb').read(); out=sys.argv[2]; p=4
def u8():
    global p; p+=1; return d[p-1]
def u30():
    global p; r=0
    for s in range(0,35,7):
        b=d[p]; p+=1; r|=(b&127)<<s
        if b<128: break
    return r&0xffffffff
def s32():
    v=u30(); return v-(1<<32) if v>>31 else v
def pool(f):
    n=u30(); return [None]+[f() for _ in range(max(0,n-1))]
def st():
    global p; n=u30(); s=d[p:p+n].decode('utf8','replace'); p+=n; return s
def db():
    global p; v=struct.unpack_from('<d',d,p)[0]; p+=8; return v
def fl4(n):
    def r():
        global p; p+=n; return struct.unpack_from('<%df'%(n//4),d,p-n)
    return r
ints=pool(s32); uints=pool(u30); dbl=pool(db); flts=pool(fl4(4)); strs=pool(st)
ns=pool(lambda:(u8(),u30())); nss=pool(lambda:[u30() for _ in range(u30())])
def mnr():
    k=u8()
    if k in(7,13): return (k,u30(),u30())
    if k in(15,16): return (k,u30())
    if k in(17,18): return (k,)
    if k in(9,14): return (k,u30(),u30())
    if k in(27,28): return (k,u30())
    if k==29: a=u30(); return (k,a,[u30() for _ in range(u30())])
    raise Exception('mn %d'%k)
mns=pool(mnr)
def S(i): return strs[i] if i else '*'
def mn(i,full=False):
    if not i: return '*'
    m=mns[i]; k=m[0]
    if k in(7,13):
        n=S(m[2]); q=S(ns[m[1]][1]) if m[1] and ns[m[1]][1] else ''
        return (q+'::'+n) if full and q else n
    if k in(9,14): return S(m[1])
    if k in(15,16): return S(m[1])+'(rt)'
    if k in(27,28,17,18): return '[]'
    return mn(m[1])+'.<'+','.join(mn(x) for x in m[2])+'>'
meth=[]
for _ in range(u30()):
    n=u30(); r=u30(); ps=[u30() for _ in range(n)]; nm=u30(); fl=u8(); opt=[]
    if fl&8: opt=[(u30(),u8()) for _ in range(u30())]
    if fl&128: [u30() for _ in range(n)]
    meth.append((r,ps,nm,fl,opt))
for _ in range(u30()):
    u30(); n=u30(); [u30() for _ in range(2*n)]
def const(k,v):
    if k==1: return repr(strs[v])
    if k==3: return str(ints[v])
    if k==4: return str(uints[v])
    if k==6: return str(dbl[v])
    return {10:'false',11:'true',12:'null',0:'undefined'}.get(k,'ns%d'%v)
def traits():
    r=[]
    for _ in range(u30()):
        n=u30(); k=u8(); t=k&15
        if t in(0,6):
            s=u30(); ty=u30(); v=u30(); vk=u8() if v else None
            r.append((t,n,ty,const(vk,v) if v else None))
        else: s=u30(); m=u30(); r.append((t,n,m,None))
        if k&64: [u30() for _ in range(u30())]
    return r
nc=u30(); inst=[]
for _ in range(nc):
    n=u30(); sup=u30(); fl=u8()
    if fl&8: u30()
    ifs=[u30() for _ in range(u30())]; ii=u30(); inst.append((n,sup,ifs,ii,traits()))
cls=[(u30(),traits()) for _ in range(nc)]
scr=[(u30(),traits()) for _ in range(u30())]
body={}
for _ in range(u30()):
    m,ms,lc,isd,msd=u30(),u30(),u30(),u30(),u30(); n=u30(); a=p; p+=n
    ex=[(u30(),u30(),u30(),u30(),u30()) for _ in range(u30())]; body[m]=(a,n,ex,traits())
assert p==len(d),(p,len(d))
N='1 bkpt|2 nop|3 throw|4 getsuper m|5 setsuper m|6 dxns s|7 dxnslate|8 kill u|9 label|c ifnlt j|d ifnle j|e ifngt j|f ifnge j|10 jump j|11 iftrue j|12 iffalse j|13 ifeq j|14 ifne j|15 iflt j|16 ifle j|17 ifgt j|18 ifge j|19 ifstricteq j|1a ifstrictne j|1b lookupswitch L|1c pushwith|1d popscope|1e nextname|1f hasnext|20 pushnull|21 pushundefined|23 nextvalue|22 pushfloat u|24 pushbyte b|25 pushshort h|26 pushtrue|27 pushfalse|28 pushnan|29 pop|2a dup|2b swap|2c pushstring s|2d pushint i|2e pushuint U|2f pushdouble D|30 pushscope|31 pushnamespace u|32 hasnext2 u u|35 li8|36 li16|37 li32|38 lf32|39 lf64|3a si8|3b si16|3c si32|3d sf32|3e sf64|40 newfunction f|41 call u|42 construct u|43 callmethod u u|44 callstatic f u|45 callsuper m u|46 callproperty m u|47 returnvoid|48 returnvalue|49 constructsuper u|4a constructprop m u|4c callproplex m u|4e callsupervoid m u|4f callpropvoid m u|50 sxi1|51 sxi8|52 sxi16|53 applytype u|55 newobject u|54 pushfloat4 u|56 newarray u|57 newactivation|58 newclass u|59 getdescendants m|5a newcatch u|5d findpropstrict m|5e findproperty m|60 getlex m|61 setproperty m|62 getlocal u|63 setlocal u|64 getglobalscope|65 getscopeobject u|66 getproperty m|68 initproperty m|6a deleteproperty m|6c getslot u|6d setslot u|6e getglobalslot u|6f setglobalslot u|70 convert_s|71 esc_xelem|72 esc_xattr|73 convert_i|74 convert_u|79 convert_f|7a unplus|7b convert_f4|75 convert_d|76 convert_b|77 convert_o|78 checkfilter|80 coerce m|82 coerce_a|85 coerce_s|86 astype m|87 astypelate|90 negate|91 increment|92 inclocal u|93 decrement|94 declocal u|95 typeof|96 not|97 bitnot|a0 add|a1 subtract|a2 multiply|a3 divide|a4 modulo|a5 lshift|a6 rshift|a7 urshift|a8 bitand|a9 bitor|aa bitxor|ab equals|ac strictequals|ad lessthan|ae lessequals|af greaterthan|b0 greaterequals|b1 instanceof|b2 istype m|b3 istypelate|b4 in|c0 increment_i|c1 decrement_i|c2 inclocal_i u|c3 declocal_i u|c4 negate_i|c5 add_i|c6 subtract_i|c7 multiply_i|d0 getlocal0|d1 getlocal1|d2 getlocal2|d3 getlocal3|d4 setlocal0|d5 setlocal1|d6 setlocal2|d7 setlocal3|ef debug X|f0 debugline u|f1 debugfile s'
ops={}
for x in N.split('|'):
    a=x.split(); ops[int(a[0],16)]=(a[1],a[2:])
def s24():
    global p; v=d[p]|d[p+1]<<8|d[p+2]<<16; p+=3; return v-(1<<24) if v>>23 else v
def dis(m,w,ind):
    global p
    if m not in body: w(ind+'<native/abstract>'); return
    a,n,ex,tr=body[m]
    for e in ex: w(f'{ind}try {e[0]}-{e[1]} -> {e[2]} catch {mn(e[3])}')
    p=a; L=[];tg=set()
    while p<a+n:
        o=p-a; c=d[p]; p+=1; nm,ar=ops.get(c,('op_%02x'%c,[])); r=[]
        if c in(0xf0,0xf1): u30(); continue
        if c==0xef: u8();u30();u8();u30(); continue
        for t in ar:
            if t=='m': r.append(mn(u30()))
            elif t=='u': r.append(str(u30()))
            elif t=='s': r.append(repr(strs[u30()]))
            elif t=='i': r.append(str(ints[u30()]))
            elif t=='U': r.append(str(uints[u30()]))
            elif t=='D': r.append(str(dbl[u30()]))
            elif t=='b': r.append(str(struct.unpack('b',bytes([u8()]))[0]))
            elif t=='h': v=u30()&0xffff; r.append(str(v-65536 if v>32767 else v))
            elif t=='f': v=u30(); r.append('m%d'%v); sub.append(v)
            elif t=='j': v=s24(); v+=p-a; tg.add(v); r.append('L%d'%v)
            elif t=='L':
                q=[s24()+o]; q+=[s24()+o for _ in range(u30()+1)]; tg.update(q); r+=['L%d'%v for v in q]
        L.append((o,nm+' '+', '.join(r)))
    for o,s in L: w(ind+('L%d: '%o if o in tg else '')+s)
def sig(m):
    r,ps,_,_,opt=meth[m]; q=[mn(x) for x in ps]
    for i,(v,k) in enumerate(reversed(opt)): q[-1-i]+='='+const(k,v)
    return '('+', '.join(q)+'):'+mn(r)
TK=['var','method','getter','setter','class','function','const']
def dumptr(tr,w,pre):
    global sub
    for t,n,x,v in tr:
        if t in(0,6): w(f'  {pre}{TK[t]} {mn(n)}:{mn(x)}'+(f' = {v}' if v else ''))
        elif t in(1,2,3,5):
            w(f'  {pre}{TK[t]} {mn(n)}{sig(x)}'); sub=[]; dis(x,w,'      ')
            for q in sub: w(f'    closure m{q}{sig(q)}'); dis(q,w,'      ')
sub=[]; os.makedirs(out,exist_ok=True); idx=[]
for i,(n,sup,ifs,ii,tr) in enumerate(inst):
    fn=mn(n,True).replace('::','.'); lines=[]; w=lines.append
    w(f'class {fn} extends {mn(sup,True)}'+(' implements '+', '.join(map(mn,ifs)) if ifs else ''))
    dumptr(cls[i][1],w,'static '); w('  static init'); dis(cls[i][0],w,'      ')
    w('  constructor'+sig(ii)); dis(ii,w,'      '); dumptr(tr,w,'')
    safe=re.sub(r'[^\w.$-]','_',fn); path=os.path.join(out,*safe.split('.')[:-1]); os.makedirs(path,exist_ok=True)
    open(os.path.join(path,f"{safe.split('.')[-1]}.txt"),'w',encoding='utf8').write('\n'.join(lines)); idx.append(fn)
open(os.path.join(out,'_index.txt'),'w',encoding='utf8').write('\n'.join(sorted(idx))); open(os.path.join(out,'_strings.txt'),'w',encoding='utf8').write('\n'.join(map(repr,strs[1:])))
print(nc,'classes')
