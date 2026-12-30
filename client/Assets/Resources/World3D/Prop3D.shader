// Trees, stones and made things: real meshes from World3D/Props. The vertex says what each surface is made of (PropMaker.Mat), and this file how that
// looks: bark, wood, stone, metal, cloth, wax, snow, crystal, glass, leaves with light behind them, the whirl of a portal.
Shader "Exalted/Prop3D"
{
    Properties { _Leaves ("Leaves", 2D) = "white" {} }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+10" }
        CGINCLUDE
        #pragma target 4.5
        #pragma multi_compile_instancing
        #include "Soil3D.cginc"
        Texture2D<float4> _Cooked1; float _Cook; Texture2D<float4> _Leaves; SamplerState sampler_Leaves; float _Tall; // 1: thins out where it hides the player; 2: walls, whose material goes on from tile to tile; 2.25: walls that thin out too; 3: lies on the ground and bends with it
        UNITY_INSTANCING_BUFFER_START(Own)
            UNITY_DEFINE_INSTANCED_PROP(float4, _PTint)  // rgb times; a: less than 1, a ghost
            UNITY_DEFINE_INSTANCED_PROP(float4, _PFlash) // rgb toward, a how much
        UNITY_INSTANCING_BUFFER_END(Own)
        struct appdata { float4 vertex : POSITION; float4 normal : NORMAL; float4 color : COLOR; float4 mat : TEXCOORD0; float2 uv : TEXCOORD1; UNITY_VERTEX_INPUT_INSTANCE_ID };

        #define PLAIN 0
        #define LEAF 1
        #define BARK 2
        #define WOOD 3
        #define STONE 4
        #define METAL 5
        #define CLOTH 6
        #define SKIN 7
        #define SNOW 8
        #define CRYSTAL 9
        #define GLASS 10
        #define GATE 11
        #define BULB 12
        #define FLESH 13
        #define BLADE 14
        #define LIQUID 15
        #define COAL 16
        #define MASONRY 18
        #define CLIFF 19
        #define ICE 20
        #define POOL 21
        #define SOIL 22

        /// What lies on the land swells with it.
        float3 laid(float3 at) { if (_Tall > 2.5) at.y += hill(float2(at.x, -at.z)) - hill(float2(unity_ObjectToWorld._m03, -unity_ObjectToWorld._m23)); return at; }

        /// Gusts that walk over the land, and a flutter of every leaf's own.
        float3 windy(float3 at, float amount)
        {
            if (amount <= 0) return at; float g = mixn(at.xz * .30 + _Time3 * float2(-.42, .16), .12) - .30, f = at.x * 9 + at.z * 7 + at.y * 11; float2 d = float2(-.62, .24) * g + float2(sin(_Time3 * 1.9 + at.x * 1.3 + at.z), cos(_Time3 * 1.6 + at.z * 1.7)) * .10 + float2(sin(_Time3 * 6.1 + f), cos(_Time3 * 5.3 + f * 1.3)) * .035;
            at.xz += d * amount * .62; at.y -= dot(d, d) * amount * .12; return at;
        }
        float grain(float2 pos) { return frac(52.9829189 * frac(dot(floor(pos), float2(.06711056, .00583715)))); }
        /// What stands between the camera and the player lets us see him.
        float open(float3 at) { if (abs(_Tall - 1) > .5 && abs(_Tall - 2.25) > .1) return 1; float3 p = _Focus + float3(0, .4, 0), e = _WorldSpaceCameraPos, d = normalize(at - e); float3 q = p - e; float along = dot(q, d); if (length(at - e) > along - .15 || at.y < .3) return 1; return smoothstep(.40, .98, length(q - d * along)); }
        ENDCG
        Pass
        {
            Tags { "LightMode" = "ForwardBase" }
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight
            struct v2f { float4 pos : SV_POSITION; float3 at : TEXCOORD0; float3 n : TEXCOORD1; float4 uv : TEXCOORD2; float4 color : COLOR; float3 own : TEXCOORD3; nointerpolation float4 mat : TEXCOORD5; float4 fog : TEXCOORD6; float4 lamp : TEXCOORD7; SHADOW_COORDS(4) UNITY_VERTEX_INPUT_INSTANCE_ID };
            /// The lamps' light for leaves, worked out at the corners: there are many leaves, one behind the other, and few corners.
            float3 lamps(float3 at, float3 n)
            {
                float3 c = 0; uint2 left = reaching(at); [loop] while ((left.x | left.y) != 0) { int i = lamp(left); float3 l = _L3Pos[i].xyz - at; float q = dot(l, l), reach = _L3Pos[i].w; if (q > reach * reach) continue; float fall = 1 - q / (reach * reach); fall *= fall / (.35 + q); c += _L3Col[i].rgb * fall * saturate(dot(n, l * rsqrt(max(q, 1e-6))) * .6 + .4); } return c;
            }
            v2f vert(appdata v)
            {
                v2f o; UNITY_SETUP_INSTANCE_ID(v); UNITY_TRANSFER_INSTANCE_ID(v, o); float3 at = laid(mul(unity_ObjectToWorld, float4(v.vertex.xyz, 1)).xyz); at = windy(at, max(0, v.normal.w)); o.pos = mul(UNITY_MATRIX_VP, float4(at, 1)); o.at = at; o.n = UnityObjectToWorldNormal(v.normal.xyz); o.uv = float4(v.uv, unity_ObjectToWorld._m03 * 3.7 + unity_ObjectToWorld._m23 * 5.1, 0); o.color = v.color; o.own = v.vertex.xyz; o.mat = v.mat; o.fog.rgb = mist(0, at); o.fog.a = mist(1, at).r - o.fog.r; int kind = (int)(v.mat.x * 255 + .5); o.lamp = 0; if (kind == LEAF || kind == BLADE) o.lamp = float4(lamps(at, o.n), cloud(at)); TRANSFER_SHADOW(o); return o;
            }

            Texture2D<float> _CameraDepthTexture;
            /// Behind what the depth picture already knows, here and at the corners round it: most of a crown is, and need not be lit.
            bool hidden(float4 pos)
            {
                int3 p = int3(pos.xy, 0); float z = LinearEyeDepth(pos.z) - .06; if (LinearEyeDepth(_CameraDepthTexture.Load(p)) > z) return false;
                return max(max(LinearEyeDepth(_CameraDepthTexture.Load(p + int3(1, 1, 0))), LinearEyeDepth(_CameraDepthTexture.Load(p + int3(-1, 1, 0)))), max(LinearEyeDepth(_CameraDepthTexture.Load(p + int3(1, -1, 0))), LinearEyeDepth(_CameraDepthTexture.Load(p + int3(-1, -1, 0))))) < z;
            }
            void frame(float3 at, float2 uv, float3 n, out float3 t, out float3 b) // which way u and v run over the surface
            {
                float3 dx = ddx(at), dy = ddy(at); float2 ux = ddx(uv), uy = ddy(uv); float3 a = cross(dy, n), c = cross(n, dx); t = a * ux.x + c * uy.x; b = a * ux.y + c * uy.y; float m = rsqrt(max(max(dot(t, t), dot(b, b)), 1e-20)); t *= m; b *= m;
            }
            /// shade() for leaves: sun from both sides, sky, a little gloss, and the lamps from the corners
            float3 leafy(float3 n, float3 v, float3 albedo, float rough, float ao, float shadow, float through, float4 lamp)
            {
                shadow *= lamp.a; float nl = dot(n, _SunDir), a = max(rough * rough, .02), a2 = a * a; float3 h = normalize(_SunDir + v); float nh = saturate(dot(n, h)), d = nh * nh * (a2 - 1) + 1; return _SunCol * shadow * (saturate(nl) * (albedo + .02 * min(a2 / (d * d) * .5, 6)) + albedo * through * saturate(-nl * .6 + .3)) + albedo * (sky(n) * ao + lamp.rgb * lerp(.55, 1, ao));
            }
            float4 ending(float3 c, float4 fog) { c = c * fog.a + fog.rgb; if (_Grey.a > 0) c = dot(c, _Grey.rgb).xxx; return float4(c, 1); }
            /// Depth behind a flat face: rings that turn the faster the deeper they lie.
            float3 whirl(float2 p, float2 slant, float3 c, float seed)
            {
                float3 sum = 0; float edge = length(p); for (int i = 0; i < 5; i++)
                {
                    float deep = i * .20, zoom = 1 + deep * 1.3; float2 q = (p + slant * deep * .55) * zoom; float r = length(q), a = _Time3 * (.35 + .22 * i) + 3.6 * exp(-r * 1.5) + i * 1.7; float2 s = turn(q, a); float n = _Noise.SampleLevel(trilinear_repeat_sampler, s * .30 + seed + i * .37, 1).b, m = _Noise.SampleLevel(trilinear_repeat_sampler, turn(q, a * .7) * .55 - seed, 1).r;
                    float arm = .5 + .5 * sin(atan2(q.y, q.x) * 2 + 7 * log(r + .12) + _Time3 * (1.6 + i * .3) + n * 3); float v = pow(saturate(n * .58 + arm * .44), 4.4) * smoothstep(1.55, .25, r) * smoothstep(.0, .35, r); sum += lerp(c, 1, saturate(v * 1.5 - .95)) * v * (1.9 - deep * 1.5) * (.35 + m);
                }
                float2 h = p + slant * .55; float heart = exp(-dot(h, h) * 55), haze = exp(-dot(h, h) * 7); float rim = smoothstep(.62, 1.05, edge) * (.6 + .4 * sin(_Time3 * 2 + edge * 9)); return sum * 1.15 * smoothstep(-.1, .5, edge) + c * (.012 + rim * .50 + haze * .16) + lerp(c, 1, .75) * heart * (1.5 + .3 * sin(_Time3 * 3.1 + seed));
            }

            // The noise as sharp as this very pixel can show it, from the camera in the sky as from two steps away
            static float px; float4 N(float2 p, float f) { return _Noise.SampleLevel(trilinear_repeat_sampler, p * f, max(0, log2(512 * f * px))); }
            float mixed(float2 p, float f) { return (N(p, f).r + N(turn(p, 1.13) + 3.7, f * .73).a) * .5; }
            float3 relief(float3 p, float3 n, float f, float deep)
            {
                float3 w = pow(abs(n), 4); w /= w.x + w.y + w.z; float e = max(.0047 / f, px); float4 a = N(p.zy, f), b = N(p.xz, f), c = N(p.xy, f);
                float3 g = float3(0, N(p.zy + float2(0, e), f).r - a.r, N(p.zy + float2(e, 0), f).r - a.r) * w.x + float3(N(p.xz + float2(e, 0), f).r - b.r, 0, N(p.xz + float2(0, e), f).r - b.r) * w.y + float3(N(p.xy + float2(e, 0), f).r - c.r, N(p.xy + float2(0, e), f).r - c.r, 0) * w.z; return normalize(n - (g - n * dot(g, n)) * deep / e * .02);
            }
            uint covered(int k, float dots) { return k >= 4 ? 15 : k == 3 ? 7 << (int)(dots * 1.99) : k == 2 ? 5 << (int)(dots * 1.99) : 1 << (int)(dots * 3.99); }
            float4 frag(v2f i, out uint cover : SV_Coverage) : SV_Target
            {
                if (hidden(i.pos)) discard; UNITY_SETUP_INSTANCE_ID(i); int kind = (int)(i.mat.x * 255 + .5); float4 tint = UNITY_ACCESS_INSTANCED_PROP(Own, _PTint), flash = UNITY_ACCESS_INSTANCED_PROP(Own, _PFlash); px = max(length(ddx(i.own)), length(ddy(i.own))); float dots = grain(i.pos.xy), there = min(tint.a, open(i.at)); cover = 15; if (there < .999) cover = thin(i.pos, there); if (_Tall > 2.5 && (kind == SOIL || kind == SNOW)) { float y = i.own.y - lerp(-.010, .034, N(i.own.xz * 1.1, 1).r); int k = (int)(saturate(y / max(fwidth(y), 1e-4) + .5) * 4 + .5); if (k <= 0) discard; cover &= (1u << k) - 1; } // heaps end in a ragged line
                float3 v = normalize(_WorldSpaceCameraPos - i.at), n = normalize(i.n), own = abs(_Tall - 2) < .5 ? i.at : i.own + i.uv.z * .13; float rough = i.mat.y, glow = i.mat.z * 4, metal = 0, through = 0, ao = i.color.a, snow = i.mat.w * 255 < 127.5 ? i.mat.w * 255 / 127 : 0, moss = i.mat.w * 255 > 127.5 ? (i.mat.w * 255 - 128) / 127 : 0; float3 c = lin(i.color.rgb), glowing = 0, flat0 = n; float lies = 0; // snow on ledges too small to be there
                if (kind != LEAF && kind != BLADE && kind != GATE && dot(n, v) < -.12) n = -n; float curve = saturate(length(fwidth(flat0)) / max(px, 1e-5) * .010 - .12); // edges, where hands and weather rub
                float blot = kind == LEAF || kind == BLADE ? N(own.xz * 1.3 + own.y * 1.7, .5).a : mixed(own.xz * 1.3 + own.y * 1.7, .55);
                if (kind == LEAF)
                {
                    float4 l = _Leaves.Sample(sampler_Leaves, i.uv.xy); float a = saturate((l.a - .42) / max(fwidth(l.a), .12) + .5) * there; int k = (int)(a * 4 + dots * .99); if (k <= 0) discard; cover = covered(k, dots);
                    float3 t, b; frame(i.at, i.uv.xy, n, t, b); float2 s = l.gb * 2 - 1; n = normalize(n + (t * s.x + b * s.y) * .62); c *= l.r * 2; c *= lerp(.82, 1.18, blot); through = .75; ao *= lerp(.55, 1.1, l.r * 1.5); rough = lerp(rough, .42, l.r);
                }
                else if (kind == BLADE) { if (dot(n, v) < 0) n = normalize(n + v * -dot(n, v) * 1.4); float rib = abs(i.uv.x * 2 - 1); c *= .86 + .22 * rib; through = .7; c *= lerp(.85, 1.15, blot); }
                else if (kind == BARK) { float3 p = own * float3(1, .20, 1); float r = mixed(p.xz * 2.2 + p.y * 1.3, 1.7), q = _Noise.SampleLevel(trilinear_repeat_sampler, float2(p.x + p.z * .7, p.y) * 1.9, 1).b; float cut = N(float2(p.x + p.z * .8, p.y * .55) * 4.3 + r * .12, 1).b, bits = N(own.xy * 3 + own.z * 2.3, 2.6).a; n = relief(p * 2.4, n, 1.3, 2.6); n = relief(p * 5.5, n, 2.1, 1.6); c *= lerp(.42, 1.45, r * r * 1.5 + q * .18) * lerp(1.18, .55, smoothstep(.45, .85, cut)) * lerp(.82, 1.16, bits); ao *= lerp(.65, 1, r * 1.4) * lerp(1, .7, smoothstep(.5, .9, cut)); }
                else if (kind == WOOD)
                {
                    float2 g = i.uv.xy + i.color.rg * 3 + (abs(_Tall - 2) < .5 ? floor(i.at.xz * 1.0) * .37 : 0); float warp = N(g * float2(.35, 1.2), .7).r - .5, r = N(float2(g.x * .55, g.y * 5.2 + warp * .5), .6).a, fibre = N(float2(g.x * .9, g.y * 17), .9).a, vein = N(float2(g.x * .5, g.y * 9 + warp), 1.1).b, knot = smoothstep(.80, .95, N(g * float2(.55, 1.6), .55).g); float ring = .5 + .5 * sin((g.y * 85 + warp * 26 + knot * 9));
                    c *= lerp(.55, 1.32, r) * lerp(.72, 1.22, fibre) * (1 - .20 * ring) * (1 - .42 * smoothstep(.72, .90, vein)) * lerp(1, .45, knot * .8); float old = saturate(blot * 1.5 - .45) * saturate(flat0.y * .6 + .5); c = lerp(c, dot(c, .36).xxx * float3(1.02, 1, .95), old * .38); c *= 1 + curve * .75; c *= lerp(.70, 1, ao);
                    float3 t, b; frame(i.at, i.uv.xy, n, t, b); n = normalize(n - b * ((fibre - .5) * .35 + (smoothstep(.72, .90, vein)) * .30) * saturate(1.2 - px * 60)); rough = clamp(rough + (r - .5) * .22 + old * .15, .34, 1);
                }
                else if (kind == STONE)
                {
                    float3 side = abs(flat0); float r = N(own.xz * .9 + own.y * .6, .9).b, q = N(own.xy * 1.1 + own.z * .8, 2.3).a, warp = mixed(own.xz * .8 + own.y * .3, .6); float bed = N(float2(own.y * 1.9 + warp * .55 + own.x * .12, warp * .6), .8).a, fine = N(float2(own.y * 7 + warp * 1.6, own.x * .4 + own.z * .3), .9).a; n = relief(own * 1.5 + 3, n, 1.0, 1.8); n = relief(own * 3.1, n, 2.2, 1.0);
                    float crack = smoothstep(.86, .95, N(own.xy * .75 + own.z * .9 + warp * .25, .55).b) * smoothstep(.40, .62, N(own.zy * .5 + 7, .5).r); c *= lerp(.70, 1.24, blot) * lerp(.82, 1.14, q) * lerp(.86, 1.12, bed) * lerp(.93, 1.06, fine) * (1 - .24 * smoothstep(.70, .90, r)) * (1 - .62 * crack); c *= lerp(float3(1.05, .99, .92), float3(.94, .99, 1.06), bed);
                    float2 on = side.y > max(side.x, side.z) ? own.xz : side.x > side.z ? own.zy : own.xy; float spot = N(on * 2.4 + 5, 1.5).g, where = smoothstep(.56, .74, N(on * .7 + 3, .6).a); float lichen = smoothstep(.72, .80, spot) * where * smoothstep(.05, .55, flat0.y); if (moss > 0 || snow > 0) c = lerp(c, lerp(float3(.36, .38, .27), float3(.50, .36, .12), step(.6, N(own.xz * .4, .6).r)) * (.6 + .8 * q), lichen * .42); c *= 1 + curve * .40; ao *= (1 - .25 * smoothstep(.70, .90, r)) * (1 - .4 * crack);
                }
                else if (kind == METAL)
                {
                    float r = N(own.xy * 1.4 + own.z, 1.2).a, scratch = N(float2(own.x * .7 + own.z * .9, own.y * 9 + own.x * 3), 1.3).b; metal = 1; float wear = smoothstep(.45, .75, blot), tarnish = saturate(smoothstep(.42, .68, r) * .55 + (1 - ao) * .8) * saturate((rough - .20) * 3.2); rough = saturate(rough * .82 + (r - .5) * .28 + tarnish * .25 - curve * .15); c *= lerp(.86, 1.12, r); c = lerp(c, c * float3(.46, .40, .34), tarnish * .75); c *= 1 + curve * .55; c *= 1 + .16 * smoothstep(.75, .9, scratch); n = relief(own * 2.2, n, 1.6, .30); metal = 1 - tarnish * .35;
                }
                else if (kind == CLOTH) { float2 w = i.uv.xy * 560; float px = saturate(1.35 - max(fwidth(w.x), fwidth(w.y)) * .95); float weave = (sin(w.x) * .5 + .5) * (sin(w.y) * .5 + .5); c *= lerp(1, .78 + .44 * weave, px) * lerp(.86, 1.10, blot); n = relief(own * 1.6, n, .8, 1.0); glowing += c * pow(1 - saturate(dot(n, v)), 3) * .25 * ao; through = .15; }
                else if (kind == SKIN) { float r = N(own.xy * 1.2 + own.z * 1.1, 2.1).g; n = relief(own * 2.0, n, 1.7, 1.6); c *= lerp(.68, 1.18, blot) * lerp(.85, 1.08, r); rough = saturate(rough + (.5 - r) * .25); }
                else if (kind == PLAIN) { float r = N(own.xy * 1.1 + own.z * .9, 1.1).a, crack = smoothstep(.90, .97, N(own.xy * .5 + own.z * .6, .5).b); n = relief(own * 1.7, n, 1.2, .35); c *= lerp(.84, 1.10, blot) * lerp(.94, 1.05, r) * (1 - .35 * crack) * lerp(.72, 1, ao); }
                else if (kind == MASONRY) // courses of blocks: u runs along the wall, v up
                {
                    const float high = .34; float3 t, b; frame(i.at, i.uv.xy, n, t, b); float2 p = i.uv.xy + (N(i.uv.xy * .3, .5).rg - .5) * .07; float row = floor(p.y / high), y = p.y - row * high, h = hash2(float2(row, 3.1)), wide = lerp(.44, .78, h), x0 = p.x / wide + h * 7, x = frac(x0) * wide; float2 cell = float2(floor(x0), row); float id = hash2(cell), id2 = hash2(cell * 1.7 + 5.3), chip = N(p * .8, 1.0).a, fine = N(i.uv.xy * 1.6, 1.5).r;
                    float2 e2 = min(float2(x, y), float2(wide - x, high - y)); float e = min(e2.x, e2.y) + (chip - .5) * .05 - saturate(.13 - e2.x - e2.y) * step(.55, id2) * .8, w = max(.020, px * .75), joint = (1 - smoothstep(w * .5, w * 1.7, e)) * saturate(.05 / max(px, 1e-4)), gone = step(.945, id) * smoothstep(.015, .05, e);
                    n = normalize(n + (t * (x - wide / 2 > 0 ? 1 : -1) * smoothstep(.085, .0, e2.x) + b * (y > high / 2 ? 1 : -1) * smoothstep(.085, .0, e2.y)) * .55 * (1 - gone) + (t * (id - .5) + b * (id2 - .5)) * .16); n = relief(float3(i.uv.xy, id * 5) * 1.3, n, 1.0, 1.7);
                    float crack = smoothstep(.84, .93, N(p * .55 + 3, .55).b) * smoothstep(.38, .60, N(p * .21, .5).r), wet1 = smoothstep(.48, .78, N(float2(p.x * .9, p.y * .10), .6).a); c *= lerp(.58, 1.36, id) * lerp(float3(1.10, .99, .86), float3(.90, .98, 1.08), id2) * lerp(.72, 1.20, fine) * lerp(1, .58, wet1) * lerp(1, .40, crack); c *= lerp(1, .34, joint) * lerp(1, .13 + .25 * smoothstep(high, 0, y), gone); ao *= lerp(1, .45, joint) * lerp(1, .35, gone);
                    float patchy = smoothstep(.62, .76, N(p * .7 + 9, .7).g); c = lerp(c, lerp(float3(.30, .33, .19), float3(.42, .33, .13), id) * (.5 + fine), patchy * .45 * (moss > 0 ? 1 : .35)); if (snow > 0) lies = max(smoothstep(.10, .035, high - y + (chip - .5) * .10) * step(.42, id2), gone * smoothstep(.15, .07, y + (chip - .5) * .08)) * smoothstep(.2, .4, blot);
                }
                else if (kind == CLIFF) // beds of rock, tilted, some of them standing out
                {
                    float warp = mixed(own.xz * .30 + own.y * .12, .5), q = N(own.xy * .8 + own.z * .7, 1.1).a, bed = (own.y + own.x * .15 - own.z * .08 + (warp - .5) * .55) / .27, row = floor(bed), f = bed - row, id = hash2(float2(row, 1.7)), id2 = hash2(float2(row, 8.3)), steep = 1 - saturate(abs(flat0.y) * 1.15 - .1);
                    n = relief(own * .75 + 3, n, .9, 2.6); n = relief(own * 1.9, n, 1.5, 1.3); n = normalize(n + float3(0, (smoothstep(.70, 1, f) - smoothstep(.30, 0, f)) * lerp(.25, .85, id2), 0) * steep); float seam = smoothstep(max(.10, px * 3), 0, f) * steep * step(.25, id2) * saturate(.06 / max(px, 1e-4)), split = smoothstep(.80, .91, N(float2(own.x * .8 + own.z * .65 + warp * .2 + id * .3, own.y * .16), .55).b) * steep, crack = smoothstep(.85, .94, N(own.xz * .5 + own.y * .55 + warp * .2, .55).b);
                    c *= lerp(.62, 1.30, id) * lerp(float3(1.12, .98, .84), float3(.92, .99, 1.06), id2) * lerp(.70, 1.24, q) * lerp(.78, 1.16, blot) * (1 - .62 * seam) * (1 - .60 * split) * (1 - .5 * crack); ao *= (1 - .45 * seam) * (1 - .5 * split) * (1 - .3 * crack); float where = smoothstep(.55, .70, N(own.xz * .33 + own.y * .2 + 3, .55).a), spot = smoothstep(.60, .74, N(own.xz * 1.1 + own.y * .9, .9).g); c = lerp(c, lerp(float3(.33, .36, .22), float3(.46, .34, .12), step(.55, N(own.xz * .2, .5).r)) * (.55 + q), spot * where * .55); c *= 1 + curve * .3;
                    if (snow > 0) lies = smoothstep(.62, .86, f + (q - .5) * .35) * step(.35, id2) * smoothstep(-.35, .1, flat0.y) * smoothstep(.30, .45, blot);
                }
                else if (kind == ICE)
                {
                    float2 q = own.xz - v.xz / max(.3, v.y) * .05; float a = N(own.xz * .42, .55).r, a2 = N(own.xz * .9 + 4, .6).a, deep = N(q * .5 + 7, .6).b; float2 w = float2(.012, .016) + px * .5; float c1 = smoothstep(w.x, 0, abs(a - .5)) , c2 = smoothstep(w.y, 0, abs(a2 - .5)) * .55, below = smoothstep(.03, 0, abs(N(q * .42, .55).r - .5)) * .30; float frost = smoothstep(.50, .74, blot * .6 + N(own.xz * 1.5, 1.2).a * .45); float cut = saturate(max(max(c1, c2), below)) * step(.25, N(own.xz * .2, .4).g + .1);
                    c = lerp(c * lerp(.35, 1.0, deep), float3(.62, .72, .80), saturate(cut * .75 + frost * .55)); rough = lerp(.05, .55, saturate(frost + cut * .5)); n = relief(own * .8, n, .8, .25 + frost); through = .3;
                }
                else if (kind == POOL) { float2 q = own.xz * 1.3; float r = N(q + _Time3 * .02, .6).a, mud = smoothstep(.45, .70, N(own.xz * .35 + 2, .5).r); n = normalize(n + float3(r - .5, 0, N(q.yx - _Time3 * .017, .6).r - .5) * .07); c *= lerp(.35, 1.5, mud) * lerp(.85, 1.15, blot); rough = lerp(.03, .16, mud); glowing += mirrored(reflect(-v, n), .1) * float3(.085, .080, .072); }
                else if (kind == SOIL) // the very ground it lies on, heaped up
                {
                    float2 w = float2(i.at.x, -i.at.z); float3 g = _Cook > .5 ? _Cooked1.Sample(trilinear_repeat_sampler, w / MAP).rgb : 0; g *= g; if (_Cook < .5) g = lin(meanAt(w)); float r = N(own.xz * 1.1, 1.2).a; c = g * i.color.rgb * 2 * lerp(.86, 1.12, r); n = relief(own * 1.6, n, 1.2, .7); rough = .92; float rip = sin(own.x * 26 + own.z * 7 + N(own.xz * .5, .5).r * 9) * smoothstep(0, .1, i.uv.x) * saturate(1.3 - px * 45); n = normalize(n + float3(rip * .16, 0, 0) * i.mat.z); c *= 1 + rip * .06 * i.mat.z;
                }
                else if (kind == SNOW) { snow = 1; }
                else if (kind == FLESH) { n = relief(own * 1.8, n, 1.2, .45); c *= lerp(.84, 1.14, blot); through = .30; }
                else if (kind == CRYSTAL)
                {
                    float3 d = refract(-v, n, .72); float a = N(own.xy * 1.1 + d.xy * .22 + own.z, .8).b, b = N(own.zy * 1.3 + d.zx * .38, 1.1).a, f = pow(1 - saturate(dot(n, v)), 2.2); float3 h = normalize(_SunDir + v); float flash1 = pow(saturate(dot(n, h)), 60) * 2.5, spark = step(.985, hash2(floor(own.xy * 60 + own.z * 40))) * pow(saturate(sin(_Time3 * 1.7 + hash2(floor(own.xz * 60)) * 40 + dot(v, 9))), 8);
                    glowing += c * (.16 + .55 * a * a + .35 * smoothstep(.62, .8, b)) + lerp(c, 1, .55) * f * .38 + (flash1 + spark * 1.6) * lerp(c, 1, .7); c *= .55; through = .6; metal = .1;
                }
                else if (kind == GLASS) discard; // PropGlass3D draws it
                else if (kind == BULB) { float f = .90 + .10 * sin(_Time3 * 2.6 + own.x * 37 + own.z * 53 + own.y * 29) + .05 * sin(_Time3 * 17 + own.x * 90); glowing += lerp(c, float3(1, .96, .86), .35 * saturate(dot(n, v))) * glow * f; glow = 0; c *= .5; }
                else if (kind == LIQUID) { float2 q = own.xz * 2.5; float r = N(q + _Time3 * .13, .7).a + N(q * 1.4 - _Time3 * .10, .9).a; n = normalize(n + float3(N(q + _Time3 * .13 + .02, .7).a * 2 - r, 0, N(q * 1.4 - _Time3 * .1 + .02, .9).a * 2 - r) * .8); c *= .6 + .5 * r; }
                else if (kind == COAL) { float r = N(own.xy * 2.3 + own.z * 1.7, 1.1).b, pulse = .72 + .28 * sin(_Time3 * 1.7 + own.x * 21 + own.z * 17); n = relief(own * 2.4, n, 1.6, 1.6); float3 e = c * float3(1, .75, .6); c = lerp(.012, .05, blot); glowing += e * glow * smoothstep(.48, .80, r) * pulse * 1.7 + e * glow * .08 * pulse; glow = 0; }
                if (kind == GATE)
                {
                    float3 t, b; frame(i.at, i.uv.xy, n, t, b); float2 slant = float2(dot(v, t), dot(v, b)) / max(.35, abs(dot(v, n))) * .8; float3 g = whirl((i.uv.xy * 2 - 1), -slant, lerp(c, dot(c, .33), -.15), frac(i.uv.z)) * i.mat.z * 4; g = lerp(g, flash.rgb * .5, flash.a); return ending(g * 1.15, i.fog);
                }
                // what lies on it: snow where it looks up, moss where it is damp
                float up = saturate(flat0.y);
                if (moss > 0) { float s = smoothstep(1.30 - moss * .75, 1.42 - moss * .70, up * .42 + blot * 1.05 + (1 - saturate(own.y * 1.5)) * (kind == MASONRY || kind == CLIFF ? .45 : .20)); float g = N(own.xz * 2.2 + own.y, 2.4).a; c = lerp(c, lin(float3(.27, .32, .13)) * (.45 + .9 * g), s * .92); n = normalize(lerp(n, relief(own * 5, n, 2.4, 2.2), s)); rough = lerp(rough, .95, s); metal *= 1 - s; }
                if (snow > 0) { float s = kind == SNOW ? 1 : max(lies, smoothstep(1.02 - snow * .80, 1.12 - snow * .72, up * .72 + blot * .42)); float3 m = kind == SNOW ? relief(own * 1.2, n, 1.0, .7) : n; float g = N(own.xz * 3 + own.y * 2, 2.2).a; float3 h = normalize(_SunDir + v); float spark = step(.975, hash2(floor(own.xz * 90 + own.y * 70))) * pow(saturate(dot(n, h)), 6); c = lerp(c, float3(.80, .86, .95) * (.88 + .20 * g) * (kind == SNOW ? min(1.1, i.color.rgb * i.color.rgb * float3(1.18, 1.14, 1.09)) : 1), s); n = normalize(lerp(n, m, s)); rough = lerp(rough, .80, s); metal *= 1 - s; through = lerp(through, .35, s); glowing *= 1 - s; glowing += spark * s * .8; ao = lerp(ao, max(ao, .7), s); }
                c *= tint.rgb; c = lerp(c, lin(flash.rgb), flash.a); UNITY_LIGHT_ATTENUATION(shadow, i, i.at);
                if (kind == LEAF || kind == BLADE) return ending(leafy(n, v, c, rough, ao, shadow, through, i.lamp) + glowing, i.fog);
                float3 light = shade(i.at, n, v, c, clamp(rough, .04, 1), metal, ao, shadow, through) + c * (kind == SOIL ? 0 : glow) + glowing; light += pow(1 - saturate(dot(n, v)), 3) * _SkyCol * .14 * ao; return ending(light, i.fog);
            }
            ENDCG
        }
        Pass
        {
            Tags { "LightMode" = "ShadowCaster" }
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_shadowcaster
            struct v2f { V2F_SHADOW_CASTER; float3 at : TEXCOORD1; float3 uv : TEXCOORD2; UNITY_VERTEX_INPUT_INSTANCE_ID };
            v2f vert(appdata i)
            {
                v2f o; UNITY_SETUP_INSTANCE_ID(i); UNITY_TRANSFER_INSTANCE_ID(i, o); float3 at = windy(laid(mul(unity_ObjectToWorld, float4(i.vertex.xyz, 1)).xyz), max(0, i.normal.w)); int kind = (int)(i.mat.x * 255 + .5); struct { float4 vertex; float3 normal; } v; v.vertex = mul(unity_WorldToObject, float4(at, 1)); v.normal = i.normal.xyz; o.at = at; o.uv = float3(i.uv, kind);
                TRANSFER_SHADOW_CASTER_NORMALOFFSET(o) if (kind == GLASS) o.pos = 0; return o;
            }
            float4 frag(v2f i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i); float a = UNITY_ACCESS_INSTANCED_PROP(Own, _PTint).a; if (UNITY_MATRIX_P._m33 < .5 && min(a, open(i.at)) < .999) discard; clip(a - grain(i.pos.xy) * .995 - .002); if (i.uv.z > .5 && i.uv.z < 1.5) clip(_Leaves.Sample(sampler_Leaves, i.uv.xy).a - .42); SHADOW_CASTER_FRAGMENT(i)
            }
            ENDCG
        }
    }
}
