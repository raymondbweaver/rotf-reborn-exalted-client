// The world, small and blurred, for the glass panels to show behind them.
Shader "RotfReborn/UiGlass"
{
    Properties { _MainTex ("Picture", 2D) = "black" {} }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex; float4 _MainTex_TexelSize; float _Step;
            float4 frag(v2f_img i) : SV_Target
            {
                float2 e = _MainTex_TexelSize.xy * _Step; float3 c = saturate(tex2D(_MainTex, i.uv).rgb) * 4;
                c += saturate(tex2D(_MainTex, i.uv + e).rgb) + saturate(tex2D(_MainTex, i.uv - e).rgb) + saturate(tex2D(_MainTex, i.uv + float2(e.x, -e.y)).rgb) + saturate(tex2D(_MainTex, i.uv + float2(-e.x, e.y)).rgb);
                return float4(c / 8, 1);
            }
            ENDCG
        }
    }
}
