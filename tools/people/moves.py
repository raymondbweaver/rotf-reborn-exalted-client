"""Boils movements down for the figures: StreamingAssets/World3D/moves.bin.
  python moves.py <assets folder> <client/Assets folder>
Of every frame: where the hips are, how hips, spine, chest, neck, head and feet are turned against standing upright, where the hands are from the shoulders (in the chest's own space, an arm's length is 1) and which way
the elbows point, where the ankles are on the ground (a leg's length is 1), which way the knees point, and which way a blade in the right fist would point (in the chest's space). So they fit any build. Steps begin when the right heel comes down. Frames are a thirtieth of a second apart."""
import sys, os, glob, struct
import numpy as np
from clips import Glb, rocket, BONES, FLIP
A, OUT = sys.argv[1], sys.argv[2]; B = {n: i for i, n in enumerate(BONES)}; TRUNK = [B[n] for n in ('Hips', 'Spine', 'Chest', 'Neck', 'Head', 'RFoot', 'LFoot')]
unit = lambda v: v / np.maximum(1e-9, np.linalg.norm(v, axis=-1, keepdims=True)); T = lambda m: np.swapaxes(m, -1, -2)
def quats(m):
    m = np.asarray(m); o = np.zeros(m.shape[:-2] + (4,)); t = m[..., 0, 0] + m[..., 1, 1] + m[..., 2, 2]; c = [t, m[..., 0, 0], m[..., 1, 1], m[..., 2, 2]]; k = np.argmax(np.stack(c, -1), -1)
    for i in np.ndindex(k.shape):
        a = m[i]; j = k[i]
        if j == 0: s = np.sqrt(max(0, 1 + t[i])) * 2; q = [(a[2, 1] - a[1, 2]) / s, (a[0, 2] - a[2, 0]) / s, (a[1, 0] - a[0, 1]) / s, s / 4]
        else: x = j - 1; y, z = (x + 1) % 3, (x + 2) % 3; s = np.sqrt(max(1e-12, 1 + a[x, x] - a[y, y] - a[z, z])) * 2; q = [0] * 4; q[x] = s / 4; q[y] = (a[y, x] + a[x, y]) / s; q[z] = (a[z, x] + a[x, z]) / s; q[3] = (a[z, y] - a[y, z]) / s
        o[i] = q
    for f in range(1, len(o)): o[f] *= np.where((o[f] * o[f - 1]).sum(-1, keepdims=True) < 0, -1, 1)
    return o
def record(turn, at, floor, ahead=(0, 0), stands=0):
    """turn: against upright; at: joints; floor: the ankles' height when they stand"""
    leg = np.linalg.norm(at[:, B['RThigh']] - at[:, B['RShin']], axis=1).mean() + np.linalg.norm(at[:, B['RShin']] - at[:, B['RFoot']], axis=1).mean(); arm = np.linalg.norm(at[:, B['RArm']] - at[:, B['RFore']], axis=1).mean() + np.linalg.norm(at[:, B['RFore']] - at[:, B['RHand']], axis=1).mean(); o = [None] * 9; ch = T(turn[:, B['Chest']]); q = quats(turn[:, TRUNK]); rows = []
    hips = at[:, B['Hips']] - [ahead[0], 0, ahead[1]]; limbs = []
    for s in 'RL':
        a, e, h = (at[:, B[s + n]] for n in ('Arm', 'Fore', 'Hand')); g = np.einsum('fij,fj->fi', ch, h - a) / arm; d = unit(h - a); p = e - a; p = unit(p - d * (p * d).sum(-1, keepdims=True)); limbs += [g, np.einsum('fij,fj->fi', ch, p)]
    for s in 'RL':
        a, k, f = (at[:, B[s + n]] for n in ('Thigh', 'Shin', 'Foot')); g = (f - [ahead[0], floor, ahead[1]]) / leg; d = unit(f - a); p = k - a; p = p - d * (p * d).sum(-1, keepdims=True); w = np.clip(np.linalg.norm(p, axis=-1, keepdims=True) / (.04 * leg), 0, 1); limbs += [g, unit(unit(p) * w + np.array([0, 0, 1.]) * (1 - w))]
    return np.concatenate([(hips - [0, stands, 0]) / leg] + [q.reshape(len(q), -1)] + limbs, 1)
R_FOOT, L_FOOT = slice(3 + 28 + 12, 3 + 28 + 15), slice(3 + 28 + 18, 3 + 28 + 21)
def loop(r, blend=0):
    """Closes a circle: what is over at the end melts into the beginning, or the last frame, which is the first again, goes."""
    if blend == 0: return r[:-1]
    n = len(r) - blend; o = r[:n].copy(); t = (np.arange(blend) / blend)[:, None]; t = t * t * (3 - 2 * t); o[:blend] = r[n:] * (1 - t) + r[:blend] * t; return o
def stepped(r):
    k = int(np.argmax(r[:, R_FOOT.stop - 1])); r = np.roll(r, -k, 0); v = []
    for s in (R_FOOT, L_FOOT): z, y = r[:, s.stop - 1], r[:, s.start + 1]; d = (np.roll(z, -1) - np.roll(z, 1)) * 15; low = y < np.percentile(y, 38); v.append(-np.median(d[low]))
    return r, float(np.mean(v))
q1 = Glb(glob.glob(A + '/quaternius/ual1/*/Unreal-Godot/UAL1_Standard.glb')[0]); q2 = Glb(glob.glob(A + '/quaternius/ual2/*/Unreal-Godot/UAL2_Standard.glb')[0]); clips = []
def quat_clip(g, name, kind): c = g.clip(name); r = record(c['turn'], c['at'], c['rest'][B['RFoot'], 1], (0, 0), c['rest'][B['Hips'], 1]); return r
def blade(g, name, chest):
    """Along the fist, from the little finger's knuckle to the first one's."""
    p = [g.joint(name, f'{f}_01_r') for f in ('index', 'pinky')]; return np.einsum('fij,fj->fi', T(chest), unit((p[0] - p[1]) @ FLIP))
def cut(g, name, first=0, last=None): c = g.clip(name); r = record(c['turn'], c['at'], c['rest'][B['RFoot'], 1], (0, 0), c['rest'][B['Hips'], 1]); return np.concatenate([r, blade(g, name, c['turn'][:, B['Chest']])], 1)[first:last]
def mirrored(r):
    r = r.copy(); o = r.copy(); q = lambda i: slice(3 + 4 * i, 7 + 4 * i); o[:, 0] *= -1
    for i, j in ((0, 0), (1, 1), (2, 2), (3, 3), (4, 4), (5, 6), (6, 5)): o[:, q(i)] = r[:, q(j)] * [1, -1, -1, 1]
    for a, b in ((31, 37), (37, 31), (43, 49), (49, 43)): o[:, a:a + 6] = r[:, b:b + 6] * [-1, 1, 1, -1, 1, 1]
    return o
def add(name, r, speed=0):
    r = r.copy()
    if r.shape[1] == 55: r = np.concatenate([r, np.tile([0., 0, 1], (len(r), 1))], 1)
    [r.__setitem__((slice(None), slice(3 + 4 * i, 7 + 4 * i)), r[:, 3 + 4 * i:7 + 4 * i] / np.linalg.norm(r[:, 3 + 4 * i:7 + 4 * i], axis=1, keepdims=True)) for i in range(7)]; clips.append((name, r.astype('<f4'), speed)); print('%-12s %4d frames, speed %.2f legs a second, hips %.2f, right hand %s, left %s' % (name, len(r), speed, r[:, 1].mean(), np.round(r[0, 31:34], 2), np.round(r[0, 37:40], 2)))
# Rocketbox tells no pose of rest: a man who only stands is upright on the average
still = rocket(A + '/rocketbox/m_idle_neutral_01.max.fbx'); mean = still['r'].mean(0); u, _, vt = np.linalg.svd(mean); up = u @ vt; stands = still['p'][:, B['Hips'], 1].mean(); floor = np.percentile(still['p'][:, [B['RFoot'], B['LFoot']], 1], 20)
def rock(name, goes=False):
    c = rocket(A + '/rocketbox/' + name + '.max.fbx'); t = FLIP @ (c['r'] @ T(up)) @ FLIP; p = c['p'] @ FLIP; h = p[:, B['Hips']]; way = (h[-1] - h[0]) * [1, 0, 1] if goes else np.zeros(3)
    p = p - (np.arange(len(p)) / (len(p) - 1))[:, None, None] * way; mid = p[:, B['Hips']].mean(0); r = record(t, p, floor, (mid[0], mid[2]), stands); leg = np.linalg.norm(p[0, B['RThigh']] - p[0, B['RShin']]) + np.linalg.norm(p[0, B['RShin']] - p[0, B['RFoot']]); return (r, float(np.linalg.norm(way) / leg / ((len(p) - 1) / 30))) if goes else r
def goes(name): r, v = rock(name, True); return stepped(loop(r))[0], v
add('stand', loop(rock('m_idle_neutral_01'), 30)); add('stand2', loop(rock('m_idle_neutral_04'), 30)); add('breathe', loop(rock('m_idle_breathe_02'), 30)); add('about', loop(rock('m_idle_look_around_01'), 30))
add('walk', *goes('m_walk_neutral')); add('run', *goes('m_run_neutral')); add('sprint', *stepped(loop(quat_clip(q1, 'Sprint_Loop', 0))))
add('spell', np.concatenate([quat_clip(q1, n, 0) for n in ('Spell_Simple_Enter', 'Spell_Simple_Shoot', 'Spell_Simple_Exit')])); add('hit', quat_clip(q1, 'Hit_Chest', 0)); add('knock', quat_clip(q2, 'Hit_Knockback', 0)); add('death', quat_clip(q1, 'Death01', 0)); add('cutA', cut(q2, 'Sword_Regular_A', 1)); add('cutB', cut(q2, 'Sword_Regular_B')); add('throw', mirrored(quat_clip(q2, 'OverhandThrow', 0))); add('bash', quat_clip(q2, 'Shield_OneShot', 0))
o = struct.pack('<3i', 0x45564F4D, len(clips), clips[0][1].shape[1])
for n, r, s in clips: o += n.encode().ljust(12, b'\0') + struct.pack('<if', len(r), s) + (np.clip(r, -3.9, 3.9) * 8192).round().astype('<i2').tobytes()
p = os.path.join(OUT, 'StreamingAssets', 'World3D', 'moves.bin'); open(p, 'wb').write(o); print(len(o) // 1024, 'KB')
