"""Offline stand-in for the world server: plays one captured connection's server packets to whoever connects.
usage: replay_server.py capture.frames [conn] [port=3250] [--http 8080] [--drop N] [--speed N]
capture.frames: 64206 Nexus, 64207 Vault, 55037 Nexus, 55050 Realm, 55062 Nexus
videocapture.frames: 58699 Nexus (new character), 58717 Market, 58725 Nexus, 58726 Vault, 58729 Nexus, 58730 Realm (ends in a death), 57707 Nexus
 
Listens on 127.0.0.1 only. MapInfo goes out after Hello, the rest after Load/Create, at the captured pace. Client packets are counted and,
for Load, printed. Reconnects are played to a new connection of the next conn in the list. It does not react to what the client does.
--http PORT: the app engine too, for the client's "-offline PORT": answers from the http and http2 folders beside the capture, with this server
as the only entry of every server list. Any login works except the password "wrong"; nothing it is told is kept, only paths and field names are printed.
--drop N: close the first N world connections at once, to see the client retry. --speed N: play N times as fast."""
import sys,struct,socket,time,threading,collections,os,re
from http.server import BaseHTTPRequestHandler,ThreadingHTTPServer
from urllib.parse import parse_qs,urlsplit
ORDER=[]; SPEED=1
def frames(path):
    d=open(path,'rb').read(); p=0; r=collections.defaultdict(list)
    while p<len(d):
        c,t,k,n=struct.unpack_from('<idBi',d,p); p+=17; r[c].append((t,chr(k),d[p:p+n])); p+=n
    return r
def rd(s,n):
    b=b''
    while len(b)<n:
        x=s.recv(n-len(b))
        if not x: raise ConnectionError
        b+=x
    return b
def client(s,conn,F):
    got=collections.Counter(); go=threading.Event(); hello=threading.Event(); dead=threading.Event()
    def reader():
        try:
            while True:
                n=struct.unpack('>i',rd(s,4))[0]; b=rd(s,n-4); got[b[0]]+=1
                if b[0]==16: hello.set()
                if b[0] in(2,24): print('  Load/Create',b[1:].hex()[:90]); go.set()
        except OSError: dead.set(); hello.set(); go.set()
    threading.Thread(target=reader,daemon=True).start(); send=lambda b:s.sendall(struct.pack('>i',len(b)+4)+b)
    ev=[(t,b) for t,k,b in F[conn] if k=='S']; hello.wait()
    try:
        send(ev[0][1]); go.wait(); t0=time.time(); first=ev[1][0]
        for t,b in ev[1:]:
            time.sleep(max(0,t0+(t-first)/SPEED-time.time()))
            if dead.is_set(): break
            send(b)
        print('  played',conn); time.sleep(3)
    except OSError: pass
    print('  client packets',dict(got)); s.close()
# path -> captured reply, first folder that has it. http2 names repeats (1), (3)...
REPLIES={'/account/verify':'account_verify.txt','/app/init':'app_init.txt','/app/version':'app_version.txt','/app/globalNews':'app_globalNews.txt','/char/list':'char_list.txt',
 '/app/getLanguageStrings':'app_getLanguageStrings.txt','/app/serverList':'serverList(1)','/char/delete':'delete(1)','/char/fame':'fame(1)','/account/grabPotions':'grabPotions(1)','/account/grabRunes':'grabRunes(1)'}
LEGENDS={'all':'list(9)','month':'list(11)','week':'list(13)'}
DONE={'/account/register','/account/changePassword','/char/favorite','/clientError/add'}  # nothing captured: just say yes
def web(folder,http,port):
    def find(name):
        for d in('http','http/sfx','http2'):
            f=os.path.join(folder,d,name)
            if os.path.isfile(f): return open(f,'rb').read()
    def answer(path,form):
        name=os.path.basename(path)
        if name.endswith('.mp3'): return find(name)  # /sfx and /music
        if 'password' in form and form['password'][0]=='wrong' and path in('/account/verify','/char/list'): return b'<Error>Account credentials not valid</Error>'
        if path=='/fame/list': return find(LEGENDS.get(form.get('timespan',['week'])[0],'list(13)'))
        if path in DONE: return b'<Success/>'
        b=find(REPLIES[path]) if path in REPLIES else None
        if b and b'<Server>' in b:
            b=re.sub(rb'<DNS>.*?</DNS>',b'<DNS>127.0.0.1</DNS>',b); b=re.sub(rb'<Port>.*?</Port>',b'<Port>%d</Port>'%port,b)
        if b and path=='/char/list' and 'password' not in form: b=re.sub(rb'<Char id=.*?</Char>',b'',b,flags=re.S)  # a guest has no characters
        return b
    class H(BaseHTTPRequestHandler):
        def do_POST(self):
            path=urlsplit(self.path).path; form=parse_qs(self.rfile.read(int(self.headers.get('Content-Length') or 0)).decode('utf8'))
            b=answer(path,form); print('  web',path,sorted(form),'%d bytes'%len(b) if b else 'not captured',flush=True)
            self.send_response(200 if b else 404); b=b or b'<Error>Not available offline</Error>'
            self.send_header('Content-Type','audio/mpeg' if path.endswith('.mp3') else 'text/xml'); self.send_header('Content-Length',str(len(b))); self.end_headers(); self.wfile.write(b)
        do_GET=do_POST
        def log_message(self,*a): pass
    s=ThreadingHTTPServer(('127.0.0.1',http),H); s.daemon_threads=True; threading.Thread(target=s.serve_forever,daemon=True).start(); print('web on 127.0.0.1:%d'%http,flush=True)
def option(name):
    if name not in sys.argv: return 0
    i=sys.argv.index(name); v=int(sys.argv[i+1]); del sys.argv[i:i+2]; return v
if __name__=='__main__':
    http,drop,SPEED=option('--http'),option('--drop'),option('--speed') or 1
    F=frames(sys.argv[1]); ORDER[:]=list(F); conn=int(sys.argv[2]) if len(sys.argv)>2 else ORDER[0]; port=int(sys.argv[3]) if len(sys.argv)>3 else 3250
    if http: web(os.path.dirname(os.path.abspath(sys.argv[1])),http,port)
    l=socket.socket(); l.setsockopt(socket.SOL_SOCKET,socket.SO_REUSEADDR,1); l.bind(('127.0.0.1',port)); l.listen(); print('replay on 127.0.0.1:%d, first'%port,conn,flush=True)
    while True:
        s,_=l.accept()
        if drop: drop-=1; print('dropped a connection',flush=True); s.close(); continue
        print('connected, playing',conn,flush=True); threading.Thread(target=client,args=(s,conn,F),daemon=True).start(); conn=ORDER[(ORDER.index(conn)+1)%len(ORDER)]
