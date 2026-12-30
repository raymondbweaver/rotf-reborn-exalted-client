// The AIR client's Renderer.blurPostProcessing_: while drunk the picture swells and shrinks round a point near the player.
Shader "RotfReborn/WorldDrunk"
{
    Properties { _MainTex ("Picture", 2D) = "black" {} _Power ("Power", Float) = 1.5 }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex; float _Power;
            float4 frag(v2f_img i) : SV_Target
            {
                float2 uv = float2(i.uv.x, 1 - i.uv.y), d = uv - float2(0.4, 0.6); float r = max(length(d), 1e-4);
                uv = d * pow(r / 0.4, _Power) / (r / 0.4) + float2(0.4, 0.6);
                return tex2D(_MainTex, float2(saturate(uv.x), 1 - saturate(uv.y)));
            }
            ENDHLSL
        }
    }
}
