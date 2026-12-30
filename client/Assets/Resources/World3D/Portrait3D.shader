// The last step of a figure's portrait: from light to screen colours, the ground clear.
Shader "Exalted/Portrait3D"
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
            sampler2D _MainTex;
            float4 frag(v2f_img i) : SV_Target { float4 c = tex2D(_MainTex, i.uv); float3 x = max(0, c.rgb / max(c.a, 1e-3)) * .95; x = saturate(x * (2.51 * x + .03) / (x * (2.43 * x + .59) + .14)); return float4(pow(x, 1 / 2.2), saturate(c.a)); }
            ENDCG
        }
    }
}
