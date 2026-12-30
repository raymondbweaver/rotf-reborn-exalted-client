// The light of Exalted's 3D world. All sums are in linear light; Post3D turns the result into screen colours.
#ifndef LIGHT3D
#define LIGHT3D
#ifndef COMPUTE
#include "UnityCG.cginc"
#include "AutoLight.cginc"
#endif

float _Ab; // tests: what to leave out
#define LIGHTS 48
float4 _L3Pos[LIGHTS], _L3Col[LIGHTS]; float _L3Count; // place and reach; colour
float4 _L3Cell[128], _L3Grid; // the land round us in 16 x 16 squares, two to a row: which lights reach into each, as bits, the first 24 and the rest; the grid's corner, squares to a tile, 1 when it is there
/// The lights that can reach a place: so nobody asks all 48 at every pixel
uint2 reaching(float3 at)
{
    uint n = (uint)_L3Count; uint2 all = uint2(n >= 24 ? 0xffffff : (1u << n) - 1, n <= 24 ? 0 : (1u << (n - 24)) - 1); if (_L3Grid.w < .5) return all;
    float2 g = (at.xz - _L3Grid.xy) * _L3Grid.z; if (any(g < 0) || any(g >= 16)) return all; uint k = (uint)g.y * 16 + (uint)g.x; float4 two = _L3Cell[k >> 1]; return all & (uint2)((k & 1) ? two.zw : two.xy);
}
/// The next of them, taken out
int lamp(inout uint2 m) { int i; if (m.x != 0) { i = firstbitlow(m.x); m.x &= m.x - 1; } else { i = 24 + firstbitlow(m.y); m.y &= m.y - 1; } return i; }
float3 _SunDir, _SunCol, _SkyCol, _SoilCol; float3 _Focus; float _Time3, _TilePx, _Sight; float4 _Grey, _Haze; static float _Veil = 0;
Texture2D<float4> _Noise; SamplerState trilinear_repeat_sampler;

float3 lin(float3 c) { return c * (c * (c * .305306 + .682171) + .012523); }
static float _PxHere = 0; // pixels to a tile where we look, if somebody worked it out
float4 T(float2 p, float f) { return _Noise.SampleLevel(trilinear_repeat_sampler, p * f, max(0, log2(512 * f / (_PxHere > 0 ? _PxHere : _TilePx)))); }
float2 turn(float2 p, float a) { float s, c; sincos(a, s, c); return float2(p.x * c - p.y * s, p.x * s + p.y * c); }
float mixn(float2 p, float f) { return (T(p, f).r + T(turn(p, 1.13) + 3.7, f * .73).a) * .5; } // two layers, so nobody sees the pattern repeat
float hash2(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }

/// Clouds drift over the land
float _Clouds; float cloud(float3 at) { if (_Clouds < .5) return 1; return lerp(.42, 1, smoothstep(.36, .58, mixn(at.xz + _Time3 * float2(.55, .3), .021))); }
float3 _Air, _Zenith; // the haze at the horizon and the sky overhead
/// What a surface mirrors: dark ground, a bright horizon, the sky, the glow round the sun; the rougher, the softer
float3 mirrored(float3 d, float rough)
{
    float soft = .04 + rough * .55, s = saturate(dot(d, _SunDir)); float3 up = lerp(_Air * 1.15, _Zenith * .8 + _SkyCol * .35, smoothstep(0, .25 + soft, d.y)), low = lerp(_Air * .5, _SoilCol * .8, smoothstep(0, .12 + soft, -d.y)); return lerp(low, up, smoothstep(-soft, soft, d.y)) + _SunCol * pow(s, lerp(40, 4, rough)) * .25 * (1 - rough);
}
float3 sky(float3 d) { return lerp(_SoilCol, _SkyCol, saturate(d.y * .5 + .5)); }

#ifndef COMPUTE
/// Half there: a part of every pixel's samples, so it looks thin instead of dotted. Every layer of a body takes the same ones, so one does not see into it
uint thin(float4 pos, float solid)
{
    if (solid > .99) return 0xffffffffu; int s = GetRenderTargetSampleCount(), n = (int)(saturate(solid) * s + frac(52.9829189 * frac(dot(floor(pos.xy), float2(.06711056, .00583715))))); if (n <= 0) discard; return (1u << n) - 1;
}
#endif

/// albedo linear; rough 0 mirror to 1 matt; metal 0 or 1; ao how open the place is; shadow of the sun
float3 shade(float3 at, float3 n, float3 v, float3 albedo, float rough, float metal, float ao, float shadow, float through)
{
    shadow *= cloud(at);
    float a = max(rough * rough, .02), a2 = a * a, nv = saturate(dot(n, v)) + 1e-3; float3 f0 = lerp(.04, albedo, metal), diff = albedo * (1 - metal);
    // sun; "through": leaves let some light pass
    float3 h = normalize(_SunDir + v); float nl = dot(n, _SunDir), nh = saturate(dot(n, h)), d = nh * nh * (a2 - 1) + 1, spec = a2 / (d * d) * .25 / max(.1, lerp(saturate(nl) * nv, 1, a) + .05);
    float3 f = f0 + (1 - f0) * pow(1 - saturate(dot(v, h)), 5), c = _SunCol * shadow * (saturate(nl) * (diff + f * min(spec, 24)) + diff * through * (saturate(-nl * .6 + .3)));
    // sky and what it mirrors
    float3 r = reflect(-v, n), fr = f0 + (max(1 - rough, f0) - f0) * pow(1 - nv, 5); c += sky(n) * diff * ao + mirrored(r, rough) * fr * ao * (1 - rough * .55);
    uint2 left = _Ab == 2 ? 0 : reaching(at); [loop] while ((left.x | left.y) != 0)
    {
        int i = lamp(left); float3 l = _L3Pos[i].xyz - at; float q = dot(l, l), reach = _L3Pos[i].w; if (q > reach * reach) continue;
        float dist = sqrt(q), fall = 1 - q / (reach * reach); fall *= fall / (.35 + q); l /= max(dist, 1e-3); nl = saturate(dot(n, l) * .8 + .2); float3 h2 = normalize(l + v); nh = saturate(dot(n, h2)); d = nh * nh * (a2 - 1) + 1; spec = min(a2 / (d * d) * .25, 12);
        c += _L3Col[i].rgb * fall * (nl * diff * lerp(.55, 1, ao) + saturate(dot(n, l)) * f0 * spec * 2.5);
    }
    return c;
}

float4 _Fog; // the fog over what nobody has seen
#ifndef COMPUTE
/// Seen from the ground distance pales into the haze. From above, land nobody has seen lies dim and grey under drifting fog.
float3 mist(float3 c, float3 at)
{
    float2 d = at.xz - _Focus.xz; float dist = length(d); if (_Haze.a > 1.5) return lerp(c, _Haze.rgb, max(smoothstep(6, 15, dist), _Veil * smoothstep(1.5, 6, dist)));
    if (_Haze.a > 0)
    {
        float3 e = normalize(at - _WorldSpaceCameraPos); float far = 1 - exp(-pow(dist / 46, 2.0)), sun = pow(saturate(dot(e, _SunDir)), 5); float3 air = _Haze.rgb * (.92 + .16 * mixn(at.xz + _Time3 * .2, .05)) + _SunCol * sun * .30; return lerp(c, air, saturate(far * lerp(1, 1.12, _Veil)));
    }
    float wisp = mixn(at.xz * .8 + _Time3 * float2(.16, .10), .085) * .65 + mixn(at.xz - _Time3 * float2(.10, -.13), .21) * .35, out1 = smoothstep(14.5, 24, dist + (wisp - .5) * 5), v = max(_Veil, smoothstep(14.5, 18.5, dist)); float3 dim = lerp(dot(c, float3(.3, .55, .15)), c, .45) * _Fog.a;
    c = lerp(c, dim, v); return lerp(c, _Fog.rgb * (.55 + .9 * smoothstep(.3, .75, wisp)), saturate(v * smoothstep(.36, .74, wisp + v * .16) * .75 + out1 * .85));
}
float4 finish(float3 c, float3 at) { c = mist(c, at); if (_Grey.a > 0) c = dot(c, _Grey.rgb).xxx; return float4(c, 1); }
#endif

/// Noise on any surface from three sides: x the value, yz(w) the slope for the normal
float3 bumped(float3 p, float3 n, float f, float deep)
{
    float3 w = pow(abs(n), 4); w /= w.x + w.y + w.z; float e = .6 / (512 * f);
    float4 a0 = T(p.zy, f), b0 = T(p.xz, f), c0 = T(p.xy, f); float h = a0.r * w.x + b0.r * w.y + c0.r * w.z;
    float3 g = float3(0, T(p.zy + float2(0, e * 4), f).r - a0.r, T(p.zy + float2(e * 4, 0), f).r - a0.r) * w.x + float3(T(p.xz + float2(e * 4, 0), f).r - b0.r, 0, T(p.xz + float2(0, e * 4), f).r - b0.r) * w.y + float3(T(p.xy + float2(e * 4, 0), f).r - c0.r, T(p.xy + float2(0, e * 4), f).r - c0.r, 0) * w.z;
    return normalize(n - (g - n * dot(g, n)) * deep / (e * 4) * .02) ;
}
#endif
