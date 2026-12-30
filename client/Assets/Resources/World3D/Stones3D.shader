// Loose stones and clods on bare land, straight from the graphics card, coloured like the ground they lie on.
Shader "Exalted/Stones3D"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+10" }
        Pass
        {
            Tags { "LightMode" = "ForwardBase" }
            CGPROGRAM
            #pragma target 4.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight
            #include "Soil3D.cginc"
            struct Tuft { float2 at; float2 more; float3 color; float up; }; StructuredBuffer<Tuft> _Tufts; StructuredBuffer<float3> _Stone;
            struct v2f { float4 pos : SV_POSITION; float3 at : TEXCOORD0; float3 own : TEXCOORD1; float3 n : TEXCOORD3; float4 color : COLOR; SHADOW_COORDS(2) };
            v2f vert(uint id : SV_VertexID, uint n : SV_InstanceID)
            {
                v2f o; UNITY_INITIALIZE_OUTPUT(v2f, o); Tuft g = _Tufts[n]; float2 w = g.at, r = frac(w * 7.3); float size = g.more.x; float3 s = _Stone[id]; s *= .72 + .5 * _Noise.SampleLevel(trilinear_repeat_sampler, (s.xy * .5 + s.z * .3 + r * 7) * .5, 2).r; s.xz = turn(s.xz * float2(1, .72 + .3 * r.y), g.more.y); float3 round = s; s.y *= .55;
                float3 at = float3(w.x, g.up - size * .10, -w.y) + s * size; o.n = normalize(float3(round.x, round.y * 1.8, round.z)); o.at = at; o.own = at - float3(w.x, 0, -w.y); o.pos = mul(UNITY_MATRIX_VP, float4(at, 1)); o.color = float4(g.color, unseen(w));
                #if defined(SHADOWS_SCREEN)
                o._ShadowCoord = ComputeScreenPos(o.pos);
                #endif
                return o;
            }
            float4 frag(v2f i) : SV_Target
            {
                float shadow = SHADOW_ATTENUATION(i); float3 n = normalize(i.n), v = normalize(_WorldSpaceCameraPos - i.at); float2 at = float2(i.at.x, -i.at.z); _Veil = i.color.a;
                n = bumped(i.at, n, 3.1, .8); n = bumped(i.at, n, 13, .55); /* sunk in: earth climbs its foot, its back is worn pale */ float foot0 = smoothstep(.035, .0, i.own.y - (T(at, 5.1).g - .5) * .05); i.color.rgb = lerp(dot(i.color.rgb, .333) * float3(1.25, 1.2, 1.12) * lerp(.75, 1.5, smoothstep(.3, .9, n.y)) * (.6 + .8 * T(at + i.own.y, 9).b), i.color.rgb * .8, foot0); bool snowed = kindAt(at).r == 3; if (snowed) i.color.rgb = lerp(i.color.rgb, .62, smoothstep(.45, .75, n.y + (T(at, 2.1).r - .5) * .5)); return finish(shade(i.at, n, v, i.color.rgb * (.8 + .4 * T(at, 2.1).r), .85, 0, saturate(.35 + i.own.y * 16), shadow, 0), i.at);
            }
            ENDCG
        }
    }
}
