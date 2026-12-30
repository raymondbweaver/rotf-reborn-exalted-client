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

BIN={'add':'+','subtract':'-','multiply':'*','divide':'/','modulo':'%','lshift':'<<','rshift':'>>','urshift':'>>>','bitand':'&','bitor':'|','bitxor':'^','equals':'==','strictequals':'===','lessthan':'<','lessequals':'<=','greaterthan':'>','greaterequals':'>=','instanceof':'instanceof','in':'in','istypelate':'is','astypelate':'as','add_i':'+','subtract_i':'-','multiply_i':'*'}
CJ={'iflt':'<','ifle':'<=','ifgt':'>','ifge':'>=','ifeq':'==','ifne':'!=','ifstricteq':'===','ifstrictne':'!==','ifnlt':'!<','ifnle':'!<=','ifngt':'!>','ifnge':'!>='}
UN={'negate':'-','not':'!','bitnot':'~','typeof':'typeof ','negate_i':'-'}
CONV={'convert_i':'int','convert_u':'uint','convert_f':'float'}
NOP={'convert_d','convert_b','convert_o','coerce_a','coerce_s','convert_s','label','nop','checkfilter','unplus','kill','pushwith','bkpt'}
def rawops(m):
    global p
    a,n,ex,tr=body[m]; p=a; L=[]
    while p<a+n:
        o=p-a; c=d[p]; p+=1; nm,ar=ops.get(c,('op_%02x'%c,[])); r=[]
        if c in(0xf0,0xf1): u30(); L.append((o,'nop',[])); continue
        if c==0xef: u8();u30();u8();u30(); L.append((o,'nop',[])); continue
        for t in ar:
            if t in 'mf' or t=='u': r.append(u30())
            elif t=='s': r.append(repr(strs[u30()]))
            elif t=='i': r.append(str(ints[u30()]))
            elif t=='U': r.append(str(uints[u30()]))
            elif t=='D': r.append(str(dbl[u30()]))
            elif t=='b': r.append(str(struct.unpack('b',bytes([u8()]))[0]))
            elif t=='h': v=u30()&0xffff; r.append(str(v-65536 if v>32767 else v))
            elif t=='j': v=s24(); r.append(v+p-a)
            elif t=='L': q=[s24()+o]; q+=[s24()+o for _ in range(u30()+1)]; r.append(q)
        L.append((o,nm,r))
    return L
def dis(m,w,ind):
    if m not in body: w(ind+'<native>'); return
    L=rawops(m); a,n,ex,tr=body[m]; np=len(meth[m][1])
    if len(tr): w(ind+'activation: '+', '.join(f'{mn(t[1])}:{mn(t[2])}' if t[0] in(0,6) else mn(t[1]) for t in tr))
    slots={i+1:mn(t[1]) for i,t in enumerate(tr)}
    tg={}
    for o,nm,r in L:
        if r and nm in CJ or nm in('jump','iftrue','iffalse'): tg.setdefault(r[0],None)
        if nm=='lookupswitch':
            for v in r[0]: tg.setdefault(v,None)
    for e in ex: tg[e[2]]=['$ex']; w(f'{ind}try L{e[0]}..L{e[1]} catch({mn(e[3])}) -> L{e[2]}')
    st=[]; sc=[]; dead=False
    loc=lambda i:'this' if i==0 else ('a%d'%i if i<=np else 'v%d'%i)
    out=lambda x:w(ind+x)
    def pop(): return st.pop() if st else '$?'
    def par(x): return '('+x+')' if re.search(r' (\S+) ',x) and not (x[0]=='(' and x[-1]==')' and x.count('(')==1) else x
    def args(k): r=[pop() for _ in range(k)][::-1]; return ', '.join(r)
    def name(i):
        k=mns[i][0]
        if k in(27,28): return '['+pop()+']'
        if k in(15,16): pop(); return '.'+mn(i)
        if k in(17,18): x=pop(); pop(); return '['+x+']'
        return '.'+mn(i)
    def ref(ob,nn): return nn[1:] if ob=='~' and nn[0]=='.' else ('' if ob=='~' else par(ob))+nn
    def spill(o):
        for i in range(len(st)):
            if st[i]!='$%d'%i: out(f'${i} = {st[i]};'); st[i]='$%d'%i
    def to(t): spill(0); tg[t]=list(st) if tg.get(t) is None else tg[t]
    for o,nm,r in L:
        if o in tg:
            if not dead: spill(o)
            if dead or tg[o] is not None: st=list(tg[o] or [])
            w(ind[:-2]+'L%d:'%o); dead=False
        if dead: continue
        if nm in NOP: pass
        elif nm in('getlocal0','getlocal1','getlocal2','getlocal3'): st.append(loc(int(nm[-1])))
        elif nm=='getlocal': st.append(loc(r[0]))
        elif nm in('setlocal0','setlocal1','setlocal2','setlocal3','setlocal'):
            i=r[0] if r else int(nm[-1]); x=pop()
            for j in range(len(st)):
                if re.search(r'\b%s\b'%loc(i),st[j]): out(f'$t{j} = {st[j]};'); st[j]='$t%d'%j
            out(f'{loc(i)} = {x};')
        elif nm in('inclocal','inclocal_i','declocal','declocal_i'):
            for j in range(len(st)):
                if re.search(r'\b%s\b'%loc(r[0]),st[j]): out(f'$t{j} = {st[j]};'); st[j]='$t%d'%j
            out(loc(r[0])+('++;' if nm[0]=='i' else '--;'))
        elif nm=='pushscope': x=pop(); sc.append(x)
        elif nm=='popscope': sc and sc.pop()
        elif nm=='getscopeobject': st.append(sc[r[0]] if r[0]<len(sc) else '$scope')
        elif nm=='newactivation': st.append('$act')
        elif nm in('getglobalscope',): st.append('$global')
        elif nm in('pushnull','pushundefined','pushtrue','pushfalse','pushnan'): st.append({'pushnan':'NaN'}.get(nm,nm[4:]))
        elif nm in('pushbyte','pushshort','pushstring','pushint','pushuint','pushdouble'): st.append(r[0])
        elif nm=='pushnamespace': st.append('ns')
        elif nm=='pop':
            x=pop()
            if '(' in x and not x.startswith('$'): out(x+';')
        elif nm=='dup':
            x=pop()
            if len(x)>1 and re.search(r'[(\[]|\+\+',x): t='$d%d'%o; out(f'{t} = {x};'); x=t
            st+=[x,x]
        elif nm=='swap': x=pop(); y=pop(); st+=[x,y]
        elif nm in BIN: y=pop(); x=pop(); st.append(f'{par(x)} {BIN[nm]} {par(y)}')
        elif nm in UN: st.append(UN[nm]+par(pop()))
        elif nm in CONV: x=pop(); st.append(x if re.fullmatch(r'-?\d+|int\(.*\)|uint\(.*\)',x) and x.count('(')<2 else f'{CONV[nm]}({x})')
        elif nm in('increment','increment_i'): st.append(par(pop())+' + 1')
        elif nm in('decrement','decrement_i'): st.append(par(pop())+' - 1')
        elif nm=='coerce': pass
        elif nm=='istype': st.append(f'{par(pop())} is {mn(r[0])}')
        elif nm=='astype': st.append(f'{par(pop())} as {mn(r[0])}')
        elif nm in('findpropstrict','findproperty'): 
            if mns[r[0]][0] in(27,28): pop()
            st.append('~')
        elif nm=='getlex': st.append(mn(r[0]))
        elif nm=='getproperty': nn=name(r[0]); st.append(ref(pop(),nn))
        elif nm=='getdescendants': nn=name(r[0]); st.append(pop()+'..'+nn[1:])
        elif nm in('setproperty','initproperty'): v=pop(); nn=name(r[0]); out(f'{ref(pop(),nn)} = {v};')
        elif nm=='deleteproperty': nn=name(r[0]); st.append('delete '+ref(pop(),nn))
        elif nm=='getslot': x=pop(); st.append(slots.get(r[0],'slot%d'%r[0]) if x=='$act' or x.startswith('$') else x+'.slot%d'%r[0])
        elif nm=='setslot': v=pop(); pop(); out(f"{slots.get(r[0],'slot%d'%r[0])} = {v};")
        elif nm in('callproperty','callproplex'): x=args(r[1]); nn=name(r[0]); st.append(f'{ref(pop(),nn)}({x})')
        elif nm=='callpropvoid': x=args(r[1]); nn=name(r[0]); out(f'{ref(pop(),nn)}({x});')
        elif nm=='constructprop': x=args(r[1]); nn=name(r[0]); st.append(f'new {ref(pop(),nn)}({x})')
        elif nm=='call': x=args(r[0]); pop(); f=pop(); st.append(f'{f}({x})')
        elif nm=='construct': x=args(r[0]); st.append(f'new {pop()}({x})')
        elif nm=='constructsuper': x=args(r[0]); pop(); x and out(f'super({x});')
        elif nm in('callsuper','callsupervoid'):
            x=args(r[1]); nn=name(r[0]); pop(); y=f'super{nn}({x})'
            st.append(y) if nm=='callsuper' else out(y+';')
        elif nm=='getsuper': nn=name(r[0]); pop(); st.append('super'+nn)
        elif nm=='setsuper': v=pop(); nn=name(r[0]); pop(); out(f'super{nn} = {v};')
        elif nm=='applytype': x=args(r[0]); st.append(f'{pop()}.<{x}>')
        elif nm=='newarray': st.append('['+args(r[0])+']')
        elif nm=='newobject': q=[pop() for _ in range(2*r[0])][::-1]; st.append('{'+', '.join(f'{q[i]}: {q[i+1]}' for i in range(0,len(q),2))+'}')
        elif nm=='newfunction': sub.append(r[0]); st.append('fn_m%d'%r[0])
        elif nm=='newclass': pop(); st.append('class%d'%r[0])
        elif nm=='newcatch': st.append('$act')
        elif nm in('nextname','nextvalue'): i=pop(); x=pop(); st.append(f'{nm}({x}, {i})')
        elif nm=='hasnext2': st.append(f'hasnext2({loc(r[0])}, {loc(r[1])})')
        elif nm=='hasnext': i=pop(); x=pop(); st.append(f'hasnext({x}, {i})')
        elif nm in('li8','li16','li32','lf32','lf64'): st.append(f'{nm}({pop()})')
        elif nm in('si8','si16','si32','sf32','sf64'): x=pop(); out(f'{nm}({x}, {pop()});')
        elif nm=='jump': to(r[0]); out(f'goto L{r[0]};'); dead=True
        elif nm in('iftrue','iffalse'):
            x=pop(); 
            if st and st[-1]==x and x[0]!='$' : spill(o); x=st[-1]
            to(r[0]); out(f"if ({'' if nm=='iftrue' else '!'}{x if nm=='iftrue' else par(x)}) goto L{r[0]};")
        elif nm in CJ: y=pop(); x=pop(); to(r[0]); out(f'if ({par(x)} {CJ[nm]} {par(y)}) goto L{r[0]};')
        elif nm=='lookupswitch': x=pop(); [to(v) for v in r[0]]; out(f"switch ({x}) default L{r[0][0]} cases "+' '.join(f'{i}:L{v}' for i,v in enumerate(r[0][1:]))); dead=True
        elif nm=='returnvoid': 
            if o!=L[-1][0]: out('return;')
            dead=True
        elif nm=='returnvalue': out(f'return {pop()};'); dead=True
        elif nm=='throw': out(f'throw {pop()};'); dead=True
        else: out(f'/*{nm} {r}*/')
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
