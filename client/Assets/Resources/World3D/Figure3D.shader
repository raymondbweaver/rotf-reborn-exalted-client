// People, beasts and what they carry. Bones and colours come from one buffer a frame; what a surface is made of (Stuff in FiguresClay.cs) is worked out here.
Shader "Exalted/Figure3D"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+10" }
        CGINCLUDE
// Upgrade NOTE: excluded shader from OpenGL ES 2.0 because it uses non-square matrices
#pragma exclude_renderers gles
        #pragma target 4.5
        #include "Light3D.cginc"
        StructuredBuffer<float4> _Ink; // three rows a bone; three a colour: rgb and stuff; glow, size of the pattern, grey; a second colour and where it lies
        float _First; // where the numbers of this call's cards begin, four a row
        // a card: three rows of the figure's place in the world; where its bones and colours start, tiles to a model's unit, its own number 0 to 1; tint; flash
        static float _Wounds; /* how torn, 0 to 7, and eight times by what one sees it */ static float4 _Where, _Tint, _Flash; static float3x4 place;
        void card(uint id) { int k = (int)_Ink[(int)_First + (id >> 2)][id & 3]; place = float3x4(_Ink[k], _Ink[k + 1], _Ink[k + 2]); _Where = _Ink[k + 3]; _Wounds = floor(_Where.w); _Where.w -= _Wounds; _Tint = _Ink[k + 4]; _Flash = _Ink[k + 5]; }
        float3 turned(float3 n) { float3x3 m = (float3x3)place; return normalize(mul(float3x3(cross(m[1], m[2]), cross(m[2], m[0]), cross(m[0], m[1])), n)); } // rows of the cofactors: right for any stretch
        struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float4 color : COLOR; uint4 bones : TEXCOORD0; float4 weights : TEXCOORD1; float2 uv : TEXCOORD2; uint id : SV_InstanceID; };

        float3x4 skinned(appdata v) { float3x4 m = 0; for (int i = 0; i < 4; i++) { if (v.weights[i] <= 0) continue; int b = (int)_Where.x + (int)v.bones[i] * 3; m += float3x4(_Ink[b], _Ink[b + 1], _Ink[b + 2]) * v.weights[i]; } return m; }
        Texture2DArray _Hairs, _Cards; SamplerState trilinear_clamp_sampler;
        /// Which picture cuts a corner's surface out: its place in it and its number, 0 for none; lashes and brows cast no shadow at all
        float3 sheet(appdata v) { int s = (int)_Where.y + (int)round(v.color.r * 255) * 3; float stuff = _Ink[s].a; return float3(v.uv, stuff > 42.5 && stuff < 43.5 ? round(_Ink[s + 1].y) : stuff > 40.5 && stuff < 41.5 ? -9 : 0); }
        void holes(float3 s) { if (s.z < -1) discard; if (s.z > .5 && _Hairs.SampleLevel(trilinear_clamp_sampler, float3(s.xy, s.z - 1), 1).a < .4) discard; }
        float ghost(float4 pos, float solid) { return solid > .99 ? 1 : solid - frac(52.9829189 * frac(dot(floor(pos.xy), float2(.06711056, .00583715)))); }
        ENDCG
        Pass
        {
            Tags { "LightMode" = "ForwardBase" }
            Cull Off
            CGPROGRAM
// Upgrade NOTE: excluded shader from OpenGL ES 2.0 because it uses non-square matrices
#pragma exclude_renderers gles
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight
            struct v2f { float4 pos : SV_POSITION; float3 at : TEXCOORD0; float3 n : TEXCOORD1; float3 own : TEXCOORD2; float3 bind : TEXCOORD3; float4 more : COLOR; nointerpolation float slot : TEXCOORD4; SHADOW_COORDS(5) nointerpolation float4 where : TEXCOORD6; nointerpolation float4 tint : TEXCOORD7; nointerpolation float4 flash : TEXCOORD8; float3 cells : TEXCOORD9; };
            v2f vert(appdata v)
            {
                v2f o; card(v.id); float3x4 m = skinned(v); float3 p = mul(m, float4(v.vertex.xyz, 1)), n = mul((float3x3)m, v.normal); o.at = mul(place, float4(p, 1)); o.pos = mul(UNITY_MATRIX_VP, float4(o.at, 1)); o.n = turned(n); o.own = v.vertex.xyz * _Where.z + _Where.w * 7; o.bind = v.normal; o.more = v.color; o.slot = round(v.color.r * 255); o.where = _Where; o.tint = _Tint; o.flash = _Flash; o.cells = float3(v.uv, _Wounds);
                #if defined(SHADOWS_SCREEN) && defined(UNITY_NO_SCREENSPACE_SHADOWS)
                o._ShadowCoord = mul(unity_WorldToShadow[0], float4(o.at, 1));
                #elif defined(SHADOWS_SCREEN)
                o._ShadowCoord = ComputeScreenPos(o.pos);
                #endif
                return o;
            }

            static float foot; // how many tiles of the figure's skin lie under this pixel
            float4 N(float2 p, float f) { return _Noise.SampleLevel(trilinear_repeat_sampler, p * f, max(0, log2(max(foot * f, 1e-6) * 380))); }
            /// Noise on the unposed body from three sides: xyz the slope, w the value
            float4 grain(float3 p, float3 b, float f)
            {
                float3 w = pow(abs(b), 4) + 1e-4; w /= w.x + w.y + w.z; float e = max(1.6 / (256 * f), foot * .7); float2 x = float2(e, 0), y = float2(0, e); float a0 = N(p.zy, f).r, b0 = N(p.xz, f).r, c0 = N(p.xy, f).r;
                float3 g = w.x * float3(0, N(p.zy + y, f).r - a0, N(p.zy + x, f).r - a0) + w.y * float3(N(p.xz + x, f).r - b0, 0, N(p.xz + y, f).r - b0) + w.z * float3(N(p.xy + x, f).r - c0, N(p.xy + y, f).r - c0, 0); return float4(g / e, a0 * w.x + b0 * w.y + c0 * w.z);
            }
            /// A height's slope on the unposed body bends the normal of the posed one
            float3 bend(float3 n, float3 at, float3 own, float3 g)
            {
                float3 dx = ddx(at), dy = ddy(at), r1 = cross(dy, n), r2 = cross(n, dx); float det = dot(dx, r1), hx = dot(g, ddx(own)), hy = dot(g, ddy(own)); float3 s = sign(det) * (hx * r1 + hy * r2); float a = abs(det), l = length(s); if (!(a > 1e-14)) return n; if (l > a * 1.6) s *= a * 1.6 / l; return normalize(n - s / a);
            }
            float2 side(float3 p, float3 b) { float3 a = abs(b); return a.x > a.y && a.x > a.z ? p.zy : a.y > a.z ? p.xz : p.xy; }
            Texture2D<float> _StageMap; float4 _StageX, _StageY, _StageSun; float _StageOn; // a picture's own shadow map
            float staged(float3 at, float3 n, float4 pos)
            {
                float3 p = at + n * .010; float2 uv = float2(dot(p, _StageX.xyz) + _StageX.w, dot(p, _StageY.xyz) + _StageY.w) * .5 + .5; float w, h; _StageMap.GetDimensions(w, h); uv.y = 1 - uv.y; float own = -dot(p, _StageSun.xyz), turn = 6.2832 * frac(52.9829189 * frac(dot(floor(pos.xy), float2(.06711056, .00583715)))), hit = 0;
                for (int i = 0; i < 12; i++) { float a = turn + i * 2.4, q = sqrt((i + .5) / 12) * .0065 / _StageOn * .5; float2 o; sincos(a, o.x, o.y); hit += own > _StageMap.Load(int3((uv + o * q) * w, 0)) + .006; } return 1 - hit / 12;
            }
            /// Threads over and under each other: x how high, yz the slope. Some cloth is twilled: its threads step aside row by row
            float4 weave(float2 p, float kind) { p /= 6.2832; float2 c = floor(p), q = frac(p) - .5; bool twill = frac(kind * 3.7) > .5, over = twill ? frac((c.x + c.y) * .25) < .499 : frac((c.x + c.y) * .5) < .25; float2 h = sqrt(saturate(1 - 3.2 * q * q)); float hi = over ? h.x * (.72 + .28 * h.y) : h.y * (.72 + .28 * h.x); return float4(hi, over ? -q.x * 1.6 : -q.x * .4, over ? -q.y * .4 : -q.y * 1.6, 0); }
            /// Rows of overlapping scales: x how high, y which one, zw the slope
            float4 scaled(float2 p, float size)
            {
                p /= size; float row = floor(p.y); float best = -1; float4 o = 0; for (int i = 0; i < 2; i++) { float r = row + i; float2 q = float2(frac(p.x + r * .5) - .5, p.y - r); float d = length(float2(q.x * 1.05, max(0, q.y + .15))), h = 1 - smoothstep(.38, .62, d); if (q.y < .62 && h > 0 && best < 0) { best = h; o = float4(h * (.55 - q.y * .5), hash2(float2(floor(p.x + r * .5), r)), 0, 0); o.zw = float2(-q.x * 1.8, -.9) * h / size; } } return o;
            }
            /// What a polished thing mirrors: a bright rim of sky over dark land, the sun's glow
            float3 around(float3 r, float rough) { float up = r.y; float3 low = _SoilCol * .7, high = _SkyCol * 1.15; float k = smoothstep(-.10 - rough * .7, .16 + rough * .7, up); float3 c = lerp(low, high, k); c += (_SkyCol * 1.6 + _SunCol * .10) * exp(-abs(up - .10) * (9 - rough * 6)) * .75; c += _SunCol * .55 * pow(saturate(dot(r, _SunDir)), lerp(40, 4, rough)); return c * (1 + .35 * (N(r.xz * .23 + r.y * .1, 1).r - .5)); }

            #include "Hide3D.cginc"
            Texture2D _Cloth, _ClothDeep; SamplerState trilinear_repeat_aniso4_sampler;
            /// Wrinkles of a pressed sheet from three sides: xyz the slope, w how deep the place lies. hang: how much of it are long folds that run down
            float4 wrinkled(float3 p, float3 b, float f, float hang)
            {
                float3 w = pow(abs(b), 3) + 1e-4; w /= w.x + w.y + w.z; float3 g = 0; float deep = 0;
                [unroll] for (int k = 0; k < 3; k++) { if (w[k] < .04) continue; float2 q = (k == 0 ? p.zy : k == 1 ? p.xz : p.xy) * f + k * .31, d = _ClothDeep.Sample(trilinear_repeat_aniso4_sampler, q).rg; float4 a = _Cloth.Sample(trilinear_repeat_aniso4_sampler, q) * 2 - 1.004; float h = k == 1 ? hang * .4 : hang; float2 s = lerp(a.zw, a.xy, h); deep += w[k] * lerp(d.g, d.r, h); g += w[k] * (k == 0 ? float3(0, s.y, s.x) : k == 1 ? float3(s.x, 0, s.y) : float3(s, 0)); }
                g *= 100; return float4(g, deep * 2 - 1);
            }
            Texture2DArray _Skins; // skins: colour against its own mean, half is the mean, and how high the skin stands; cards: hairs on a sheet
            float4 frag(v2f i, bool front : SV_IsFrontFace, out uint cover : SV_Coverage) : SV_Target
            {
                _Where = i.where; _Tint = i.tint; _Flash = i.flash; bool glass = _Tint.a > 1.01; if (glass) _Tint.a -= 1; if (_Ink[(int)i.where.y + (int)i.slot * 3].a > 49) discard; /* the dark under a body */ cover = thin(i.pos, (glass && _Haze.a <= 0 ? 1 : _Tint.a) * (_Haze.a > 0 && _Haze.a < 1.5 ? saturate((16 - length(i.at.xz - _Focus.xz)) / 1.8) : 1)); /* who comes into sight does not pop up */ foot = max(length(ddx(i.own)), length(ddy(i.own))); int s = (int)_Where.y + (int)i.slot * 3; float4 ink = _Ink[s], more = _Ink[s + 1], tone = _Ink[s + 2]; int stuff = (int)(ink.a + .5); float size = max(.05, more.y), glow = more.x;
                float3 n = i.n / max(length(i.n), 1e-4), v = normalize(_WorldSpaceCameraPos - i.at), b = i.bind / max(length(i.bind), 1e-4), own = i.own; if (dot(n, v) < -.05) n = -n; float3 c = lin(ink.rgb) * (stuff > 29 ? 1 : lerp(.55, 1, i.more.a)) * _Tint.rgb; float open = i.more.g, edge = (i.more.b - .5) * 2, hollow = saturate(-edge), worn = saturate(edge), rough = .8, metal = 0, through = 0, sheen = 0; float3 emit = 0;
                // a living hide has a dark back, a pale belly, blotches between and mud on the legs; cloth fades and gathers dirt at the hem
                float lie = tone.a, patch = 0; if (lie > .5 && stuff < 30)
                {
                    float big = N(own.xy * 1.1 + own.z * .7, .42).r, small = N(own.zy * 1.3 + own.x, 1.25).a, low = saturate(1 - (own.y - _Where.w * 7) / .26); float3 second = lin(tone.rgb);
                    if (lie < 2.5) { float belly = lie < 1.5 ? smoothstep(-.05, .75, -b.y + (big - .5) * .7) : smoothstep(.45, .92, b.z * (1 - .55 * abs(b.x)) + (big - .5) * .35), back = lie < 1.5 ? smoothstep(.25, .95, b.y + (small - .5) * .6) : smoothstep(.10, .85, -b.z + (small - .5) * .6); patch = belly; c *= lerp(1, float3(.40, .37, .44), back * .8); c = lerp(c, c * float3(.50, .44, .42), smoothstep(.56, .70, small) * .55 * (1 - belly)); c = lerp(c, second * (.75 + .5 * small), belly * .85); c = lerp(c, c.gbr * .55 + c * .45, smoothstep(.55, .85, big) * .30); c = lerp(c, float3(.050, .036, .024), low * low * (.25 + .5 * small)); }
                    else { c = lerp(c, dot(c, .333).xxx * 1.06, .06 + .10 * smoothstep(.45, .75, big)); c = lerp(c, second * .55, saturate(low * 1.3 - .72) * (.25 + .5 * small)); c *= .95 + .10 * small; }
                }
                #define FINE(period) saturate(1.6 - foot * 3.2 / (period))
                [branch] if (stuff > 29 && stuff < 40) { Hide o = hide(stuff, i.at, n, v, own, b, i.cells.xy, c, lin(tone.rgb), size, glow, i.more.a, open, edge); c = o.c; n = o.n; emit = o.emit; rough = o.rough; metal = o.metal; through = o.through; sheen = o.sheen; glow = o.glow; if (i.cells.y > 0) hollow = worn = 0; }
                else if (stuff == 0)
                {
                    // cloth: threads over and under as fine as the picture can show, slubs in the yarn, small crumples between the folds of the model, faded on the ridges
                    float4 f = grain(own, b, 1.3), g = grain(own + 3, b, 3.7); float2 q0 = side(own, b); float level = log2(max(foot * 7600 / size, .5)), at = clamp(level, 0, 1.2), k = saturate(2.1 - level); float3 slope = f.xyz * .0035 + g.xyz * .0022;
                    // the wrinkles between the folds of the model: long ones where it hangs, a crumple where it lies on the body, none where it is drawn tight
                    float loose = smoothstep(.30, .62, f.w), down0 = saturate(1 - abs(b.y) * 1.5); float4 big = wrinkled(own, b, 2.1, .25 + .6 * down0), tiny = wrinkled(own * 1.07 + 3.3, b, 5.3, .15); [branch] if (foot < .006) slope += wrinkled(own * .93 + 7.7, b, 13.0, .05).xyz * .0042 * saturate(1.3 - foot * 200) * (.3 + g.w); /* the finest creases, seen from near */ float bigK = .0215 * (.35 + .9 * loose), tinyK = .0130 * (.4 + .9 * g.w) * FINE(.06); slope += (big.xyz * bigK + tiny.xyz * tinyK) * (1 - .5 * worn); float valley = saturate(-big.w) * (.45 + .7 * loose) + .35 * saturate(-tiny.w), ridge = saturate(big.w) * loose; open *= 1 - .42 * saturate(valley); hollow = saturate(hollow + .30 * valley); c *= 1 - .26 * valley + .10 * ridge; c *= .90 + .20 * g.w; { float fluff = N(side(own, b) * float2(13, 11), 1).a; c *= 1 + (fluff - .5) * .30 * FINE(.02); }
                    if (k > 0) { float step0 = floor(at), t = smoothstep(.2, .8, at - step0); float4 w0 = weave(q0 * 7600 / size / exp2(step0), ink.g + ink.b), w1 = weave(q0 * 7600 / size / exp2(step0 + 1), ink.g + ink.b); float4 w = lerp(w0, w1, t); float slub = N(q0 * float2(.35, 9), 1).r * .5 + N(q0 * float2(9, .35) + .4, 1).r * .5; c *= 1 + k * (.34 * (w.x - .62) + .34 * (slub - .5)); float3 a = abs(b); slope += k * .085 * (a.x > a.y && a.x > a.z ? float3(0, w.z, w.y) : a.y > a.z ? float3(w.y, 0, w.z) : float3(w.yz, 0)); }
                    n = bend(n, i.at, own, slope); c *= .93 + .14 * f.w; c = lerp(c, dot(c, .333).xxx * 1.15 + .008, worn * .22); rough = .92 - .10 * ridge; sheen = .10; c *= 1 - hollow * .50; { float top = max(c.r, max(c.g, c.b)), grey = dot(c, float3(.3, .59, .11)); c = max(0, lerp(grey, c, 1.16)) * (.80 - .30 * top); } // dyes sink into cloth: deep, never glaring
                    { float h = (own.y - _Where.w * 7) / max(_Where.z, 1e-4), low = saturate(1 - h / .20) * step(own.y, _Where.w * 7 + _Where.z * .3), mud = N(q0 * .9 + 2.7, 1).g; low = saturate(low * low * (.35 + 1.3 * mud) * 1.15 - .06); c = lerp(c, float3(.052, .038, .026) * (.7 + .6 * g.w), low * .72); c = lerp(c, dot(c, .333) * 1.35 + .012, saturate(worn * 1.6 - .4) * .35 * smoothstep(.45, .65, f.w)); }
                }
                else if (stuff == 1)
                {
                    // leather: grained, creased where it bends, dark in the creases, pale and polished where it rubs
                    float4 f = grain(own, b, 2.3), g = grain(own + 5, b, 9), h = grain(own + 2, b, 26); float2 q = side(own, b); float cut = abs(N(q, 3.1).r - .5) + .35 * abs(N(q + 3, 7.7).r - .5), crease = (1 - smoothstep(.004, .040, cut)) * smoothstep(.42, .62, f.w + .3 * hollow) * FINE(.02); n = bend(n, i.at, own, f.xyz * .0045 + g.xyz * .0030 * FINE(.06) + h.xyz * .0011 * FINE(.022));
                    c *= .80 + .24 * f.w + .22 * (g.w - .5); c *= 1 - .45 * crease; c = lerp(c, c * 1.55 + .014, worn * .6); c *= 1 - hollow * .55; rough = .66 - .16 * worn + .30 * (g.w - .5) + .15 * crease;
                }
                else if (stuff == 2 || stuff == 3)
                {
                    // worked metal: beaten a little, scratched, black in the corners, bright where it rubs
                    float4 f = grain(own, b, 2.3), g = grain(own * float3(1, 7, 1) + 2, b, 6), h = grain(own * float3(6, 1, 6) + 9, b, 5); n = bend(n, i.at, own, f.xyz * .0065 + (g.xyz * float3(1, 7, 1) + h.xyz * float3(6, 1, 6)) * .00016 * FINE(.03)); metal = 1; float dirt = saturate(hollow * 1.6 + (1 - open) * .8 + smoothstep(.52, .78, f.w) * .35 - worn); float scratch = smoothstep(.70, .80, g.w) + smoothstep(.72, .82, h.w);
                    c = c * lerp(.92, 1.28, worn) + worn * .06; c *= 1 - .72 * dirt; rough = lerp(.30, .66, dirt) + .10 * (f.w - .5) - .05 * worn + .10 * saturate(scratch) * FINE(.02); metal = 1 - .45 * dirt;
                }
                else if (stuff == 4)
                {
                    // skin: blotches, pores, blood under it where the model says so (lips, nose, ears, cheeks, knuckles), oily on brow and nose, dry elsewhere
                    float blood = 1 - i.more.a; c /= max(.55, lerp(.55, 1, i.more.a)); float4 f = grain(own, b, 4.2), g = grain(own + 4, b, 17), p = grain(own + 9, b, 58); n = bend(n, i.at, own, f.xyz * .0007 + g.xyz * .0004 * FINE(.03) + p.xyz * .00022 * FINE(.009)); c *= .97 + .05 * f.w + .04 * (g.w - .5);
                    float lip = saturate((blood - .44) * 7); float ears = saturate((blood - .22) * 4) * (1 - lip);
                    if (size > 1.5)
                    {
                        // a face, measured in millimetres from between the eyes: shaded lids, a beard's shadow, veins in the cheeks, lines of age, pores that show close up
                        float3 q = (own - _Where.w * 7) / max(_Where.z, 1e-4); q = float3(q.x, q.y - .9272, q.z) / .000632; bool man = size < 3.5; float age = saturate((size - (man ? 2 : 4)) / .95), x = abs(q.x), fine = N(q.xy * .021 + q.z * .013, 1).g, spots = N(q.xy * .011 + 3.1, 1).b, near = FINE(.012), front = smoothstep(5, 40, q.z);
                        // lips: their edge, a paler rim round them, the line between them and its shadow, fine creases
                        float mw = tone.r * 51, full = tone.g * 2.04, ly = q.y / (tone.b * 1.02 + .5), uu = saturate(x / mw), arc = sqrt(saturate(1 - uu * uu)), above = -69.8 + (6.3 - 1.3 * exp(-x * x / 12)) * full * arc * (1 - .22 * uu), below = -70.2 - 8.6 * full * pow(saturate(1 - uu * uu), .55), middle = -70.1 + .5 * uu * uu + .5 * exp(-x * x / 20), soft = max(.8, foot / .000632 / max(_Where.z, .1) * .8), inside = smoothstep(-soft * .4, soft * 1.3, min(above - ly, ly - below)) * step(x, mw) * front; lip = inside * (man ? .62 : .85); blood = max(blood * (1 - inside), inside * .5);
                        float rimlight = smoothstep(3.2, 1, abs(ly - above - .8)) * arc * front * (1 - inside); c *= 1 + rimlight * .10; float upper = step(middle, ly); float gapline = exp(-pow((ly - middle) / (.75 + soft * .4), 2)) * smoothstep(1.06, .92, x / mw) * front, corner = exp(-(pow((x - mw - 1) / 3.2, 2) + pow((ly + 69.2) / 3, 2))) * front;
                        float lids = exp(-dot(float2(x - 32, q.y + 3) / float2(22, 15), float2(x - 32, q.y + 3) / float2(22, 15))); c *= lerp(1, float3(.74, .62, .64), lids * (.50 + .35 * age) * front);
                        float cheek = exp(-dot(float2(x - 42, q.y + 32) / float2(20, 17), float2(x - 42, q.y + 32) / float2(20, 17))) * front; c *= lerp(1, float3(1.06, .80, .76), cheek * (.35 + .75 * spots));
                        if (man) { float jaw = smoothstep(-38, -58, q.y + .10 * max(0, x - 30)) * smoothstep(-150, -122, q.y) * smoothstep(-12, 18, q.z) + .8 * exp(-pow((q.y + 56) / 6, 2)) * smoothstep(34, 22, x) * front; jaw = saturate(jaw) * (1 - lip) * (.45 + .45 * frac(ink.r * 57 + ink.g * 31)); float dots = N(q.xy * .085 + q.z * .05, 1).a; c *= lerp(1, float3(.66, .67, .70), jaw * lerp(.62, saturate(dots * 1.7 - .15), near)); }
                        c *= 1 + (fine - .5) * .10 * near + (spots - .5) * .09; c = lerp(c, c * float3(.70, .56, .46), smoothstep(.66, .78, N(q.xy * .034 + 7.7, 1).r) * (.02 + .28 * age) * front);
                        // lines across the brow and from the corners of the eyes, small folds under them
                        float wave = q.y + 2.4 * sin(q.x * .09 + ink.b * 40) + 5 * (N(q.xx * .006 + .3, 1).r - .5); float lines = smoothstep(26, 36, q.y) * smoothstep(74, 60, q.y) * smoothstep(48, 26, x) * front; float2 o = float2(x - 47, q.y + 1); float feet = exp(-dot(o - float2(8, 0), o - float2(8, 0)) / 90) * front, fan = atan2(o.y, max(o.x + 6, .5)); // brows and lashes: drawn as well as made, since one sees them from farther than single hairs
                        float bt = (x - 9) / 38, by_ = 12.6 + 6.4 * sin(bt * 2.4) - 5.5 * bt * bt - 1.9 * pow(1 - saturate(bt), 3) + (man ? 0 : 1.6), bw = (man ? 5.6 : 3.7) * (1.05 - .6 * saturate(bt)), brow = exp(-pow((q.y - by_) / bw, 2)) * smoothstep(-.02, .10, bt) * smoothstep(1.06, .86, bt) * front * (.72 + .5 * (N(q.xy * .11 + q.y * .3, 1).a - .5) * near); c = lerp(c, c * float3(.16, .115, .095), saturate(brow) * lerp(.94, .66, saturate(bt)));
                        float eu = (x - 32) / 15.5, lidline = 5.6 * (1 - eu * eu) + .4 + .8 * eu; float lash = exp(-pow((q.y - lidline) / (man ? 1.5 : 2.0), 2)) * smoothstep(1.12, .92, abs(eu)) * front, under = exp(-pow((q.y + 6.2 * (1 - eu * eu) + .6) / 1.2, 2)) * smoothstep(1.05, .8, abs(eu)) * front; c *= 1 - lash * .72; c *= 1 - under * .30;
                        float cut = lines * pow(saturate(cos(wave * .56)), 8) + feet * pow(saturate(cos(fan * 9 + 1)), 6); c *= 1 - cut * (.02 + .22 * age);
                        float3 slope2 = float3(0, lines * sin(wave * .56) * pow(saturate(cos(wave * .56) * .5 + .5), 5), 0) * (.05 + .30 * age); float4 pores = grain(own + 2, b, 34); n = bend(n, i.at, own, slope2 * near + pores.xyz * .00026 * near * (1 - lip)); blood *= .8;
                        c *= (1 - gapline * .80) * (1 - corner * .40) * (1 - inside * upper * .22) * (1 - .22 * exp(-pow((ly - below + 3) / 3.5, 2)) * arc * front * (1 - inside)); if (lip > 0) { float line_ = N(float2(q.x * .10, q.y * .008), 1).r; c *= 1 - lip * .35 * smoothstep(.45, .7, line_) * near; }
                    } c *= lerp(1, float3(1.02, .82, .78), saturate(blood * 1.5)); c = lerp(c, c * float3(.86, .56, .56), lip); c = lerp(c, c * float3(.76, .66, .64), saturate(hollow * .75)); rough = lerp(.56, .42, saturate(blood * 2)) + .22 * (f.w - .5) + .16 * (p.w - .5); rough = lerp(rough, .34 + .14 * p.w, lip); through = .34; sheen = .10;
                    // light that has gone through: red where the lit side ends, and in thin ears against the sun
                    float end = dot(n, _SunDir); emit += c * float3(.22, .065, .035) * _SunCol * .32 * smoothstep(-.42, .02, end) * (1 - smoothstep(.02, .46, end)) * open; emit += c * float3(.55, .10, .04) * _SunCol * .30 * pow(saturate(dot(-v, _SunDir)), 2) * saturate(blood * 2.4) * open; if (_StageOn > 0) emit += c * float3(.50, .14, .05) * (.35 * saturate(blood * 2.2) + .5 * pow(1 - saturate(dot(n, v)), 2.2)) * (.35 + .65 * open);
                    if (lie > .5) { float vein = smoothstep(.70, .84, N(side(own, b), 2.4).b); c = lerp(c, c * float3(.60, .45, .50), vein * .5); c = lerp(c, c * 1.7 + float3(.03, .012, .010), smoothstep(.985, .995, N(own.xy * float2(4, .8) + own.z, 1.1).b) * .8); }
                }
                else if (stuff == 40)
                {
                    // a sculpted face: a photograph's colour over the tone of this person's skin, its pores and wrinkles as relief, finer pores close up
                    float2 uv = i.cells.xy; float layer = round(size) - 1, w, h, l; _Skins.GetDimensions(w, h, l); float4 t = _Skins.Sample(trilinear_clamp_sampler, float3(uv, layer)); float3 rel = 2 * pow(max(t.rgb, .002), 2.2); float grey = dot(rel, float3(.3, .59, .11)); c = c / lerp(.55, 1, i.more.a) * rel;
                    float2 e = 1.2 / float2(w, h), dx = ddx(uv), dy = ddy(uv); e = max(e, .5 * max(abs(dx), abs(dy))); float hu = _Skins.Sample(trilinear_clamp_sampler, float3(uv + float2(e.x, 0), layer)).a - _Skins.Sample(trilinear_clamp_sampler, float3(uv - float2(e.x, 0), layer)).a, hv = _Skins.Sample(trilinear_clamp_sampler, float3(uv + float2(0, e.y), layer)).a - _Skins.Sample(trilinear_clamp_sampler, float3(uv - float2(0, e.y), layer)).a;
                    float2 slope = float2(hu, hv) / (2 * e); float3 ax = ddx(i.at), ay = ddy(i.at), r1 = cross(ay, n), r2 = cross(n, ax); float det = dot(ax, r1), deep = (layer > 3.5 ? .00046 : .00080) * _Where.z, hx = dot(slope, dx) * deep, hy = dot(slope, dy) * deep; float3 bent = sign(det) * (hx * r1 + hy * r2); float a = abs(det), len = length(bent); if (a > 1e-14) { if (len > a * .9) bent *= a * .9 / len; n = normalize(n - bent / a); }
                    float4 pore = grain(own + 2, b, 40), g = grain(own + 4, b, 13); float near = FINE(.011); n = bend(n, i.at, own, pore.xyz * .00019 * near + g.xyz * .00022 * FINE(.03)); c *= 1 + (pore.w - .5) * .12 * near + (g.w - .5) * .06;
                    float3 q = (own - _Where.w * 7) / max(_Where.z, 1e-4); q = float3(abs(q.x), q.y - .9272, q.z) / .000632; float red = saturate((rel.r - rel.g) * 2.2), lip = saturate(red * 3 - .5) * smoothstep(36, 26, q.x) * smoothstep(-42, -50, q.y) * smoothstep(-96, -88, q.y) * step(60, q.z), oily = exp(-dot(float2(q.x / 26, (q.y - 42) / 24), float2(q.x / 26, (q.y - 42) / 24))) * .7 + exp(-dot(float2(q.x / 13, (q.y + 22) / 26), float2(q.x / 13, (q.y + 22) / 26)));
                    // a beard's shadow under its hairs, or what a razor leaves
                    float grown = saturate((i.more.b - .502) * 2.02); if (grown > .01) { float dots = N(q.xy * .075 + q.z * .043, 1).a, many = saturate(grown * 1.35 * lerp(1, saturate(dots * 1.9 - .30), near * .8)); c = lerp(c, lin(tone.rgb) * .45 + c * .10, many * .82); }
                    rough = lerp(.58, .43, saturate(oily)) + (.5 - t.a) * .5 + .14 * (pore.w - .5) * near; rough = clamp(lerp(rough, .36 + .2 * pore.w, lip), .28, .8); through = .30; sheen = .06; hollow = worn = 0;
                    float end = dot(n, _SunDir), thin_ = smoothstep(64, 78, q.x) * smoothstep(-52, -40, q.y) * smoothstep(40, 26, q.y); emit += c * float3(.20, .050, .028) * _SunCol * .34 * smoothstep(-.40, .02, end) * (1 - smoothstep(.02, .42, end)) * open; emit += c * float3(.60, .10, .04) * _SunCol * .32 * pow(saturate(dot(-v, _SunDir)), 2) * thin_ * open;
                }
                else if (stuff == 41)
                {
                    // hairs lying on a sheet: brows and lashes
                    float4 t = _Cards.Sample(trilinear_clamp_sampler, float3(i.cells.xy, round(size) - 1)); cover &= thin(i.pos, _Tint.a * saturate((t.a - .12) * 1.7)); c *= .55 + .9 * dot(t.rgb, .333); rough = .7; sheen = .08; hollow = worn = 0;
                }
                else if (stuff == 42)
                {
                    // an eyeball, worked out from the way each place on it faces: white with veins toward the corners, a ring, fibres round the pupil, a clear dome over it
                    float3 d = b; float eyeSide = i.cells.x > .5 ? -1 : 1, away = acos(clamp(d.z, -1, 1)), turn0 = atan2(d.y, d.x), rim = .485, soft = max(.018, foot / (.0088 * max(_Where.z, .1)) * .8), inIris = 1 - smoothstep(rim - soft, rim + soft, away); float3 iris = c; float r = saturate(away / rim), fib = N(float2(turn0 * .80, r * .22 + .1), 1).r * .6 + N(float2(turn0 * 2.1, r * .10 + .6), 1).a * .4, pupil = .36 - .06 * saturate(dot(_SunCol, .1));
                    float vein = smoothstep(.60, .80, N(float2(turn0 * .5 + .2, away * .55), 1).b) * smoothstep(.55, 1.25, away); float3 white = lerp(float3(.56, .53, .49), float3(.50, .22, .17), vein * .55 + smoothstep(.8, 1.5, away) * .30); iris *= (.45 + 1.5 * fib) * lerp(1.35, .75, smoothstep(.40, .85, r)); iris = lerp(iris, iris * float3(1.5, 1.05, .55), smoothstep(.62, .42, r) * .55); iris *= 1 - .80 * smoothstep(.80, .99, r); iris *= smoothstep(pupil - .03 - soft, pupil + .05 + soft, r); c = lerp(white, iris, inIris);
                    float lid = smoothstep(.02, .42, d.y) * .62 + smoothstep(-.20, -.46, d.y) * .28 + smoothstep(.45, .80, abs(d.x)) * .35; float shadeHere = saturate(1 - lid); c *= shadeHere; open *= shadeHere;
                    float3 plain = normalize(i.n); if (dot(plain, v) < 0) plain = -plain; float3 dome = normalize(plain + (inIris > .01 ? 0 : 0)); rough = .12; hollow = worn = 0; through = .15;
                    float3 lamp = normalize(v + float3(0, .55, 0) + .42 * normalize(cross(float3(0, 1, 0), v))); emit += pow(saturate(dot(dome, normalize(lamp + v))), 520) * (_SkyCol * 2.6 + _SunCol * .30 + .08) * saturate(.35 + open); float3 rr = reflect(-v, dome); emit += pow(saturate(dot(rr, _SunDir)), 260) * _SunCol * 1.2 * open;
                }
                else if (stuff == 43)
                {
                    // hair in sheets: every corner says which way it runs; light glides over it in two bands, one white, one of its own colour
                    float4 t = _Hairs.Sample(trilinear_clamp_sampler, float3(i.cells.xy, round(size) - 1)); float cut = saturate((t.a - .38) / max(fwidth(t.a), .10) + .5); cover &= thin(i.pos, _Tint.a * cut); float2 way = i.more.ba * 2 - 1; float turn1 = .5 * atan2(way.y, way.x); float3 along = normalize(cross(n, float3(0, 1, 1e-3))), T = cos(turn1) * along + sin(turn1) * cross(n, along); float lum = t.r * 2, r0 = frac(lum * 7.3);
                    c *= lerp(.50, 1.25, saturate(lum * .62)) * lum * lerp(.42, 1, open); float3 h = normalize(_SunDir + v), h2 = normalize(v + float3(0, .8, 0)); float a = dot(normalize(T - n * .07), h), a1 = dot(normalize(T + n * .13), h), a2 = dot(T, h2); UNITY_LIGHT_ATTENUATION(lit, i, i.at); if (_StageOn > 0) lit *= staged(i.at, n, i.pos); float sun = saturate(dot(n, _SunDir) * .72 + .28) * lit * open;
                    emit += _SunCol * sun * (pow(saturate(1 - a * a), 90) * .040 + (c * 1.5 + .004) * pow(saturate(1 - a1 * a1), 22) * .46) * (.45 + .8 * r0) * (.4 + .6 * lum) + _SkyCol * (c + .010) * pow(saturate(1 - a2 * a2), 34) * .50 * open; rough = .90; sheen = .10; through = .16; hollow = worn = 0;
                }
                else if (stuff == 5 && i.cells.y > .004)
                {
                    // hairs of a flat lock: every one ends where it likes, gaps open toward the tips; light runs along them in two bands
                    float card = floor(i.cells.x * 16), u = frac(i.cells.x * 16), t = i.cells.y; float2 du = float2(ddx(i.cells.x), ddy(i.cells.x)) * 16; float wide = length(du), many = clamp(round(.40 / max(wide, .004)), 4, 22); u += .035 * sin(t * 7 + card * 2); float strand = floor(u * many), across = frac(u * many) - .5, r0 = hash2(float2(strand, card)), r1 = hash2(float2(strand + 7, card * 3)); float lock_ = N(float2(u * .35 + card * .37, t * .10), 1).r;
                    float ends = .50 + .50 * r0, tip = saturate((ends - t) / .16), side0 = smoothstep(0, .13, u) * smoothstep(1, .87, u), gap = saturate(1.25 - abs(across) * (1.0 + 2.6 * t)); cover &= thin(i.pos, _Tint.a * saturate(tip * lerp(side0, 1, .25) * gap * 1.5));
                    float3 T = ddx(i.at) * ddy(i.cells.x) - ddy(i.at) * ddx(i.cells.x); T = normalize(T + 1e-12); if (dot(T, normalize(ddx(i.at) * ddx(t) + ddy(i.at) * ddy(t) + 1e-12)) < 0) T = -T; T = normalize(T + n * (.22 * (r1 - .5) + .10)); n = normalize(n + cross(T, n) * across * .9);
                    c *= (.62 + .62 * r1) * (.72 + .5 * lock_) * lerp(.50, 1.12, saturate(t * 1.8)); c = lerp(c, dot(c, .333), .12 * r0); float3 h = normalize(_SunDir + v), h2 = normalize(v + float3(0, .8, 0)); float a = dot(T, h), a1 = dot(normalize(T + n * .16), h), a2 = dot(T, h2); UNITY_LIGHT_ATTENUATION(lit, i, i.at); if (_StageOn > 0) lit *= staged(i.at, n, i.pos); float sun = saturate(dot(n, _SunDir) * .7 + .3) * lit * open;
                    emit += _SunCol * sun * (pow(1 - a * a, 110) * .055 + (c * 1.6) * pow(1 - a1 * a1, 26) * .42) * (.4 + r0) + _SkyCol * (c + .015) * pow(1 - a2 * a2, 40) * .5 * open; rough = .92; sheen = .12; through = .18; hollow = worn = 0;
                }
                else if (stuff == 5 || stuff == 6)
                {
                    // strands: long streaks down the body, lit in bands
                    bool fur = stuff == 6; float3 k = fur ? float3(1, .28, 1) : float3(1, .10, 1); float4 f = grain(own * k, b, fur ? 7 : 9), g = grain(own * k + 5, b, 21), h = grain(own, b, 2.2); float3 slope = (f.xyz * .010 + g.xyz * .0045 * FINE(.03)) * k * (fur ? 1.25 : 1); n = bend(n, i.at, own, slope + (fur ? h.xyz * .012 : 0)); c *= lerp(.42, 1.45, f.w) * (.8 + .4 * g.w) * (.8 + .4 * h.w); rough = fur ? .78 : .46; sheen = fur ? .6 : .25; through = .12; c *= 1 - hollow * .5; c += c * worn * .35;
                }
                else if (stuff == 7)
                {
                    float2 q = side(own, b); float4 h = grain(own, b, 2.1); float z = .052 * size * (patch > .5 ? 1.7 : 1); float4 f = scaled(patch > .5 ? q * float2(.45, 1) : q, z); float k = FINE(z * 1.4) * smoothstep(.22, .50, h.w + .25 * edge + .15); float3 a = abs(b), g = a.x > a.y && a.x > a.z ? float3(0, f.w, f.z) : a.y > a.z ? float3(f.z, 0, f.w) : float3(f.zw, 0); n = bend(n, i.at, own, g * z * .42 * k + h.xyz * .008); c *= lerp(1, .62 + .62 * f.x + .30 * f.y, k); c *= .74 + .5 * h.w; c = lerp(c, c * 1.6 + .02, worn * .5); rough = lerp(.50, .27, f.x * k) + .25 * (h.w - .5); c *= 1 - hollow * .5;
                }
                else if (stuff == 8) { float4 f = grain(own, b, 3), g = grain(own * float3(1, .3, 1), b, 9); n = bend(n, i.at, own, f.xyz * .006 + g.xyz * float3(1, .3, 1) * .003); c *= .80 + .36 * f.w; c = lerp(c, c * float3(.42, .30, .18), saturate(hollow * 1.5 + (1 - open) * 1.1)); rough = .56; through = .12; }
                else if (stuff == 9) { float3 k = float3(1, .16, 1); float4 f = grain(own * k, b, 6 / size), g = grain(own * k + 8, b, 17), h = grain(own, b, 1.7); n = bend(n, i.at, own, (f.xyz * .020 + g.xyz * .005 * FINE(.03)) * k); c *= lerp(.38, 1.38, f.w) * (.8 + .4 * h.w); c = lerp(c, c * 1.7 + .01, worn * .5); rough = .70; c *= 1 - hollow * .55; }
                else if (stuff == 10)
                {
                    float4 f = grain(own, b, 1.5), g = grain(own + 6, b, 6.5); float2 q = side(own, b); float cell = N(q, 1.15).g, crack = smoothstep(.80, .95, 1 - abs(cell - N(q + 2.3, 1.7).g) * 2); n = bend(n, i.at, own, f.xyz * .045 + g.xyz * .009); c *= .62 + .62 * f.w + .18 * (g.w - .5); c *= 1 - .45 * crack * f.w; c = lerp(c, c * 1.35 + .03, worn); c *= 1 - hollow * .6; rough = .86; if (glow > 0) { float lava = smoothstep(.56, .74, N(q + own.y * .2, 1.3).b + .16 * sin(_Time3 * 1.3 + own.y * 6)); emit = float3(4.2, 1.15, .16) * lava * glow * 1.4; glow = 0; }
                }
                else if (stuff == 11)
                {
                    float4 f = grain(own + float3(0, _Time3 * .03, 0), b, 1.6); n = bend(n, i.at, own, f.xyz * .020); float rim = pow(1 - saturate(dot(n, v)), 2); emit = c * (.30 + .55 * rim) * (.6 + .8 * f.w); c *= .75 + .4 * f.w; rough = .14; through = .8; float bubble = smoothstep(.86, .93, N(side(own, b) + float2(0, -_Time3 * .02), 2.3).g); emit += c * bubble * .7;
                }
                else if (stuff == 12)
                {
                    // mist: whole above, torn away toward the ground
                    float f = N(own.xy * float2(1, .5) + float2(own.z, -_Time3 * .10), 1.4).r, rim = pow(1 - saturate(dot(n, v)), 1.6), hem = saturate((own.y - _Where.w * 7) / .34); cover &= thin(i.pos, _Tint.a * saturate(hem * 1.7 + (f - .5) * 1.5 * (1 - hem) + .10)); float deep = lerp(.10, 1, smoothstep(.25, .95, open)) * (1 - .75 * hollow); emit = c * (.16 + 1.7 * rim + .5 * worn) * (.5 + .9 * f) * deep; c *= .55 * deep; rough = .9;
                }
                else if (stuff == 13) { float f = N(own.xy * float2(1, .55) + float2(own.z * .7, -_Time3 * .55), 1.7).r, g = N(own.zy * float2(1, .6) + float2(own.x, -_Time3 * .8), 3.1).a, hot = saturate(dot(n, v)) * .8 + (f + g - 1) * 1.1; cover &= thin(i.pos, _Tint.a * saturate(.15 + dot(n, v) * 1.7 + (f + g - 1) * 1.5)); emit = lerp(c * float3(.9, .35, .3), lerp(c, dot(c, .333) + .25, .30) * float3(1.15, 1.05, .9), smoothstep(.1, .9, hot)) * (.65 + 1.15 * smoothstep(.25, 1.1, hot)); c *= .1; }
                else if (stuff == 14)
                {
                    // cut stone: every facet its own mirror, light from inside
                    float4 f = grain(own, b, 2.4); float inner = N(own.xy * 1.3 + v.xy * .35 + own.z, 2.2).r, rim = pow(1 - saturate(dot(n, v)), 2.5); emit = c * (glow * (.55 + .9 * inner + .8 * rim) + .10 + .35 * rim); glow = 0; c *= .55 + .5 * inner; rough = .08; metal = .25; c = lerp(c, 1, worn * .18);
                }
                else if (stuff == 15) { float4 f = grain(own, b, 2.2), g = grain(own + 2, b, 9); n = bend(n, i.at, own, f.xyz * .010 + g.xyz * .0022); c *= .70 + .55 * f.w; c = lerp(c, c * 1.7 + .02, worn * .6); c *= 1 - hollow * .6; rough = .26 + .2 * (g.w - .4); metal = .12; }
                else if (stuff == 16) { float4 f = grain(own, b, 2.4), g = grain(own + 6, b, 7); n = bend(n, i.at, own, f.xyz * .018 + g.xyz * .004); float vein = smoothstep(.62, .80, N(side(own, b), 1.5).b); c *= .76 + .5 * f.w; c = lerp(c, c * float3(.62, .38, .42), vein * .55 + hollow * .5); rough = .32; through = .4; }
                else if (stuff == 17) { rough = .10; c *= .74 + .26 * open; { float3 lamp = normalize(v + float3(0, .42, 0) + .34 * normalize(cross(float3(0, 1, 0), v))); emit += pow(saturate(dot(normalize(i.n), normalize(lamp + v))), 340) * (_SkyCol * 2.2 + _SunCol * .55 + .10); } // the catchlight that makes an eye alive
                    float3 r = reflect(-v, n); emit += (pow(saturate(dot(r, normalize(_SunDir + v * .8))), 90) * _SunCol * .55 + pow(saturate(dot(r, normalize(float3(.25, .8, 0) + v))), 160) * _SkyCol * 1.6) * (.35 + .65 * open); } // wet: a small light in it even under a hood
                else if (stuff == 18) { emit = c * (.6 + glow) * (1.0 + .12 * sin(_Time3 * 3 + _Where.w * 40)); emit = lerp(emit, max(emit.r, max(emit.g, emit.b)).xxx, .16 * saturate(dot(n, v))); c *= .2; glow = 0; rough = .3; }
                else if (stuff == 19) { float4 f = grain(own, b, 4.5); n = bend(n, i.at, own, f.xyz * .008); c *= .64 + .7 * f.w; rough = .55; through = .7; c = lerp(c, c * 1.5, worn * .5); }
                else { float2 q = side(own, b); float z = .060 * size; float4 f = scaled(q, z), h = grain(own * float3(1, .3, 1), b, 13); float k = FINE(z * 1.3); float3 a = abs(b), g = a.x > a.y && a.x > a.z ? float3(0, f.w, f.z) : a.y > a.z ? float3(f.z, 0, f.w) : float3(f.zw, 0); n = bend(n, i.at, own, g * z * .20 * k + h.xyz * float3(1, .3, 1) * .004); c *= lerp(1, .70 + .45 * f.x + .28 * f.y, k) * (.8 + .4 * h.w); rough = .66; sheen = .35; through = .25; } // feathers

                if (i.cells.z > .5 && stuff != 12 && stuff != 13 && stuff != 18 && stuff != 34 && stuff != 36) torn(i.cells.z, own, b, c, rough, metal, emit);
                { float grey = dot(c, .333); c = c * max(1, .034 / max(grey, .012)) + max(0, .012 - grey); } /* nothing is a black hole */
                [branch] if (glass)
                {
                    // cloaked: glass that lets the ground through, a clear shimmering outline, waves of light that run up the body
                    bool high = _Haze.a <= 0; /* from above he is small: whole and quiet instead of a scribble of bright dots */ float facing = saturate(abs(dot(i.n / max(length(i.n), 1e-4), v))), line_ = high ? smoothstep(.45, 1.0, 1 - facing) : smoothstep(.30, .72, 1 - facing), wave = N(i.at.xz * .35 + i.at.y * .5 + float2(_Time3 * .11, -_Time3 * .17), 1).r, run = pow(saturate(1 - abs(frac((own.y - _Where.w * 7) * .9 - _Time3 * .35 + wave * .5) - .5) * 5), 2); if (high) cover = 7u; /* the same samples everywhere: no dots */ else cover &= thin(i.pos, line_ > .55 ? 1 : saturate(.30 + .9 * line_ + .30 * run)); float edge0 = high ? line_ * .32 : smoothstep(.50, .70, line_);
                    c = (high ? float3(.022, .062, .095) : float3(.010, .030, .046)) * (1 - edge0); emit = float3(.62, .92, 1.10) * (edge0 * (.85 + .55 * wave) + run * .22 + .02) * (.55 + .8 * dot(_SkyCol + _SunCol * .25, .333)); rough = .12; metal = 0; through = 0; glow = 0; hollow = 0; // the outline is whole and bright, what is inside a dark, thin glass
                }
                c = lerp(c, lin(_Flash.rgb), _Flash.a); emit += c * glow * 1.2; if (more.z > 0) { c = lerp(c, dot(c, float3(.3, .59, .11)), more.z); emit = lerp(emit, dot(emit, float3(.3, .59, .11)), more.z); }
                UNITY_LIGHT_ATTENUATION(shadow, i, i.at); if (_StageOn > 0) { shadow *= staged(i.at, n, i.pos); if (stuff == 40) shadow = lerp(.34, 1, shadow); /* skin lets light round its corners */ } float nv = saturate(dot(n, v)); open *= lerp(1, .8, hollow); float covered = open; float3 light = shade(i.at, n, v, c, rough, metal, open, shadow * smoothstep(.10, .72, open + .12), through);
                if (metal > .2 || rough < .2 && stuff != 17) { float3 r = reflect(-v, n), f0 = lerp(.05, c, metal), f = f0 + (max(1 - rough, f0) - f0) * pow(1 - nv, 5); light += around(r, rough) * f * open * lerp(1, .55, rough); }
                if (_StageOn > 0) { light *= lerp(.42, 1, covered); float3 right = normalize(cross(float3(0, 1, 0), v)); float edge2 = pow(1 - nv, 2.6), from = saturate(.62 + .55 * abs(dot(n, right)) - .45 * n.y); light += edge2 * from * float3(1.45, .62, .24) * (.06 + c) * lerp(.10, 1, covered); } // the burning plain behind draws the edge
                 light += sheen * c * pow(1 - nv, 3) * (sky(n) * 1.4 + _SunCol * .30 * saturate(dot(n, _SunDir) + .35) * shadow) * open + emit * _Tint.rgb;
                float rim = pow(1 - nv, 3.5) * saturate(n.y * .6 + .5); light += rim * (_SkyCol * .62 + _SunCol * .10) * open * (.22 + c); { float over = smoothstep(.45, .68, v.y); if (over > 0) { float3 back = normalize(float3(-v.x, .75 * length(v.xz) + .05, -v.z)); float edge1 = pow(1 - nv, 2.1) * saturate(dot(n, back) * .75 + .35); light += over * edge1 * (_SunCol * .30 + _SkyCol * .75) * (.10 + 1.1 * c) * lerp(.5, 1, open); light += over * c * (_SkyCol * .50 + _SunCol * .16) * open; /* and he is lit a little more than the ground he stands on */ } } /* seen from above a light from behind draws everybody's outline */ // stands off from the ground behind
                if (!(dot(light, 1) < 1e4)) light = c * .3; if (glass && _Haze.a <= 0) light = lerp(float3(.035, .085, .13), float3(.14, .32, .42), smoothstep(.55, 1.0, 1 - saturate(abs(dot(i.n / max(length(i.n), 1e-4), v))))); /* one quiet colour, no sparks */ return finish(min(light, 14), i.at);
            }
            ENDCG
        }
        Pass
        {
            Tags { "LightMode" = "ShadowCaster" }
            Cull Off
            CGPROGRAM
// Upgrade NOTE: excluded shader from OpenGL ES 2.0 because it uses non-square matrices
#pragma exclude_renderers gles
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_shadowcaster
            struct v2f { V2F_SHADOW_CASTER; nointerpolation float solid : TEXCOORD3; float3 sheet : TEXCOORD4; };
            v2f vert(appdata v)
            {
                v2f o; card(v.id); float3x4 m = skinned(v); float3 at = mul(place, float4(mul(m, float4(v.vertex.xyz, 1)), 1)), n = turned(mul((float3x3)m, v.normal)); o.solid = _Tint.a > 1.01 ? (_Tint.a - 1) * .6 : _Tint.a; o.sheet = sheet(v);
                #if defined(SHADOWS_CUBE) && !defined(SHADOWS_CUBE_IN_DEPTH_TEX)
                o.vec = at - _LightPositionRange.xyz; o.pos = mul(UNITY_MATRIX_VP, float4(at, 1));
                #else
                if (unity_LightShadowBias.z != 0) { float c = dot(n, normalize(UnityWorldSpaceLightDir(at))); at -= n * (unity_LightShadowBias.z * sqrt(1 - c * c)); } o.pos = UnityApplyLinearShadowBias(mul(UNITY_MATRIX_VP, float4(at, 1)));
                #endif
                return o;
            }
            float4 frag(v2f i) : SV_Target { holes(i.sheet); clip(ghost(i.pos, i.solid)); SHADOW_CASTER_FRAGMENT(i) }
            ENDCG
        }
        Pass
        {
            Name "Stage"
            Tags { "LightMode" = "Stage" } // only when asked for by its number
            Cull Off
            CGPROGRAM
// Upgrade NOTE: excluded shader from OpenGL ES 2.0 because it uses non-square matrices
#pragma exclude_renderers gles
            #pragma vertex vert
            #pragma fragment frag
            float4 _StageSun; struct v2f { float4 pos : SV_POSITION; float far : TEXCOORD0; float3 sheet : TEXCOORD1; };
            v2f vert(appdata v) { v2f o; card(v.id); float3 at = mul(place, float4(mul(skinned(v), float4(v.vertex.xyz, 1)), 1)); o.pos = mul(UNITY_MATRIX_VP, float4(at, 1)); o.far = -dot(at, _StageSun.xyz); o.sheet = sheet(v); return o; }
            float4 frag(v2f i) : SV_Target { holes(i.sheet); return i.far; }
            ENDCG
        }
    }
}
