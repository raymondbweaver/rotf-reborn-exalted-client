"""Capture -> _local/capture.frames for the protocol test: per frame [int32 conn][double t][byte dir C/S][int32 n][id+payload].
Hello's guid and password are blanked to x's of the same length. usage: export_frames.py capture.pcapng out"""
import sys,struct,os
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__))); from streams import load
o=open(sys.argv[2],'wb'); n=0
for port,ev in load(sys.argv[1]).items():
    for t,k,i,b in ev:
        if k=='C' and i==16:
            b=bytearray(b); p=2+struct.unpack_from('>H',b,0)[0]+4
            for _ in range(2):
                l=struct.unpack_from('>H',b,p)[0]; b[p+2:p+2+l]=b'x'*l; p+=2+l
            b=bytes(b)
        o.write(struct.pack('<idBi',port,t,ord(k),len(b)+1)+bytes([i])+b); n+=1
print(n,'frames')
