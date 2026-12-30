// Light a shot throws on what is under it: the ground takes the light's colour. Dark ground brightens, snow keeps its brightness and is tinted instead.
Shader "RotfReborn/MagicLight"
{
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Cull Off ZWrite Off ZTest Always Blend DstColor Zero
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 4.5
            #include "UnityCG.cginc"
            float4 _View;
            struct appdata { float3 pos : POSITION; float4 uv : TEXCOORD0; float4 color : TEXCOORD1; float4 data : TEXCOORD2; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float4 color : TEXCOORD1; };
            v2f vert(appdata v) { v2f o; o.pos = float4(v.pos.xy * _View.xy + _View.zw, 0.5, 1); o.pos.y *= _ProjectionParams.x; o.uv = v.uv.xy; o.color = v.color; return o; }
            float4 frag(v2f i) : SV_Target { float g = saturate(1 - length(i.uv)); return float4(1 + i.color.a * g * g * (i.color.rgb * 1.7 - .6), 1); }
            ENDHLSL
        }
    }
}
