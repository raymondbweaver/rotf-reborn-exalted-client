// Lays the finished 3D picture behind the shots, names and bars.
Shader "Exalted/Behind3D"
{
    SubShader
    {
        Tags { "Queue" = "Background" } Cull Off ZWrite Off ZTest Always
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _Scene; struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            v2f vert(float4 p : POSITION) { v2f o; o.pos = float4(p.xy, .5, 1); o.uv = p.xy * .5 + .5; o.pos.y *= _ProjectionParams.x; return o; }
            float4 frag(v2f i) : SV_Target { return float4(tex2D(_Scene, float2(i.uv.x, i.uv.y)).rgb, 1); }
            ENDHLSL
        }
    }
}
