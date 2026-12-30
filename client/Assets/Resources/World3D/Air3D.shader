// What floats in the air round us: snow over snowy land, dust and seeds in the sun elsewhere. Every speck finds out for itself where it is.
Shader "Exalted/Air3D"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" }
        Pass
        {
            Tags { "LightMode" = "ForwardBase" }
            Cull Off ZWrite Off Blend One One
            CGPROGRAM
            #pragma target 4.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Soil3D.cginc"
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 color : TEXCOORD1; };
            v2f vert(uint id : SV_VertexID, uint n : SV_InstanceID)
            {
                static const float2 corner[6] = { float2(-1, -1), float2(1, -1), float2(1, 1), float2(-1, -1), float2(1, 1), float2(-1, 1) };
                v2f o; float3 r = float3(hash2(float2(n, 1.7)), hash2(float2(n, 5.3)), hash2(float2(n, 9.1))); const float box = 22, high = 4.5; float t = _Time3;
                float3 drift = float3(t * .55, -t * (.55 + .4 * r.z), t * .25), p = r * float3(box, high, box) + drift + float3(sin(t * .9 + n) * .3, 0, cos(t * .7 + n * 1.3) * .3), c = _Focus - float3(box / 2, 0, box / 2);
                p = c + float3(fmod(p.x - c.x + box * 4096, box), fmod(p.y + high * 4096, high), fmod(p.z - c.z + box * 4096, box)); int k = kindAt(float2(p.x, -p.z)).r; bool snow = k == 3 || k == 6; if (k == 0 || plain(float2(p.x, -p.z)).b > .004) { o.pos = float4(0, 0, -9, 1); o.uv = 0; o.color = 0; return o; }
                if (!snow) { p.y = fmod(r.y * high + t * .08 + .3 * sin(t * .4 + n), high * .5); if (r.z > .45) { o.pos = float4(0, 0, -9, 1); o.uv = 0; o.color = 0; return o; } }
                float size = snow ? .016 + .018 * r.x : .009 + .008 * r.x; float3 right = UNITY_MATRIX_V[0].xyz, up = UNITY_MATRIX_V[1].xyz; float2 q = corner[id]; o.pos = mul(UNITY_MATRIX_VP, float4(p + (right * q.x + up * q.y) * size, 1)); o.uv = q;
                float lit = cloud(p), edge = saturate(5 - abs(p.x - _Focus.x) * .5) * saturate(5 - abs(p.z - _Focus.z) * .5); o.color = (snow ? .55 : (.25 + .25 * sin(t * 2 + n * 2.1)) * 1.1) * (_SunCol * .5 * lit + _SkyCol) * edge * (1 - _Grey.a); return o;
            }
            float4 frag(v2f i) : SV_Target { float g = saturate(1 - dot(i.uv, i.uv)); return float4(i.color * g * g, 0); }
            ENDCG
        }
    }
}
