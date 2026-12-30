// Presses a foot into the map of tracks: how deep, and when, so that nobody has to wipe it out again.
Shader "Exalted/Tracks3D"
{
    SubShader
    {
        Cull Off ZWrite Off ZTest Always Blend One Zero
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct v2f { float4 pos : SV_POSITION; float3 uv : TEXCOORD0; };
            v2f vert(float4 p : POSITION, float3 uv : TEXCOORD0) { v2f o; o.pos = float4(p.x * 2 - 1, 1 - p.y * 2, .5, 1); o.uv = uv; return o; } // row 0 of the map is its top row
            float4 frag(v2f i) : SV_Target { float2 q = i.uv.xy; float sole = length((q - float2(0, .26)) / float2(.52 + .10 * q.y, .70)), heel = length((q - float2(0, -.70)) / float2(.40, .30)), r = min(sole, heel); clip(1 - r); return float4(smoothstep(1, .72, r), i.uv.z, 0, 1); /* a boot: sole and heel */ }
            ENDHLSL
        }
    }
}
