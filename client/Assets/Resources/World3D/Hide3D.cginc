// What monsters are made of (Stuff 30 and up in FiguresClay.cs): hides that change from skin to scales to belly plates, wet shells, mossy rock, old bronze, mouths, horns, eyes.
// Read by Figure3D.shader inside its first pass; "own" is a place on the unposed body in tiles, "cells" counts scales round and along it where the model says so.
#define NEAR_(period) saturate(1.6 - foot * 3.2 / (period))
struct Hide { float3 c, n, emit; float rough, metal, through, sheen, glow; };

/// As bend, for a height over the counted scales: dh in tiles a scale
float3 bent(float3 n, float3 at, float2 dh, float2 uv)
{
    float3 dx = ddx(at), dy = ddy(at), r1 = cross(dy, n), r2 = cross(n, dx); float det = dot(dx, r1), hx = dot(dh, ddx(uv)), hy = dot(dh, ddy(uv)); float3 s = sign(det) * (hx * r1 + hy * r2); float a = abs(det), l = length(s); if (!(a > 1e-14)) return n; if (l > a * 1.5) s *= a * 1.5 / l; return normalize(n - s / a);
}
/// Overlapping scales with a keel: x how high, y which one, zw the slope over a scale
float4 scale1(float2 p)
{
    float row = floor(p.y); float4 o = 0; float best = -1; for (int i = 0; i < 2; i++) { float r = row + i; float2 q = float2(frac(p.x + r * .5) - .5, p.y - r); float d = length(float2(q.x * 1.02, max(0, q.y + .12) * .92)), h = 1 - smoothstep(.40, .56, d); if (q.y < .60 && h > 0 && best < 0) { best = h; float keel = 1 - smoothstep(0, .12, abs(q.x)); o = float4(h * (.62 - q.y * .55 + keel * .10), hash2(float2(floor(p.x + r * .5), r)), 0, 0); o.zw = float2(-q.x * 1.6 - sign(q.x) * keel * .55, -.75) * h; } } return o;
}
/// Pits, craters and warts strewn over a surface: x how far from the middle of the nearest (1 its rim), y its number, zw the way to it
float4 warts(float2 p, float share)
{
    float2 c = floor(p), f = p - c; float4 o = float4(9, 0, 0, 0); for (int y = -1; y <= 1; y++) for (int x = -1; x <= 1; x++) { float2 g = float2(x, y), k = c + g; float h = hash2(k), s = hash2(k + 19.7); if (s > share) continue; float2 d = f - g - .5 - (float2(h, frac(h * 17.3)) - .5) * .7; float r = .20 + .26 * frac(h * 7.1), l = length(d) / r; if (l < o.x) o = float4(l, h, d / max(r * l, 1e-3)); } return o;
}
/// Every creature its own shade of its kind
float3 own1(float3 c, float seed) { float a = frac(seed * 7.31), b = frac(seed * 3.17), d = frac(seed * 11.9); c = lerp(c, c.gbr, (a - .5) * .16 * step(.5, a)); c = lerp(c, c.brg, (.5 - a) * .16 * step(a, .5)); c = lerp(dot(c, .333).xxx, c, .80 + .34 * b); return c * (.80 + .40 * d); }

/// Where it was hit: open flesh, green ichor, fresh breaks in stone, dark slime; while a hit still flashes the edges glow
void torn(float code, float3 own, float3 b, inout float3 c, inout float rough, inout float metal, inout float3 emit)
{
    float kind = floor(code / 8), w = (code - kind * 8) / 7; float2 q = side(own, b); float g = N(q + 3.1, .85).r * .72 + N(q, 3.1).a * .28, line1 = lerp(.76, .635, w), hole = smoothstep(line1, line1 + .035, g), lip = smoothstep(line1 - .035, line1, g) * (1 - hole), deep = N(q, 6).r; if (hole + lip < .01) return;
    float3 in1 = kind < .5 ? lerp(float3(.16, .008, .006), float3(.045, .002, .003), deep) : kind < 1.5 ? float3(.055, .040, .012) * (.4 + deep) : kind < 2.5 ? c * 1.9 + .06 : c * .35; c = lerp(c, c * .45, lip); c = lerp(c, in1, hole * .92); rough = lerp(rough, kind > 1.5 && kind < 2.5 ? .9 : .16, hole); metal *= 1 - hole; emit += lip * _Flash.a * (kind < .5 ? float3(3, .35, .10) : float3(2.4, 1.3, .4));
}

Hide hide(int stuff, float3 at, float3 n, float3 v, float3 own, float3 b, float2 raw, float3 c, float3 tone, float size, float glow, float m, float open, float edge)
{
    Hide o; o.emit = 0; o.metal = 0; o.through = 0; o.sheen = 0; o.glow = glow; o.rough = .5; float hollow = saturate(-edge), worn = saturate(edge), seed = _Where.w; float3 at0 = own - seed * 7; bool counted = raw.y > 0; float low = saturate(1 - at0.y / .30);
    if (stuff == 30) // skin, scales, belly
    {
        c = own1(c, seed); tone = own1(tone, seed + .13); float2 uv = raw * float2(64, 512); float4 h = grain(own, b, 1.9), g = grain(own + 4, b, 7); float back = counted ? saturate(edge * 1.7) : smoothstep(.05, .95, -b.z * .8 + b.y * .7 + (h.w - .5) * .8); if (counted) { hollow = 0; worn = 0; }
        float belly = saturate(m * 2 - 1), skin = saturate(1 - m * 2), k, px; float4 f; float3 bn = n;
        // scales, each one there or not where the hide turns into skin
        if (counted) { px = max(length(ddx(uv)), length(ddy(uv))); float cell = foot / max(px, 1e-5); k = saturate(1.7 - px * 2.2); f = scale1(uv); bn = bent(n, at, f.zw * cell * .34 * k * (1 - belly), uv); }
        else
        {
            float z = .036 * size; px = foot / z; k = saturate(1.7 - px * 2.2); float3 w = pow(abs(b), 7); w /= w.x + w.y + w.z; float2 q = own.zy; float3 gx = float3(0, 0, 0); f = 0; [branch] if (k > 0) { if (w.x > .02) { float4 a = scale1(own.zy * float2(1, -1) / z); f += a * w.x; gx += w.x * float3(0, -a.w, a.z); } if (w.y > .02) { float4 a = scale1(own.xz * float2(1, -1) / z); f += a * w.y; gx += w.y * float3(a.z, 0, -a.w); } if (w.z > .02) { float4 a = scale1(own.xy * float2(1, -1) / z); f += a * w.z; gx += w.z * float3(a.z, -a.w, 0); } bn = bend(n, at, own, gx * .34 * k * (1 - belly) * (1 - smoothstep(.35, .9, skin))); }
        }
        float there = 1 - smoothstep(-.12, .12, skin * 1.25 - f.y - (h.w - .5) * .7 - .06), dark = smoothstep(.42, .62, h.w + .22 * back); float3 scales = c * lerp(1, .50 + .95 * f.x + .34 * f.y, k);
        // a snake's saddles down the back, dark with a pale rim, and freckles
        float saddle = counted ? N(float2(uv.y * .045, uv.x * .02) + seed * 5, 1).r : h.w, spot = smoothstep(.49, .60, saddle + .10 * back + (f.y - .5) * .05 * k), rim = smoothstep(.40, .49, saddle + .10 * back) * (1 - spot); scales = lerp(scales, scales * float3(.30, .30, .36), spot * (counted ? .85 : .42)); scales = lerp(scales, scales * 1.5 + tone * .10, rim * .7); scales = lerp(dot(scales, float3(.3, .55, .15)).xxx * float3(1.02, 1, .90), scales, .58); scales *= lerp(1.12, .34, back * .85); scales = lerp(scales, scales * float3(.55, .60, .50), dark * .5);
        float3 flesh = tone * (.72 + .5 * h.w) * (.86 + .28 * g.w), vein = smoothstep(.66, .80, N(side(own, b), 1.9).b); flesh = lerp(flesh, flesh * float3(.62, .56, .60), vein * .55); flesh = lerp(flesh, flesh * float3(.88, .50, .44), hollow * .8); flesh = lerp(flesh, scales * 1.2, .16);
        // belly plates across the body
        float across = counted ? uv.y / 1.7 : own.y / .055, pf = frac(across), pk = saturate(1.6 - fwidth(across) * 2.4), lip = smoothstep(0, .10, pf) * (1 - smoothstep(.80, 1, pf) * .7); float3 plates = tone * float3(1.06, 1.02, .90) * (.62 + .44 * h.w) * lerp(1, .42 + .66 * lip, pk); plates = lerp(plates, plates * scales * 4, .20);
        n = lerp(bn, n, saturate(1 - there + belly * .8)); n = bend(normalize(n), at, own, h.xyz * .010 + g.xyz * .0022); if (belly > .05) { float2 dh = float2(0, (smoothstep(0, .14, pf) * (1 - smoothstep(.14, .3, pf)) * 1.2 - smoothstep(.80, 1, pf) * 2.2)) * pk * belly; if (counted) n = bent(n, at, dh * foot / max(px, 1e-5) * .16, uv); else n = bend(n, at, own, float3(0, dh.y * .16, 0)); }
        c = lerp(flesh, scales, there); c = lerp(c, plates, smoothstep(.10, .80, belly + (f.y - .5) * .35 * k)); float scar = smoothstep(.975, .99, N(own.xy * float2(3.1, .7) + own.z * .6, .9).b); c = lerp(c, float3(.44, .23, .18) * (.6 + .5 * g.w), scar * .75);
        c = lerp(c, c * float3(.42, .37, .32) + float3(.010, .008, .005), low * low * (.35 + .5 * g.w)); c *= 1 - hollow * .45; c = lerp(c, c * 1.5 + .012, worn * .4); float wet = smoothstep(.38, .62, N(own.zx * .9 + own.y, .8).r + .10 * back); o.rough = lerp(lerp(.46, .36, wet), lerp(.34, .13, wet) + .16 * (1 - f.x) * k, there) + .10 * (g.w - .5); o.through = .22 * (1 - there); o.sheen = .10;
        float nv = 1 - saturate(dot(n, v)); c += there * (1 - belly) * c.gbr * nv * nv * .55; // a little oil on the scales
    }
    else if (stuff == 31) // a crab's shell: mottled, warty, grown over, wet at the rims
    {
        c = own1(c, seed); float4 h = grain(own, b, 1.35), g = grain(own + 3, b, 5.5); float2 q = side(own, b); float mott = smoothstep(.40, .62, h.w), fleck = smoothstep(.56, .68, N(q + seed, 3.1).a); float3 base = lerp(c * float3(.40, .34, .40), c * 1.12, mott); base = lerp(base, c * float3(1.25, 1.0, .80) + float3(.05, .035, .015), smoothstep(.55, .75, N(q.yx, .9).g) * .55); base = lerp(base, base * .38, fleck * .55); float under = smoothstep(-.1, -.7, b.y); base = lerp(base, tone * (.7 + .4 * h.w), max(under, saturate(m < .99 ? 1 - m : 0)) * .85);
        float up = smoothstep(-.25, .5, b.y); float4 wa = warts(q / (.030 * size), .75); float wk = saturate(1.7 - foot * 2.4 / (.030 * size)), bump = 1 - smoothstep(.2, 1, wa.x); float3 a = abs(b), wd = a.x > a.y && a.x > a.z ? float3(0, wa.w, wa.z) : a.y > a.z ? float3(wa.z, 0, wa.w) : float3(wa.zw, 0); n = bend(n, at, own, h.xyz * .016 + g.xyz * .0035 - wd * .55 * (wa.x < 1 ? wa.x : 0) * wk * up); base = lerp(base, base * 1.45 + .012, bump * wk * up * .5);
        // barnacles sit in clusters on top
        float z = .085 * size; float4 bar = warts(q / z + 7.3, .34 * smoothstep(.40, .60, N(q + 3, .7).r)); float bk = saturate(1.8 - foot * 2.2 / z), cone = bar.x < 1 ? 1 : 0; if (cone > 0 && b.y > .05) { float hole = 1 - smoothstep(.26, .40, bar.x), rib = .5 + .5 * sin(atan2(bar.w, bar.z) * 9 + bar.y * 6); float3 bc = lerp(float3(.46, .43, .36), float3(.30, .29, .24), rib * .6) * (.7 + .5 * g.w); bc = lerp(bc, .012, hole * .9); float skirt = 1 - smoothstep(.80, 1, bar.x); base = lerp(base, bc, skirt * lerp(.75, 1, bk)); float3 bd = a.x > a.y && a.x > a.z ? float3(0, bar.w, bar.z) : a.y > a.z ? float3(bar.z, 0, bar.w) : float3(bar.zw, 0); n = bend(n, at, own, -bd * (bar.x > .34 ? .85 : -1.2) * bk); }
        float weed = smoothstep(.58, .72, N(q.yx + 11, 1.1).a) * saturate(b.y * 1.5) * hollow; base = lerp(base, float3(.05, .085, .03), max(weed, hollow * .28)); base = lerp(base, base * 1.8 + float3(.05, .02, .01), worn * .5); base *= 1 - hollow * .55; base = lerp(base, base * float3(.62, .56, .46), low * low * .6);
        c = base; float wet = saturate(smoothstep(.42, .60, N(own.zx * .8 + 5, .8).r) + low * .8 + worn * .5); o.rough = lerp(.46, .14, wet) + .10 * (g.w - .5); o.metal = .06; float nv = 1 - saturate(dot(n, v)); c += c.brg * nv * nv * .22;
    }
    else if (stuff == 32) // weathered rock: beds, cracks, broken edges, moss on what looks up
    {
        float4 h = grain(own, b, 1.1), g = grain(own + 6, b, 4.6); float2 q = side(own, b); float bed = N(float2(own.y * 1.7 + .25 * h.w, q.x * .10), 1.6).r, cell = N(q, .95).g, crack = smoothstep(.86, .97, 1 - abs(cell - N(q + 2.3, 1.45).g) * 2); n = bend(n, at, own, h.xyz * .050 + g.xyz * .011); c *= (.55 + .50 * h.w + .32 * (bed - .5)) * (.80 + .4 * g.w); c = lerp(c, c * float3(1.12, .98, .80), smoothstep(.45, .7, bed) * .5); c = lerp(c, c * 1.75 + .035, worn * smoothstep(.3, .6, g.w)); c *= (1 - .62 * crack) * (1 - hollow * .65);
        float moss = size < 1 ? 0 : saturate(smoothstep(.15, .80, n.y + (h.w - .5) * 1.2) * smoothstep(.42, .58, N(own.xz * .9 + own.y * .3, .8).r) + hollow * .35 * h.w); c = lerp(c, float3(.050, .078, .022) * (.55 + 1.1 * g.w), moss * .85); o.rough = lerp(.80, .96, moss); if (glow > 0) { float lava = saturate(smoothstep(.84, .97, 1 - abs(cell - N(q + 2.3, 1.45).g) * 2) * .9 + smoothstep(.70, .84, N(q + own.y * .2, 1.1).b) * .7 + hollow * .7) * (.75 + .35 * sin(_Time3 * 1.7 + own.y * 7)); o.emit = (dot(tone, 1) > .02 ? tone * 5 : float3(4.6, 1.2, .16)) * lava * glow; c *= 1 - lava * .8; o.glow = 0; }
    }
    else if (stuff == 33) // bronze and iron that lay in the ground
    {
        bool warm = c.r > c.b * 1.35; float4 h = grain(own, b, 2.0), g = grain(own + 2, b, 7), l = grain(own * float3(1, 6, 1) + 9, b, 5); n = bend(n, at, own, h.xyz * .016 + g.xyz * .0030 + l.xyz * float3(1, 6, 1) * .00022); float rot = saturate(smoothstep(.44, .66, h.w + .22 * hollow - .30 * worn + (1 - open) * .22) + hollow * .7), pit = smoothstep(.62, .76, g.w) * (1 - worn); float3 crust = warm ? lerp(float3(.070, .150, .120), float3(.060, .046, .026), smoothstep(.40, .62, g.w)) : lerp(float3(.150, .058, .022), float3(.040, .026, .018), smoothstep(.40, .62, g.w));
        c = c * (.62 + .30 * h.w) + worn * .16 * c; c = lerp(c, c * .35, pit * .7); c = lerp(c, crust, rot * .88); o.metal = lerp(.95, .12, rot); o.rough = lerp(.34, .86, rot) + .12 * (g.w - .5) - .08 * worn; float cut = smoothstep(.80, .88, l.w) * (1 - rot); c = lerp(c, c * 1.8 + .04, cut * NEAR_(.03));
    }
    else if (stuff == 34) { float4 h = grain(own, b, 3), g = grain(own + 6, b, 10); n = bend(n, at, own, h.xyz * .012 + g.xyz * .003); c *= (.45 + .6 * h.w) * lerp(.10, 1, smoothstep(.15, .75, open)); o.rough = .14 + .12 * g.w; o.through = .35; o.emit = c * .05; } // the inside of a mouth, wet
    else if (stuff == 35) // horn, claw and tooth: m 0 at the root, 1 at the tip
    {
        float4 h = grain(own * float3(1, .4, 1), b, 4), g = grain(own + 5, b, 14); n = bend(n, at, own, h.xyz * .006 + g.xyz * .0012); float t = smoothstep(.02, .75, m + (h.w - .5) * .35); float3 root = c * float3(.34, .29, .25); c = lerp(root, c, t) * (.72 + .5 * h.w); c = lerp(c, c * float3(.55, .40, .26), smoothstep(.55, .72, g.w) * .5); c = lerp(c, c * 1.5 + .02, worn * .35); c *= 1 - hollow * .5; o.rough = .26 + .22 * (h.w - .3); o.through = .10 * t;
    }
    else if (stuff == 36) // an eye: a slit in a ring of fire, wet
    {
        float2 e = (raw * 65535 - 32768) / 32000; float white = step(1.5, size); e *= lerp(1, 1.75, white); float d = length(e), a = atan2(e.y, e.x); float slit = smoothstep(.02, .09, abs(e.x) * (1.0 + 1.2 * e.y * e.y) - .055 + .10 * max(0, abs(e.y) - .42) * -1), iris = 1 - smoothstep(.72, .82, d), ray = N(float2(a * .8, d * .35) + seed, 1.3).r; float3 deep = c * .25; float3 col = lerp(c * float3(1, .35, .20) * .5, c * 1.3, smoothstep(.75, .15, d)) * (.55 + .9 * ray); o.emit = col * iris * slit * (glow * 1.6 + .10) * (.90 + .12 * sin(_Time3 * 5 + seed * 50)); float3 ball = lerp(float3(.10, .025, .015), lerp(float3(.62, .56, .46), float3(.42, .05, .035), saturate(smoothstep(.60, .74, N(own.xy * .9 + own.z, 1.4).b) + smoothstep(1.1, 1.75, d) * .6)), white); c = lerp(ball, col * .3, iris) * lerp(1, slit, iris); o.rough = .05; o.glow = 0; n = normalize(n + .0);
    }
    else if (stuff == 38) // the skin of a wing: thin, veined, lit from behind
    {
        c = own1(c, seed); float4 h = grain(own, b, 2.2), g = grain(own + 2, b, 8); float2 q = side(own, b); float vein = smoothstep(.74, .92, 1 - abs(N(q + h.w * .12, 1.15).r - N(q * 1.1 + 4, 1.6).g) * 3.2), fine = smoothstep(.62, .78, N(q, 3.6).b); n = bend(n, at, own, h.xyz * .014 + g.xyz * .003); c *= (.62 + .55 * h.w) * lerp(.55, 1.15, m); c = lerp(c, c * float3(.50, .32, .32), vein * .75 + fine * .25); c = lerp(c, tone * .8, .18); o.rough = .42; o.through = .75; o.sheen = .12; float hole1 = smoothstep(.79, .80, N(q + seed * 3, 1.7).a); if (hole1 > .5) discard;
    }
    else // matted fur: clumps, dark back, dried mud
    {
        c = own1(c, seed) * 1.5 + .008; float3 k = float3(1, .26, 1); float4 h = grain(own, b, 1.7), f = grain(own * k + h.xyz * .002, b, 5), g = grain(own * k + 5, b, 16); float back = smoothstep(.0, .95, b.y * .8 - b.z * .3 + (h.w - .5) * .7), bel = saturate(m * 2 - 1); n = bend(n, at, own, (f.xyz * .020 + g.xyz * .0045 * NEAR_(.03)) * k + h.xyz * .020); c = lerp(c, tone, bel * .8 + .25 * smoothstep(.55, .70, h.w)); c *= lerp(.34, 1.50, f.w) * (.78 + .44 * g.w) * (.78 + .4 * h.w); c *= lerp(1, .48, back * .8); c = lerp(c, float3(.050, .036, .022) * (.6 + g.w), low * (.35 + .5 * smoothstep(.4, .6, h.w))); float scar = smoothstep(.975, .99, N(own.xy * float2(3.1, .7) + own.z * .6, .9).b); c = lerp(c, float3(.30, .12, .09), scar * .7); c *= 1 - hollow * .55; o.rough = .74; o.sheen = .55; o.through = .10; float sk = saturate(1 - m * 2); if (sk > 0) { c = lerp(c, tone * (.7 + .5 * h.w), sk); o.sheen *= 1 - sk; o.rough = lerp(.74, .45, sk); }
    }
    o.c = max(c, .004); o.n = n; return o;
}
