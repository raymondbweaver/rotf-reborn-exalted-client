// The dark where a body stands on the land: soft, laid over the ground before anything that stands on it is drawn.
Shader "Exalted/Under3D"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Geometry+5" }
        Pass
        {
            Tags { "LightMode" = "ForwardBase" }
            Cull Off ZWrite Off ZTest LEqual Offset -8, -8 Blend DstColor Zero
            CGPROGRAM
            #pragma target 4.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Soil3D.cginc"
            StructuredBuffer<float4> _Under; // place, size, how dark
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float dark : TEXCOORD1; };
            v2f vert(uint id : SV_VertexID, uint n : SV_InstanceID) { static const float2 corner[6] = { float2(-1, -1), float2(1, -1), float2(1, 1), float2(-1, -1), float2(1, 1), float2(-1, 1) }; float4 u = _Under[n]; float2 c = corner[id], w = u.xy + c * u.z; v2f o; o.uv = c; o.dark = u.w; o.pos = mul(UNITY_MATRIX_VP, float4(w.x, hill(w) + .015, -w.y, 1)); return o; }
            float4 frag(v2f i) : SV_Target { float r = length(i.uv), g = smoothstep(1, .1, r); return 1 - i.dark * g * (.55 + .45 * g); }
            ENDCG
        }
    }
}
