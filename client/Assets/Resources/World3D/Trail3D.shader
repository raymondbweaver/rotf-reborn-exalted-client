// The smear of a blade that is quicker than the eye, and the sparks where a blow lands. It lies on the finished picture, because the sky is painted last there; what stands nearer hides it.
// Places are the eye's: x right, y up, z ahead. uv: age (0 new to 1 gone), from the hilt (0) to the point (1); above 1.5 a spark, above 9 a flare round (0, 12), above 19 a plain mark, above 30 a puff of dust.
Shader "Exalted/Trail3D"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" }
        Pass
        {
            Blend One OneMinusSrcAlpha ZWrite Off ZTest Always Cull Off
            CGPROGRAM
            #pragma target 4.5
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float4 _Lens; Texture2D<float> _SceneFar; Texture2D<float4> _Noise; SamplerState trilinear_repeat_sampler; float3 _SunCol, _SkyCol;
            struct v2f { float4 pos : SV_POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; float3 screen : TEXCOORD1; };
            v2f vert(float4 p : POSITION, float4 c : COLOR, float2 uv : TEXCOORD0) { v2f o; o.pos = float4(p.x * _Lens.x + p.z * _Lens.z, p.y * _Lens.y + p.z * _Lens.w, p.z * .5, p.z); o.screen = o.pos.xyw; o.pos.y *= _ProjectionParams.x; o.color = c; o.uv = uv; return o; }
            float4 frag(v2f i) : SV_Target
            {
                uint w, h; _SceneFar.GetDimensions(w, h); float2 at = i.screen.xy / i.screen.z; float wall = _SceneFar.Load(int3((at * .5 + .5) * float2(w, h), 0)), near0 = saturate((wall - i.screen.z + .004) * 140); if (near0 <= 0) discard;
                if (i.uv.y > 30) { float2 e = float2(frac(i.uv.x * .1 + .5) * 10 - 5, i.uv.y - 32); float n = _Noise.SampleLevel(trilinear_repeat_sampler, e * .11 + floor(i.uv.x * .1 + .5) * .37, 1).r, a = saturate((1 - length(e)) * 1.6 + (n - .55) * 1.5) * i.color.a * near0; return float4(i.color.rgb * lerp(float3(.58, .62, .72), 1.05, saturate(e.y * .5 + .55 + (n - .5))) * a, a); }
                if (i.uv.y > 19) return float4(i.color.rgb * i.color.a, i.color.a * .6); if (i.uv.y > 9) { float2 e = i.uv - float2(0, 12); float d = length(e), rays = pow(saturate(1 - abs(e.x) * 1.05), 3) * exp(-abs(e.y) * 34) + pow(saturate(1 - abs(e.y) * 1.05), 3) * exp(-abs(e.x) * 34), heart = exp(-d * d * 46), veil = exp(-d * d * 7) * saturate(1 - d); return float4((i.color.rgb * (veil * .75 + rays * .9 + heart * 1.3) + heart * .45 + rays * .12) * i.color.a * near0, 0); }
                if (i.uv.y > 1.5) { float x = i.uv.y - 3, g = exp(-x * x * 7) * saturate(i.uv.x * 1.3); return float4((i.color.rgb + .4 * g) * g * i.color.a * 1.5 * near0, 0); }
                // an arc of light on the blade's edge: widest and whitest where it is newest, drawn out to a thread
                float age = i.uv.x, y = i.uv.y, thick = lerp(.20, .025, pow(age, .55)), d = (1 - y) / thick; float a = i.color.a * near0 * pow(saturate(1 - age), .8), line0 = saturate(1.05 - d) * smoothstep(0, .10, 1 - y + .02), core = exp(-pow((d - .22) * 4.2, 2)) * (1 - age * .6), wisp = saturate(_Noise.SampleLevel(trilinear_repeat_sampler, float2(y * 2.3, age * .10 + .2), 0).r * 1.7 - .45); i.color.rgb = lerp(i.color.rgb, dot(i.color.rgb, .333) * float3(.96, 1, 1.05), .6); float body = line0 * line0 * lerp(1, wisp, age) * a;
                // a breath of steel behind the outer blade, gone at once: the blade itself stays to be seen (all ten critics took a full smear for a pane of glass)
                float steel = _Noise.SampleLevel(trilinear_repeat_sampler, float2(y * .55 + .3, age * .05), 2).r, ghost = .30 * exp(-age * 13) * saturate(1.2 - age * 2.6) * smoothstep(.25, .85, y) * smoothstep(1, .93, y) * saturate(i.color.a * 1.3) * near0 * (.74 + .26 * steel), hair = smoothstep(.60, .80, _Noise.SampleLevel(trilinear_repeat_sampler, float2(y * 3.1, age * .04 + .6), 1).a); float3 metal = lerp(float3(.34, .37, .43), float3(.88, .91, .96), smoothstep(.30, .72, steel) * .6 + .4 * smoothstep(.35, 1, y)) * lerp(1, i.color.rgb, .10) + hair * .22;
                float4 g0 = float4(metal * ghost, ghost), g1 = float4(lerp(i.color.rgb, 1, saturate(core * 1.1)) * saturate(body * .62 + core * a), saturate(body * .50 + core * a * .85)); return g1 + g0 * (1 - g1.a);
            }
            ENDCG
        }
    }
}
