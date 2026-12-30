// Everything solid in the 3D world: figures, walls, trees, stones. Colour comes from the vertices, or from a cell of the pixel atlas whose
// pixels vote for the colour of every point between them, which gives smooth shapes instead of squares.
Shader "Exalted/Lit3D"
{
    Properties { _MainTex ("Atlas", 2D) = "white" {} }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+10" }
        CGINCLUDE
        #pragma target 4.5
        #include "Light3D.cginc"
        Texture2D<float4> _MainTex;
        float4 _Rect;    // the cell in the atlas; w 0: vertex colours only
        float4 _Tint;    // rgb times; a: 1 solid, less: a ghost
        float4 _Flash;   // rgb toward, a how much
        float4 _Surface; // rough, metal, grain (relief of the material), glow of its own
        float4 _Stuff;   // x: 1 timber, 2 masonry: what walls are built of
        float4 _Sway;    // wind for leaves: how far; x sway, y through-light, z repeat the cell, w picture relief

        struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float4 color : COLOR; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
        float3 windy(float3 at, float amount)
        {
            float g = mixn(at.xz * .35 + _Time3 * float2(.35, .2), .12) - .35; at.x += amount * (g * .5 + .06 * sin(_Time3 * 2.3 + at.x * 2 + at.z)); at.z += amount * (g * .3 + .05 * sin(_Time3 * 1.9 + at.z * 2.4)); return at;
        }
        float ghost(float4 pos) { return _Tint.a > .99 ? 1 : _Tint.a - frac(52.9829189 * frac(dot(floor(pos.xy), float2(.06711056, .00583715)))); }
        ENDCG
        Pass
        {
            Tags { "LightMode" = "ForwardBase" }
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight
            struct v2f { float4 pos : SV_POSITION; float3 at : TEXCOORD0; float3 n : TEXCOORD1; float2 uv : TEXCOORD2; float4 color : COLOR; float3 own : TEXCOORD3; SHADOW_COORDS(4) };
            v2f vert(appdata v)
            {
                v2f o; float3 at = mul(unity_ObjectToWorld, v.vertex).xyz; at = windy(at, _Sway.x * v.color.a); o.pos = mul(UNITY_MATRIX_VP, float4(at, 1)); o.at = at; o.n = UnityObjectToWorldNormal(v.normal); o.uv = v.uv; o.color = v.color; o.own = v.vertex.xyz * length(unity_ObjectToWorld._m01_m11_m21);
                TRANSFER_SHADOW(o); return o;
            }

            float4 px(int2 i)
            {
                int2 s = int2(_Rect.zw); if (_Sway.z > .5) i -= s * (int2)floor(float2(i) / s); else i = clamp(i, 0, s - 1); return _MainTex.Load(int3(int2(_Rect.xy) + i, 0));
            }
            /// The voted colour at p, in the cell's pixels. Clear pixels have no say.
            float3 voted(float2 p)
            {
                int2 b = (int2)floor(p - .5); float4 c[16]; float g[16]; int i, j;
                for (i = 0; i < 16; i++) { int2 q = b + int2(i % 4, i / 4) - 1; float2 d = p - (float2(q) + .5); c[i] = px(q); c[i].rgb /= max(c[i].a, .01); g[i] = exp(-dot(d, d) * 1.45) * c[i].a; }
                float3 sum = 0; float all = 1e-5;
                for (i = 0; i < 16; i++) { float s = .035; for (j = 0; j < 16; j++) { float3 d = c[i].rgb - c[j].rgb; float k = dot(d, d) * 90; s += g[j] / (1 + k * k); } float w = g[i] * s * s * s; sum += c[i].rgb * w; all += w; }
                return sum / all;
            }

            float4 frag(v2f i, bool front : SV_IsFrontFace, out uint cover : SV_Coverage) : SV_Target
            {
                cover = thin(i.pos, _Tint.a); float3 n = normalize(i.n), v = normalize(_WorldSpaceCameraPos - i.at); if (dot(n, v) < -.15) n = -n; float3 c = i.color.rgb; float rough = _Surface.x, metal = _Surface.y;
                if (_Rect.z > 0)
                {
                    float2 p = i.uv * _Rect.zw; float3 picture = voted(p); c *= picture;
                    if (_Sway.w > 0) { float h = dot(picture, float3(.3, .59, .11)); float3 dx = ddx(i.at), dy = ddy(i.at), r1 = cross(dy, n), r2 = cross(n, dx); float det = dot(dx, r1); float3 g = sign(det) * (ddx(h) * r1 + ddy(h) * r2); n = normalize(abs(det) * n - _Sway.w * g); }
                }
                float ao2 = 1;
                if (_Stuff.x > .5)
                {
                    // built of boards or of blocks: uv runs along the wall and down it
                    bool timber = _Stuff.x < 1.5; float2 q = i.uv * float2(1, timber ? 3 : 2), dqx = ddx(i.uv), dqy = ddy(i.uv); float row = floor(q.y), along = q.x + (timber ? hash2(float2(row, 3)) * .7 : frac(row * .5)), piece = floor(along * (timber ? .5 : 2)), id = hash2(float2(piece + row * 7.3, row)); float2 in01 = float2(frac(along * (timber ? .5 : 2)), frac(q.y));
                    float2 far2 = min(in01, 1 - in01) * (timber ? float2(2, .33) : float2(.5, .5)); float gap = smoothstep(.006, .028, min(far2.x, far2.y)), h2;
                    if (timber) { float2 g = float2(along * .22 + id * 9, q.y * .9 + id * 5); float ring = T(g + (T(g, .4).a - .5) * .06, 1).r, fine = T(float2(along * .06 + id, q.y * 2.6), 1).b, knot = smoothstep(.86, .97, T(float2(along * .5, q.y * .55) + id * 3, .7).g); h2 = ring * .5 + fine * .3 - knot * .5; c *= lerp(.55, 1.22, ring) * lerp(.82, 1.1, fine) * lerp(.80, 1.12, id) * lerp(1, .42, knot); rough = .62; }
                    else { h2 = T(i.uv * 1.3 + id * 7, .8).r * .6 + T(i.uv * 4 + id, .9).a * .25; c *= lerp(.74, 1.18, h2) * lerp(.82, 1.12, id); rough = .85; }
                    float hh = h2 * .035 + gap * .05; float3 dx = ddx(i.at), dy = ddy(i.at), r1 = cross(dy, n), r2 = cross(n, dx); float det = dot(dx, r1); n = normalize(abs(det) * n - sign(det) * (ddx(hh) * r1 + ddy(hh) * r2) * .8); c *= lerp(.32, 1, gap); ao2 = lerp(.45, 1, gap);
                }
                // cloth, skin, bark, stone: fine relief and a little unevenness of colour
                n = bumped(i.own * 2.3 + 7, n, 1.1, _Surface.z); float blot = mixn(i.own.xy * 1.7 + i.own.z, .5); c = lin(saturate(c * _Tint.rgb)) * lerp(1, .72 + .56 * blot, saturate(_Surface.z * 1.5));
                c = lerp(c, lin(_Flash.rgb), _Flash.a);
                float lum = dot(c, float3(.3, .59, .11)), sat = max(c.r, max(c.g, c.b)) - min(c.r, min(c.g, c.b)); if (metal < 0) { metal = smoothstep(.12, .3, lum) * smoothstep(.12, .04, sat); rough = lerp(.72, .34, metal); metal *= .85; } // a figure's grey parts are its steel
                UNITY_LIGHT_ATTENUATION(shadow, i, i.at); float ao = (i.color.a > 0 && _Sway.x <= 0 ? i.color.a : 1) * ao2;
                float3 light = shade(i.at, n, v, c, rough, metal, ao, shadow, _Sway.y) + c * _Surface.w * 3;
                float rim = pow(1 - saturate(dot(n, v)), 3); light += rim * _SkyCol * .22 * ao; // stands off from the ground behind
                return finish(light, i.at);
            }
            ENDCG
        }
        Pass
        {
            Tags { "LightMode" = "ShadowCaster" }
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_shadowcaster
            struct v2f { V2F_SHADOW_CASTER; };
            v2f vert(appdata v)
            {
                v2f o; float3 at = windy(mul(unity_ObjectToWorld, v.vertex).xyz, _Sway.x * v.color.a); v.vertex = mul(unity_WorldToObject, float4(at, 1)); TRANSFER_SHADOW_CASTER_NORMALOFFSET(o) return o;
            }
            float4 frag(v2f i) : SV_Target { clip(ghost(i.pos)); SHADOW_CASTER_FRAGMENT(i) }
            ENDCG
        }
    }
}
