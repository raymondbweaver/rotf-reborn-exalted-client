"""Reads movements: Quaternius' libraries (glTF) and Microsoft Rocketbox (binary FBX). Gives for every frame where seventeen bones are and how they are turned, in the figures' own space (right +x, up +y, ahead +z)."""
import json, struct, zlib, math
import numpy as np
BONES = ['Hips', 'Spine', 'Chest', 'Neck', 'Head', 'RArm', 'RFore', 'RHand', 'LArm', 'LFore', 'LHand', 'RThigh', 'RShin', 'RFoot', 'LThigh', 'LShin', 'LFoot']
UE = ['pelvis', 'spine_01', 'spine_03', 'neck_01', 'Head', 'upperarm_r', 'lowerarm_r', 'hand_r', 'upperarm_l', 'lowerarm_l', 'hand_l', 'thigh_r', 'calf_r', 'foot_r', 'thigh_l', 'calf_l', 'foot_l']
BIP = ['Pelvis', 'Spine', 'Spine2', 'Neck', 'Head', 'R UpperArm', 'R Forearm', 'R Hand', 'L UpperArm', 'L Forearm', 'L Hand', 'R Thigh', 'R Calf', 'R Foot', 'L Thigh', 'L Calf', 'L Foot']
def quat(q):
    x, y, z, w = np.moveaxis(np.asarray(q, float) / np.linalg.norm(q, axis=-1, keepdims=True), -1, 0); return np.stack([np.stack([1 - 2 * (y*y + z*z), 2 * (x*y - z*w), 2 * (x*z + y*w)], -1), np.stack([2 * (x*y + z*w), 1 - 2 * (x*x + z*z), 2 * (y*z - x*w)], -1), np.stack([2 * (x*z - y*w), 2 * (y*z + x*w), 1 - 2 * (x*x + y*y)], -1)], -2)
def slerp(a, b, t): d = (a * b).sum(-1, keepdims=True); b = np.where(d < 0, -b, b); q = a * (1 - t) + b * t; return q / np.linalg.norm(q, axis=-1, keepdims=True)
FLIP = np.diag([-1., 1, 1])

class Glb:
    def __init__(self, path):
        b = open(path, 'rb').read(); n = struct.unpack('<I', b[12:16])[0]; self.j = json.loads(b[20:20 + n]); self.bin = b[28 + n:]; j = self.j; self.up = {}
        for i, q in enumerate(j['nodes']):
            for c in q.get('children', []): self.up[c] = i
        s = j['skins'][0]; ib = self.read(s['inverseBindMatrices']).reshape(-1, 4, 4).transpose(0, 2, 1); self.name = {j['nodes'][k]['name']: k for k in s['joints']}; bind = {k: np.linalg.inv(m) for k, m in zip(s['joints'], ib)}
        self.bind = np.array([bind[self.name[b]][:3, :3] / np.linalg.norm(bind[self.name[b]][:3, :3], axis=0) for b in UE]); self.rest = np.array([bind[self.name[b]][:3, 3] for b in UE]); self.anims = {a['name']: a for a in j['animations']}
    def read(self, a):
        a = self.j['accessors'][a]; v = self.j['bufferViews'][a['bufferView']]; n = {'SCALAR': 1, 'VEC3': 3, 'VEC4': 4, 'MAT4': 16}[a['type']]; return np.frombuffer(self.bin, '<f4', a['count'] * n, v.get('byteOffset', 0) + a.get('byteOffset', 0)).reshape(a['count'], n).squeeze()
    def joint(self, name, joint): return self.clip(name, 30, joint)
    def clip(self, name, fps=30, joint=None):
        a = self.anims[name]; tracks = {}; end = 0
        for c in a['channels']: s = a['samplers'][c['sampler']]; t = np.atleast_1d(self.read(s['input'])); tracks[(c['target']['node'], c['target']['path'])] = (t, self.read(s['output']).reshape(len(t), -1)); end = max(end, t[-1])
        times = np.arange(0, end + 1e-4, 1 / fps); made = {}
        def at(node, path, base):
            if (node, path) not in tracks: return np.broadcast_to(np.array(base, float), (len(times), len(base)))
            t, v = tracks[(node, path)]; i = np.clip(np.searchsorted(t, times, 'right') - 1, 0, max(0, len(t) - 2)); k = np.minimum(i + 1, len(t) - 1); f = np.clip((times - t[i]) / np.maximum(1e-6, t[k] - t[i]), 0, 1)[:, None]; return slerp(v[i], v[k], f) if path == 'rotation' else v[i] * (1 - f) + v[k] * f
        def world(k):
            if k in made: return made[k]
            q = self.j['nodes'][k]; m = np.zeros((len(times), 4, 4)); m[:, 3, 3] = 1; m[:, :3, :3] = quat(at(k, 'rotation', q.get('rotation', [0, 0, 0, 1]))) * at(k, 'scale', q.get('scale', [1, 1, 1]))[:, None, :]; m[:, :3, 3] = at(k, 'translation', q.get('translation', [0, 0, 0]))
            if k in self.up: m = world(self.up[k]) @ m
            made[k] = m; return m
        if joint: return world(self.name[joint])[:, :3, 3]
        w = [world(self.name[b]) for b in UE]; r = np.stack([m[:, :3, :3] / np.linalg.norm(m[:, :3, :3], axis=1, keepdims=True) for m in w], 1); p = np.stack([m[:, :3, 3] for m in w], 1); return pack(r @ self.bind.transpose(0, 2, 1), p, self.rest)

def pack(d, p, rest): return dict(turn=FLIP @ d @ FLIP, at=p @ FLIP, rest=rest @ FLIP)

def fbx(path):
    b = open(path, 'rb').read(); v = struct.unpack('<I', b[23:27])[0]; wide = v >= 7500
    def node(o):
        end, n, size = struct.unpack('<3Q' if wide else '<3I', b[o:o + (24 if wide else 12)]); o += 24 if wide else 12; l = b[o]; name = b[o + 1:o + 1 + l].decode('latin1'); o += 1 + l
        if end == 0: return None, o
        props = []
        for _ in range(n):
            t = chr(b[o]); o += 1
            if t in 'YCIFDL': f, s = {'Y': ('<h', 2), 'C': ('<?', 1), 'I': ('<i', 4), 'F': ('<f', 4), 'D': ('<d', 8), 'L': ('<q', 8)}[t]; props.append(struct.unpack(f, b[o:o + s])[0]); o += s
            elif t in 'SR': s = struct.unpack('<I', b[o:o + 4])[0]; props.append(b[o + 4:o + 4 + s]); o += 4 + s
            else: c, e, s = struct.unpack('<3I', b[o:o + 12]); raw = b[o + 12:o + 12 + s]; o += 12 + s; props.append(np.frombuffer(zlib.decompress(raw) if e else raw, {'f': '<f4', 'd': '<f8', 'l': '<i8', 'i': '<i4', 'b': 'u1'}[t], c))
        kids = []
        while o < end:
            k, o = node(o)
            if k is None: break
            kids.append(k)
        return (name, props, kids), end
    o = 27; top = []
    while o < len(b) - 200:
        k, o = node(o)
        if k is None: break
        top.append(k)
    return top
def euler(e, order=0):
    x, y, z = [np.radians(e[..., i]) for i in range(3)]; o = np.zeros_like(x); i = np.ones_like(x); m = lambda *r: np.stack([np.stack(q, -1) for q in r], -2)
    X = m((i, o, o), (o, np.cos(x), -np.sin(x)), (o, np.sin(x), np.cos(x))); Y = m((np.cos(y), o, np.sin(y)), (o, i, o), (-np.sin(y), o, np.cos(y))); Z = m((np.cos(z), -np.sin(z), o), (np.sin(z), np.cos(z), o), (o, o, i)); return Z @ Y @ X
TICK = 46186158000
def rocket(path, fps=30, rest=None):
    top = {k[0]: k for k in fbx(path)}; kid = lambda n, name: next((k for k in n[2] if k[0] == name), None); models, nodes, curves = {}, {}, {}
    for k in top['Objects'][2]:
        if k[0] == 'Model': p = {q[1][0].decode(): [x for x in q[1][4:] if not isinstance(x, bytes)] for q in kid(k, 'Properties70')[2]}; models[k[1][0]] = dict(name=k[1][1].split(b'\0')[0].decode(), p=p)
        elif k[0] == 'AnimationCurveNode': nodes[k[1][0]] = k[1][1].split(b'\0')[0].decode()
        elif k[0] == 'AnimationCurve': curves[k[1][0]] = (kid(k, 'KeyTime')[1][0] / TICK, kid(k, 'KeyValueFloat')[1][0])
    up, own, part = {}, {}, {}
    for c in top['Connections'][2]:
        kind, a, b_ = c[1][:3]; prop = c[1][3].decode() if len(c[1]) > 3 else ''
        if a in models and b_ in models: up[a] = b_
        elif a in nodes and b_ in models: own[(b_, prop)] = a
        elif a in curves and b_ in nodes: part[(b_, prop)] = a
    end = max(c[0][-1] for c in curves.values()); start = min(c[0][0] for c in curves.values()); times = np.arange(start, end + 1e-4, 1 / fps); made = {}
    def val(m, prop, base):
        o = np.tile(np.array(base, float), (len(times), 1)); n = own.get((m, prop))
        if n is not None:
            for i, a in enumerate('XYZ'):
                c = part.get((n, 'd|' + a))
                if c: o[:, i] = np.interp(times, *curves[c])
        return o
    def world(m):
        if m in made: return made[m]
        p = models[m]['p']; r = np.zeros((len(times), 4, 4)); r[:, 3, 3] = 1; pre = euler(np.array(p.get('PreRotation', [0, 0, 0]), float)); post = euler(np.array(p.get('PostRotation', [0, 0, 0]), float)); r[:, :3, :3] = pre @ euler(val(m, 'Lcl Rotation', p.get('Lcl Rotation', [0, 0, 0]))) @ np.linalg.inv(post); r[:, :3, 3] = val(m, 'Lcl Translation', p.get('Lcl Translation', [0, 0, 0]))
        if m in up: r = world(up[m]) @ r
        made[m] = r; return r
    name = {q['name'].replace('Bip01 ', '').replace('Bip02 ', ''): m for m, q in models.items()}; w = [world(name[b]) for b in BIP]; return dict(r=np.stack([m[:, :3, :3] for m in w], 1), p=np.stack([m[:, :3, 3] for m in w], 1), names=list(name))
