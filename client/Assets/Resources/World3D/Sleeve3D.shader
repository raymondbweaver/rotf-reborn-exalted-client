// Our own sleeves in first person: woven cloth that folds as the elbow bends, embroidered cuffs, bracers, plates. SleeveForge.cs hangs the cloth; here it follows the arm's middle line.
Shader "Exalted/Sleeve3D"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+10" }
        CGINCLUDE
        #pragma target 4.5
        #include "Hand3D.cginc"
        float4 _Line[24], _Out[24], _Side, _Mix, _Dye[10], _Arm; // the middle line and its outer side; across it; how much of each of the four folds; colours; twist, sway across and out, the kind of trim
        struct appdata { float4 vertex : POSITION; float4 kind : COLOR; float4 o0 : TEXCOORD0; float4 o1 : TEXCOORD1; float4 o2 : TEXCOORD2; float4 o3 : TEXCOORD3; float4 n0 : TEXCOORD4; float4 n1 : TEXCOORD5; float4 n2 : TEXCOORD6; float4 n3 : TEXCOORD7; };
        void placed(appdata v, out float3 at, out float3 n, out float ridge, out float3 outward)
        {
            float s = saturate((v.vertex.x + .03) / .46) * 22.999; int i = (int)s; s -= i; float3 p = lerp(_Line[i].xyz, _Line[i + 1].xyz, s), o = normalize(lerp(_Out[i].xyz, _Out[i + 1].xyz, s)), way = cross(o, _Side.xyz); // may lie glossed: then _Side does too
            way *= _Side.w; float4 off = v.o0 * _Mix.x + v.o1 * _Mix.y + v.o2 * _Mix.z + v.o3 * _Mix.w; float3 m = v.n0.xyz * _Mix.x + v.n1.xyz * _Mix.y + v.n2.xyz * _Mix.z + v.n3.xyz * _Mix.w; float sn, cs; sincos(_Arm.x * v.kind.b, sn, cs); off.xy = float2(off.x * cs - off.y * sn, off.x * sn + off.y * cs); m.xy = float2(m.x * cs - m.y * sn, m.x * sn + m.y * cs);
            float loose = v.kind.a > .5 / 255 ? 0 : smoothstep(.05, .20, v.vertex.x); off.xy += _Arm.yz * loose * float2(1, 1) * (.6 + .4 * sin(v.vertex.y * 2 + v.vertex.x * 18)); at = p + o * off.x + _Side.xyz * off.y + way * off.z; n = o * m.x + _Side.xyz * m.y + way * m.z; ridge = off.w; outward = o * off.x + _Side.xyz * off.y;
        }
        ENDCG
        Pass
        {
            Tags { "LightMode" = "ForwardBase" }
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight
            struct v2f { float4 pos : SV_POSITION; float3 at : TEXCOORD0; float3 n : TEXCOORD1; float4 along : TEXCOORD2; float3 around : TEXCOORD3; nointerpolation float stuff : TEXCOORD4; SHADOW_COORDS(5) };
            v2f vert(appdata v)
            {
                v2f o; float ridge; placed(v, o.at, o.n, ridge, o.around); o.pos = onscreen(o.at); o.along = float4(v.vertex.xyz, ridge); o.stuff = round(v.kind.r * 255); v.vertex = float4(o.at, 1); TRANSFER_SHADOW(o); return o;
            }

            /// Threads over and under each other. x how high, y which thread
            float2 weave(float2 uv, float period) { float2 q = uv / period, c = floor(q), f = frac(q) - .5; float over = fmod(abs(c.x + c.y), 2); float a = 1 - 4 * f.x * f.x, b = 1 - 4 * f.y * f.y; return over < .5 ? float2(a * (.45 + .55 * b), hash2(float2(c.x, 7))) : float2(b * (.45 + .55 * a), hash2(float2(3, c.y))); }
            float clothy(float2 uv, float k) { return weave(uv, .00135).x * .00030 * k + (N(uv * float2(1, .35), 13).r * .0034 + N(uv * float2(.45, 1) + .4, 27).b * .0013 + abs(N(uv * float2(.7, .5) + .2, 6).a - .5) * .0050); }
            /// The band's needlework: rows of thread that make a pattern. x how high, y how much of it is thread
            float2 needle(float2 uv, float s)
            {
                float v = (s + .005) / .0525, u = uv.x / .0165; float inside = smoothstep(.24, .27, v) * smoothstep(.66, .63, v), y = (v - .45) / .18; float2 f = float2(frac(u) * 2 - 1, y); float d; int kind = (int)_Arm.w;
                if (kind == 0) d = abs(abs(f.x) + abs(f.y) * .9 - .72) - .13; else if (kind == 1) d = abs(f.y - .55 * sin(u * 6.2832)) - .20; else if (kind == 2) d = min(length(f * float2(1, .9)) - .30, abs(length(f * float2(1, .9)) - .72) - .12); else d = min(abs(abs(f.x) - .5 + f.y * .25) - .13, abs(f.y) - .12);
                float ink = smoothstep(.06, -.04, d) * inside, stitch = .6 + .4 * sin((uv.x + s * (f.x > 0 ? 1 : -1)) * 6.2832 / .0011); return float2(ink * (.00035 + .00025 * stitch * FINE(.0030)), ink);
            }

            float4 frag(v2f i, out uint cover : SV_Coverage) : SV_Target
            {
                cover = thin(i.pos, _Tint.a); float2 uv = float2(i.along.z, i.along.x); foot = max(length(ddx(uv)), length(ddy(uv))); if (foot > .01) foot = length(ddx(i.at)); float3 v = toward(i.at); float a = i.along.y; float3 b = float3(cos(a), sin(a), 0), own = float3(b.xy * .040, i.along.x); int stuff = (int)i.stuff;
                Look k = (Look)0; k.n = normalize(i.n); if (dot(k.n, normalize(i.around)) < -.45 && stuff != 5 && stuff != 4) k.n = -k.n; if (dot(k.n, v) < -.05) k.n = -k.n; k.rough = .9; k.open = 1; float ridge = saturate(i.along.w), hollow = saturate(-i.along.w); k.c = lin(_Dye[stuff].rgb); float2 c0 = covered(i.at, k.n); float3 ox = float3(ddx(uv), 0), oy = float3(ddy(uv), 0);
                if (stuff == 4 || stuff == 6)
                {
                    float w = FINE(.0036), h = clothy(uv, w), hx = clothy(uv + ox.xy, w), hy = clothy(uv + oy.xy, w); float2 t = weave(uv, .00135), ink = 0; float seam = 0;
                    if (stuff == 4) { float z = abs(a - 3.95) * .055, puck = sin(i.along.x * 1100 + sin(i.along.x * 260) * 2); seam = exp(-z * z / .0000022); float q = exp(-z * z / .000060); h -= seam * .0011 - q * puck * .00035; float zx = abs(a + ddx(a) - 3.95) * .055, zy = abs(a + ddy(a) - 3.95) * .055; hx -= exp(-zx * zx / .0000022) * .0011 - q * sin((i.along.x + ox.y) * 1100 + sin(i.along.x * 260) * 2) * .00035; hy -= exp(-zy * zy / .0000022) * .0011 - q * sin((i.along.x + oy.y) * 1100 + sin(i.along.x * 260) * 2) * .00035; }
                    else
                    {
                        ink = needle(uv, uv.y); h += ink.x; hx += needle(uv + ox.xy, uv.y + ox.y).x; hy += needle(uv + oy.xy, uv.y + oy.y).x; float v1 = (uv.y + .005) / .0525, row = min(abs(v1 - .205), abs(v1 - .695)), st = step(.42, frac(uv.x / .0034)); float thread = smoothstep(.022, .010, row) * st * FINE(.0040); h += thread * .00045; k.c *= lerp(1, .55, smoothstep(.030, .012, row) * (1 - thread)); ink.y = max(ink.y, thread * .8); float pipe = smoothstep(.06, .03, abs(v1 - .10)) + smoothstep(.06, .03, abs(v1 - .80)); ink.y = max(ink.y, saturate(pipe) * .85);
                    }
                    k.n = dent(k.n, i.at, hx - h, hy - h, 1.1); float slub = N(float2(uv.x * 1.0, uv.y * .06), 60).r * .5 + N(float2(uv.x * .06, uv.y), 60).a * .5, blot = N(uv, 4.3).r; k.c *= lerp(1, .58 + .55 * t.x + .18 * (t.y - .5), w) * (.72 + .56 * slub) * (.52 + .96 * blot);
                    float grey = dot(k.c, float3(.3, .59, .11)); k.c = lerp(k.c, lerp(k.c, grey.xxx, .42) * 1.65 + .012, ridge * .55); k.c *= 1 - .76 * smoothstep(0, .8, hollow); k.c *= 1 - .5 * seam; float dirt = smoothstep(.45, .75, N(uv + .37, 6.1).a) * smoothstep(.11, .0, abs(uv.y - .035)) + .4 * smoothstep(.60, .8, N(uv + .1, 2.7).r); k.c = lerp(k.c, float3(.055, .040, .028), saturate(dirt) * .42);
                    if (ink.y > 0) { k.c = lerp(k.c, lin(_Dye[3].rgb) * (.55 + .5 * t.x), ink.y); k.metal = ink.y * .55; k.rough = lerp(.9, .42, ink.y); } k.open = 1 - .72 * smoothstep(0, .8, hollow); k.sheen = .55 * (1 - ink.y); k.through = .10;
                }
                else if (stuff == 5) { k.c *= .5 + .5 * N(uv, 21).r; k.open = saturate(.05 + 1.4 * i.along.w + 1.0); k.open *= k.open; k.c *= k.open; }
                else if (stuff == 1)
                {
                    // two rows of stitches along the borders
                    float row = min(abs(uv.y - .0135), abs(uv.y - .1385)); float st = smoothstep(.0012, .0005, row), on = step(.35, frac(uv.x / .0042)); leather(k, i.at, own, b, ridge, max(hollow, st * (1 - on) * .8)); if (st * on > .1) { k.c = lerp(k.c, float3(.32, .24, .15), st * FINE(.004)); k.rough = .8; }
                }
                else steel(k, i.at, own * 1.2, b, ridge, hollow, stuff == 3);
                k.c = lerp(k.c * _Tint.rgb, lin(_Flash.rgb), _Flash.a); UNITY_LIGHT_ATTENUATION(shadow, i, i.at + ORIGIN); float3 light = lit(i.at, k.n, v, k.c, k.rough, k.metal, c0.x * k.open, c0.y, shadow, k.through, k.sheen); if (!(dot(light, 1) < 1e4)) light = k.c * .3; return finish(min(light, 14), i.at + ORIGIN);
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
            struct v2f { V2F_SHADOW_CASTER; }; struct Caster { float4 vertex; float3 normal; };
            v2f vert(appdata v0) { v2f o; float3 at, n, r; float w; placed(v0, at, n, w, r); Caster v; v.vertex = float4(at, 1); v.normal = normalize(n); TRANSFER_SHADOW_CASTER_NORMALOFFSET(o) return o; }
            float4 frag(v2f i) : SV_Target { clip(ghost(i.pos, _Tint.a)); SHADOW_CASTER_FRAGMENT(i) }
            ENDCG
        }
    }
}
