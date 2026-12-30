// Our own hands in first person: skin with creases, veins and blood under it, nails, gloves and gauntlets. HandForge.cs makes the mesh, HandRig.cs bends it.
Shader "Exalted/Hand3D"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+10" }
        CGINCLUDE
// Upgrade NOTE: excluded shader from OpenGL ES 2.0 because it uses non-square matrices
#pragma exclude_renderers gles
        #pragma target 4.5
        #include "Hand3D.cginc"
        float4 _Bone[51]; float4 _Dye[10]; float4 _Skin; // three rows a bone; a colour for every material; the skin's own, and how cold it is
        struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float4 kind : COLOR; float4 place : TEXCOORD0; uint4 bones : TEXCOORD1; float4 weights : TEXCOORD2; };
        float3x4 skinned(appdata v) { float3x4 m = 0; for (int i = 0; i < 4; i++) { if (v.weights[i] <= 0) continue; int b = (int)v.bones[i] * 3; m += float3x4(_Bone[b], _Bone[b + 1], _Bone[b + 2]) * v.weights[i]; } return m; }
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
            struct v2f { float4 pos : SV_POSITION; float3 at : TEXCOORD0; float3 n : TEXCOORD1; float3 own : TEXCOORD2; float3 bind : TEXCOORD3; float4 kind : COLOR; float4 place : TEXCOORD4; nointerpolation float stuff : TEXCOORD5; SHADOW_COORDS(6) };
            v2f vert(appdata v)
            {
                v2f o; float3x4 m = skinned(v); o.at = mul(m, float4(v.vertex.xyz, 1)); o.n = mul((float3x3)m, v.normal); o.pos = onscreen(o.at); o.own = v.vertex.xyz; o.bind = v.normal; o.kind = v.kind; o.place = v.place; o.stuff = round(v.kind.r * 255); v.vertex = float4(o.at, 1); TRANSFER_SHADOW(o); return o;
            }

            float line1(float x, float w) { x /= w; return exp(-x * x); }
            /// The skin's relief in tiles. creases: how deep in a fold
            float relief(float3 own, float3 b, float4 place, float finger, out float creases)
            {
                float2 q = side(own, b); float wob = (N(q, 14).r - .5) * .0022, wob2 = (N(q + .7, 23).a - .5) * .0016, d1 = place.x + wob, d2 = place.y + wob, back = smoothstep(.05, .55, place.z), front = smoothstep(.15, -.45, place.z); creases = 0;
                float inner = line1(d1, .00055) + .7 * line1(d1 + .0026 + wob2, .00045) + .9 * line1(d2, .00055) + .35 * line1(d2 - .0022, .0004), a = exp(-d1 * d1 / .000038), c = exp(-d2 * d2 / .000016);
                float outer = a * pow(1 - abs(sin((d1 + wob2) * 1250)), 3) + .8 * c * pow(1 - abs(sin((d2 + wob2) * 1700)), 3); creases = finger * (front * inner + back * outer * .75); float h = -creases * .00060;
                float hollow = 1 - finger, palm = smoothstep(-.15, -.6, b.y) * hollow, top = smoothstep(.2, .7, b.y) * hollow; float2 p = own.xz; float l = line1(p.y - .0715 - .0035 * sin(p.x * 70 + .6) + wob * .4, .0007) * step(-.014, p.x) + line1(p.y - .057 + .36 * (p.x + .030) + wob * .4, .0007) * step(p.x, .026) + line1(length(p - float2(-.036, .026)) - .0315 + wob * .4, .0008); creases += palm * l * .9; h -= palm * l * .00050;
                float w = line1(own.z + .0045 + wob, .0007) + .6 * line1(own.z - .0005 + wob2, .0006); w *= smoothstep(.1, -.5, b.y) * step(own.z, .012); creases += w * .8; h -= w * .00040;
                // veins on the back, wandering toward the knuckles
                float2 vp = float2(p.x + .010 * (N(p, 9).r - .5) + .10 * p.y * sign(p.x) * .4, p.y * .28); float vein = 1 - abs(N(vp, 17).r * 2 - 1); vein = smoothstep(.86, .985, vein) * top * smoothstep(-.03, .02, own.z) * smoothstep(.088, .070, own.z); h += vein * .00075;
                // the skin's own net, and pores
                float4 k = N(q, 46), m = N(q * float2(1.3, .8) + .3, 110); h += (abs(k.r - .5) * .00036 * FINE(.010) + (m.g - .5) * .00015 * FINE(.004)) + (N(q, 21).r - .5) * .0005; return h;
            }

            float4 frag(v2f i, bool front : SV_IsFrontFace, out uint cover : SV_Coverage) : SV_Target
            {
                cover = thin(i.pos, _Tint.a); foot = max(length(ddx(i.own)), length(ddy(i.own))); float3 v = toward(i.at), b = normalize(i.bind); Look k = (Look)0; k.n = normalize(i.n); if (dot(k.n, v) < -.12) k.n = -k.n; k.rough = .8; k.open = 1; int stuff = (int)i.stuff; float edge = (i.kind.b - .5) * 2, ridge = saturate(edge), hollow = saturate(-edge), red = i.kind.g, finger = i.kind.a;
                float2 c0 = covered(i.at, k.n); float skin = 0, thin = 0; bool nail = stuff == 8;
                if (stuff == 0)
                {
                    float cr, c1, c2; float3 ox = ddx(i.own), oy = ddy(i.own); float4 px = ddx(i.place), py = ddy(i.place); float h = relief(i.own, b, i.place, finger, cr); k.n = dent(k.n, i.at, relief(i.own + ox, b, i.place + px, finger, c1) - h, relief(i.own + oy, b, i.place + py, finger, c2) - h, .75);
                    float2 q = side(i.own, b); float m = N(q, 7).r, m2 = N(q + .4, 19).a, freckle = smoothstep(.80, .93, N(q + .2, 33).b) * smoothstep(-.1, .5, b.y); float3 base = lin(_Skin.rgb), blood = base * float3(1.08, .60, .60), pale = base * float3(1.10, 1.06, 1.02); float palm = saturate(-b.y * 1.6 - .1);
                    k.c = lerp(base, pale, palm * .45); k.c = lerp(k.c, blood, saturate(red * .80 + (m - .5) * .60 + palm * .10)); k.c *= .90 + .20 * m2; k.c = lerp(k.c, base * float3(.62, .42, .32), freckle * .30); k.c = lerp(k.c, base * float3(.72, .90, 1.02), .42 * smoothstep(.45, .85, N(i.own.xz * float2(1, .28), 17).b) * saturate(b.y) * (1 - finger));
                    k.c *= lerp(1, float3(.58, .38, .34), saturate(cr) * .80); k.c *= lerp(1, .86 + .28 * N(q + .6, 62).g, FINE(.006)); k.c *= lerp(1, .80, hollow * .4); k.rough = .50 - .10 * red + .16 * (m2 - .5) + .12 * palm; skin = 1; thin = finger * .8 + .15;
                }
                else if (nail)
                {
                    float u = i.place.x * 2 - 1, w = i.place.y; float3 base = lin(_Skin.rgb); k.c = lerp(base * float3(1.16, .82, .76), base * float3(1.25, 1.12, 1.05), smoothstep(.30, .16, w + .10 * u * u) * .75); k.c = lerp(k.c, float3(.70, .62, .52), smoothstep(.87, .92, w - .06 * u * u)); k.c *= 1 - .45 * smoothstep(.84, 1, abs(u)) - .4 * smoothstep(.07, .0, w); k.c *= .94 + .12 * N(float2(u * .06, w * .004), 30).r; k.rough = .27; skin = .7; thin = .5;
                }
                else { k.c = lin(_Dye[stuff].rgb); if (stuff == 1) leather(k, i.at, i.own, b, ridge, hollow); else steel(k, i.at, i.own * 1.3, b, ridge, hollow, stuff == 3); }
                k.c = lerp(k.c * _Tint.rgb, lin(_Flash.rgb), _Flash.a); UNITY_LIGHT_ATTENUATION(shadow, i, i.at + ORIGIN); float3 light = lit(i.at, k.n, v, k.c, k.rough, k.metal, c0.x * k.open, c0.y, shadow, k.through, k.sheen);
                if (skin > 0)
                {
                    // light that went in beside a place and comes out reddened: past the edge of the shade, in soft shadows, and through a finger against the sun
                    float nl = dot(normalize(i.n) * (dot(i.n, k.n) < 0 ? -1 : 1) * .55 + k.n * .45, _SunDir); float3 wrap = float3(.38, .15, .08) * skin, soft = saturate((nl + wrap) / (1 + wrap)); soft *= soft * .35 + .65; float3 sh = pow(c0.y, float3(.45, .95, 1.15)); light += _SunCol * shadow * k.c * max(0, soft * sh - saturate(dot(k.n, _SunDir)) * c0.y) * .95;
                    float back = saturate(dot(v, -_SunDir) * .5 + .5) * saturate(-nl + .35); light += _SunCol * shadow * thin * back * back * float3(.50, .085, .035) * lerp(.35, 1, c0.y); light += k.c * float3(.16, .055, .035) * (1 - c0.x) * (_SkyCol + _SunCol * .22);
                }
                if (!(dot(light, 1) < 1e4)) light = k.c * .3; return finish(min(light, 14), i.at + ORIGIN);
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
