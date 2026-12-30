// Everything the magic edition draws for shots: heads, trails, sparks and bursts, all worked out per pixel. Magic/MagicBatch.cs feeds it.
// Colours are premultiplied and may go far above 1: MagicBloom turns that into glow. Alpha hides what is behind (ice, void, smoke), light leaves it 0.
Shader "RotfReborn/Magic"
{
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

            Texture2D<float4> _Noise; SamplerState linear_repeat_sampler; // r clouds, g cells, b ridges, a other clouds
            float4 _View, _Grey; float _T;

            Texture2D<float> _SceneFar;
            struct appdata { float3 pos : POSITION; float4 uv : TEXCOORD0; float4 color : TEXCOORD1; float4 data : TEXCOORD2; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; nointerpolation float far : TEXCOORD4; nointerpolation float2 kind : TEXCOORD3; float2 screen : TEXCOORD5; float4 color : TEXCOORD1; nointerpolation float4 data : TEXCOORD2; };
            v2f vert(appdata v)
            {
                v2f o; o.pos = float4(v.pos.xy * _View.xy + _View.zw, 0.5, 1); o.far = v.pos.z; o.screen = o.pos.xy; o.pos.y *= _ProjectionParams.x;
                o.uv = v.uv.xy; o.kind = v.uv.zw; o.color = v.color; o.data = v.data; return o;
            }

            float4 N(float2 p) { return _Noise.SampleLevel(linear_repeat_sampler, p, 0); }
            float2 turn(float2 p, float a) { float s, c; sincos(a, s, c); return float2(p.x * c - p.y * s, p.x * s + p.y * c); }
            float luma(float3 c) { return dot(c, float3(.3, .59, .11)); }

            // From glowing edge to white heat. Red to yellow bases burn as a real fire does, others keep their hue.
            float3 heat(float3 base, float h)
            {
                float warm = smoothstep(.25, .6, base.r - base.b) * step(base.g, base.r + .05);
                float3 real = lerp(float3(.55, .05, .01), float3(1, .33, .04), smoothstep(0, .4, h)); real = lerp(real, float3(1, .72, .22), smoothstep(.35, .7, h)); real = lerp(real, float3(1, .96, .8), smoothstep(.7, 1, h));
                float3 own = lerp(base * base * .6, base * 1.15, smoothstep(0, .45, h)); own = lerp(own, base * .35 + .75, smoothstep(.55, 1, h));
                return lerp(own, real, warm) * (.6 + 2 * h * h * h);
            }

            float hash(float n) { return frac(sin(n * 127.1 + 3.7) * 43758.5453); }

            // Signed distance to the outline, in units of the shot's half width; k: half its length in the same units. +x is the way it flies.
            // seed bends every shot a little its own way: lumps, taper, curve, the number of a star's points.
            float outline(int form, float2 p, float k, float seed)
            {
                float v = hash(seed * 91), w = hash(seed * 37 + 5);
                if (form == 1 || form == 2 || form == 7) { float x = p.x / k; p.y += (w - .5) * .5 * (x * x - .3); }
                if (form == 1) { float fat = lerp(.7, .86, v), h = saturate((p.x + k) / max(.1, 2 * k - fat)); return length(p - float2(lerp(-k, k - fat, h), 0)) - lerp(lerp(.05, .24, w), fat, pow(h, lerp(.4, .75, v))); }
                if (form == 2) { p.x -= (v - .4) * .45 * k * (1 - abs(p.x) / (k * 1.3)); float2 q = abs(p); return max((q.x / (k * 1.15) + q.y / lerp(.72, .92, w) - 1) * .6, q.y - .62); }
                if (form == 3)
                {
                    float2 q = float2(p.x, abs(p.y)); float head = max(q.x - k, dot(q - float2(k, 0), normalize(float2(lerp(.5, .75, v), 1)))); head = max(head, k - lerp(1.15, 1.55, w) - q.x + q.y * .35);
                    return min(head, max(q.y - .13, max(-k - q.x, q.x - k + .7)));
                }
                if (form == 4) { float2 q = turn(p, _T * lerp(7, 11, v) * (w < .5 ? -1 : 1) + seed * 6); float r = length(q), a = atan2(q.y, q.x), arms = 4 + floor(v * 2.99); return (r - lerp(lerp(.34, .48, w), 1.08, pow(abs(cos(a * arms * .5)), lerp(4, 7, w)))) * .7; }
                if (form == 5) { p.y += (v - .5) * .2; return abs(p.x + lerp(.4, .8, w) * p.y * p.y - .2) - lerp(.24, .36, v) * (1 - p.y * p.y); }
                if (form == 7) { float2 q = abs(p); return length(max(q - float2(k - .5, .12), 0)) - lerp(.36, .46, v); }
                float t = atan2(p.y, p.x); return length(p) - .82 * (1 + .07 * sin(t * 3 + seed * 40) + .05 * sin(t * 5 + seed * 71));
            }

            // A crooked line of straight pieces, as lightning is; clouds would make it a worm.
            float kinks(float x, float s) { float i = floor(x), f = x - i; return lerp(hash(i + s * 17.3), hash(i + 1 + s * 17.3), f) - .5; }
            float jag(float x, float s) { return kinks(x * .8, s) + kinks(x * 2.1, s + 1.7) * .5 + kinks(x * 5.3, s + 3.1) * .22; }
            float bolt(float2 p, float amp, float s, float wide)
            {
                float y = jag(p.x, s) * amp, g = (jag(p.x + .04, s) * amp - y) * 25, d = abs(p.y - y) / sqrt(1 + g * g);
                return smoothstep(wide, wide * .25, d) * 1.7 + .32 * exp(-d * 6);
            }

            // Liquids tremble; everything else keeps its outline.
            float field(int form, int element, float2 p, float k, float seed)
            {
                float d = outline(form, p, k, seed);
                if (element == 4 || element == 5 || element == 8) d += (N(float2(p.x * .13 + _T * .5, p.y * .15 + seed)).r - .5) * (element == 5 ? .5 : .42);
                return d;
            }

            static const float3 L = normalize(float3(-.5, -.72, .55)); // the light comes from the upper left of the screen

            float4 slash(float2 p, float3 base, int element, float seed)
            {
                // A crescent: the edge leads, the steel fades out behind it in streaks.
                float a = hash(seed * 91), b = hash(seed * 37 + 5); p = turn(p, (a - .5) * .6); if (b < .5) p.y = -p.y; p.y += (a - .5) * .12;
                float y = p.y / lerp(1.12, 1.32, b), lead = .85 - lerp(.8, 1.4, a) * y * y - .12 * y, thick = .15 + 1.15 * pow(saturate(1 - y * y), .7), s = (lead - p.x) / thick; if (abs(y) > 1) return 0;
                float ends = smoothstep(1, .72, abs(y)), streak = N(float2(y * .42 + seed, s * .06 + seed * 3)).b, body = step(0, s) * pow(saturate(1 - s), 1.6) * (.35 + 1.1 * streak);
                float edge = exp(-abs(s) * 16) * ends; float3 steel = lerp(float3(.86, .93, 1), base, element == 10 ? .2 + .55 * saturate((max(base.r, max(base.g, base.b)) - min(base.r, min(base.g, base.b))) * 1.6) : .75);
                float3 c = steel * body * 1.15 + (steel * .4 + .75) * edge * 2.6;
                if (element != 10 && element != 0) { float n = N(float2(p.x * .22 + _T * 1.5, p.y * .3 + seed)).r; c += heat(base, saturate(1 - s)) * smoothstep(.35, .8, n + .35 - s * .5) * step(-.15, s) * ends * .9; }
                return float4(c * ends, saturate(body * 1.1 + edge * .6) * ends * .9);
            }

            float4 head(float2 p, float3 base, int element, int form, float k, float seed, float angle)
            {
                if (form == 6) return slash(p, base, element, seed);
                float t = _T, r = length(p), a = atan2(p.y, p.x); float4 o = 0;
                if (element == 1)
                {
                    // Flames streaming back over the shape: clouds bent by other clouds, torn more the farther back.
                    float2 w = N(float2(p.x * .1 + t * .8, p.y * .13 + seed)).ar - .5; float2 n = N(float2(p.x * .15 + t * 1.5 + w.x * .22, p.y * .21 + w.y * .25 + seed)).ra - .5;
                    float tear = lerp(1.5, .45, saturate(p.x / k * .5 + .5)), d = outline(form, p + float2(0, w.y * .6 * tear), k, seed) - .1 + n.x * tear + n.y * .3;
                    float h = saturate(smoothstep(.35, -.75, d) + .35 * exp(-dot(p, p) * 2.2)); o.rgb = heat(base, h) * smoothstep(.5, .1, d); o.a = smoothstep(.42, -.1, d) * .92; return o;
                }
                float d = field(form, element, p, k, seed);
                if (element == 2)
                {
                    // Cut like a crystal: eight flat facets round a flat top, each as bright as it faces the light.
                    float2 g = float2(field(form, 2, p + float2(.04, 0), k, seed) - d, field(form, 2, p + float2(0, .04), k, seed) - d); float turned = form == 4 ? 0 : seed; float b = floor((atan2(g.y, g.x) / 6.2832 + turned) * 8 + .5) / 8 - turned;
                    float inside = smoothstep(.03, -.03, d), bevel = smoothstep(-.33, -.31, d), plane = floor(N(p * .045 + seed).r * 5) / 5; float2 n = turn(float2(1, 0), b * 6.2832 + angle);
                    float3 facet = normalize(float3(n * lerp(.18 + .3 * plane, .95, bevel), .7)); float lit = saturate(dot(facet, L)), shine = pow(saturate(dot(facet, normalize(L + float3(0, 0, 1)))), 18);
                    float3 deep = base * .3 + float3(0, .04, .11), pale = lerp(base, 1, .7); float crack = smoothstep(.8, .93, N(p * .07 + seed * 5).b) * (1 - bevel);
                    o.rgb = (lerp(deep, pale, .12 + lit * .95) + shine * .8 + pale * crack * .45 + base * .5 * smoothstep(.1, 0, abs(d + .32))) * inside; o.a = inside * .93;
                    o.rgb += pale * smoothstep(.09, 0, abs(d + .02)) * 1.3; float2 q = p - float2(.15, -.25); float glint = pow(saturate(sin(t * 6 + seed * 30)), 14); o.rgb += glint * exp(-min(abs(q.x), abs(q.y)) * 26) * exp(-length(q) * 2.8) * 3;
                    float mist = exp(-max(d, 0) * 2.8) * smoothstep(.2, .8, N(p * .1 - float2(t * -.3, seed)).r) * (1 - inside); o.rgb += pale * mist * .55; o.a += mist * .45; return o;
                }
                if (element == 3)
                {
                    float beat = floor(t * 20 + seed * 9), young = 1 - frac(t * 20 + seed * 9), reach = k + 1.3, env = saturate(1 - p.x * p.x / (reach * reach)), arcs = 0;
                    arcs += bolt(p, 1.5 * env, beat + seed, .075) * smoothstep(0, .25, env) * (.7 + .5 * young); arcs += bolt(p * float2(1, -1), 1.9 * env, beat * .5 + 40 + seed, .045) * smoothstep(0, .25, env) * .7;
                    for (int i = 0; i < 5; i++) // forks out of the middle
                    {
                        float h = hash(beat + i * 7.7 + seed * 50), far = 1.1 + 1.1 * hash(h * 91); float2 q = turn(p - float2((h - .5) * 1.6 * (k - 1), 0), i * 1.2566 + h * 1.3);
                        arcs += bolt(q, .95 * smoothstep(0, .5, q.x), beat + i * 3.3, .05) * smoothstep(-.05, .1, q.x) * smoothstep(far, far * .4, q.x) * step(.25, h) * .85;
                    }
                    float m = length(p / float2(max(1, k * .7), 1)), core = exp(-m * m * 9), haze = exp(-max(d + .3, 0) * 3); float3 hot = lerp(base, 1, .7);
                    o.rgb = hot * arcs * 1.5 + base * arcs * .5 + (hot * core * 3 + base * haze * .5) * (.85 + .3 * young); o.a = saturate(arcs * .5 + core + haze * .3); return o;
                }
                if (element == 4 || element == 5 || element == 8 || element == 10)
                {
                    // Round and wet (or polished): a normal from the outline, one light, a sharp highlight, and light gathered on the far side.
                    float2 g = float2(field(form, element, p + float2(.05, 0), k, seed) - d, field(form, element, p + float2(0, .05), k, seed) - d); g = turn(g / max(length(g), 1e-4), angle); float deepness = element == 10 ? .45 : .8, up = saturate(-d / deepness);
                    float2 xy = g * sqrt(saturate(1 - up * up)) * .97; float2 ripple = (N(p * .16 + float2(t * .22, seed)).ra - .5) * (element == 10 ? 0 : element == 5 ? .5 : .22); float3 n = normalize(float3(xy + ripple * up, sqrt(saturate(1 - dot(xy, xy))) + .02));
                    float inside = smoothstep(.05, -.05, d), diff = saturate(dot(n, L)), rim = pow(1 - saturate(n.z), 2), spec = pow(saturate(dot(n, normalize(L + float3(0, 0, 1)))), element == 8 ? 45 : 70);
                    if (element == 10) { float sky = smoothstep(-.35, .15, -n.y - n.x * .4) * .8 + .15 * sin(n.y * 9); o.rgb = (lerp(base * .22, 1, sky) * (.45 + .7 * diff) + spec * 2.2 + rim * .35) * inside; o.a = inside; return o; }
                    float bubbles = 0, gather = pow(saturate(dot(xy, -L.xy)), 1.5); if (element == 4) { float c = N(p * .13 + float2(t * .12, seed)).g; bubbles = smoothstep(.78, .84, c) - smoothstep(.88, .97, c) * .8; }
                    float3 c = base * (element == 8 ? .12 + .75 * diff : .22 + .8 * diff); c += base * gather * (element == 5 ? 1.5 : element == 4 ? 1.1 : .35) + lerp(base, 1, .45) * rim * (element == 5 ? .8 : .35) + lerp(base, 1, .4) * bubbles * .7 + spec * 2.6;
                    o.rgb = c * inside; o.a = inside * (element == 5 ? .8 : .97); float fume = exp(-max(d, 0) * 2.6) * (1 - inside); o.rgb += base * fume * (element == 4 ? .6 : .22) * smoothstep(.2, .8, N(p * .1 + float2(t * .3, seed)).r); o.a += fume * (element == 8 ? .1 : .3); return o;
                }
                if (element == 6)
                {
                    float2 q = turn(p, t * .7 + seed * 6); float b = atan2(q.y, q.x), rays = pow(abs(cos(b * 4)), 22) * exp(-r * 1.15) + pow(abs(cos(b * 2 + .8)), 60) * exp(-r * .75);
                    float3 pale = lerp(base, 1, .55); o.rgb = pale * (smoothstep(.1, -.5, d) * 2.3 + rays * 1.7 + exp(-max(d, 0) * 3.4) * .75) + smoothstep(-.1, -.7, d) * .8; o.a = saturate(exp(-max(d, 0) * 3) * .75); return o;
                }
                if (element == 7 && form != 0 && form != 4 && form != 5)
                {
                    // a rent in the air: black inside, violet fire torn back along its edges
                    float x = p.x / k, wide = smoothstep(-1.35, .35, x) * smoothstep(1.25, .6, x), stream = p.x * .12 + t * 1.8; float2 w = N(float2(stream, p.y * .17 + seed)).ra - .5; float y = p.y + w.x * lerp(1.2, .3, saturate(x * .5 + .5)), thin = max(wide, .02), e = abs(y) / (.62 * thin);
                    float f = N(float2(stream * 1.3, p.y * .4 + seed)).b, hole = smoothstep(1.02, .62, e) * wide, edge = exp(-pow((e - .92) * 3.4, 2)) * wide, flames = smoothstep(2.6, .9, e) * smoothstep(.35, .85, f + .25 * wide) * wide;
                    o.rgb = base * (edge * 2.6 + flames * 1.5) + lerp(base, 1, .65) * exp(-pow((e - .9) * 9, 2)) * wide * 1.6; o.a = saturate(hole * 1.15 + flames * .55); return o;
                }
                if (element == 7)
                {
                    float swirl = form == 0 || form == 4 ? N(float2(a / 6.2832 * 2 + r * .5 - t * .35, r * .33 + t * .3 + seed)).r : N(float2(p.x * .1 + t * .75, p.y * .13 + seed) + (N(p * .08 + seed + t * .2).ar - .5) * .25).r, rim = smoothstep(.42, 0, abs(d - .06 + (swirl - .5) * .75)), hole = smoothstep(.04, -.16, d);
                    float haze = exp(-max(d, 0) * 1.9) * smoothstep(.25, .75, swirl); o.rgb = base * rim * 2.1 + lerp(base, 1, .5) * smoothstep(.09, 0, abs(d + .02)) * 1.7; o.a = saturate(hole * .97 + haze * .55); return o;
                }
                if (element == 9)
                {
                    float surge = .7 + .6 * N(float2(p.x * .12 - t * 2.4, seed)).r, inner = smoothstep(.02, -.42, d); o.rgb = lerp(base, 1, .85) * inner * inner * 2.6 * surge + base * exp(-max(d, 0) * 5) * 1.5 + base * exp(-abs(d) * 11) * 1.2; float rail = N(float2(p.x * .3 - t * 3, p.y * .5 + seed)).b; o.rgb += lerp(base, 1, .4) * smoothstep(.7, .95, rail) * exp(-max(d, 0) * 4) * .9; o.a = saturate(exp(-max(d, 0) * 5) * .85); return o;
                }
                // Arcane: raw energy without a skin. Long ones are a white-hot thread in torn, streaming light; round ones a turning ball that sheds wisps.
                {
                    if (form == 0 || form == 4)
                    {
                        float2 q = turn(p, t * 2.6 - r * 1.8 + seed * 6), w = N(q * .11 + seed).ar - .5; float f = N(q * .16 + w * .35 + seed * 3).b, wisps = N(float2(a / 6.2832 * 3 + r * .35 - t * .4, r * .22 - t * .9 + seed)).r, inside = smoothstep(.22, -.5, d + (wisps - .5) * .5), corona = exp(-max(d + .1, 0) * 3.2) * smoothstep(.38, .8, wisps);
                        o.rgb = base * inside * (.35 + 3.6 * f * f * f) + lerp(base, 1, .8) * exp(-r * r * 7) * 3 + base * corona * 1.5 + lerp(base, 1, .4) * smoothstep(.7, 1, f) * inside * 1.2; o.a = saturate(inside * .85 + corona * .45); return o;
                    }
                    float x = p.x / k, wide = smoothstep(-1.3, .5, x) * smoothstep(1.22, .72, x), stream = p.x * .11 + t * 2.1; float2 w = N(float2(stream, p.y * .16 + seed)).ra - .5; float y = p.y + w.x * lerp(1.3, .25, saturate(x * .5 + .5)), thin = max(wide, .02);
                    float core = exp(-y * y / (.035 * thin * thin + .0012)) * wide, body = exp(-y * y / (.42 * thin * thin + .004)) * smoothstep(0, .25, wide), f = N(float2(stream * 1.4, y * .34 + seed) + w * .12).b;
                    o.rgb = lerp(base, 1, .88) * core * 3.2 + base * body * (.45 + 3.2 * f * f * f) + lerp(base, 1, .35) * exp(-dot(p - float2(k * .55, 0), p - float2(k * .55, 0)) * 3.5) * 1.3; o.a = saturate(body * .8 + core); return o;
                }
            }

            // u: 0 at the shot, 1 where the trail ends; v: across. s: the way flown at this place in half widths, so the pattern stays where the shot has been.
            float4 trail(float2 uv, float3 base, int element, float s, float seed, float start)
            {
                float u = uv.x, v = uv.y, side = saturate(1 - abs(v)), fade = (1 - u) * start; float4 n = N(float2(s * .09 + seed, v * .16 + seed * 3)), o = 0;
                if (element == 1)
                {
                    // Tongues that waver more the older they are, red at the ends, then thin smoke
                    float2 w = N(float2(s * .055 - _T * .55, v * .1 + seed)).ar - .5; float y = v + w.x * 2.2 * u, f = N(float2(s * .085 - _T * .9, y * .22 + seed * 2) + w * .12).r, wide = lerp(1, .5, u), body = saturate(1 - abs(y) / wide);
                    float h = saturate(body * 1.25 + (f - .5) * 1.9 - u * 1.15) * start; o.rgb = heat(base, saturate(h * .85)) * smoothstep(0, .22, h); o.a = smoothstep(0, .3, h) * .85;
                    float smoke = body * smoothstep(.3, .8, u) * (1 - u) * f * 1.6 * (1 - o.a); o.rgb += smoke * .07; o.a += smoke * .6; return o;
                }
                if (element == 3)
                {
                    float beat = floor(_T * 20 + seed * 9), loose = saturate(u * 5) * (1 - .3 * u); float2 q = float2(s * .55, v * 1.25); float a = bolt(q, 1.3 * loose, beat + seed, .085) + bolt(q, 1.9 * loose, beat * .5 + 20 + seed, .05) * .6 * step(.35, hash(beat + seed));
                    o.rgb = (lerp(base, 1, .65) * a * 1.35 + base * side * .25) * (1 - u) * smoothstep(1, .8, abs(v)); o.a = saturate(luma(o.rgb) * .4); return o;
                }
                if (element == 2) { float mist = side * side * n.r * fade; o.rgb = lerp(base, 1, .5) * (mist * .95 + smoothstep(.75, .95, n.b) * side * fade * .9); o.a = saturate(mist * .6); return o; }
                if (element == 4 || element == 8 || element == 5)
                {
                    // A wet string that thins into drops, lit like the head
                    float q = n.g * .75 + side * .35, drop = smoothstep(u * .9 + .12, u * .9 + .17, q), round = saturate((q - u * .9 - .12) * 3.2), shade = saturate(.55 - v * .6);
                    o.rgb = (base * (element == 8 ? .2 + .6 * shade : .35 + .75 * shade) + base * (1 - round) * (element == 5 ? .5 : .15) + smoothstep(.72, .9, round) * smoothstep(.5, .9, shade) * .8) * drop * saturate(fade * 2.5); o.a = drop * saturate(fade * 2.5) * (element == 5 ? .7 : .92); return o;
                }
                if (element == 7) { float smoke = side * smoothstep(.2, .75, n.r) * fade; o.rgb = base * smoke * (.35 + pow(n.b, 5) * 3); o.a = smoke * .8; return o; }
                if (element == 10) { o.rgb = base * side * side * side * fade * fade * .55; return o; }
                float silk = exp(-v * v * 5) * fade * fade, threads = pow(n.b, 4) * side * fade; o.rgb = lerp(base, 1, .5) * silk * (element == 9 ? 1.7 : 1.15) + base * threads * (element == 9 ? .3 : 1.7); o.a = saturate(silk * .6 + threads * .3); return o;
            }

            float4 Soft(float2 p) { return _Noise.SampleLevel(linear_repeat_sampler, p, 2.5); }
            /// One of many billows of a blast: fire that rolls, cools and is smoke in the end
            float4 billow(float2 p, float3 base, float age, float seed)
            {
                float r = length(p); if (r > 1) return 0; float2 q = p * .115 + seed * 5 - float2(0, _T * .06 + age * .05); q += (Soft(q * 1.2 + 3.3).ra - .5) * .20; float roll = Soft(q).r * .70 + Soft(q * 2.1 + seed).a * .30, next = Soft(q + float2(.014, .020)).r * .70 + Soft((q + float2(.014, .020)) * 2.1 + seed).a * .30, ball = sqrt(saturate(1 - r * r)), lit = saturate(.55 + (roll - next) * 5 - p.y * .22 - p.x * .14);
                float thick = saturate(ball * 1.45 - .32 + (roll - .5) * 1.25 - age * .45), body = thick * thick * (3 - 2 * thick), hot = 1.10 - age * 2.3 + (roll - .5) * .75 - r * .50, burn = smoothstep(-.08, .42, hot), gone = smoothstep(1, .30, age); float3 smoke = lerp(.075, .25, lit) * float3(1, .96, .92);
                float4 o; o.rgb = (heat(base, saturate(hot)) * burn * (.75 + .45 * lit) * (1 + .7 * saturate(hot - .7)) + smoke * (1 - burn)) * body * gone; o.a = body * gone * lerp(.60, .88, burn); return o;
            }

            float4 burst(float2 p, float3 base, int element, float age, float seed)
            {
                float r = length(p), left = 1 - age, front = 1 - pow(left, 2.6); float4 o = 0; if (r > 1) return 0;
                float2 way = p / max(r, .001), flow = p * (.34 / (.35 + front)); float4 w = N(flow * .5 + seed), m = N(flow + (w.ra - .5) * .3 + seed * 3 - way * age * .1); float n = m.r, edge = smoothstep(1, .8, r); float3 pale = lerp(base, 1, .65);
                float flash = exp(-r * (6 + age * 14)) * left * left; o.rgb = pale * flash * 2.8; o.a = flash * .8;
                if (element == 1)
                {
                    // A ball of fire that rolls outward, cools from its rim and turns to smoke
                    float reach = .2 + front * .72, d = r / reach; float2 q = way * d * .42 - way * age * .16 + (Soft(p * .35 + seed * 2).ra - .5) * .35; float a1 = Soft(q + seed * 3).r, a2 = Soft(q * 2.1 + seed * 7).a, roll = a1 * .65 + a2 * .35, lit = saturate(.5 + (roll - (Soft(q + float2(.02, .028) + seed * 3).r * .65 + Soft((q + float2(.02, .028)) * 2.1 + seed * 7).a * .35)) * 7);
                    float body = smoothstep(1.12, .62, d + (roll - .5) * 1.1), hot = 1.12 - age * 1.9 + (roll - .5) * 1.5 - d * .42, burn = saturate(hot), gone = smoothstep(1, .45, age); float3 smoke = lerp(.035, .16, lit) * (1 + base * .4);
                    o.rgb += (heat(base, burn * .92) * smoothstep(.02, .30, hot) * (.55 + .6 * lit) + smoke * (1 - smoothstep(.05, .40, hot))) * body * gone; o.a = saturate(o.a + body * gone * .94);
                }
                else if (element == 2)
                {
                    // Splinters thrown outward, each with its own direction, reach and width
                    float spikes = 0; for (int i = 0; i < 11; i++) { float c = hash(i + seed * 60); float2 s = turn(p, i * .571 + c * 1.1); float far = front * (.4 + .6 * hash(c * 77)), x = s.x - far; spikes += smoothstep(.03 + .04 * hash(c * 33), 0, abs(s.y) + max(0, x) * .35 + max(0, -x) * .07) * step(0, s.x) * smoothstep(far * .3, far * .75, s.x); }
                    float cloud = smoothstep(front, 0, r) * smoothstep(.25, .75, n); o.rgb += pale * (spikes * 1.7 + cloud * .7) * left; o.a = saturate(o.a + (spikes + cloud * .7) * left * .8);
                }
                else if (element == 3) { float beat = floor(_T * 22), arc = 0; for (int i = 0; i < 7; i++) { float c = hash(i * 3.1 + seed * 50 + beat); float2 q = turn(p, i * .8976 + c * 1.2); arc += bolt(q * 4, .9 * smoothstep(0, 1.6, q.x * 4), beat + i * 5.1, .075) * step(0, q.x) * smoothstep(front * (.55 + .5 * c), front * .3, q.x); } o.rgb += (pale * arc * 1.5 + base * exp(-r * 4) * .8) * left; o.a = saturate(o.a + arc * left * .5); }
                else if (element == 4 || element == 5 || element == 8)
                {
                    float drops = 0, shine = 0; for (int i = 0; i < 13; i++) { float c = hash(i + seed * 60), far = front * (.25 + .72 * hash(c * 77)), fat = (.03 + .055 * hash(c * 33)) * (1 - .6 * age); float2 q = turn(p, i * .483 + c * .9); q.x -= far; q.x *= q.x < 0 ? .3 : 1; float d = length(q); drops = max(drops, smoothstep(fat, fat * .7, d)); shine = max(shine, smoothstep(fat * .45, 0, length(q - fat * .25))); }
                    float fades = saturate(left * 2.2), pool = smoothstep(.1, .5, n * 1.3 - abs(r - front * .4) * 2.6) * left; o.rgb += (base * drops * (element == 8 ? .6 : .85) + shine * .8 + base * pool * .55) * fades; o.a = saturate(o.a + (drops + pool * .75) * fades * .95);
                }
                else if (element == 7)
                {
                    // Falls in on itself: a dark heart, torn violet wisps drawn inward
                    float reach = .15 + left * .7, wisps = smoothstep(.45, .8, m.b * .7 + n * .5 - abs(r - reach) * 1.5), hole = smoothstep(reach * .95, reach * .35, r + (n - .5) * .25);
                    o.rgb = base * wisps * 2.2 * left + lerp(base, 1, .5) * smoothstep(.06, 0, abs(r - reach * .8 + (n - .5) * .25)) * left * 1.2; o.a = saturate(hole * .95 + wisps * .5) * saturate(left * 1.6);
                }
                else if (element == 10) { float rays = 0; for (int i = 0; i < 9; i++) { float c = hash(i + seed * 60); float2 q = turn(p, i * .698 + c); float far = front * (.3 + .7 * hash(c * 77)); rays += smoothstep(.018, 0, abs(q.y)) * step(0, q.x) * smoothstep(far, far * .6, q.x) * smoothstep(far * .1, far * .6, q.x); } o.rgb += lerp(float3(1, .8, .5), 1, left) * rays * left * 2.4; }
                else
                {
                    // A thin ring with a bright front runs ahead of threads of light
                    float gap = front * .82 - r + (n - .5) * .07, ring = smoothstep(-.012, .006, gap) * exp(-max(gap, 0) * 30) * smoothstep(.3, .75, n + .3 * left), threads = pow(m.b, 3) * smoothstep(front * .95, front * .1, r), motes = 0; for (int i = 0; i < 12; i++) { float c = hash(i + seed * 60), far = front * (.3 + .75 * hash(c * 77)); float2 q = turn(p, i * .5236 + c * 1.9); q.x -= far; q.x *= q.x < 0 ? .22 : 1; motes += smoothstep(.012 + .026 * hash(c * 33), 0, length(q)) * (.4 + .6 * hash(c * 19)); }
                    o.rgb += (base * ring * 1.9 + pale * smoothstep(.05, 0, abs(gap - .012)) * .9 + base * threads * 1.6 + pale * motes * 2.4) * left; o.a = saturate(o.a + (ring * .6 + threads * .4 + motes * .5) * left);
                }
                return o * edge;
            }

            float3 hue(float h) { return saturate(abs(frac(h + float3(0, .6667, .3333)) * 6 - 3) - 1); }

            float4 frag(v2f i) : SV_Target
            {
                int kind = (int)(i.kind.x + .5), element = (int)(i.data.z + .5), form = (int)(i.data.w + .5); float seed = i.kind.y; float3 base = i.color.rgb; base = max(0, lerp(luma(base), base, 1.2)); float2 p = i.uv; float4 o;
                if (i.data.z < -.5) { element = 6; base = lerp(hue(_T * .7 + seed + p.x * .12), 1, .15); } // every colour in turn
                if (kind == 0) { o = head(p, base, element, form, i.data.y, seed, i.data.x); float2 rim = smoothstep(0, .7, float2(i.data.y + 1.7, 2.3) - abs(p)); o *= rim.x * rim.y; } // MagicView.Heads' reach
                else if (kind == 1) o = trail(p, base, element, i.data.x - p.x * i.data.y, seed, smoothstep(0, 1.3, (p.x - (form == 6 || form == 8 ? .3 : 0)) * i.data.y + .5 - .5 * p.y * p.y)); // round where it begins
                else if (kind == 2) { float g = saturate(1 - length(p)); o = float4(base * g * g, g * g * .8); }                              // a soft light
                else if (kind == 3) { float g = saturate(1 - abs(p.y)) * saturate(1 - abs(p.x)); o = float4((base * .5 + .5 * lerp(base, 1, g)) * g * g * 2.8, g * g * .55); } // a spark
                else if (kind == 4) { float r = length(p), a = atan2(p.y, p.x); float arm = smoothstep(.16, 0, abs(sin(a * 3)) * r) * smoothstep(1, .7, r) + smoothstep(.12, 0, abs(r - .5)) * pow(abs(cos(a * 3)), 6); o = float4(lerp(base, 1, .7) * arm * 1.2, arm * .4); } // a flake
else if (kind == 5)
                {
                    // smoke: a billow that frays as it thins, lit from the upper left and from the fire below while it is young
                    float r = length(p); float2 w = N(p * .10 + seed + _T * .03).ra - .5; float n = N(p * .15 + w * .35 + seed * 3 - float2(0, _T * -.05)).r, puff = smoothstep(.18, .62, (1 - r) * 1.25 + (n - .5) * 1.5 - (1 - i.color.a) * .35) * smoothstep(1, .72, r), lit = saturate(.55 + (n - N(p * .15 + w * .35 + seed * 3 + float2(.03, .04)).r) * 3 - p.y * .25 - p.x * .15);
                    o = float4(base * lerp(.45, 1.7, lit) * puff, puff * .8);
                }
                else if (kind == 8) { float2 q = abs(p); float d = max(q.x * .9 + q.y * .5, q.y * 1.1), s = step(d, .8); o = float4(base * (p.x + p.y < -.1 ? 1.5 : .7) * s, s); } // a chip of stone
                else if (kind == 9) { float2 q = abs(p); float r = length(float2(max(q.x - i.data.x, 0), q.y)), g = smoothstep(1, .80, r); o = float4(base * base * .16 * g, g); } // a deep ground in its own hue, so that a pale shot stands out from snow
                else if (kind == 13) { float d = field(form, element, p, i.data.y, seed), g = smoothstep(.42, .16, d); o = float4(base * base * .14 * g, g); } // the same outline a little larger, deep in its own hue: the edge of what can hurt us
                else if (kind == 11) { float L = i.data.x, u = saturate((p.x + L) / max(2 * L - 1, .01)), d = p.x > L - 1 ? length(float2(p.x - L + 1, p.y)) : abs(p.y) / lerp(.10, 1, u), s = smoothstep(1, .40, d); float3 wet = i.color.rgb * (.70 + .75 * d * d - .35 * p.y); wet += smoothstep(.42, .05, length(float2(p.x - L + .80, p.y + .34))) * .60; o = float4(wet * s, s); } // a drop with its tail
                else if (kind == 12) { float a = atan2(p.y, p.x / 1.5) / 6.2832 * 6 + seed * 6, f = frac(a), k0 = frac(sin(floor(a) % 6 * 41.3 + seed * 90) * 43.7), k1 = frac(sin((floor(a) + 1) % 6 * 41.3 + seed * 90) * 43.7), r = lerp(k0, k1, f) * .5 + .42, d = length(float2(p.x / 1.5, p.y)), s = smoothstep(r, r - .14, d); float turn = .62 + .55 * sin(i.data.x + (p.x + p.y > (seed - .5) * .6 ? 1.3 : 0)); o = float4(i.color.rgb * turn * s, s); } // a splinter, its faces catching the light in turn
                else if (kind == 10) o = billow(p, base, i.data.x, seed);
                else if (kind == 7) o = float4(base, 1); // a plain ground for the gallery
                else o = burst(p, base, element, i.data.x, seed);
                if (frac(i.kind.x) > .2) { float m = max(o.r, max(o.g, o.b)), w = max(base.r, max(base.g, base.b)); o.rgb = lerp(o.rgb / max(m, 1e-3), base / max(w, 1e-3), .72 * (1 - .75 * smoothstep(1.1, 2.4, m))) * min(m, .92 + .45 * smoothstep(1.1, 2.4, m)); o.a = min(o.a, .6); } // our own shot before our own eyes: its hue round a small hot heart, never a glare
                o = max(o, 0) * i.color.a; if (i.far > 0) { uint w, h; _SceneFar.GetDimensions(w, h); float wall = _SceneFar.Load(int3((i.screen * .5 + .5) * float2(w, h), 0)); o *= saturate((wall - i.far + .30) * 5) * saturate((i.far - .25) * 2.2); } if (_Grey.a > 0) o.rgb = dot(min(o.rgb, 1), _Grey.rgb).xxx; return o;
            }
            ENDHLSL
        }
    }
}
