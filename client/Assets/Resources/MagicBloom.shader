// Glow for what is brighter than white, which only the magic is: the rest of the picture passes unchanged.
Shader "RotfReborn/MagicBloom"
{
    Properties { _MainTex ("Picture", 2D) = "black" {} }
    CGINCLUDE
    #include "UnityCG.cginc"
    sampler2D _MainTex, _Glow; float4 _MainTex_TexelSize, _Glow_TexelSize; float _Strength;
    float3 four(sampler2D t, float2 uv, float2 px) { return (tex2D(t, uv + px * float2(-1, -1)).rgb + tex2D(t, uv + px * float2(1, -1)).rgb + tex2D(t, uv + px * float2(-1, 1)).rgb + tex2D(t, uv + px).rgb) * .25; }
    float4 bright(v2f_img i) : SV_Target { float3 c = min(four(_MainTex, i.uv, _MainTex_TexelSize.xy), 12); float m = max(c.r, max(c.g, c.b)); return float4(c * max(0, m - 1.3) / max(m, .001), 1); }
    float4 down(v2f_img i) : SV_Target { return float4(four(_MainTex, i.uv, _MainTex_TexelSize.xy), 1); }
    float4 up(v2f_img i) : SV_Target { return float4(four(_MainTex, i.uv, _MainTex_TexelSize.xy) * .9, 1); }
    float4 join(v2f_img i) : SV_Target
    {
        float4 c = tex2D(_MainTex, i.uv); float2 g = i.uv;
        #if UNITY_UV_STARTS_AT_TOP
        if (_MainTex_TexelSize.y < 0) g.y = 1 - g.y;
        #endif
        c.rgb = max(c.rgb, 0) + four(_Glow, g, _Glow_TexelSize.xy * .5) * _Strength;
        float m = max(c.r, max(c.g, c.b)); if (m > 1) c.rgb = lerp(c.rgb / m, 1, saturate((m - 1) / 5)); // too bright for its colour: it goes white
        return float4(c.rgb, 1);
    }
    ENDCG
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass { CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment bright
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment down
            ENDCG }
        Pass { Blend One One CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment up
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment join
            ENDCG }
    }
}
