// First person: the hills beyond what anybody has shown us, in the colours of the land we stand on.
Shader "Exalted/Beyond3D"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+1" }
        CGINCLUDE
        #pragma target 4.5
        #include "Light3D.cginc"
        float4 _Tone;
        // Scene3D.Beyond is the same sum
        float beyond(float2 w, float far) { float t = saturate((far - 23) / 30); t = t * t * (3 - 2 * t); return t * (1.5 + 1.3 * sin(w.x * .083 + sin(w.y * .061) * 1.9) + 1.1 * sin(w.y * .097 + sin(w.x * .071) * 1.6) + .5 * sin(w.x * .21 - w.y * .17)); }
        float up(float2 at) { float far = length(at - float2(_Focus.x, -_Focus.z)); return beyond(at, far) - .30 * (1 - saturate((far - 26) / 3)); }
        ENDCG
        Pass
        {
            Tags { "LightMode" = "ForwardBase" }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            struct v2f { float4 pos : SV_POSITION; float3 at : TEXCOORD0; };
            v2f vert(float4 v : POSITION) { v2f o; float3 at = mul(unity_ObjectToWorld, v).xyz; at.y = up(float2(at.x, -at.z)); o.at = at; o.pos = mul(UNITY_MATRIX_VP, float4(at, 1)); return o; }
            float4 frag(v2f i) : SV_Target
            {
                float2 w = float2(i.at.x, -i.at.z); _PxHere = 40; float e = .7; float rough1 = mixn(w, .11), rough2 = mixn(w, .4); float2 s = float2(up(w + float2(e, 0)) - up(w - float2(e, 0)), up(w + float2(0, e)) - up(w - float2(0, e))) / (2 * e); s += float2(mixn(w + float2(.4, 0), .11) - rough1, mixn(w + float2(0, .4), .11) - rough1) * 2.2 + float2(mixn(w + float2(.12, 0), .4) - rough2, mixn(w + float2(0, .12), .4) - rough2) * 1.4;
                float3 n = normalize(float3(-s.x, 1, s.y)), c = lin(min(_Tone.rgb, .8)); int k = (int)(_Tone.a + .5); c *= .7 + .6 * rough2; if (k == 1) c = lerp(c, float3(.085, .15, .035) * (dot(c, .33) * 2.6 + .4), .62) * lerp(.7, 1.3, rough1); if (k == 2) c = lerp(c, dot(c, float3(.35, .5, .15)) * float3(1.16, .98, .74), .7);
                float steep = 1 - n.y; if (k == 3) c = lerp(c, float3(.10, .10, .11), smoothstep(.16, .30, steep + (rough2 - .5) * .3)); if (k == 5) c = lerp(c, .62, smoothstep(.12, .04, steep + (rough1 - .5) * .25) * .8);
                _Veil = 0; return finish(shade(i.at, n, normalize(_WorldSpaceCameraPos - i.at), c, .9, 0, .9, 1, 0), i.at);
            }
            ENDCG
        }
        Pass
        {
            Tags { "LightMode" = "ShadowCaster" }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            float4 vert(float4 v : POSITION) : SV_POSITION { float3 at = mul(unity_ObjectToWorld, v).xyz; at.y = up(float2(at.x, -at.z)); return mul(UNITY_MATRIX_VP, float4(at, 1)); }
            float4 frag() : SV_Target { return 0; }
            ENDCG
        }
    }
}
