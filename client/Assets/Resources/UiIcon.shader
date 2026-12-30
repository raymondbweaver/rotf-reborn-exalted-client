// A small pixel picture as a smooth, solid, lit thing. Pass 0: every point asks its 16 nearest pixels, like colours vote together; 1 and 2: blurs of the outline
// (its height) and the brightness; 3: light, metal, gloss, a dark rim and a shadow. Runs once per icon and size (Hud/UiIcons.cs).
Shader "RotfReborn/UiIcon"
{
    Properties { _MainTex ("Picture", 2D) = "black" {} _Shape ("Shape", 2D) = "black" {} _Soft ("Soft", 2D) = "black" {} }
    CGINCLUDE
    #include "UnityCG.cginc"
    sampler2D _MainTex, _Shape, _Soft; float4 _MainTex_TexelSize, _Shape_TexelSize, _Soft_TexelSize;
    float4 _Cell, _Size, _Ink; float2 _Way; float _Look, _S, _Fine; // _Cell: pixels of the sheet; _Size: the picture's own size and its margin in target pixels
    ENDCG
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #pragma target 4.0
            float4 one(float2 t) { float4 c = tex2Dlod(_MainTex, float4((_Cell.xy + t) * _MainTex_TexelSize.xy, 0, 0)); c.a = c.a > .5 ? 1 : c.a; c.rgb *= c.a; return c; }
            // _Fine: how many texels make one pixel; more than one where a dye has put a weave into the pixels: then their mean
            float4 at(float2 c)
            {
                if (any(c < 0) || any(c >= _Cell.zw)) return 0; if (_Fine < 1.5) return one(c + .5); float4 s = 0; [unroll] for (int y = 0; y < 4; y++) [unroll] for (int x = 0; x < 4; x++) s += one(floor((c + float2(x + .5, y + .5) / 4) * _Fine) + .5); s /= 16; float a = s.a; s /= max(a, .001); s.a = step(.5, a); s.rgb *= s.a; return s;
            }
            float4 frag(v2f_img i) : SV_Target
            {
                float2 p = (i.uv * _Size.xy - _Size.zw) / (_Size.xy - 2 * _Size.zw) * _Cell.zw - .5, c = floor(p), f = p - c; float4 m[36], n[16]; float g[16], own[16]; int k = 0;
                [unroll] for (int v = 0; v < 6; v++) [unroll] for (int u = 0; u < 6; u++) m[v * 6 + u] = at(c + float2(u - 2, v - 2));
                [unroll] for (int y = 0; y < 4; y++) [unroll] for (int x = 0; x < 4; x++)
                {
                    int j = (y + 1) * 6 + x + 1; n[k] = m[j]; float2 d = f - float2(x - 1, y - 1); g[k] = exp(-dot(d, d) * 1.3); float like = 0; // a lone eye, a thin blade: the fewer neighbours like it, the louder a pixel
                    [unroll] for (int b = -1; b < 2; b++) [unroll] for (int a = -1; a < 2; a++) if (a != 0 || b != 0) { float4 e = m[j] - m[j + b * 6 + a]; float q = dot(e * e, float4(1, 1, 1, 2)); like += 1 / (1 + 196 * q * q); }
                    own[k] = lerp(m[j].a > .5 ? 7 : 1, 1, saturate(like / 3)); k++;
                }
                float4 sum = 0; float all = 0;
                [unroll] for (int a1 = 0; a1 < 16; a1++)
                {
                    float s = 0; [unroll] for (int b1 = 0; b1 < 16; b1++) { float4 e = n[a1] - n[b1]; float q = dot(e * e, float4(1, 1, 1, 2)); s += g[b1] / (1 + 196 * q * q); }
                    float w = g[a1] * (s * s * s + .02) * own[a1]; sum += n[a1] * w; all += w;
                }
                float4 o = sum / all; o.rgb /= max(o.a, .001);
                if (_Fine > 1.5) { float2 t = clamp(p + .5, .01, _Cell.zw - .01); float4 w = one(floor(t * _Fine) + .5), mean = at(floor(t)); o.rgb = max(0, o.rgb + (w.rgb - mean.rgb) * w.a * .6); }
                o.a = saturate((o.a - .47) * max(1.2, _S * .36) + .5); return o;
            }
            ENDCG
        }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #pragma target 3.0
            float4 frag(v2f_img i) : SV_Target
            {
                float4 sum = 0; float3 all = 0; float s1 = _S * .55, s2 = _S * .2, s3 = _S * .1; // wide, near, brightness
                [loop] for (int k = -20; k <= 20; k++)
                {
                    float x = k / 20.0 * 2.4 * s1; float3 w = exp(-x * x / (2 * float3(s1 * s1, s2 * s2, s3 * s3))); float4 t = tex2Dlod(_MainTex, float4(i.uv + _Way * _MainTex_TexelSize.xy * x, 0, 0));
                    float3 v = _Way.x > 0 ? float3(t.a, t.a, dot(t.rgb, float3(.3, .59, .11)) * t.a) : t.rgb; sum.rgb += v * w; all += w;
                }
                return float4(sum.rgb / all, 1);
            }
            ENDCG
        }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #pragma target 3.0
            float hash(float2 p) { p = frac(p * float2(.1031, .1030)); p += dot(p, p.yx + 33.33); return frac((p.x + p.y) * p.x); }
            float height(float2 uv) { float3 b = tex2Dlod(_Soft, float4(uv, 0, 0)).rgb; return (b.r * .75 + b.g * .4) * 2.2 + b.b * .4; }
            float4 frag(v2f_img i) : SV_Target
            {
                float4 c = tex2D(_Shape, i.uv); float2 e = _Shape_TexelSize.xy * 1.25; float3 b = tex2D(_Soft, i.uv).rgb;
                if (_Look > 2.5 && _Look < 3.5) { float line_ = c.a - tex2D(_Shape, i.uv + e * float2(0, 1.2)).a; float3 q = _Ink.rgb * (.8 + .5 * saturate(line_)); float a = c.a * _Ink.a; return float4(q * a, a); } // an empty slot's hint
                float2 g = float2(height(i.uv - float2(e.x, 0)) - height(i.uv + float2(e.x, 0)), height(i.uv - float2(0, e.y)) - height(i.uv + float2(0, e.y))) * _S * .2;
                float3 n = normalize(float3(g, .8)), l = normalize(float3(-.5, .62, .62)); float lum = dot(c.rgb, float3(.3, .59, .11)), sat = max(c.r, max(c.g, c.b)) - min(c.r, min(c.g, c.b));
                float dif = saturate(dot(n, l)), half_ = saturate(dot(n, normalize(l + float3(0, 0, 1)))), metal = saturate(1.15 - sat * 4.5) * smoothstep(.3, .6, lum);
                float sky = smoothstep(-.35, .55, n.y), rim = max(1 - n.z, 1e-4); rim *= rim * sqrt(rim); float3 base = lerp(lum, c.rgb, 1.06);
                float3 o = base * (.34 + .9 * dif + .16 * sky); float bands = .501 + .498 * sin(n.y * 7 + n.x * 3 + 1.2); o = lerp(o, base * (.42 + .75 * sky + .55 * bands * bands * bands), metal * .55);
                o += pow(max(half_, .001), 26) * lerp(.28, .6, metal) + rim * saturate(n.y + .3) * .22 * float3(.75, .88, 1) + rim * saturate(-n.y) * .10 * float3(1, .7, .45);
                o *= 1 - .35 * saturate(b.g - b.r * 1.02) + (hash(i.uv * _Size.xy) - .5) * .05; o *= lerp(.72, 1, smoothstep(.45, .95, b.g));
                if (_Look > .5 && _Look < 1.5) o *= .42; else if (_Look > 1.5 && _Look < 2.5) o = dot(o, float3(.3, .59, .11)) * .8; else if (_Look > 3.5) o = o * 1.12 + .04;
                float under = max(saturate(b.g * 2.6 - .12) * .62, saturate(tex2D(_Soft, i.uv + float2(-.16, .3) * _S * _Shape_TexelSize.xy).r * 1.25) * .6);
                float3 shade = _Ink.a > 0 ? _Ink.rgb : 0; if (_Ink.a > 0) under = saturate(b.r * 2.4); float a = c.a + under * (1 - c.a); return float4(saturate(o) * c.a + shade * under * (1 - c.a), a);
            }
            ENDCG
        }
    }
}
