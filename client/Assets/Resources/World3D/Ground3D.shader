// The ground: one sheet round the player. Two maps, which repeat every 64 tiles, say what every tile is made of and hold its original pixels;
// everything finer is worked out here: grass, sand, snow, stone, wood, water, lava.
Shader "Exalted/Ground3D"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" }
        CGINCLUDE
        #pragma target 4.5
        #include "Soil3D.cginc"
        /// What hands painted on it, sliding if it moves
        float3 picture(float2 w, int4 k)
        {
            if (k.b != 128 || k.a != 128) w = floor(w) + frac(w + (float2(k.b, k.a) - 128) / 32 * _Time3); return lin(colorAt(w));
        }
        float pebbles(float2 w, float f) { return smoothstep(.66, .84, T(w, f).g) * smoothstep(.45, .62, mixn(w + 5, .33)); }
        /// A line that winds over the land: 1 in its middle
        float rill(float2 w, float f, float wide) { return smoothstep(wide, 0, abs(mixn(w + 51, f) + (T(w, .5).r - .5) * .05 - .5)); }
        /// A drift's crest: rises slowly, falls off on its lee side
        float crest(float2 w) { float2 q = turn(w, .5) * float2(.6, 1.3) + 17; float d = _Noise.SampleLevel(trilinear_repeat_sampler, q * .055, 3.5).r - .53; return smoothstep(-.16, 0, d) * smoothstep(.075, 0, d) * smoothstep(.42, .60, mixn(w + 61, .045)); }
        /// How rough the land itself is, 0 to 1 or so
        float rough(int k, float2 w)
        {
            if (k == 1) return mixn(w, .35) * .7 + T(w, 1.3).r * .22;
            if (k == 2) return (sin(dot(w, float2(4.2, 8.1)) + mixn(w, .28) * 11) * .5 + .5) * .16 + mixn(w, .24) * .6 + T(w, 2.6).r * .05 + pebbles(w, .5) * .06 - rill(w, .045, .05) * .45 * smoothstep(.54, .64, mixn(w + 77, .05)) + crest(w) * .75;
            if (k == 3) return mixn(w, .13) * 1.05 + mixn(w, .45) * .13 + mixn(turn(w, .5) * float2(.30, 1), .30) * .16 + T(w, 1.9).a * .012 + crest(w) * .62; // drifts, combed by the wind
            if (k == 4) return mixn(w, .38) * .6 - rill(w, .06, .045) * .45 + pebbles(w, .42) * .16 + T(w, 1.4).r * .16;
            if (k == 5) { float crack = smoothstep(.80, .93, T(w, .16).b) + smoothstep(.84, .95, T(w, .41).b) * .5, ledge = mixn(w + mixn(w, .6) * .6, .19) * 5; return mixn(w, .27) * .5 + (floor(ledge) + smoothstep(.55, .95, frac(ledge))) * .11 - crack * .22 + T(w, 1.1).r * .16 + pebbles(w, .37) * .1; }
            if (k == 6) return mixn(w, .15) * .25 - smoothstep(.88, .96, T(w, .19).b) * .07;
            return T(w, 1.2).r * .10 + mixn(w, .5) * .08;
        }
        float grown(int k, float2 w)
        {
            return rough(k, w) + (T(w, 5.3).r - .5) * (k == 3 ? .014 : .05);
        }
        /// Boards: four to a tile, two tiles long and staggered. x which board (0 to 1), y how far from its edge in tiles, zw its middle
        float4 board(float2 w, int4 k) { float2 l = lined(k) ? w.yx : w; float row = floor(l.y * 4), at = l.x / 2.1 + hash2(float2(row, 3.7)) * 5, cell = floor(at), fy = frac(l.y * 4), fx = frac(at); float2 mid = float2((cell + .5 - hash2(float2(row, 3.7)) * 5) * 2.1, (row + .5) / 4); return float4(hash2(float2(cell * 1.3, row)), min(min(fy, 1 - fy) / 4, min(fx, 1 - fx) * 2.1), lined(k) ? mid.yx : mid); }
        /// Slabs: rows half a tile high of different lengths
        float4 slab(float2 w) { w += (float2(T(w, .7).r, T(w, .7).a) - .5) * .035; float row = floor(w.y * 3), wide = .42 + .42 * hash2(float2(row, 8.1)), shift = hash2(float2(row, 1.9)) * 7, at = w.x / wide + shift, cell = floor(at), fy = frac(w.y * 3), fx = frac(at); return float4(hash2(float2(cell, row * 1.7)), min(min(fy, 1 - fy) / 3, min(fx, 1 - fx) * wide), (cell + .5 - shift) * wide, (row + .5) / 3); }
        /// Old road in the sand: which slabs are gone, how much sand lies on it
        float gone(float4 b) { return _Sandy * step(.87, hash2(b.zw + 3.3)); }
        float blownSand(float2 w, float low) { return _Sandy * smoothstep(.52, .62, mixn(w + 19, .15) + (T(w, 1.1).g - .5) * .20 + (.45 - low) * .12); }
        float grain(float2 w, int4 k, float who) { float2 l = lined(k) ? w.yx : w; return T(l * float2(.06, 1) + who * 7, .9).r * .5 + T(l * float2(.035, .55) + who * 3, .5).b * .3 + T(l * float2(.05, 1) + who * 5, 3.3).r * .2; }
        float laid(int4 k, float2 w, float2 from)
        {
            if (k.r == 10) { float4 b = board(w, k); return smoothstep(.002, .018, b.y) * .55 + grain(w, k, b.x) * .16 + b.x * .10; }
            if (k.r == 9 && !rich(k)) { float4 b = slab(w); return smoothstep(.004, .035, b.y + (T(w, 1.6).r - .5) * .02) * .6 + T(w, 1.7).r * .12 + b.x * .08 - smoothstep(.88, .97, T(w + b.x * 9, .33).b) * .2 * step(.6, b.x) + _Sandy * (hash2(b.zw + 1.7) - .5) * .35 - gone(b) * smoothstep(.004, .05, b.y) * .75; }
            return dot(colorAt(from), float3(.3, .59, .11)) * .5 + T(w, 1.7).r * .06;
        }
        /// Of the upper land here: x how much shows, y how far in from its edge (below 0: outside)
        float2 over(Land l, float2 w, float low)
        {
            if (l.share >= .999) return 1; if (l.share <= .001) return float2(0, -1); float e = min(1, 5 * l.share * (1 - l.share)), d = (l.share - .5) * 2 + ((mixn(w, .55) - .5) * 1.1 + (T(w, .8).r - .5) * .35 - (low - .45) * (l.low.g > 0 ? .28 : .55)) * e; return float2(smoothstep(-.06, .22, d), d);
        }
        static const float rise[14] = { .2, .36, .19, .34, .36, .36, .36, .3, .3, .3, .3, .3, .3, .3 }; // how rough each is
        static const float bulk[14] = { 0, .055, .045, .105, .02, 0, 0, 0, 0, 0, 0, 0, 0, 0 }; // how thick it lies
        /// How high the surface is, in tiles; more: x how much of the upper land shows, y how deep in it we are, z of the carpet
        float surface(float2 w, Land l, out float3 more)
        {
            float low = l.low.g > 0 ? laid(l.low, w, l.from) : grown(l.low.r, w), h = low * (l.low.g > 0 ? .045 : rise[l.low.r]); more = 0;
            if (l.cloth > 0) { more.z = smoothstep(.485, .515, l.cloth + (T(w, 2.3).r - .5) * .01); h = lerp(h, .03 + smoothstep(.5, .56, l.cloth) * .035, more.z); low = lerp(low, .3, more.z); }
            if (l.top != l.low.r || l.low.g > 0) { more.xy = over(l, w, low); if (more.y > -1) h = lerp(h, grown(l.top, w) * rise[l.top] + smoothstep(-.06, .5, more.y) * smoothstep(1, .45, more.y) * bulk[l.top] + (l.low.g > 0 ? .02 * smoothstep(1, .5, more.y) : 0), more.x); }
            return h;
        }
        float surface(float2 w) { float3 m; Land l = landAt(w); return surface(w, l, m); }
        float wave(float2 w) { float t = _Time3; return T(w + float2(t * .11, t * .05), .23).r * .6 + T(turn(w, .8) - float2(t * .09, -t * .07), .37).a * .4 + T(w - float2(t * .2, t * .13), .95).r * .12; }

        struct Skin { float3 c; float rough, ao; };
        Skin wild(int k, float2 at, float3 c, float h)
        {
            Skin s; s.rough = .92; s.ao = 1; if (_Ab == 7) { s.c = c * c; return s; } float big = mixn(at, .045), mid = mixn(at, .2); float3 tone = .80 + .40 * mid; c = lerp(dot(c, float3(.3, .59, .11)), c, 1.05); c = lin(saturate(min(c, k == 3 ? .74 : .82)));
            if (k == 1) { c = lerp(c, float3(.096, .138, .044) * (dot(c, .33) * 2.6 + .4), .66); tone = lerp(float3(.5, .68, .45), float3(1.45, 1.3, .8), saturate(h * 1.2 - .12 + (big - .5) * 1.3)); tone *= lerp(1, float3(1.35, 1.05, .62), smoothstep(.50, .68, mixn(at + 43, .06)) * .75); s.ao = saturate(.3 + h * .95); }
            else if (k == 2) { c = lerp(c, dot(c, float3(.35, .5, .15)) * float3(1.16, .98, .74), .7); tone = lerp(float3(.66, .67, .74), float3(1.14, 1.08, .98), saturate(h * 1.1 + (big - .5) * 1.8)); tone *= lerp(1, float3(.86, .74, .62), smoothstep(.56, .72, mixn(at + 31, .07)) * .6); }
            else if (k == 3) { tone = lerp(float3(.70, .81, 1.0), 1.04, saturate(h * .95 + (big - .5) * .6)); s.rough = .6; s.ao = saturate(.55 + h * .6); c += pow(T(at, 3.1).g, 24) * .3; }
            else if (k == 4) { tone = lerp(.66, 1.25, saturate(h * 1.1 + (big - .5))); s.ao = saturate(.5 + h * .7); tone = lerp(tone, float3(1.2, 1.15, 1.1), pebbles(at, .42) * .6); }
            else if (k == 5) { float scree = smoothstep(.50, .64, mixn(at + 11, .085)); tone = lerp(float3(.45, .46, .52), float3(1.5, 1.42, 1.3), saturate(h * 1.15 + (big - .5) * 1.5)); c = lerp(c, dot(c, .333) * float3(1.12, 1.08, 1.05), .55); tone *= lerp(.86, 1.42, scree); tone = lerp(tone, dot(tone, .333) + (T(at, 2.1).g - .5) * .9, scree * .55); s.ao = saturate(.35 + h); s.rough = .78; float lichen = smoothstep(.60, .74, mixn(at + 17, .5)) * smoothstep(.35, .6, big); tone = lerp(tone, tone * float3(1.15, 1.25, .8), lichen * .7); }
            else if (k == 6) { s.rough = .12; tone = lerp(.75, 1.2, h * 2); }
            s.c = c * tone; return s;
        }
        Skin made(int4 k, float2 at, float2 from, float h)
        {
            Skin s; s.ao = 1; s.rough = .5; float mid = mixn(at, .2), worn = mixn(at, .33); float3 pic = picture(from, k);
            if (k.r == 10)
            {
                float4 b = board(at, k); float g = grain(at, k, b.x), gap = smoothstep(.001, .014, b.y); float3 own = lin(_Mean.Load(spot(kindAt(b.zw).r == 10 ? b.zw : from)).rgb); if (rich(k)) own = lerp(own, pic, .7); own = lerp(dot(own, .333), own, .56) * .78;
                s.c = own * lerp(.62, 1.22, b.x) * lerp(float3(.62, .56, .50), float3(1.28, 1.24, 1.16), g) * lerp(.82, 1.12, mid) * lerp(1, float3(1.06, .98, .88), hash2(b.zw)); s.c = lerp(s.c, s.c * float3(.50, .43, .37), smoothstep(.50, .74, mixn(at + 7, .13)) * .7); s.c *= lerp(.12, 1, gap); s.ao = lerp(.3, 1, smoothstep(0, .03, b.y)); s.rough = lerp(.72, .42, smoothstep(.4, .7, worn)) + g * .15;
                float2 l = lined(k) ? at.yx : at, m = lined(k) ? b.wz : b.zw; float2 nail = float2(1.05 - abs(l.x - m.x) - .06, abs(abs(l.y - m.y) - .065)); s.c *= lerp(.25, 1, smoothstep(.008, .014, length(nail)));
            }
            else if (k.r == 9 && !rich(k))
            {
                float4 b = slab(at); float gap = smoothstep(.004, .024, b.y + (T(at, 1.6).r - .5) * .02), crack = smoothstep(.90, .96, T(at + b.x * 9, .33).b) * step(.6, b.x); float3 own = lin(_Mean.Load(spot(kindAt(b.zw).r == 9 ? b.zw : from)).rgb); own = lerp(dot(own, .333), own, .85);
                s.c = own * lerp(.74, 1.2, b.x) * lerp(.78, 1.18, T(at, 1.7).r) * lerp(.82, 1.14, mid); s.c = lerp(own * .22 * float3(1, .95, .85), s.c, gap) * lerp(1, .4, crack); s.ao = lerp(.45, 1, smoothstep(0, .06, b.y)); s.rough = lerp(.85, .38, smoothstep(.38, .7, worn) * gap);
                if (_Sandy > .5)
                {
                    // bleached, uneven, some gone, sand over it
                    float3 sand = float3(.46, .345, .205) * lerp(.72, 1.12, mixn(at, .24)) * lerp(.9, 1.1, T(at, 2.6).r); s.c = lerp(dot(s.c, .333) * float3(1.12, 1, .84), s.c, .50) * lerp(.62, 1.22, hash2(b.zw + 5.1)); float chip = smoothstep(.62, .72, T(at + b.x * 5, .8).b) * smoothstep(.10, .0, b.y); s.c *= 1 - .45 * chip;
                    float lies = max(max(blownSand(at, h * 22), gone(b)), (1 - gap) * .8); s.c = lerp(s.c, sand * lerp(1, .62, gone(b) * (1 - smoothstep(.0, .09, b.y))), lies); s.rough = lerp(max(s.rough, .62), .95, lies);
                }
            }
            else { s.c = lerp(dot(pic, .333), pic, .88) * lerp(.76, 1.2, T(at, 1.7).r) * lerp(.82, 1.14, mid); s.rough = lerp(.7, .35, smoothstep(.4, .7, worn)); }
            return s;
        }
        Skin woven(Land l, float2 at, int4 own)
        {
            Skin s; float t = saturate((l.cloth - .5) * 2); float3 main = lin(l.rug), rim = lin(l.trim); rim = lerp(dot(rim, float3(.4, .5, .1)) * float3(1.12, .86, .42), rim, rim.b > .3 ? 1 : .25) * .8; main = lerp(dot(main, .333), main, .80) * float3(.60, .52, .56); bool edged = dot(l.trim, 1) > .01;
            float2 q = at * 2; float2 f = abs(frac(q) - .5), g = abs(frac(q + .5) - .5); float leaf = smoothstep(.02, -.02, abs(length(f) - .27) - .035) + smoothstep(.02, -.02, length(g) - .11); s.c = main * (1 - .24 * saturate(leaf)); // a damask in its own colour
            if (rich(own) && own.r == 11 && t > .9) s.c = lerp(s.c, picture(at, own), .75 * smoothstep(.9, .99, t));
            if (edged) { float2 m = frac(at * 4) - .5; float knot = smoothstep(.05, -.05, abs(m.x) + abs(m.y) - .30), band = smoothstep(.10, .13, t) * smoothstep(.62, .59, t), line1 = smoothstep(.72, .74, t) * smoothstep(.80, .78, t); s.c = lerp(s.c, lerp(rim, main * .35, knot * .85), band); s.c = lerp(s.c, rim * .9, line1); }
            s.c *= lerp(.35, 1, smoothstep(0, .06, t)); float px = _PxHere > 0 ? _PxHere : _TilePx, seen = saturate(px / 260 - .35); float2 th = frac(at * 46) - .5; s.c *= lerp(1, .62 + .75 * saturate(1 - 2 * abs((frac(floor(at.x * 46) * .5 + floor(at.y * 46) * .5) < .25 ? th.x : th.y))), seen); // threads
            float use = smoothstep(.54, .74, mixn(at + 3, .17)); s.c = lerp(s.c, lerp(dot(s.c, .333), s.c, .6) * 1.35, use * .5); s.c *= lerp(.70, 1.14, mixn(at, .3)) * lerp(.85, 1.12, T(at, 2.2).r); s.rough = .97; s.ao = 1; return s;
        }

        float heap(float2 w, float by) { return by * .95 + mixn(w + 19, .33) * .42 + (T(w, 1.3).g - .5) * .16; } float body3(float o) { return smoothstep(.84, 1.15, o) * .11; }
        /// Everything about dry land at a place that stays as it is: its stuff, its slopes, what feet press into
        void cooked(float2 at, Land l, int4 own, float e, out Skin k, out float2 s, out int feet)
        {
            float3 more; float h = surface(at, l, more), hx, hy; [branch] if (_Ab == 3) hx = hy = h; else [branch] if (plain(at).r > .5 && own.g == 0) { float a = rise[l.low.r]; hx = grown(own.r, at + float2(e, 0)) * a; hy = grown(own.r, at + float2(0, e)) * a; } else { hx = surface(at + float2(e, 0)); hy = surface(at + float2(0, e)); }
            s = float2(hx - h, hy - h) / e; 
            if (l.low.g > 0) k = made(l.low, at, l.from, h); else k = wild(l.low.r, at, l.cLow, grown(l.low.r, at));
            if (more.z > 0) { Skin r = woven(l, at, own); k.c = lerp(k.c, r.c, more.z); k.rough = lerp(k.rough, r.rough, more.z); k.ao = lerp(k.ao, 1, more.z); } else if (l.cloth > 0) k.ao *= lerp(1, .45, smoothstep(.38, .49, l.cloth)); // the shadow at its hem
            if (l.low.g == 0 && (l.low.r == 1 || l.top == 1)) { float chill = cold(at) * smoothstep(.25, .6, mixn(at + 5, .4) + cold(at) * .5); if (l.low.r == 1) { k.c = lerp(k.c, float3(.155, .125, .055) * (.6 + .8 * mixn(at, .5)), chill * .9); k.c = lerp(k.c, float3(.50, .54, .60), smoothstep(.55, .95, cold(at) * .8 + (T(at, .9).g - .5) * .9) * .8); } }
            feet = l.low.g > 0 ? 0 : l.low.r;
            if (more.y > -1 && (l.top != l.low.r || l.low.g > 0))
            {
                Skin t = wild(l.top, at, l.cTop, grown(l.top, at)); float near = smoothstep(-.75, 0, more.y), dust = near * (l.top == 1 ? .25 : 1) * smoothstep(.62, .30, T(at, .85).r + (l.low.g > 0 ? .25 : .15) * (h * 6 - .5)) * smoothstep(.34, .62, T(at, 1.2).g + near * .22);
                k.c *= lerp(1, l.top == 3 ? .52 : .8, near * (1 - dust)); k.rough = lerp(k.rough, l.top == 3 ? .30 : k.rough, near); k.ao *= lerp(1, .6, smoothstep(-.3, 0, more.y)); // melt water and shade at the foot of it
                float a = max(more.x, dust * .8); k.c = lerp(k.c, t.c, a); k.rough = lerp(k.rough, t.rough, a); k.ao = lerp(k.ao, t.ao, a); if (more.x > .5) feet = l.top;
            }
            if (_Powder > .5 && l.low.g > 0 && more.z < .9 && more.x < .99)
            {
                // snow the wind has carried onto the boards: heaped where the real snow is near, in the cracks a little farther, swept where people walk
                float by = cold(at); [branch] if (by > .05)
                {
                    float o = heap(at, by), lies = smoothstep(.86, .93, o), crack = smoothstep(.030, .010, h) * smoothstep(.35, .65, by) * .8; float2 lean = float2(body3(heap(at + float2(.02, 0), by)) - body3(o), body3(heap(at + float2(0, .02), by)) - body3(o)) / .02; s = lerp(s, lean, lies); k.ao *= 1 - .45 * smoothstep(.70, .88, o) * (1 - lies);
                    k.c = lerp(k.c, float3(.50, .54, .60), max(lies, crack)); k.rough = lerp(k.rough, .65, max(lies, crack)); k.ao = lerp(k.ao, 1, lies);
                }
            }
            if (l.low.g == 0 && (l.low.r == 4 || l.low.r == 5))
            {
                // rain and melt water stand in the hollows and shine
                float lie = mixn(at + 23, .075) * .6 + mixn(at + 9, .26) * .4 + (l.low.r == 4 ? rill(at, .06, .045) * .07 : 0), dry = (1 - more.x) * (1 - more.z), damp = smoothstep(.52, .62, lie), pool = smoothstep(.625, .642, lie + (T(at, 1.7).r - .5) * .02) * dry, moist = damp * dry;
                k.c *= 1 - .38 * moist; k.rough = lerp(k.rough, .42, moist * .8); k.c = lerp(k.c, k.c * .55 + float3(.050, .060, .074), pool); k.rough = lerp(k.rough, .07, smoothstep(.25, .75, pool)); k.ao = lerp(k.ao, 1, pool); s *= 1 - .96 * smoothstep(.25, .7, pool);
            }
            float shore = smoothstep(.04, .45, l.water); if (own.g == 0) { k.rough = lerp(k.rough, .22, shore * .85); k.c *= lerp(1, .5, shore); }
        }
        /// What one sees only with the nose near it: crumbs, grit, small stones sunk in, each with a light and a dark side
        void closely(float2 at, int feet, float near, float3 v, inout Skin k, inout float2 s, out float glint)
        {
            glint = 0; float4 a = T(at, 6.1), b = T(turn(at, .7), 15); float wetness = smoothstep(.35, .12, k.rough), dry = near * (1 - wetness); if (feet == 3)
            {
                float4 c = T(at, 2.7); s += dry * ((c.ra - .5) * .42 + (a.ra - .5) * .34 + (b.ra - .5) * .30); k.c *= lerp(1, .84 + .30 * a.g, dry); k.ao *= lerp(1, saturate(.72 + .55 * c.r), dry); float2 cell = floor(at * 150); float who = hash2(cell); glint = near * step(.965, who) * pow(saturate(1 - abs(frac(who * 91 + dot(v.xz, float2(5.3, 7.9)) + v.y * 6.1) - .5) * 7), 2); return;
            }
            s += dry * ((a.ra - .5) * .60 + (b.ra - .5) * .42); k.c *= lerp(1, feet == 2 ? (.84 + .30 * a.g) * (.88 + .24 * b.g) : (.62 + .72 * a.g) * (.80 + .40 * b.g), dry); k.ao *= lerp(1, saturate(.6 + .75 * a.r), dry); if (feet == 1 || dry < .02) return;
            float beds = smoothstep(.44, .64, mixn(at + 5, .33)) * (feet == 2 ? .30 : .48) + (feet == 5 ? .20 : feet == 2 ? .012 : .05); [unroll] for (int layer1 = 0; layer1 < 2; layer1++)
            {
                float f = layer1 == 0 ? 5.5 : 13; float2 q = at * f + layer1 * 7.7, id = floor(q); float best = 9, who = 0; float2 to = 0; [unroll] for (int j = 0; j < 9; j++) { float2 c = id + float2(j % 3 - 1, j / 3 - 1); float h = hash2(c + 3.1); if (h > beds) continue; float2 d = q - c - .5 - (float2(hash2(c + 11), hash2(c + 23)) - .5) * .6; float turn1 = h * 40, sn, cs; sincos(turn1, sn, cs); d = float2(d.x * cs - d.y * sn, (d.x * sn + d.y * cs) * (1.15 + .7 * hash2(c + 37))); float r = length(d) / (.20 + .26 * hash2(c + 5)) + (T(at + h * 9, f * .35).g - .5) * .5; if (r < best) { best = r; who = hash2(c + 41); to = q - c - .5; } }
                float edge = saturate(1.5 / f * _PxHere * .12), inside = smoothstep(1.04, .90, best) * dry * edge, dirt = smoothstep(1.55, 1, best) * (1 - inside) * dry * edge; k.ao *= 1 - .50 * dirt; float3 tone = lerp(float3(.10, .092, .085), float3(.30, .27, .235), who) * (.7 + .6 * a.b) * (feet == 2 ? float3(1.5, 1.22, .86) : 1); k.c = lerp(k.c * (1 - .35 * dirt), tone, inside * .92); s = lerp(s, -to * smoothstep(.35, 1, best) * 2.1 + (b.ra - .5) * .30, inside * .9); k.rough = lerp(k.rough, .62, inside);
            }
        }
        SamplerState sampler_Cooked1; Texture2D<float4> _Cooked1, _Cooked2; float _Cook; // the land as Bake left it: colour and roughness (water: its colour and how near the bank); slopes, openness, water
        float2 coded(float2 s) { return sign(s) * sqrt(saturate(abs(s) / 2)) * .5 + .5; } float2 decoded(float2 c) { c = c * 2 - 1; return sign(c) * c * c * 2; }
        float low(float2 w) { if (_Cook < .5) return lift(w); return hill(w) - smoothstep(.3, .8, _Cooked2.SampleLevel(trilinear_repeat_sampler, w / MAP, 2).w) * .17; }
        ENDCG
        Pass
        {
            Tags { "LightMode" = "ForwardBase" }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight
            struct v2f { float4 pos : SV_POSITION; float3 at : TEXCOORD0; SHADOW_COORDS(1) };
            struct appdata { float4 vertex : POSITION; };
            v2f vert(appdata v) { v2f o; float3 at = mul(unity_ObjectToWorld, v.vertex).xyz; at.y = low(float2(at.x, -at.z)); o.at = at; o.pos = mul(UNITY_MATRIX_VP, float4(at, 1)); TRANSFER_SHADOW(o); return o; }

            float4 frag(v2f i) : SV_Target
            {
                float2 at = float2(i.at.x, -i.at.z); float2 px2 = float2(length(ddx(at)), length(ddy(at))); _PxHere = clamp(1 / sqrt(max(px2.x * px2.y, 1e-9)), 4, 4000); int4 own = kindAt(at); _Veil = _Ab == 4 ? 0 : unseen(at); if (own.r == 0) { _Veil = 1; return finish(_Fog.rgb * .3, i.at); }
                if (_Ab == 1) return finish(lin(meanAt(at)) * .5, i.at);
                bool stored = _Cook > .5 && _Ab != 8 && own.b == 128 && own.a == 128 && (_Haze.a <= 0 || dot(at - float2(_Focus.x, -_Focus.z), at - float2(_Focus.x, -_Focus.z)) > 20); float4 stuff = 0, form = 0; if (stored) { stuff = _Cooked1.Sample(sampler_Cooked1, at / MAP); form = _Cooked2.Sample(sampler_Cooked1, at / MAP); }
                Land l; [branch] if (!stored || form.w > .5 && own.g == 0) l = landAt(at); else { l = (Land)0; l.low = own; l.top = own.r; } float3 v = normalize(_WorldSpaceCameraPos - i.at), n = float3(0, 1, 0); UNITY_LIGHT_ATTENUATION(shadow, i, i.at); float e = max(_Haze.a > 0 ? .007 : .016, 1.6 / _PxHere); float2 g;
                if (l.water > .5 && own.g == 0)
                {
                    int k = l.low.r; g = float2(wave(at + float2(e * 3, 0)) - wave(at), wave(at + float2(0, e * 3)) - wave(at)) / (e * 3); n = normalize(float3(-g.x * .24, 1, g.y * .24)); float bank = 1 - l.water; float3 c = lin(l.cLow);
                    if (k == 8)
                    {
                        // Lava: black crust over a glow
                        float crust = smoothstep(.42, .62, mixn(at + _Time3 * .03, .3) * .7 + T(at + mixn(at, .4) * .5 - _Time3 * .02, .33).g * .35), heat = pow(1 - crust, 2); n = normalize(float3(-g.x * .3 - ddx(crust), 1, g.y * .3)); float3 b = shade(i.at, n, v, .025, .6, 0, 1, shadow, 0) * crust;
                        return finish(b + float3(3.4, .75, .08) * heat * (1.1 + .3 * sin(_Time3 * 1.3 + at.x)) + float3(1.2, .16, .01) * (1 - crust), i.at);
                    }
                    float deep = smoothstep(.42, .0, l.rim) * (.62 + .38 * smoothstep(.35, .65, mixn(at, .13))); float3 shoal = lerp(c, float3(.10, .24, .25), .55) * (.65 + .5 * mixn(at, .6)), sea = c * c * .55 + float3(.004, .018, .03), body = k == 12 ? c * .8 : lerp(shoal, sea, deep); float2 cw = at + float2(wave(at), wave(at + 3.1)) * .35; float caustic = pow(1 - abs(2 * T(cw, .42).r - 1), 7) * (1 - deep * .75) * .9;
                    float3 o = shade(i.at, n, v, body * (1 + caustic), k == 12 ? .16 : .07, 0, 1, lerp(shadow, 1, .25), 0); float3 r = reflect(-v, normalize(float3(n.x * 2, 1, n.z * 2))); o += lerp(_Air, _Zenith, sqrt(saturate(r.y))) * (.03 + .97 * pow(1 - saturate(dot(n, v)), 5)) * (k == 12 ? .4 : .9);
                    for (int q = 0; q < (int)_L3Count; q++) { float3 to = _L3Pos[q].xyz - i.at; float far = length(to), reach = _L3Pos[q].w * 1.6; if (far > reach) continue; float fit = saturate(dot(r, to / max(far, .01))); o += _L3Col[q].rgb * (pow(fit, 90) * 1.6 + pow(fit, 16) * .10) * pow(1 - far / reach, 1.5); }
                    float edge = bank * 1.5 + (mixn(at + _Time3 * .04, .45) - .5) * .4, wash = .5 + .5 * sin(edge * 26 - _Time3 * 1.6 + mixn(at, .3) * 6), lace = smoothstep(.40, .75, T(at + _Time3 * float2(.03, .02), .62).g);
                    edge = max(edge, l.rim * 1.35 + (mixn(at + _Time3 * .04, .45) - .5) * .3); float foam = saturate(smoothstep(.42, .72, edge) * lace + smoothstep(.15, .45, edge) * smoothstep(.75, .98, wash) * lace * .7) * (k == 12 ? .2 : .75); return finish(lerp(o, (_SunCol * shadow * .5 + _SkyCol) * .62, foam), i.at);
                }
                Skin k; float2 s; int feet;
                if (stored) { k.c = stuff.rgb * stuff.rgb; k.rough = stuff.a; k.ao = form.z; s = decoded(form.xy); feet = own.g > 0 ? 0 : own.r; } else cooked(at, l, own, e, k, s, feet);
                float glint = 0; [branch] if (_Haze.a > 0 && feet > 0) { float near = saturate((8 - length(_WorldSpaceCameraPos - i.at)) / 4.5); if (near > 0) closely(at, feet, near, v, k, s, glint); }
                float foot = feet > 0 && feet != 5 && feet != 6 ? trodden(at) : 0; if (feet > 0) { float2 t = float2(trodden(at + float2(e, 0)), trodden(at + float2(0, e))); if (feet != 5 && feet != 6 && (foot > 0 || t.x > 0 || t.y > 0)) { s += (foot - t) / e * (feet == 3 ? .085 : feet == 1 ? .012 : .045); k.c *= 1 - foot * (feet == 3 ? .34 : .38); k.ao *= 1 - foot * .4; if (feet == 3) k.c = lerp(k.c, k.c * float3(.8, .9, 1.08), foot); } }
                float2 e2 = float2(.25, 0); s += float2(hill(at + e2.xy) - hill(at - e2.xy), hill(at + e2.yx) - hill(at - e2.yx)) / .5;
                if (_Haze.a > 0 && feet == 3) s *= .8; n = normalize(float3(-s.x, 1, s.y)); if (feet == 3) n = normalize(n + (float3(hash2(floor(at * 90)), 0, hash2(floor(at * 90) + 7)) - .5) * .12 * saturate(_PxHere / 90));
                float3 ember = _SunCol * shadow * glint * 2.2;
                for (int q = 0; q < (int)_MarkCount; q++)
                {
                    float2 d = at - _Mark[q].xy; float big2 = _Mark[q].z, r = length(d) / big2; if (r > 1) continue; float age = _Mark[q].w, left = saturate((1 - age) * 3), kind = _MarkLook[q].w; float3 hue = _MarkLook[q].rgb;
                    float tear = mixn(at + kind, .8), m = smoothstep(1, .35, r + (tear - .5) * 1.1) * left;
                    if (kind == 2) { float frost = m * smoothstep(.35, .65, T(at, .9).b + m * .35); k.c = lerp(k.c, lerp(hue, 1, .75) * .8, frost * .85); k.rough = lerp(k.rough, .18, frost); }
                    else if (kind == 4 || kind == 5 || kind == 8) { float pool = kind == 8 ? smoothstep(.42, .50, m + (T(at, 1.7).b - .5) * 1.5 * smoothstep(.15, .7, r)) : smoothstep(.35, .5, m); /* blood is flung about, not poured */ k.c = lerp(k.c, kind == 5 ? k.c * .45 : hue * (kind == 8 ? .25 : .45), pool * .85); k.rough = lerp(k.rough, .08, pool); n = normalize(lerp(n, float3(0, 1, 0), pool * .7)); ember += kind == 4 ? hue * pool * .10 : 0; }
                    else { float burnt = m * .9; k.c = lerp(k.c, .012, burnt); k.rough = lerp(k.rough, feet == 3 ? .25 : .95, burnt); float glow = saturate(1 - age * 10) * smoothstep(.62, .95, T(at + age, .7).b) * m * m; ember += hue * hue * glow * (kind == 1 ? 1.4 : 2.2); }
                }
                if (_Ab == 6) return finish(k.c * n.y + ember, i.at); return finish(shade(i.at, n, v, k.c, k.rough, 0, k.ao, shadow, 0) + ember, i.at);
            }
            ENDCG
        }
        Pass
        {
            Tags { "LightMode" = "ShadowCaster" }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_shadowcaster
            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; };
            struct v2f { V2F_SHADOW_CASTER; float3 at : TEXCOORD1; };
            v2f vert(appdata v) { v2f o; float3 at = mul(unity_ObjectToWorld, v.vertex).xyz; at.y = low(float2(at.x, -at.z)); o.at = at; v.vertex = mul(unity_WorldToObject, float4(at, 1)); TRANSFER_SHADOW_CASTER_NORMALOFFSET(o) return o; }
            float4 frag(v2f i) : SV_Target { SHADOW_CASTER_FRAGMENT(i) }
            ENDCG
        }
        Pass
        {
            // Bake: single tiles of the land, worked out once
            Tags { "LightMode" = "Bake" }
            ZTest Always ZWrite Off Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            StructuredBuffer<float2> _Due; float _CookPx;
            struct v2f { float4 pos : SV_POSITION; float2 at : TEXCOORD0; };
            v2f vert(uint id : SV_VertexID, uint n : SV_InstanceID) { static const float2 corner[6] = { float2(0, 0), float2(1, 0), float2(1, 1), float2(0, 0), float2(1, 1), float2(0, 1) }; float2 c = corner[id], to = (frac(_Due[n] / MAP) + c / MAP) * float2(2, -2) + float2(-1, 1); v2f o; o.pos = float4(to, .5, 1); o.at = _Due[n] + c; return o; }
            void frag(v2f i, out float4 stuff : SV_Target0, out float4 form : SV_Target1)
            {
                _PxHere = _CookPx; float2 at = i.at; int4 own = kindAt(at); Land l = landAt(at); if (l.water > .5 && own.g == 0) { stuff = float4(sqrt(lin(l.cLow)), l.rim); form = float4(.5, .5, 1, l.water); return; }
                Skin k; float2 s; int feet; cooked(at, l, own, 1.3 / _CookPx, k, s, feet); stuff = float4(sqrt(saturate(k.c)), k.rough); form = float4(coded(s), k.ao, l.water);
            }
            ENDCG
        }
    }
}
