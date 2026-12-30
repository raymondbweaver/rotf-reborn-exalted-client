// The whole world in one draw: see WorldView/WorldBatch.cs. Pictures are premultiplied; every quad says how it is filled (add.a).
Shader "RotfReborn/World"
{
    Properties { _MainTex ("Atlas", 2D) = "black" {} }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Cull Off ZWrite Off ZTest Always Blend One OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 4.5
            #include "UnityCG.cginc"

            Texture2D<float4> _MainTex;
            float4 _View;   // clip = position * xy + zw, +1 at the top
            float4 _Grey;   // paused and blind (Renderer's post filter): rgb the weights, a 1 when on

            struct appdata { float2 pos : POSITION; float2 uv : TEXCOORD0; uint4 rect : TEXCOORD1; float4 tint : COLOR; float4 add : TEXCOORD2; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; nointerpolation uint4 rect : TEXCOORD1; float4 tint : COLOR; nointerpolation float4 add : TEXCOORD2; };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = float4(v.pos * _View.xy + _View.zw, 0.5, 1);
                o.pos.y *= _ProjectionParams.x; // turned over when drawn into a texture
                o.uv = v.uv; o.rect = v.rect; o.tint = v.tint; o.add = v.add;
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                uint mode = (uint)(i.add.a * 255 + 0.5);
                float4 c;
                if (mode <= 1)
                {
                    float2 size = float2(i.rect.zw), p = i.uv;
                    if (mode == 1) p -= size * floor(p / size);
                    p = clamp(p, 0, size - 0.01);
                    c = _MainTex.Load(int3(int2(i.rect.xy) + int2(p), 0));
                    c.rgb = c.rgb * i.tint.rgb + i.add.rgb * c.a;
                    c *= i.tint.a;
                }
                else
                {
                    float a = i.tint.a;
                    if (mode == 2) a *= 0.5 * saturate(1 - length(i.uv));
                    else if (mode == 5)
                    {
                        // a bar with round ends: uv in 1/16 units, rect its size in them
                        float2 size = float2(i.rect.zw), q = i.uv - size * .5; float r = size.y * .5, d = length(float2(max(abs(q.x) - (size.x * .5 - r), 0), q.y)) - r; a *= saturate(.5 - d / max(fwidth(i.uv.y), 1e-3)); float up = i.uv.y / size.y;
                        return float4((_Grey.a > 0 ? dot(i.tint.rgb, _Grey.rgb).xxx : i.tint.rgb * lerp(1.28, .74, up)) * a, a);
                    }
                    else if (mode == 3) a *= 0.5 * saturate((length(i.uv) * 255 - 155) / 100);
                    c = float4(i.tint.rgb * a, a);
                }
                if (_Grey.a > 0) c.rgb = dot(c.rgb, _Grey.rgb).xxx;
                return c;
            }
            ENDHLSL
        }
    }
}
