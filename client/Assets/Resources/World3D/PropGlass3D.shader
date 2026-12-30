// The clear parts of props: bottles, domes, a globe. Drawn after everything solid, blended over it: what it mirrors, a bright rim, a little of its own colour.
Shader "Exalted/PropGlass3D"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" }
        Pass
        {
            Tags { "LightMode" = "ForwardBase" }
            Cull Off ZWrite Off Blend One OneMinusSrcAlpha, Zero OneMinusSrcAlpha
            CGPROGRAM
            #pragma target 4.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "Light3D.cginc"
            UNITY_INSTANCING_BUFFER_START(Own)
                UNITY_DEFINE_INSTANCED_PROP(float4, _PTint)
                UNITY_DEFINE_INSTANCED_PROP(float4, _PFlash)
            UNITY_INSTANCING_BUFFER_END(Own)
            struct appdata { float4 vertex : POSITION; float4 normal : NORMAL; float4 color : COLOR; float4 mat : TEXCOORD0; float2 uv : TEXCOORD1; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 pos : SV_POSITION; float3 at : TEXCOORD0; float3 n : TEXCOORD1; float3 own : TEXCOORD2; float3 puff : TEXCOORD3; float4 color : COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
            v2f vert(appdata v) { v2f o; UNITY_SETUP_INSTANCE_ID(v); UNITY_TRANSFER_INSTANCE_ID(v, o); o.at = mul(unity_ObjectToWorld, float4(v.vertex.xyz, 1)).xyz; o.puff = float3(v.uv, 0); if (v.mat.x * 255 > 16.5) { float t = v.uv.y, seed = o.at.x * 1.7 + o.at.z * 2.3; float3 side = normalize(cross(float3(0, 1, 0), _WorldSpaceCameraPos - o.at)); o.at += float3(-.55 * t * t, t * 1.75, .22 * t * t) + side * (v.uv.x * lerp(.07, .42, pow(t, .8)) + .08 * t * sin(_Time3 * .8 + t * 5 + seed)); o.puff.z = 1 + frac(seed); } o.pos = mul(UNITY_MATRIX_VP, float4(o.at, 1)); o.n = UnityObjectToWorldNormal(v.normal.xyz); o.own = v.vertex.xyz; o.color = v.color; return o; }
            float3 env(float3 r)
            {
                float up = r.y; float2 q = r.xz / (abs(up) + .30); float n = _Noise.SampleLevel(trilinear_repeat_sampler, q * .14, 2).r; float3 above = lerp(_SkyCol * 1.4 + _SunCol * .22, _SkyCol * .9, pow(saturate(up), .5)) + _SunCol * .45 * smoothstep(.46, .66, n) * _Clouds, below = (_SunCol * .18 * _Clouds + _SkyCol * .5 + _SoilCol) * float3(.6, .5, .42); return lerp(below, above, smoothstep(-.08, .06, up));
            }
            float4 frag(v2f i, bool front : SV_IsFrontFace) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i); float there = UNITY_ACCESS_INSTANCED_PROP(Own, _PTint).a; if (i.puff.z > .5) { float t = i.puff.y, q = i.puff.x; float2 p = float2(q * (.25 + t * .55), t * 1.4 - _Time3 * .26) + i.puff.z * 7; float a = _Noise.SampleLevel(trilinear_repeat_sampler, p * .55, 1).r * .62 + _Noise.SampleLevel(trilinear_repeat_sampler, p * 1.4 + 3, 1).a * .38; float d = saturate((a - .30 - .42 * q * q - .20 * t) * 3.2) * smoothstep(0, .06, t) * smoothstep(1, .45, t) * .55; float3 c = lin(i.color.rgb) * (_SunCol * .42 * (.55 + .45 * saturate(q * .5 + .5)) + _SkyCol * .9); float4 o = finish(c, i.at); return float4(o.rgb * d, d) * there; }
                float3 v = normalize(_WorldSpaceCameraPos - i.at), n = normalize(i.n); if (dot(n, v) < 0) n = -n; float nv = saturate(dot(n, v)), f = .04 + .96 * pow(1 - nv, 4.2); float3 r = reflect(-v, n), h = normalize(_SunDir + v), c = env(r) * f * (front ? 1 : .35); float nh = saturate(dot(n, h));
                c += _SunCol * cloud(i.at) * (pow(nh, 900) * 7 + pow(nh, 90) * .22) * (front ? 1 : .35); // the sun, and the soft light round it
                uint2 left = reaching(i.at); [loop] while ((left.x | left.y) != 0) { int k = lamp(left); float3 l = _L3Pos[k].xyz - i.at; float q = dot(l, l), reach = _L3Pos[k].w; if (q > reach * reach) continue; float fall = 1 - q / (reach * reach); c += _L3Col[k].rgb * fall * fall / (.5 + q) * pow(saturate(dot(n, normalize(normalize(l) + v))), 260) * 1.6; }
                float3 body = lin(i.color.rgb); float dense = (front ? .05 : .03) + f * .16; c += body * sky(n) * dense * .8; float a = saturate(dense + f * .55);
                float4 o = finish(c, i.at); float3 dark = mist(0, i.at); o.rgb = max(0, o.rgb - dark * (1 - a)); return float4(o.rgb, a) * there;
            }
            ENDCG
        }
    }
}
