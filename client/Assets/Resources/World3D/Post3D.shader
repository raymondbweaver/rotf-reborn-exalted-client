// The 3D picture on its way to the screen: dark corners where things meet (from depth), then film-like colours.
Shader "Exalted/Post3D"
{
    Properties { _MainTex ("Picture", 2D) = "black" {} }
    CGINCLUDE
    #pragma target 4.5
    #include "UnityCG.cginc"
    sampler2D _MainTex, _Dark; float4 _MainTex_TexelSize, _Dark_TexelSize; sampler2D_float _CameraDepthTexture; float4 _Proj; float _Reach, _Exposure, _SkyOn; // _Proj: what turns screen into view space
    float3 place(float2 uv) { float z = LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_LOD(_CameraDepthTexture, float4(uv, 0, 0))); return float3((uv * 2 - 1) * _Proj.xy * z + _Proj.zw * z, z); }
    float4 dark(v2f_img i) : SV_Target
    {
        float2 e = _MainTex_TexelSize.xy * 2; float3 p = place(i.uv), px = place(i.uv + float2(e.x, 0)) - p, mx = p - place(i.uv - float2(e.x, 0)), py = place(i.uv + float2(0, e.y)) - p, my = p - place(i.uv - float2(0, e.y));
        float3 n = normalize(cross(abs(px.z) < abs(mx.z) ? px : mx, abs(py.z) < abs(my.z) ? py : my)); if (n.z > 0) n = -n;
        float turn = frac(52.9829189 * frac(dot(floor(i.pos.xy), float2(.06711056, .00583715)))) * 6.2832, sum = 0; float r = _Reach / p.z;
        for (int k = 0; k < 14; k++) { float a = turn + k * 2.39996, d = (k + .5) / 14; float2 o = float2(cos(a), sin(a)) * d * r; o.x *= _MainTex_TexelSize.x / _MainTex_TexelSize.y; float3 q = place(i.uv + o) - p; float l = dot(q, q); sum += max(0, dot(q, n) - .015) / (l + .02) * step(l, .8); }
        return lerp(saturate(1 - sum / 14 * 1.5), 1, _SkyOn > 0 ? smoothstep(12, 26, p.z) : 0);
    }
    float4 blurred(v2f_img i) : SV_Target { float s = 0; for (int y = -1; y < 3; y++) for (int x = -1; x < 3; x++) s += tex2Dlod(_MainTex, float4(i.uv + (float2(x, y) - .5) * _MainTex_TexelSize.xy, 0, 0)).r; return s / 16; }
    sampler2D _Shine; float3 four(float2 uv, float2 px) { return (tex2D(_MainTex, uv + px * float2(-1, -1)).rgb + tex2D(_MainTex, uv + px * float2(1, -1)).rgb + tex2D(_MainTex, uv + px * float2(-1, 1)).rgb + tex2D(_MainTex, uv + px).rgb) * .25; }
    float4 bright(v2f_img i) : SV_Target { float3 c = min(four(i.uv, _MainTex_TexelSize.xy), 20); float m = max(c.r, max(c.g, c.b)); return float4(c * smoothstep(.75, 2.2, m), 1); }
    float4 down(v2f_img i) : SV_Target { return float4(four(i.uv, _MainTex_TexelSize.xy), 1); }
    float3 film(float3 x) { return saturate(x * (2.51 * x + .03) / (x * (2.43 * x + .59) + .14)); }
    float4x4 _Turn; float3 _SunDir, _SunCol, _SkyCol; float4 _Haze; float _Time3; Texture2D<float4> _Noise; SamplerState trilinear_repeat_sampler;
    float clouds(float2 p) { float2 t = _Time3 * float2(.004, .002); return _Noise.SampleLevel(trilinear_repeat_sampler, p * .11 + t, 0).r * .6 + _Noise.SampleLevel(trilinear_repeat_sampler, p * .27 + t * 1.7, 0).a * .3 + _Noise.SampleLevel(trilinear_repeat_sampler, p * .8 + t * 2.3, 0).r * .1; }
    float3 _Zenith; float4 _Sky1, _Sky2; // clouds, mesas, green hills, snow; the colour of their rock
    Texture2D<float4> _Alps, _Hills, _Mesas;
    float4 N(float2 p) { return _Noise.SampleLevel(trilinear_repeat_sampler, p, 0); }
    /// Over the haze: a sky that deepens upward, drifting clouds lit from the sun's side, the sun, mountains on the horizon
    float3 heaven(float2 uv)
    {
        if (_Haze.a > 1.5) return _Haze.rgb;
        float3 d = normalize(mul((float3x3)_Turn, float3((uv * 2 - 1) * _Proj.xy + _Proj.zw, 1))); float up = saturate(d.y), s = saturate(dot(d, _SunDir)); float3 low = _Haze.rgb * 1.06 + _SunCol * pow(s, 5) * .16, c = lerp(low, _Zenith, pow(smoothstep(0, .85, up), .62)); c += _SunCol * (pow(s, 24) * .22 + pow(s, 220) * 1.2 + smoothstep(.9994, .9997, s) * 16);
        float n = 0, m = 0; if (d.y > .015) { float2 p = d.xz / (d.y + .10); n = clouds(p); float edge = lerp(.70, .34, _Sky1.x); m = smoothstep(edge, edge + .20, n) * smoothstep(.015, .20, d.y); float lit = saturate((n - clouds(p + _SunDir.xz * .30)) * 3.4 + .50), thick = smoothstep(edge, edge + .42, n); float3 shade = lerp(_Zenith * .8 + _Haze.rgb * .34, _Zenith * .45 + _Haze.rgb * .16, thick), sun = _SunCol * (.30 + .55 * pow(s, 3)) + _Haze.rgb * .22; c = lerp(c, lerp(shade, sun, lit * (1 - thick * .45)), m * .95); }
        if (d.y > -.12 && d.y < .5)
        {
            // three landscapes worn by water (tools/horizon.py); every region shows its own, and one fades into the other
            float e = max(d.y / length(d.xz), .001), round = atan2(d.z, d.x) / 6.283185, alps = saturate(1 - _Sky1.y - _Sky1.z); float2 at = float2(round, e / .5); float3 all = 0; float shown = 0;
            for (int i = 0; i < 3; i++)
            {
                float part = i == 0 ? alps : i == 1 ? _Sky1.z : _Sky1.y; if (part < .01 || at.y > .995) continue; float4 p = i == 0 ? _Alps.SampleLevel(trilinear_repeat_sampler, at, 0) : i == 1 ? _Hills.SampleLevel(trilinear_repeat_sampler, at, 0) : _Mesas.SampleLevel(trilinear_repeat_sampler, at, 0);
                float grit = _Noise.SampleLevel(trilinear_repeat_sampler, at * float2(23, 5), 0).r * .55 + _Noise.SampleLevel(trilinear_repeat_sampler, at * float2(61, 13) + .3, 0).g * .45, lies = i == 0 ? smoothstep(.44, .60, p.g + (grit - .5) * .75) : p.g; float3 rock = i == 2 ? _Sky2.rgb * (.72 + .55 * p.g) * (.82 + .36 * grit) : lerp(_Sky2.rgb * (i == 0 ? .42 : .8) * (.6 + .8 * grit), .68, lies * (i == 0 ? _Sky1.w : .8)), body = rock * (_SunCol * p.r * p.r * 1.45 + _SkyCol * lerp(.62, .95, p.r)); float air = 1 - exp(-(pow(p.b, 1.4) * .95 + .13)); air = saturate(air + smoothstep(.055, 0, e) * .45); all += lerp(body, low, air) * p.a * part; shown += p.a * part;
            }
            c = c * (1 - saturate(shown)) + all;
        }
        return c;
    }
    // Shafts of light: what the sun shows of itself past trees and heads, drawn out from it across the picture
    float4 _SunAt; sampler2D _Rays;
    float4 glare(v2f_img i) : SV_Target { float open = LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_LOD(_CameraDepthTexture, float4(i.uv, 0, 0))) > 60; float2 d = (i.uv - _SunAt.xy) * float2(_MainTex_TexelSize.y / _MainTex_TexelSize.x, 1); return open * smoothstep(.55, 0, length(d)) * smoothstep(-.02, .04, i.uv.y - (_SunAt.y - .5)) * _SunAt.z; }
    float4 shafts(v2f_img i) : SV_Target { float2 step1 = (_SunAt.xy - i.uv) * _SunAt.w / 12; float s = 0, g = 1, all = 0; float2 p = i.uv; for (int k = 0; k < 12; k++) { s += tex2Dlod(_MainTex, float4(p, 0, 0)).r * g; all += g; g *= .93; p += step1; } return s / all; }
    float4 apart(v2f_img i) : SV_Target { return LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_LOD(_CameraDepthTexture, float4(i.uv, 0, 0))); }
    float4 done(v2f_img i) : SV_Target
    {
        float4 seen = tex2D(_MainTex, i.uv); float3 scene = max(0, seen.rgb); if (_SkyOn > 0 && LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_LOD(_CameraDepthTexture, float4(i.uv, 0, 0))) > 60) scene = seen.a > .995 ? heaven(i.uv) : heaven(i.uv) * seen.a + max(0, scene - _Haze.rgb * seen.a); // less than 1: glass before the sky
        float3 c = scene * lerp(.25, 1, tex2D(_Dark, i.uv).r) + tex2D(_Shine, i.uv).rgb * .055; if (_SkyOn > 0) c += _SunCol * tex2D(_Rays, i.uv).r * .20; float2 far1 = i.uv - .5; c *= _Exposure * (1 - dot(far1, far1) * .42); c = film(c); c = pow(c, 1 / 2.2);
        float g = dot(c, float3(.3, .59, .11)); c = lerp(g, c, 1.02); c = lerp(c, c * c * (3 - 2 * c), _SkyOn > 0 ? .46 : .32); return float4(saturate(c), 1);
    }
    ENDCG
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass { CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment dark
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment blurred
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment done
            ENDCG }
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
            #pragma fragment down
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment apart
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment glare
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment shafts
            ENDCG }
    }
}
