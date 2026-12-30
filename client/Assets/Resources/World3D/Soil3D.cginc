// What the ground is made of, for everything that needs to know. The maps repeat every 64 tiles.
#ifndef SOIL3D
#define SOIL3D
#include "Light3D.cginc"
#define MAP 64
Texture2D<float4> _Colors, _Kinds, _Plain, _Mean, _Trim;
// _Colors: 32 pixels to a tile, what hands laid. _Kinds: r kind, g how man-made (0 not; 200 its lines run down the map; one less: a rich picture), ba how its picture moves.
// _Plain: r all neighbours are the same land, g everything round it is known, b nobody has seen it (what is there is a guess), a how much the land may swell.
// _Mean: the tile's own colour. _Trim: of cloth the colour of its border, a whether it has one.
SamplerState linear_repeat_sampler;
// tiles: x to the right on the map, y down; in the world z = -y
int3 spot(float2 w) { return int3(((int2)floor(w)) & (MAP - 1), 0); }
int4 kindAt(float2 w) { return int4(_Kinds.Load(spot(w)) * 255 + .5); }
float4 plain(float2 w) { return _Plain.Load(spot(w)); }
float3 colorAt(float2 w) { return _Colors.SampleLevel(linear_repeat_sampler, w / MAP, 0).rgb; }
float3 meanAt(float2 w) { return _Mean.SampleLevel(linear_repeat_sampler, w / MAP, 0).rgb; }
bool wet(int k) { return k == 7 || k == 8 || k == 12; }
bool lined(int4 k) { return k.g == 200 || k.g == 199; } bool rich(int4 k) { return k.g == 254 || k.g == 199; }
float2 ragged(float2 w) { return w + (float2(mixn(w, .5), mixn(w + 9.3, .5)) - .5) * .5; }

/// What lies at a place: one land, or one (top) that thins out over another (low). share: how much of the place round it belongs to the top, 0 to 1.
struct Land { int4 low; int top; float share, water, cloth, rim; float3 cLow, cTop, rug, trim; float2 from; };
static const int layer[14] = { 0, 4, 3, 5, 2, 1, 0, 0, 0, 0, 0, 0, 0, 0 }; // which lies on which: snow on grass on sand on earth on rock
Land landAt(float2 w)
{
    Land l; int4 own = kindAt(w); l.low = own; l.top = own.r; l.share = own.g > 0 ? 0 : 1; l.water = wet(own.r); l.cloth = own.r == 11; l.rim = 0; l.from = w; l.trim = 0; l.cLow = l.cTop = l.rug = own.g > 0 ? _Mean.Load(spot(w)).rgb : meanAt(w); if (_Ab == 5 || plain(w).r > .5) { if (own.r == 11) l.trim = _Trim.Load(spot(w)).rgb; return l; }
    // the nine tiles round it, weighed smoothly: a staircase of tiles becomes a line
    float2 r = own.g > 0 && own.r != 11 ? w + (ragged(w) - w) * .4 : own.r == 11 ? w : ragged(w), f = frac(r), b = floor(r); float3 x = float3(.5 * (1 - f.x) * (1 - f.x), .75 - (f.x - .5) * (f.x - .5), .5 * f.x * f.x), y = float3(.5 * (1 - f.y) * (1 - f.y), .75 - (f.y - .5) * (f.y - .5), .5 * f.y * f.y);
    float s[14]; float3 c[14]; int i; for (i = 0; i < 14; i++) { s[i] = 0; c[i] = 0; } float laid = 0, best = 0, liquid = 0, land = 0, rug = 0, trims = 0; float3 border = 0; int4 under = own; float2 at = w;
    for (i = 0; i < 9; i++)
    {
        float2 q = b + .5 + float2(i % 3 - 1, i / 3 - 1); int4 k = kindAt(q); float g = x[i % 3] * y[i / 3]; float3 m = _Mean.Load(spot(q)).rgb; if (k.r == 0) continue;
        if (k.g > 0) { laid += g; if (k.r == 11) { rug += g; float4 t = _Trim.Load(spot(q)); border += t.rgb * t.a * g; trims += t.a * g; } else if (g > best) { best = g; under = k; at = floor(q) + clamp(w - floor(q), .02, .98); } }
        else { if (wet(k.r)) liquid += g; else land += g; } s[k.r] += g; c[k.r] += m * g;
    }
    l.rim = 1 - liquid / max(1e-4, liquid + land + laid); l.water = own.g > 0 ? 0 : liquid / max(1e-4, liquid + land); l.cloth = own.g > 0 || rug > .45 ? rug / max(1e-4, laid) : 0; l.trim = trims > 0 ? border / trims : 0; if (rug > 0) l.rug = c[11] / s[11];
    if (own.g == 0 && l.water > .5) { int d = 7; for (i = 7; i < 13; i++) if (wet(i) && s[i] > s[d]) d = i; l.low = int4(d, 0, 128, 128); l.top = d; l.cLow = l.cTop = c[d] / max(1e-4, s[d]); return l; }
    int a = 0, z = 0; for (i = 1; i < 7; i++) if (s[i] > s[a]) { z = a; a = i; } else if (s[i] > s[z]) z = i; // the two lands with most of it
    if (laid > 0 && (land > 0 || own.g > 0)) { l.low = best > 0 ? under : own; l.from = best > 0 ? (own.g > 0 && own.r != 11 ? w : at) : w; if (own.g > 0 && own.r != 11) l.low = own; l.cLow = s[l.low.r] > 0 ? c[l.low.r] / s[l.low.r] : l.cLow; l.top = a; l.share = own.g > 0 && land < .02 ? 0 : land / max(1e-4, land + laid); if (a > 0) l.cTop = c[a] / s[a]; return l; }
    if (a == 0) return l; if (z == 0 || s[z] < 1e-4) { l.top = a; l.low = int4(a, 0, 128, 128); l.share = 1; l.cTop = l.cLow = c[a] / s[a]; return l; }
    if (layer[z] > layer[a]) { int t = a; a = z; z = t; } l.top = a; l.low = int4(z, 0, 128, 128); l.share = s[a] / (s[a] + s[z]); l.cTop = c[a] / s[a]; l.cLow = c[z] / s[z]; return l;
}
/// How much snow lies about within three tiles: 0 none to 1
float cold(float2 w) { float s = 0; for (int i = 0; i < 14; i++) { float a = i * 2.39996, d = sqrt((i + .5) / 14) * 3.2; s += kindAt(w + float2(cos(a), sin(a)) * d).r == 3; } return saturate(s / 14 * 2.2); }
/// Which ground one stands on there: for grass and stones
int groundAt(float2 w, out Land l) { l = landAt(w); if (l.water > .4) return 7; if (l.share < .5) return l.low.g > 0 ? 9 : l.low.r; return l.top; }

/// Feet pressed into it: how deep still, 0 to 1
Texture2D<float2> _Tracks;
float trodden(float2 w) { float2 t = _Tracks.SampleLevel(linear_repeat_sampler, w / MAP, 0); return t.x * saturate((40 - abs(_Time3 - t.y)) / 14); }
/// The land swells and sinks a little (Scene3D.Hill is the same sum); water lies lower
float _Steep, _Powder, _Sandy; // how much the land swells; whether snow, whether sand lies about
float hill(float2 w) { return _Steep * (sin(w.x * .41 + sin(w.y * .23) * 1.7) + sin(w.y * .47 + sin(w.x * .31) * 1.4) + .5 * sin(w.x * .93 - w.y * .71)) * .055 * _Plain.SampleLevel(linear_repeat_sampler, w / MAP, 0).a; }
float lift(float2 w) { float l = plain(w).r > .5 ? wet(kindAt(w).r) : landAt(w).water; return hill(w) - smoothstep(.3, .8, l) * .17; }
/// How far toward what nobody has seen
float unseen(float2 at) { float p = plain(at).g; if (p > .5) return 0; float n = 0; float2 r = at + (ragged(at) - at) * 1.6; for (int m = 0; m < 10; m++) { float a = m * 2.39996, d = sqrt((m + .5) / 10) * 2.6; n += plain(r + float2(cos(a), sin(a)) * d).b > .004; } return smoothstep(.02, .85, n / 10); }

// Marks that blows leave: place, size, age 0 to 1; what kind (MagicView's elements) and colour
#define MARKS 40
float4 _Mark[MARKS], _MarkLook[MARKS]; float _MarkCount;
#endif
