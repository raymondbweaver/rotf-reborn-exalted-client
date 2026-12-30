// Blades of grass, and pebbles where nothing grows, straight from the graphics card: every instance looks up what the ground under it is made of.
Shader "Exalted/Grass3D"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+10" }
        Pass
        {
            Tags { "LightMode" = "ForwardBase" }
            Cull Off
            CGPROGRAM
            #pragma target 4.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight
            #include "Soil3D.cginc"
            struct Tuft { float2 at; float2 more; float3 color; float up; }; StructuredBuffer<Tuft> _Tufts;
            struct v2f { float4 pos : SV_POSITION; float3 at : TEXCOORD0; float3 n : TEXCOORD1; float4 color : COLOR; float veil : TEXCOORD3; SHADOW_COORDS(2) };
            v2f vert(uint id : SV_VertexID, uint tuft : SV_InstanceID)
            {
                v2f o; UNITY_INITIALIZE_OUTPUT(v2f, o); Tuft g0 = _Tufts[tuft]; float2 w = g0.at; bool dry = g0.more.x < 0; float thick = dry ? .5 : g0.more.x, ry = g0.more.y; uint blade = id / 15, v = id % 15;
                static const int row[15] = { 0,0,1, 0,1,1, 1,1,2, 1,2,2, 2,2,3 }; static const int side[15] = { 0,1,0, 1,1,0, 0,1,0, 1,1,0, 0,1,0 };
                float a = hash2(w * 91 + blade * 7.3) * 6.2832, spread = .10 * hash2(w * 17 + blade), t = row[v] / 3.0; float2 root = w + float2(cos(a * 3), sin(a * 3)) * spread;
                float tall = (.12 + .19 * hash2(w * 53 + blade * 3)) * lerp(.55, 1.25, saturate(thick * 1.6 - .4)), wide = .021 * (1 - t * t) * (1 + .5 * ry); float2 lean = float2(cos(a), sin(a)) * (.05 + .10 * hash2(w * 29 + blade)) * t * t;
                bool bloom = !dry && blade == 0 && hash2(w * 3.3) > .955 && mixn(w, .11) > .5; if (bloom) { tall *= 1.12; if (row[v] == 2) wide = .030; if (row[v] == 3) wide = .010; if (row[v] == 1) wide = .006; }
                float gust = _Noise.SampleLevel(trilinear_repeat_sampler, (w * .6 + _Time3 * float2(.45, .25)) * .12, 3).r - .45; lean += (float2(.9, -.35) * gust * .55 + .02 * sin(_Time3 * 3 + w.x * 4 + blade)) * t * t * tall * 3;
                float2 from = w - float2(_Focus.x, -_Focus.z); float near = saturate(1 - length(from) / .55); lean += normalize(from + 1e-4) * near * tall * 1.1 * t; float flat = trodden(w); lean += float2(cos(a * 5), sin(a * 5)) * flat * tall * t; tall *= (1 - .6 * near) * (1 - .72 * flat); // trodden
                if (dry) { tall *= -.75 * g0.more.x; wide *= .26; lean *= 1.7; } float2 across2 = float2(-sin(a), cos(a)) * wide * (side[v] * 2 - 1); float2 g = root + lean + across2; float3 at = float3(g.x, g0.up + tall * t, -g.y);
                o.at = at; o.pos = mul(UNITY_MATRIX_VP, float4(at, 1)); o.n = normalize(float3(across2.y * 14 + lean.x, .9, across2.x * 14 - lean.y));
                float3 green = g0.color * lerp(float3(.7, .9, .65), float3(1.35, 1.2, .75), saturate(hash2(w * 7 + blade) * .8 + (thick - .4))); o.veil = unseen(w);
                o.color = float4(green * lerp(.35, 1.5, t), t); if (bloom && t > .5) { float pick = hash2(floor(w * .35)); o.color.rgb = pick < .35 ? float3(.75, .62, .10) : pick < .6 ? float3(.72, .70, .66) : pick < .8 ? float3(.34, .16, .55) : float3(.65, .12, .10); }
                struct { float4 vertex; } vv; vv.vertex = float4(at, 1);
                #if defined(SHADOWS_SCREEN)
                o._ShadowCoord = ComputeScreenPos(o.pos);
                #endif
                return o;
            }
            float4 frag(v2f i) : SV_Target
            {
                float shadow = SHADOW_ATTENUATION(i); float3 v = normalize(_WorldSpaceCameraPos - i.at); _Veil = i.veil;
                return finish(shade(i.at, normalize(i.n), v, i.color.rgb, .75, 0, .35 + .65 * i.color.a, shadow, .55), i.at);
            }
            ENDCG
        }
    }
}
