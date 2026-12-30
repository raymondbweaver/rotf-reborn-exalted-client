// What our own hands hold, close to the eye: weapons and the things abilities use. The materials are Figure3D's (Stuff in FiguresClay.cs), with metal that mirrors sky and land, stones
// with facets inside, soft shadows of the fingers, bows whose limbs bend, and parts that move on up to four bones.
Shader "Exalted/Held3D"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+10" }
        CGINCLUDE
// Upgrade NOTE: excluded shader from OpenGL ES 2.0 because it uses non-square matrices
#pragma exclude_renderers gles
        #pragma target 4.5
        #include "Hand3D.cginc"
        float4 _Ink[108]; // four bones of three rows; then three rows a colour as FigureInk.Colors writes them: rgb and stuff; glow, size of the pattern; a second tone, unused here
        float4 _Bow, _Life; // a bow: how far its limbs bend back, half its length. its own number, how brightly its stones burn, how much cloth waves, how far a sheet is unrolled
        struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float4 color : COLOR; uint4 bones : TEXCOORD0; float4 weights : TEXCOORD1; };

        float3x4 skinned(inout appdata v)
        {
            if (_Bow.y > 0) { float t = v.bones.y == 1 ? v.weights.y : 0, far = v.bones.x > 1 || v.bones.x == 1 ? 0 : t > .001 ? (1 - t) * .93 : pow(abs(v.vertex.y) / _Bow.y, 2); v.vertex.z -= _Bow.x * far; v.vertex.y *= 1 - _Bow.x * .55 * far; }
            if (_Life.z > 0) { float low = saturate(.10 - v.vertex.y) * 2.2; v.vertex.xz += _Life.z * low * float2(sin(v.vertex.y * 17 + _Time3 * 11), cos(v.vertex.y * 13 + v.vertex.x * 9 + _Time3 * 9)) * .030; }
            float3x4 m = 0; for (int i = 0; i < 4; i++) { if (v.weights[i] <= 0) continue; int b = (int)v.bones[i] * 3; m += float3x4(_Ink[b], _Ink[b + 1], _Ink[b + 2]) * v.weights[i]; } return m;
        }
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
            struct v2f { float4 pos : SV_POSITION; float3 at : TEXCOORD0; float3 n : TEXCOORD1; float3 own : TEXCOORD2; float3 bind : TEXCOORD3; float4 more : COLOR; nointerpolation float slot : TEXCOORD4; float3 eye : TEXCOORD5; SHADOW_COORDS(6) };
            v2f vert(appdata v)
            {
                v2f o; float3x4 m = skinned(v); float3 p = mul(m, float4(v.vertex.xyz, 1)), n = mul((float3x3)m, v.normal); o.at = p; o.pos = onscreen(o.at); o.n = n; o.own = v.vertex.xyz + _Life.x * 7; o.eye = mul(transpose((float3x3)m), _WorldSpaceCameraPos - ORIGIN - o.at); o.bind = v.normal; o.more = v.color; o.slot = round(v.color.r * 255);
                v.vertex = float4(p, 1); TRANSFER_SHADOW(o); return o;
            }

            /// Rows of overlapping scales: x how high, y which one, zw the slope
            float4 scaled(float2 p, float size)
            {
                p /= size; float row = floor(p.y); float best = -1; float4 o = 0; for (int i = 0; i < 2; i++) { float r = row + i; float2 q = float2(frac(p.x + r * .5) - .5, p.y - r); float d = length(float2(q.x * 1.05, max(0, q.y + .15))), h = 1 - smoothstep(.38, .62, d); if (q.y < .62 && h > 0 && best < 0) { best = h; o = float4(h * (.55 - q.y * .5), hash2(float2(floor(p.x + r * .5), r)), 0, 0); o.zw = float2(-q.x * 1.8, -.9) * h / size; } } return o;
            }
            /// Light caught between the facets inside a cut stone
            float2 facets(float3 p, float3 d)
            {
                float f0 = 1, spark = 0; for (int j = 0; j < 4; j++) { float3 m = normalize(float3(sin(j * 2.4 + .3), cos(j * 1.7 + .8), sin(j * 4.1 + 1.9))); float s = abs(frac(dot(p + d * (.004 + .006 * j), m) * 78 + j * .37) - .5) * 2; f0 = min(f0, s * .8 + .35 * step(.5, frac(j * .5 + dot(d, m) * 3))); spark += pow(s, 9) * .3; } return float2(f0, spark);
            }

            float4 frag(v2f i, bool front : SV_IsFrontFace, out uint cover : SV_Coverage) : SV_Target
            {
                cover = thin(i.pos, _Tint.a); foot = max(length(ddx(i.own)), length(ddy(i.own))); int s = 12 + (int)i.slot * 3; float4 ink = _Ink[s], more = _Ink[s + 1]; int stuff = (int)(ink.a + .5); float size = max(.05, more.y), glow = more.x * (.42 + 3.4 * _Life.y / (1 + 1.1 * _Life.y)); /* a cast lights it up, but what is on it stays to be seen */
                float3 n = i.n / max(length(i.n), 1e-4), v = toward(i.at), b = i.bind / max(length(i.bind), 1e-4), own = i.own; if (dot(n, v) < -.05) n = -n; float3 c = lin(ink.rgb) * lerp(.55, 1, i.more.a) * _Tint.rgb; float open = i.more.g, edge = (i.more.b - .5) * 2, hollow = saturate(-edge), worn = saturate(edge), rough = .8, metal = 0, through = 0, sheen = 0; float3 emit = 0;
                if (stuff == 0)
                {
                    // cloth: soft folds that hang, a weave close up, worn and faded on the edges
                    float4 f = grain(own * float3(1, .32, 1), b, 1.9), g = grain(own + 3, b, 5.2); float3 slope = f.xyz * float3(1, .32, 1) * .030 + g.xyz * .0042; float2 q = side(own, b) * 900 / size; float k = saturate(2.2 - foot * 1900 / size); if (k > 0) { float2 t = sin(q); float o = sin(floor(q.x / 6.2832) * 3.1416 + floor(q.y / 6.2832) * 3.1416 + .5); c *= 1 - .16 * k * (1 - abs(o > 0 ? t.x : t.y)); slope += k * .25 * float3(cos(q.x), cos(q.y), 0) * .6; }
                    n = bend(n, i.at, own, slope); c *= .74 + .52 * f.w; c = lerp(c, dot(c, .333).xxx * 1.25 + .012, worn * .30 + .10 * g.w); rough = .92; sheen = .5; c *= 1 - hollow * .45;
                }
                else if (stuff == 1) { Look k = (Look)0; k.c = c; k.n = n; k.rough = .6; k.open = 1; leather(k, i.at, own, b, worn, hollow); c = k.c; n = k.n; rough = k.rough; open *= k.open; }
                else if (stuff == 2 || stuff == 3)
                {
                    Look k = (Look)0; k.c = c; k.n = n; k.rough = .3; k.open = 1; if (size > 1.5 && size < 2.5) { float3 p0 = own - _Life.x * 7; float g0 = chased(p0), w0 = FINE(.010); n = k.n = dent(n, i.at, (g0 - chased(p0 + ddx(p0))) * .00045 * w0, (g0 - chased(p0 + ddy(p0))) * .00045 * w0, .9); hollow = max(hollow, saturate(g0) * .62 * w0); } if (size > 2.5) blade(k, i.at, own - _Life.x * 7, worn, hollow, size > 3.5); else steel(k, i.at, own, b, worn, saturate(hollow + (1 - open) * .55), stuff == 3); c = k.c; n = k.n; rough = k.rough; metal = k.metal; open *= k.open;
                }
                else if (stuff == 4)
                {
                    float4 f = grain(own, b, 4.2), g = grain(own + 4, b, 15); n = bend(n, i.at, own, f.xyz * .0030 + g.xyz * .0016 * FINE(.03)); c *= .90 + .20 * f.w; c = lerp(c, c * float3(1.08, .72, .62), saturate(hollow * .9 + smoothstep(.55, .8, f.w) * .25)); rough = .52 + .12 * (g.w - .5); through = .30; sheen = .12;
                }
                else if (stuff == 5 || stuff == 6)
                {
                    // strands: long streaks down the body, lit in bands
                    bool fur = stuff == 6; float3 k = fur ? float3(1, .28, 1) : float3(1, .10, 1); float4 f = grain(own * k, b, fur ? 7 : 9), g = grain(own * k + 5, b, 21), h = grain(own, b, 2.2); float3 slope = (f.xyz * .010 + g.xyz * .0045 * FINE(.03)) * k * (fur ? 1.25 : 1); n = bend(n, i.at, own, slope + (fur ? h.xyz * .012 : 0)); c *= lerp(.42, 1.45, f.w) * (.8 + .4 * g.w) * (.8 + .4 * h.w); rough = fur ? .78 : .46; sheen = fur ? .6 : .25; through = .12; c *= 1 - hollow * .5; c += c * worn * .35;
                }
                else if (stuff == 7)
                {
                    float2 q = side(own, b); float z = .052 * size; float4 f = scaled(q, z), h = grain(own, b, 2.1); float k = FINE(z * 1.4); float3 a = abs(b), g = a.x > a.y && a.x > a.z ? float3(0, f.w, f.z) : a.y > a.z ? float3(f.z, 0, f.w) : float3(f.zw, 0); n = bend(n, i.at, own, g * z * .42 * k + h.xyz * .008); c *= lerp(1, .62 + .62 * f.x + .30 * f.y, k); c *= .74 + .5 * h.w; c = lerp(c, c * 1.6 + .02, worn * .5); rough = lerp(.50, .36, f.x * k); c *= 1 - hollow * .5;
                }
                else if (stuff == 8) { float4 f = grain(own, b, 3), g = grain(own * float3(1, .3, 1), b, 9); n = bend(n, i.at, own, f.xyz * .006 + g.xyz * float3(1, .3, 1) * .003); c *= .80 + .36 * f.w; c = lerp(c, c * float3(.42, .30, .18), saturate(hollow * 1.5 + (1 - open) * 1.1)); rough = .56; through = .12; }
                else if (stuff == 9) { Look k = (Look)0; k.c = c; k.n = n; k.open = 1; timber(k, i.at, own, b, worn, hollow, size); c = k.c; n = k.n; rough = k.rough; open *= k.open; }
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
                    float f = N(own.xy * float2(1, .5) + float2(own.z, -_Time3 * .10), 1.4).r, rim = pow(1 - saturate(dot(n, v)), 1.6); clip(ghost(i.pos, _Tint.a * saturate(.62 + .55 * rim + .5 * (f - .4) + open * .2))); emit = c * (.35 + 1.5 * rim) * (.6 + .8 * f); c *= .35; rough = .9;
                }
                else if (stuff == 13) { float f = N(own.xy * float2(1, .55) + float2(own.z * .7, -_Time3 * .55), 1.7).r, g = N(own.zy * float2(1, .6) + float2(own.x, -_Time3 * .8), 3.1).a, hot = saturate(dot(n, v)) * .8 + (f + g - 1) * 1.1; emit = lerp(c * float3(.9, .35, .3), lerp(c, 1, .55) * float3(1.25, 1.1, .8), smoothstep(.1, .8, hot)) * (1.1 + 1.9 * smoothstep(.2, 1, hot)); c *= .1; }
                else if (stuff == 14)
                {
                    // cut stone: every facet its own mirror, and light thrown about between facets inside
                    float3 e = normalize(i.eye), d = refract(-e, b * (dot(b, e) < 0 ? -1 : 1), .60); float2 f = facets(own, d), f2 = facets(own + d * .011 + 3.1, d); float rim = pow(1 - saturate(dot(n, v)), 2.2), core = saturate(dot(n, v)), depth = f.x * .55 + f2.x * .45; float3 deep = c * c * 1.4; float3 pure = pow(max(c, .001), 1.6) * 1.25; emit = lerp(deep * .10, pure * 1.3, depth * depth * depth) * (.12 + glow * (.25 + 1.5 * depth)) + lerp(pure, 1, .25) * (f.y * (.20 + glow * .6) + f2.y * .16) + pure * pow(core, 4) * glow * .55 + lerp(c, 1, .22 * pow(core, 5)) * _Life.y * _Life.y * (1.1 + 1.6 * core) * (.35 + .65 * depth); glow = 0; c = deep * (.25 + .5 * depth); rough = .05; metal = .10; c = lerp(c, 1, worn * .06);
                }
                else if (stuff == 15) { float4 f = grain(own, b, 2.2), g = grain(own + 2, b, 9); n = bend(n, i.at, own, f.xyz * .010 + g.xyz * .0022); c *= .70 + .55 * f.w; c = lerp(c, c * 1.7 + .02, worn * .6); c *= 1 - hollow * .6; rough = .26 + .2 * (g.w - .4); metal = .12; }
                else if (stuff == 16) { float4 f = grain(own, b, 2.4), g = grain(own + 6, b, 7); n = bend(n, i.at, own, f.xyz * .018 + g.xyz * .004); float vein = smoothstep(.62, .80, N(side(own, b), 1.5).b); c *= .76 + .5 * f.w; c = lerp(c, c * float3(.62, .38, .42), vein * .55 + hollow * .5); rough = .32; through = .4; }
                else if (stuff == 17) { rough = .24; c *= .9; }
                else if (stuff == 18) { emit = c * (.6 + glow) * (1.0 + .12 * sin(_Time3 * 3 + _Life.x * 40)); emit = lerp(emit, max(emit.r, max(emit.g, emit.b)).xxx, .16 * saturate(dot(n, v))); c *= .2; glow = 0; rough = .3; }
                else if (stuff == 19) { float4 f = grain(own, b, 4.5); n = bend(n, i.at, own, f.xyz * .008); c *= .64 + .7 * f.w; rough = .55; through = .7; c = lerp(c, c * 1.5, worn * .5); }
                else { float2 q = side(own, b); float z = .060 * size; float4 f = scaled(q, z), h = grain(own * float3(1, .3, 1), b, 13); float k = FINE(z * 1.3); float3 a = abs(b), g = a.x > a.y && a.x > a.z ? float3(0, f.w, f.z) : a.y > a.z ? float3(f.z, 0, f.w) : float3(f.zw, 0); n = bend(n, i.at, own, g * z * .20 * k + h.xyz * float3(1, .3, 1) * .004); c *= lerp(1, .70 + .45 * f.x + .28 * f.y, k) * (.8 + .4 * h.w); rough = .66; sheen = .35; through = .25; } // feathers

                c = lerp(c, lin(_Flash.rgb), _Flash.a); emit += c * glow * 1.2; UNITY_LIGHT_ATTENUATION(shadow, i, i.at + ORIGIN); float2 c0 = covered(i.at, n); open *= lerp(1, .8, hollow); float3 light = lit(i.at, n, v, c, rough, metal, open * c0.x, c0.y, shadow * smoothstep(.05, .55, open + .18), through, sheen) + emit * _Tint.rgb; if (stuff == 2) light = lerp(light, dot(light, float3(.30, .55, .15)) * float3(.97, 1, 1.05), size > 2.5 ? .72 : .5); // steel keeps little of the sky's hue
                if (!(dot(light, 1) < 1e4)) light = c * .3; return finish(min(light, 14), i.at + ORIGIN);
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
            struct v2f { V2F_SHADOW_CASTER; };
            v2f vert(appdata v) { v2f o; float3x4 m = skinned(v); v.vertex = float4(mul(m, float4(v.vertex.xyz, 1)), 1); v.normal = normalize(mul((float3x3)m, v.normal)); TRANSFER_SHADOW_CASTER_NORMALOFFSET(o) return o; }
            float4 frag(v2f i) : SV_Target { clip(ghost(i.pos, _Tint.a)); SHADOW_CASTER_FRAGMENT(i) }
            ENDCG
        }
    }
}
