// Everything the Modern interface draws, in one pass: letters and shapes from the alpha pages, baked icons, pictures, and glass panels, bars and marks worked out per pixel.
// Colours come premultiplied, sizes are screen pixels. See Hud/UiBatch.cs for what each corner carries.
Shader "RotfReborn/UiModern"
{
    Properties { _Icons ("Icons", 2D) = "black" {} _Pic ("Picture", 2D) = "white" {} _Glass ("Blurred world", 2D) = "black" {} }
    SubShader
    {
        Tags { "Queue"="Overlay" } Cull Off ZWrite Off ZTest Always Blend One OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 4.5
            #include "UnityCG.cginc"
            sampler2D _P0, _P1, _P2, _P3, _P4, _P5, _P6, _P7, _Icons, _Pic, _Glass, _Art, _Items; float4 _Pic_TexelSize; float _GlassOn, _Clock;
            struct Corner { float3 at; uint color; float4 a, b, c, d; }; StructuredBuffer<Corner> _Corners; int _First;
            struct v2f { float4 pos : SV_POSITION; fixed4 color : COLOR; float4 a : TEXCOORD0; nointerpolation float4 b : TEXCOORD1; float4 c : TEXCOORD2; nointerpolation float4 d : TEXCOORD3; float2 at : TEXCOORD4; };
            v2f vert(uint id : SV_VertexID)
            {
                uint q = id / 6, k = id % 6; Corner v = _Corners[_First + q * 4 + (k < 3 ? k : k == 3 ? 0 : k - 2)]; v2f o; o.pos = UnityObjectToClipPos(float4(v.at, 1)); o.color = float4(v.color & 255, v.color >> 8 & 255, v.color >> 16 & 255, v.color >> 24) / 255;
                o.a = v.a; o.b = v.b; o.c = v.c; o.d = v.d; o.at = v.at.xy; return o;
            }

            float3 rgb(float p) { return float3(floor(p / 65536), floor(fmod(p, 65536) / 256), fmod(p, 256)) / 255; }
            float page(float2 uv, float n)
            {
                [branch] if (n < 1) return tex2Dlod(_P0, float4(uv, 0, 0)).a; [branch] if (n < 2) return tex2Dlod(_P1, float4(uv, 0, 0)).a; [branch] if (n < 3) return tex2Dlod(_P2, float4(uv, 0, 0)).a;
                [branch] if (n < 4) return tex2Dlod(_P3, float4(uv, 0, 0)).a; [branch] if (n < 5) return tex2Dlod(_P4, float4(uv, 0, 0)).a; [branch] if (n < 6) return tex2Dlod(_P5, float4(uv, 0, 0)).a;
                [branch] if (n < 7) return tex2Dlod(_P6, float4(uv, 0, 0)).a; return tex2Dlod(_P7, float4(uv, 0, 0)).a;
            }
            float hash(float2 p) { p = frac(p * float2(.1031, .1030)); p += dot(p, p.yx + 33.33); return frac((p.x + p.y) * p.x); }
            float noise(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(hash(i), hash(i + float2(1, 0)), f.x), lerp(hash(i + float2(0, 1)), hash(i + 1), f.x), f.y); }
            float box(float2 p, float2 h, float r) { float2 q = abs(p) - h + r; return min(max(q.x, q.y), 0) + length(max(q, 0)) - r; }
            float corner(float2 p, float mask, float r) { float bit = p.y < 0 ? (p.x < 0 ? 1 : 2) : (p.x < 0 ? 8 : 4); return fmod(floor(mask / bit), 2) > .5 ? r : min(r, 1.5); }

            // the map: every point takes the colour most of the tiles around it agree on, so borders run smooth; dark tiles are unknown land
            float4 land(float2 uv, bool map)
            {
                float2 p = uv * _Pic_TexelSize.zw - .5, i = floor(p), f = p - i; float4 c[16]; float g[16]; int k = 0;
                [unroll] for (int y = -1; y < 3; y++) [unroll] for (int x = -1; x < 3; x++) { c[k] = tex2Dlod(_Pic, float4((i + float2(x, y) + .5) * _Pic_TexelSize.xy, 0, 0)); if (map) c[k].a = step(.004, dot(c[k].rgb, 1)); else c[k].rgb *= c[k].a; float2 d = f - float2(x, y); g[k] = exp(-dot(d, d) * 1.3); k++; }
                float4 sum = 0; float all = 0, known = 0;
                [unroll] for (int a = 0; a < 16; a++)
                {
                    float s = 0; [unroll] for (int b = 0; b < 16; b++) { float4 e = c[a] - c[b]; float q = dot(e.rgb, e.rgb) * 60 + abs(e.a) * 40; s += g[b] / (1 + q); }
                    float w = g[a] * s * s * s; sum += c[a] * w; all += w; known += g[a] * c[a].a;
                }
                float gs = 0; [unroll] for (int h = 0; h < 16; h++) gs += g[h];
                float4 o = sum / all; o.rgb /= max(o.a, .001); o.a = known / gs; return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                float kind = i.d.x;
                [branch] if (kind < .5) { float a = page(i.a.xy, i.d.y) * i.color.a; return float4(i.color.rgb * a, a); }
                [branch] if (kind < 1.5 && i.d.y > 1.5) // painted icons, their colours already times their cover. b.x 1: only a hint of its shape, b.y 1: grey
                {
                    float4 t; [branch] if (i.d.y > 2.5) t = tex2D(_Pic, i.a.xy); else t = tex2D(_Items, i.a.xy); float l = dot(t.rgb, float3(.3, .59, .11)); if (i.b.x > .5) t.rgb = l * .55 + t.a * .30; else if (i.b.y > .5) t.rgb = l; return float4(t.rgb * i.color.rgb, t.a) * i.color.a;
                }
                [branch] if (kind < 1.5 && i.d.y > .5) { float4 t = tex2D(_Art, i.a.xy) * i.color; return float4(t.rgb * t.a, t.a); }
                [branch] if (kind < 1.5) { float4 t = tex2D(_Icons, i.a.xy); return float4(t.rgb * i.color.rgb, t.a) * i.color.a; }
                [branch] if (kind < 2.5 && i.d.y > .5) { float4 t = land(i.a.xy, false); t.a = saturate((t.a - .5) * i.d.z * .5 + .5); t *= i.color; return float4(t.rgb * t.a, t.a); } // a pixel picture made larger
                [branch] if (kind < 2.5) { float4 t = tex2D(_Pic, i.a.xy) * i.color; if (i.d.w > 0) t.a *= smoothstep(i.d.w - .14, i.d.w, i.a.y); return float4(t.rgb * t.a, t.a); }

                float2 p = i.a.xy, h = i.a.zw; float r = corner(p, i.d.z, i.b.x), d = box(p, h, r), t = saturate(p.y / h.y * .5 + .5);
                [branch] if (kind < 3.5) // panel: fill from top to bottom, a lit edge, a sheen, and the blurred world behind it
                {
                    float cover = saturate(.5 - d); if (cover <= 0) discard;
                    float4 fill = float4(lerp(i.color.rgb, rgb(i.c.x), t), lerp(i.color.a, i.d.y, t)); float grain = (hash(i.at) - .5);
                    float top = exp(-(p.y + h.y) / max(3, h.y * .35)); fill.rgb += i.c.w * top * float3(1, .98, .95) + grain * .012;
                    float4 o = fill;
                    if (i.b.w > 0 && _GlassOn > 0)
                    {
                        float bend = saturate(1 + d / 9); float2 n = normalize(p / h + 1e-4) * bend * bend * 7; float2 at = i.at + n; at.y = _ScreenParams.y - at.y; float3 g = tex2Dlod(_Glass, float4(at / _ScreenParams.xy, 0, 0)).rgb;
                        g = lerp(dot(g, float3(.3, .59, .11)), g, 1.25) * .55; o.rgb = lerp(saturate(g), fill.rgb, saturate(fill.a)); o.a = lerp(fill.a, 1, i.b.w);
                    }
                    float edge = saturate(d + i.b.y + .5) * step(.01, i.b.y); float lit = lerp(1.15, .5, t); float4 line_ = float4(rgb(i.c.y) * lit, saturate(i.c.z * lerp(1, .75, t)));
                    float on = line_.a * edge, all = on + o.a * (1 - on); o.rgb = saturate(line_.rgb) * on + saturate(o.rgb) * o.a * (1 - on); float4 res = float4(o.rgb, all);
                    [branch] if (i.d.w > 0) // a frame of worn bronze: a rounded rail lit from above, plates with a rivet at the corners, a cut line along its inside. d.w: pixels to a unit, + 1000 leather below it
                    {
                        float u = i.d.w; bool hide = u > 500; if (hide) { u -= 1000; float g = noise(p / u * .55) * .5 + noise(p / u * 1.6 + 3) * .3 + noise(p / u * 4.1) * .2; float crease = smoothstep(.10, .0, abs(noise(p / u * .16 + 9) - .5)); res.rgb = res.rgb * (.72 + .56 * g) * (1 - .22 * crease) + float3(.020, .010, .003) * g * res.a; }
                        float2 q = h - abs(p); float in_ = -d, rail = 1.55 * u, near = min(q.x, q.y), far = max(q.x, q.y); float plate = min(h.x, h.y) > 26 * u ? max(max(near - 4.1 * u, far - 13 * u), (q.x + q.y - 15.2 * u) * .7071) : 1e3; plate = max(plate, d); float b = min(in_ > 0 ? in_ - rail : d, plate); b = max(b, d); float body = saturate(.5 - b); 
                        float wear = noise(p / u * .22 + 5) * .6 + noise(p / u * .9) * .4, thick = plate < 0 ? 4.1 * u : rail, x = saturate(in_ / thick); float bev = lerp(1.35, .62, x) ; float top_ = lerp(1.18, .72, t); float3 metal = lerp(float3(.30, .195, .105), float3(.80, .60, .35), saturate(wear * 1.15 - .12)) * bev * top_; metal = lerp(metal, float3(.17, .20, .15), .28 * smoothstep(.62, .30, noise(p / u * .35 + 21)));
                        if (plate < 0) { float2 c0 = q - 3.3 * u; float rv = length(c0); metal = lerp(metal, float3(.93, .75, .47) * lerp(1.15, .5, saturate((c0.y + 1.2 * u) / (2.4 * u))), saturate(1.25 * u - rv + .5)); metal *= 1 - .55 * saturate(.75 * u * .5 - abs(rv - 1.6 * u) + .5) * step(1.2 * u, rv); metal *= 1 - .45 * saturate(.5 - (abs(near - 2.0 * u) - .28 * u)) * step(5.4 * u, far) * step(far, 11.5 * u); }
                        float cut = saturate(1.3 * u * .6 - abs((in_ - rail) - 1.0 * u) + .5) * step(rail, in_) * step(0, plate); res.rgb *= 1 - .55 * cut; res.a = saturate(res.a + .25 * cut * (1 - res.a)); res = lerp(res, float4(saturate(metal), 1), body);
                    }
                    return res * cover * i.b.z;
                }
                [branch] if (kind < 4.5) // shadow or glow around a box: b.z its reach; c.w 1: not under the box itself, which lies c.y higher
                {
                    float s = saturate(1 - (d + i.b.z * .35) / (i.b.z * 1.35)); s = s * s * (3 - 2 * s); s *= s; float a = i.color.a * s * lerp(1, saturate(box(p + float2(0, i.c.y), h, r) + .5), i.c.w); return float4(i.color.rgb * a, a);
                }
                [branch] if (kind < 5.5) // the filled part of a bar: c.z its share, a liquid with a bright front; c.w how hard it pulses
                {
                    float cover = saturate(.5 - d), x = (p.x + h.x) / (2 * h.x), front = i.c.z * 2 * h.x - (p.x + h.x); if (cover <= 0) discard; float on = saturate(front + .5);
                    float3 c = lerp(i.color.rgb, rgb(i.c.x), smoothstep(0, 1, t)); float flow = noise(float2(i.at.x * .035 - _Clock * .7, i.at.y * .09)) * .6 + noise(float2(i.at.x * .09 + _Clock * .5, i.at.y * .2)) * .4;
                    c *= .88 + .24 * flow; c += .20 * exp(-pow((t - .2) * 6, 2)) + .5 * i.color.rgb * exp(-max(front, 0) * .16) * step(i.c.z, .995); c *= 1 - .35 * smoothstep(.72, 1, t);
                    c = lerp(c, float3(1, .55, .45), i.c.w * .5); float a = i.color.a * cover * on; return float4(saturate(c) * a, a);
                }
                [branch] if (kind < 6.5) // the map in its frame
                {
                    float cover = saturate(.5 - d); if (cover <= 0) discard; bool round_ = i.d.y > .5; if (round_) { float s, k; sincos(i.b.y, s, k); i.c.xy += float2(p.x * k - p.y * s, -(p.x * s + p.y * k)) * i.c.z * _Pic_TexelSize.xy; } float4 m = land(i.c.xy, true); if (any(i.c.xy < 0) || any(i.c.xy > 1)) m = 0;
                    float3 c = lerp(dot(m.rgb, float3(.3, .59, .11)), m.rgb, .82); c = c * .86 + .03; float e = _Pic_TexelSize.x * .8; c *= 1 + .25 * (land(i.c.xy + float2(-e, e), true).a - land(i.c.xy + float2(e, -e), true).a);
                    c *= .94 + .12 * noise(i.c.xy * _Pic_TexelSize.zw * 1.7); float known = smoothstep(.25, .75, m.a); float vig = smoothstep(1.42, .55, length(p / h)); c *= lerp(.55, 1, vig); c = lerp(float3(.028, .035, .05), c, known);
                    c += float3(.35, .42, .5) * known * (1 - known) * .55; float a = i.color.a * cover; if (round_) a *= lerp(.62, .92, known) * smoothstep(0, h.x * .10, -d); else a *= lerp(.38, 1, known); return float4(saturate(c) * a, a);
                }
                [branch] if (kind < 8.5 && kind > 7.5) // the menus' landscape: what burns in it flickers, the air above shimmers, sparks rise. d.y how blurred, d.z how dark
                {
                    float2 uv = i.c.xy; float3 hot = tex2Dlod(_Pic, float4(uv + float2(0, -.02), 0, 4)).rgb; float heat = saturate((hot.r - hot.b * 1.2 - .25) * 1.6); uv.x += heat * (noise(float2(uv.x * 90, uv.y * 60 - _Clock * 2.2)) - .5) * .0022;
                    float3 c; if (i.d.y < .5) c = tex2Dlod(_Pic, float4(uv, 0, 0)).rgb; else { c = 0; float2 e = _Pic_TexelSize.xy * exp2(i.d.y) * .75; [unroll] for (int y = -1; y < 2; y++) [unroll] for (int x = -1; x < 2; x++) c += tex2Dlod(_Pic, float4(uv + float2(x, y) * e, 0, i.d.y)).rgb * (2 - abs(x)) * (2 - abs(y)) / 16; }
                    float burn = saturate((c.r - c.b * 1.25 - .28) * 1.8); c *= 1 + burn * (.30 * noise(uv * float2(26, 15) + float2(-_Clock * .35, _Clock * .22)) + .16 * sin(_Clock * 1.3) - .12); c *= 1 - i.d.z;
                    float2 q = p / h.y; float3 spark = 0;
                    [unroll] for (int k = 0; k < 4; k++)
                    {
                        float size = .34 - .06 * k; float2 g = float2(q.x + .12 * sin(_Clock * .23 + k) + k * 3.7, q.y + _Clock * (.050 + .021 * k)) / size, id = floor(g), f = frac(g) - .5; float r = hash(id + k * 17.3), r2 = hash(id * 1.7 + 3.1 + k);
                        float2 o = float2(r - .5 + .13 * sin(_Clock * (.7 + r) + r * 40), r2 - .5) * .7; float l = length((f - o) * float2(1, .82)) * size * h.y; float life = saturate(.75 + .5 * sin(_Clock * (1.5 + r2 * 3) + r * 30)) * step(.42, frac(r * 7.31)) * smoothstep(-1.05, .35, q.y);
                        float dot_ = 1.1 + 1.5 * r2 * h.y / 700; spark += life * (exp(-l * l / (dot_ * dot_)) * float3(1.5, .82, .34) + exp(-l / (dot_ * 3.2)) * .32 * float3(1, .36, .08));
                    }
                    c += spark * (1 - i.d.z * .55) + (hash(i.at + frac(_Clock)) - .5) * .012; return float4(saturate(c) * i.color.a, i.color.a);
                }
                [branch] if (kind > 12.5) // a ring on the ground: b.x its half width, b.y how flat it lies, b.z pixels to a unit
                {
                    float2 g = float2(p.x, p.y / i.b.y); float l = length(g), e = abs(l - i.b.x) * lerp(1, i.b.y, abs(g.y) / max(l, 1)), an = abs(atan2(g.x, -g.y)); float body = saturate(.85 * i.b.z * .8 - e + .5), rim = saturate(1.7 * i.b.z * .8 - e + .5) * .40, soft = .30 * exp(-e / (2.4 * i.b.z)); float open = smoothstep(.45, 1.05, an), run = .72 + .28 * sin(atan2(g.y, g.x) * 2 - _Clock * 1.6);
                    float cover = body + max(rim, 0) * (1 - body); return float4(i.color.rgb * (body * run + soft * (1 - body)), saturate(cover)) * i.color.a * open;
                }
                [branch] if (kind > 11.5) // a slab of basalt: p in half widths, a.z pixels to one
                {
                    float2 s0 = i.a.xy; const float K = .235; float px = 1.3 / i.a.z, th = .085 + .012 * noise(s0.xx * 9 + 4), wob = 1 - .035 * noise(float2(atan2(s0.y / K, s0.x) * 2.2, 3)); float e = length(float2(s0.x, s0.y / K)), top_ = saturate((wob - e) / px); float low = K * sqrt(saturate(1 - s0.x * s0.x / (wob * wob))); float wall = saturate((s0.y - 0) / px + .5) * saturate((low + th - s0.y) / px) * step(abs(s0.x), wob);
                    float2 g = float2(s0.x, s0.y / K); float n = noise(g * 5 + 2) * .5 + noise(g * 13) * .3 + noise(g * 34) * .2; float w1 = abs(noise(g * 2.6 + 7) - .5 + (noise(g * 9) - .5) * .30), crack = smoothstep(.050, .0, w1), hot = smoothstep(.030, .0, w1) * smoothstep(.25, .95, e + .25 * n); float3 stone = float3(.115, .100, .105) * (.45 + 1.1 * n) * lerp(.85, 1.35, saturate(-s0.y * 2.2 + .5)); stone += float3(.55, .20, .05) * pow(saturate(e), 5) * .28 * (.6 + .4 * n); stone *= 1 - .75 * crack; float beat = .75 + .25 * sin(_Clock * 1.4 + g.x * 5); stone += hot * float3(1.35, .46, .09) * beat; stone *= lerp(.42, 1, smoothstep(.05, .55, e));
                    float3 side_ = float3(.075, .062, .064) * (.5 + 1.0 * noise(float2(s0.x * 16, s0.y * 9))) + float3(.42, .14, .03) * smoothstep(low + th * .2, low + th, s0.y) * .8; float lip = smoothstep(.030, .0, abs(e - wob + .012)); stone += lip * float3(.30, .20, .15) * saturate(.6 - s0.y * 2);
                    float a = max(top_, wall); float3 c = lerp(side_, stone, top_); return float4(saturate(c) * a, a) * i.color.a;
                }
                [branch] if (kind > 10.5) // light standing on something: b.x how it leans on its foot (half width at the bottom), b.y its own time; brighter low down, motes rising in it
                {
                    float up = saturate(.5 - p.y / h.y * .5), w = lerp(.30, .62, up), x = abs(p.x) / (h.x * w); float core = exp(-x * x * 3.2), thin_ = exp(-x * x * 30) * .55, fall = pow(1 - up, 1.7) * smoothstep(0, .05, up); float n = noise(float2(p.x / h.x * 5 + i.b.y * 7, up * 5 - _Clock * .55 + i.b.y * 3)); float mote = pow(noise(float2(p.x / h.x * 17 + i.b.y * 11, up * 26 - _Clock * 2.1)), 9) * 7; float a = (core * (.42 + .40 * n) + thin_ + core * mote) * fall * i.color.a; return float4(saturate(i.color.rgb + thin_ * .5) * a, saturate(a * .55));
                }
                [branch] if (kind > 8.5 && kind < 9.5) // the window's edges, where we were hurt: uneven, darker outside
                {
                    float2 far = h - abs(p); float n = .72 + .56 * noise(i.at * .011) * noise(i.at * .031 + 7); float x = saturate(1 - far.x / (i.c.x * n)), y = saturate(1 - far.y / (i.c.x * n)); float a = (p.x < 0 ? i.b.x : i.b.y) * x * x, b = (p.y < 0 ? i.b.z : i.b.w) * y * y; a = 1 - (1 - saturate(a)) * (1 - saturate(b)); return float4(i.color.rgb * (1 - .55 * a) * a, a) * i.color.a;
                }
                [branch] if (kind > 9.5) // a gate between worlds: a ring of cut stone lit from inside, a whirl in it that one falls into
                {
                    float R = i.b.x, l = length(p) / R, an = atan2(p.y, p.x), time = _Clock; float4 sum = 0; if (l > 1.5) discard; float px = 1.2 / R;
                    // the whirl: arms drawn in by a logarithmic turn, deeper toward the middle
                    float in_ = saturate((.80 - l) / px); [branch] if (l < .84) { float turn = an + 2.6 * log(max(l, .02)) + time * .55; float2 w = float2(cos(turn), sin(turn)); float arms = noise(w * 2.3 + l * 3 - time * .25) * .6 + noise(w * 5.1 - l * 6 + time * .4 + 9) * .4, thread = pow(saturate(1 - abs(arms - .52) * 5), 3); float deep = smoothstep(.02, .80, l);
                        float3 c = lerp(float3(1.0, .80, .46), lerp(float3(.95, .36, .07), float3(.20, .045, .05), smoothstep(.25, .8, l)), smoothstep(.02, .34, l)) * (.35 + 1.1 * arms); c += thread * float3(1.1, .62, .25) * (.35 + .65 * (1 - deep)); c += exp(-l * l * 26) * float3(1.1, .95, .7); c *= lerp(1, .35, smoothstep(.62, .80, l)); sum = float4(c, 1) * in_; }
                    // the ring: sixteen stones, runes that light up one after the other
                    float ring = saturate((.105 - abs(l - .895)) / px); if (ring > 0) { float k = an / 6.2831853 * 16 + .5, id = floor(k), f = frac(k) - .5; float joint = smoothstep(.0, .035, .5 - abs(f)), round_ = (l - .895) / .105; float2 nn = p / (R * l) * round_ * .8; float lit = saturate(dot(float3(nn, sqrt(saturate(1 - dot(nn, nn)))), normalize(float3(-.45, -.62, .6)))); float grit = noise(p / R * 26 + id * 3) * .5 + noise(p / R * 60) * .3; float3 c = float3(.165, .155, .17) * (.45 + 1.25 * lit) * (.65 + .6 * grit) * lerp(.25, 1, joint); c += float3(.85, .34, .08) * saturate(-round_ * .9 + .1) * .55;
                        float2 g = float2(f * 5.0, round_ * 1.5); float h0 = hash(float2(id + 16 * (id < 0), 3)), h1 = hash(float2(id + 16 * (id < 0), 7)); float rune = min(abs(g.x) + step(.62, abs(g.y)) * 9, min(abs(g.y - (h0 - .5)) + step(.42, abs(g.x)) * 9, abs(g.x * (h1 > .5 ? 1 : -1) - g.y * .7) + step(.5, abs(g.y)) * 9)); float beat = pow(saturate(.5 + .5 * cos(an - time * 1.15)), 5); c += (smoothstep(.13, .05, rune) + .35 * smoothstep(.45, .0, rune)) * float3(1, .60, .22) * (.10 + 1.3 * beat); sum = lerp(sum, float4(c, 1), ring); }
                    float edge_ = smoothstep(.028, .0, abs(l - .79)) ; sum.rgb += edge_ * float3(1, .62, .24) * .55; float halo = exp(-max(l - 1, 0) * 7.5) * step(1, l + px) * .42 * (.8 + .2 * sin(time * 1.7)); sum.rgb += float3(1, .47, .14) * halo * (1 - sum.a); float a = i.color.a * i.b.y; return float4(saturate(sum.rgb), saturate(sum.a + halo * .25)) * a;
                }
                // marks on the map: d.y 0 dot, 1 arrow, 2 ring, 3 diamond, 4 cone of view, 5 plain disc; b.y how it is turned
                float2 q = float2(cos(i.b.y) * p.x + sin(i.b.y) * p.y, -sin(i.b.y) * p.x + cos(i.b.y) * p.y); float s = i.b.x, m = i.d.y, e; float4 o = 0;
                [branch] if (m > 3.5 && m < 4.5) { float an = atan2(abs(q.x), -q.y), l = length(q) / s; float a = smoothstep(.62, .25, an) * saturate(1 - l) * i.color.a; return float4(i.color.rgb * a, a); }
                [branch] if (m > 7.5) // four strokes aslant: a hit. b.z where they begin, b.w how long they are
                {
                    float2 k2 = abs(float2(p.x + p.y, p.x - p.y)) * .7071 / s; float line2 = min(k2.x, k2.y), far2 = max(k2.x, k2.y); float e3 = max(line2 - .75, abs(far2 - i.b.z - i.b.w * .5) - i.b.w * .5) * s; float in3 = saturate(.5 - e3), out3 = saturate(1.1 * s + .5 - e3) * .5; return float4(i.color.rgb * in3, in3 + out3 * (1 - in3)) * i.color.a;
                }
                [branch] if (m > 6.5) // the cross: four strokes and a dot, light with a dark rim
                {
                    float2 k = abs(p) / s; float line_ = min(k.x, k.y), far_ = max(k.x, k.y); float e1 = min(max(line_ - .62, abs(far_ - 6.8) - 3.0), length(k) - 1.05) * s; float in1 = saturate(.5 - e1), out1 = saturate(1.6 * s * .6 + .5 - e1) * .55; return float4(i.color.rgb * in1, in1 + out1 * (1 - in1)) * i.color.a;
                }
                [branch] if (m > 5.5) // an arc round the cross, thin at its ends, its middle a point outward
                {
                    float an = abs(atan2(q.x, -q.y)), l = length(q), taper = saturate(1 - an / i.b.z), th = i.b.w * (.30 + .70 * taper), tip = i.c.x * saturate(1 - an * s / (i.c.x * 1.25)); float e2 = max(max(s - l, l - s - th - tip), (an - i.b.z) * s); float in2 = saturate(.5 - e2), rim2 = saturate(1.8 - e2) * .38, glow2 = .34 * exp(-max(e2, 0) / (i.b.w * .9)); float a2 = max(rim2, glow2) * (1 - in2); return float4(i.color.rgb * (in2 + glow2 * (1 - in2) * (1 - rim2)), in2 + a2) * i.color.a;
                }
                if (m < .5 || m > 4.5) e = length(q) - s; else if (m < 1.5) { float2 k = float2(abs(q.x), q.y); e = max(dot(k - float2(0, -s), float2(.928, -.371)), dot(k - float2(0, .42 * s), float2(-.467, .884))); }
                else if (m < 2.5) e = abs(length(q) - s * .8) - s * .28; else e = (abs(q.x) + abs(q.y)) * .7071 - s * .75;
                float body = saturate(.5 - e), rim = saturate(1.9 - e) * .8 * (m < 4.5 ? 1 : 0), soft = m < 4.5 ? .45 * exp(-max(e, 0) * .5) : 0; float3 ink = i.color.rgb * (1 + .25 * saturate(-q.y / s) * (m < 4.5 ? 1 : 0));
                o = float4(saturate(ink) * body, body); float under = max(rim, soft) * (1 - body); o.a += under; return o * i.color.a;
            }
            ENDCG
        }
    }
}
