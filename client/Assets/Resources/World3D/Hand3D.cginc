// What our own hands, sleeves and held things share: fine noise, relief, what polished metal mirrors, and the soft shadows fingers throw on what they hold.
#ifndef HAND3D
#define HAND3D
#include "Light3D.cginc"
float4 _Tint, _Flash; float4 _CapA[48], _CapB[48]; float4 _Gleam[2], _GleamHue[2]; float4 _Span; // of the rods, which ones are near: from, to; light at a staff's tip and in the ability's thing: where and how far it carries, its colour; fingers, arms, hilts as rounded rods: an end and its thickness, the other end and its thickness

// all of it is reckoned from the eye, not from the world's corner: a thousand tiles out there a number is no longer fine enough for a finger
#define ORIGIN (unity_ObjectToWorld._m03_m13_m23)
float4 onscreen(float3 at) { return mul(UNITY_MATRIX_P, float4(mul((float3x3)UNITY_MATRIX_V, at + (ORIGIN - _WorldSpaceCameraPos)), 1)); }
float3 toward(float3 at) { return normalize((_WorldSpaceCameraPos - ORIGIN) - at); }

float ghost(float4 pos, float solid) { return solid > .99 ? 1 : solid - frac(52.9829189 * frac(dot(floor(pos.xy), float2(.06711056, .00583715)))); }
static float foot; // how many tiles of the surface lie under this pixel
float4 N(float2 p, float f) { return _Noise.SampleLevel(trilinear_repeat_sampler, p * f, max(0, log2(max(foot * f, 1e-6) * 380))); }
#define FINE(period) saturate(1.6 - foot * 3.2 / (period))

/// Noise on the unposed thing from three sides: xyz the slope, w the value
float4 grain(float3 p, float3 b, float f)
{
    float3 w = pow(abs(b), 4) + 1e-4; w /= w.x + w.y + w.z; float e = max(1.6 / (256 * f), foot * .7); float2 x = float2(e, 0), y = float2(0, e); float a0 = N(p.zy, f).r, b0 = N(p.xz, f).r, c0 = N(p.xy, f).r;
    float3 g = w.x * float3(0, N(p.zy + y, f).r - a0, N(p.zy + x, f).r - a0) + w.y * float3(N(p.xz + x, f).r - b0, 0, N(p.xz + y, f).r - b0) + w.z * float3(N(p.xy + x, f).r - c0, N(p.xy + y, f).r - c0, 0); return float4(g / e, a0 * w.x + b0 * w.y + c0 * w.z);
}
/// A relief bends the normal: hx, hy how much higher the next pixel to the right and below is
float3 dent(float3 n, float3 at, float hx, float hy, float most)
{
    float3 dx = ddx(at), dy = ddy(at), r1 = cross(dy, n), r2 = cross(n, dx); float det = dot(dx, r1); float3 s = sign(det) * (hx * r1 + hy * r2); float a = abs(det), l = length(s); if (!(a > 1e-14)) return n; if (l > a * most) s *= a * most / l; return normalize(n - s / a);
}
float3 bend(float3 n, float3 at, float3 own, float3 g) { return dent(n, at, dot(g, ddx(own)), dot(g, ddy(own)), 1.6); }
float2 side(float3 p, float3 b) { float3 a = abs(b); return a.x > a.y && a.x > a.z ? p.zy : a.y > a.z ? p.xz : p.xy; }

/// How open a place is to the sky (x) and to the sun (y) between fingers, arms and hilts
float2 covered(float3 at, float3 n)
{
    float open = 1, sun = 1; float3 from = at + n * .0006; for (int i = (int)_Span.x; i < (int)_Span.y; i++)
    {
        float3 a = _CapA[i].xyz, ba = _CapB[i].xyz - a, pa = at - a; float bb = max(dot(ba, ba), 1e-8), h = saturate(dot(pa, ba) / bb), r = lerp(_CapA[i].w, _CapB[i].w, h); float3 d = ba * h - pa; float l = max(length(d), 1e-4); if (l < r * 7) { float k = r / max(l, r * .9); open *= 1 - saturate(dot(n, d / l) * 1.15 - .05) * k * k * .92; }
        float3 oa = from - a; float od = dot(oa, _SunDir), db = dot(_SunDir, ba), ob = dot(oa, ba), t = max((-od * bb + db * ob) / max(bb - db * db, 1e-7), 1e-4), u = saturate((ob + t * db) / bb); t = max(dot(a + ba * u - from, _SunDir), 1e-4); float far = length(a + ba * u - from - _SunDir * t) - lerp(_CapA[i].w, _CapB[i].w, u) * .90; float s = saturate(far * 9 / t + .5); sun = min(sun, s * s * (3 - 2 * s));
    }
    return float2(open, sun);
}

/// What a thing held close to the eye mirrors besides the shared sky and land: clouds, patches of ground, the sun's own disc, lamps and magic near it
float3 glossed(float3 r, float rough)
{
    float up = r.y, level = 1 + rough * 6.5; bool under = _Haze.a > 1.5; float2 p = r.xz / (abs(up) + .22); float3 all = mirrored(r, rough);
    float c = _Noise.SampleLevel(trilinear_repeat_sampler, p * .13 + _Time3 * .0015, level).r * .62 + _Noise.SampleLevel(trilinear_repeat_sampler, p * .31, level).a * .38, q = _Noise.SampleLevel(trilinear_repeat_sampler, p * .21 + 3.1, level).r;
    float3 o = up > 0 ? all * (smoothstep(.46, .64, c) * 1.25 - .30) * smoothstep(0, .12, up) : all * (smoothstep(.35, .75, q) - .62) * smoothstep(0, -.12, up); o *= 1 - rough * .7; o += all * .30;
    if (!under) o += _SunCol * pow(saturate(dot(r, _SunDir)), lerp(1400, 14, saturate(rough * 1.7))) * lerp(16, .7, saturate(rough * 2));
    for (int i = 0; i < (int)_L3Count; i++) { float3 l = _L3Pos[i].xyz - _WorldSpaceCameraPos; float w = _L3Pos[i].w, k = dot(l, l); if (k > w * w) continue; float d = saturate(dot(r, l / max(sqrt(k), 1e-3))); o += _L3Col[i].rgb * pow(d, lerp(120, 7, saturate(rough * 1.6))) * 1.5 * (1 - k / (w * w)) / (.6 + k * .4); } return o;
}
/// Light on anything held, with what it mirrors
float3 lit(float3 at, float3 n, float3 v, float3 c, float rough, float metal, float open, float sun, float shadow, float through, float sheen)
{
    float3 near0 = 0; for (int g = 0; g < 2; g++) { float3 l = _Gleam[g].xyz - at; float q = length(l), w = _Gleam[g].w; if (w <= 0) continue; l /= max(q, 1e-3); float fall = 1 / (1 + q * q / (w * w)); float3 h = normalize(l + v); near0 += _GleamHue[g].rgb * fall * (c * (1 - metal) * saturate(dot(n, l) * .75 + .25) + lerp(.05, c, metal) * pow(saturate(dot(n, h)), lerp(90, 8, saturate(rough * 1.5))) * lerp(3.5, .8, saturate(rough * 1.5)) + c * metal * .25 * saturate(dot(n, l) * .6 + .4)); }
    at += ORIGIN; float3 light = near0 * (.35 + .65 * open) + shade(at, n, v, c, rough, metal, open, shadow * sun, through); float nv = saturate(dot(n, v)); if (metal > .2 || rough < .45) { float3 r = reflect(-v, n), f0 = lerp(.045, c, metal), f = f0 + (max(1 - rough, f0) - f0) * pow(1 - nv, 5); light = max(0, light + glossed(r, rough) * f * lerp(open * open, open, metal) * lerp(1, .50, rough) * lerp(1, .45 + .55 * shadow * sun, .5)); }
    light += sheen * c * pow(1 - nv, 3) * (sky(n) * 1.4 + _SunCol * .30 * saturate(dot(n, _SunDir) + .35) * shadow * sun) * open; return light + pow(1 - nv, 3.5) * saturate(n.y * .6 + .5) * _SkyCol * .20 * open * (.25 + c);
}

// ---- leather and steel, on hands and arms alike

struct Look { float3 c, n, emit; float rough, metal, open, through, sheen; };
void leather(inout Look k, float3 at, float3 own, float3 b, float ridge, float hollow)
{
    float4 f = grain(own, b, 9), g = grain(own + 5, b, 34), w = grain(own + 2, b, 3); float cell = N(side(own, b), 52).g; k.n = bend(k.n, at, own, f.xyz * .0011 + g.xyz * .00034 * FINE(.012) + w.xyz * .0030); k.c *= (.62 + .62 * w.w) * lerp(1, .80 + .35 * cell, FINE(.010)); k.c = lerp(k.c, k.c * 1.9 + .020, saturate(ridge * 1.1) * .65 + smoothstep(.62, .82, f.w) * .12); k.c *= 1 - hollow * .62; k.rough = lerp(.60, .40, saturate(ridge)) + .22 * (g.w - .5); k.open *= 1 - .5 * hollow; k.sheen = .05;
}
/// Vines and bands cut into a round shaft. How deep
float chased(float3 p)
{
    float a = atan2(p.z, p.x) / 6.2832, y = p.y / .030, row = floor(y), f = frac(y) - .5; float vine = abs(frac(a * 3 + .16 * sin(y * 6.2832) + row * .5) - .5) * 2, leaf = length(float2((frac(a * 6 + row * .5) - .5) * 1.5, f * 1.5)) - .34, band = abs(abs(f) - .44); return saturate(1 - abs(vine - .5) * 9) * step(abs(f), .38) * .8 + saturate(1 - abs(leaf) * 16) * step(abs(f), .38) * .7 + saturate(1 - band * 34);
}
void steel(inout Look k, float3 at, float3 own, float3 b, float ridge, float hollow, bool gold)
{
    // cast and polished: smooth where it is whole, dull in the grooves, rubbed bright on the edges, a few dents and hair-fine scratches
    float4 f = grain(own, b, 3), g = grain(own * float3(1, 9, 1) + 2, b, 14), h = grain(own * float3(7, 1, 1) + 9, b, 11), d = grain(own + 4, b, 21); float stain = smoothstep(.66, .86, f.w) * (gold ? .10 : .30) + smoothstep(.70, .84, d.w) * (gold ? .04 : .16), dirt = saturate(hollow * 1.7 + stain - ridge * .8);
    float scratch = max(smoothstep(.76, .82, g.w), smoothstep(.77, .84, h.w)) * FINE(.012); k.n = bend(k.n, at, own, f.xyz * (gold ? .0007 : .0014) + (g.xyz * float3(1, 9, 1) + h.xyz * float3(7, 1, 1)) * .000022 * FINE(.02)); k.c = k.c * lerp(.94, 1.20, saturate(ridge)) + saturate(ridge) * .05; k.c *= 1 - .74 * dirt; k.c = lerp(k.c, k.c * (gold ? float3(.72, .60, .42) : float3(1.05, .78, .58)), dirt * .7); k.rough = saturate(lerp(gold ? .17 : .23, .66, dirt) + .06 * (f.w - .5) - .05 * ridge + .10 * scratch); k.metal = 1 - .55 * dirt; k.open *= 1 - .55 * hollow;
}
/// A blade: polished along its length, hollow ground, so that sky and snow slide over it; hair-fine scratches, a nick here and there in the edge
float ground(float3 p, bool bevel) { float nick = bevel ? smoothstep(.88, .97, N(float2(p.y * .31 + p.x, .37), 17).g) * .00045 : 0; return -p.z * p.z * (bevel ? 7 : 4.5) + (N(float2(p.y * .6, p.z * .3 + p.x), 1.7).r - .5) * .0032 - nick - smoothstep(.80, .87, N(float2(p.y * .5 + p.z * 1.6, p.z * 5 - p.y * .12), 15).b) * .00007; }
void blade(inout Look k, float3 at, float3 p, float ridge, float hollow, bool bevel)
{
    float h = ground(p, bevel); k.n = dent(k.n, at, ground(p + ddx(p), bevel) - h, ground(p + ddy(p), bevel) - h, .55); float hair = N(float2(p.z + p.x * .3, p.y * .022), 58).r, worn0 = N(float2(p.y, p.z * 2), 5.2).a, stain = smoothstep(.68, .86, worn0) * (bevel ? .06 : .22);
    k.c *= (bevel ? 1.12 : .86 + .22 * hair) * (1 - .6 * hollow) * (1 - stain * .6); k.rough = (bevel ? .06 : .17 + .11 * hair) + stain * .5 + .3 * hollow; k.metal = 1 - stain * .3; k.open *= 1 - .5 * hollow;
}
/// A board: long fibres, year rings that bow round knots, pores, scratches, and the dirt of hands
void timber(inout Look k, float3 at, float3 own, float3 b, float ridge, float hollow, float size)
{
    float2 q = side(own, b) / size; float bow = (N(q * float2(1, .22), 3.1).r - .5) * .055 + (N(q * float2(1, .12), 9).a - .5) * .010; float knot = smoothstep(.80, .95, N(q * float2(1, .45) + .31, 4.7).g); float x = q.x + bow + knot * .008; float ring = abs(frac(x * 95) - .5) * 2, late = smoothstep(.55, .95, ring); float4 fibre = N(float2(x, q.y * .035), 47), pore = N(float2(x, q.y * .09), 96);
    float scratch = smoothstep(.80, .86, N(float2(q.y * .8 + q.x * .35, q.x * .10 - q.y * .03) + .6, 21).b) * FINE(.006); k.c *= lerp(1, .70, late * FINE(.020)) * (.84 + .32 * fibre.r) * lerp(1, .62 + .6 * pore.g, FINE(.008) * .7) * (.80 + .40 * N(q, 2.3).a) * lerp(1, .45, knot); k.c = lerp(k.c, k.c * 1.7 + .012, saturate(scratch * .7 + ridge * .55)); k.c *= 1 - hollow * .6;
    float h0 = -late * .00016 - pore.g * .00006; k.n = dent(k.n, at, ddx(h0), ddy(h0), .5); k.rough = .62 + .10 * late; k.open *= 1 - .4 * hollow;
}
#endif
