// Drawn sprites for effects: no textures. TEXCOORD0.xy runs over the quad, z picks the shape, w is its age.
// Shapes: 0 soft dot, 1 ring, 2 streak, 3 puff, 4 spark star, 5 hatched danger zone (w is its fill), 6 plain,
// 7 sword arc, 8 beam along y, 9 bubble, 10 flame, 11 hit burst, 12 shockwave, 13 drop,
// 14 speed line along y, 15 halftone dots, 16 square shard. The fraction of z is the seed of a drawing, from -0.4 to 0.4.
// Fights look like a comic page: sharp corners, flat color, a thin ink line, printed dots, few drawn frames.
Shader "TD/Fx"
{
    Properties
    {
        _Tint ("Tint", Color) = (1,1,1,1)
        _Shape ("Shape, added to the mesh one", Float) = 0
        _Fill ("Fill of the zone", Range(0, 1)) = 0
        [Enum(UnityEngine.Rendering.BlendMode)] _Dst ("Destination blend", Float) = 1
        _Depth ("Depth offset", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent+10" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha [_Dst]
            ZWrite Off
            Cull Off
            Offset [_Depth], [_Depth]
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Tint;
                half _Shape;
                half _Fill;
                half _Dst;
                half _Depth;
            CBUFFER_END
            struct Attributes { float4 positionOS : POSITION; half4 color : COLOR; float4 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 positionCS : SV_POSITION; half4 color : COLOR; float4 uv : TEXCOORD0; };
            Varyings Vert(Attributes v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.color = v.color * _Tint;
                o.uv = v.uv;
                return o;
            }
            float Hash(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
            float Noise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3 - 2 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x), lerp(Hash(i + float2(0, 1)), Hash(i + 1), f.x), f.y);
            }
            // A hard edge one pixel wide: 1 where v is positive.
            float Edge(float v) { return saturate(v / max(fwidth(v), 1e-4) + 0.5); }
            static const half3 Ink = half3(0.018, 0.014, 0.04);
            static const half3 Core = half3(1.35, 1.32, 1.22);

            // Cuts a thin line of ink along the edge. D is the distance to the edge, unit is one pixel in the same measure.
            float Inside(float d, float unit) { return Edge(d - max(0.016, unit * 1.6)); }
            // Radius of a star with straight uneven rays.
            float StarEdge(float2 p, float rays, float seed, float valley)
            {
                float seg = (atan2(p.y, p.x) / 6.2832 + 0.5) * rays, id = floor(seg), f = frac(seg);
                float tip = lerp(0.52, 0.95, Hash(float2(id, seed))), mid = lerp(0.3, 0.7, Hash(float2(id, seed + 3.7)));
                return 1 / lerp(1 / valley, 1 / tip, f < mid ? f / mid : (1 - f) / (1 - mid));
            }
            // Printed dots, share is how much of the paper they cover.
            float Dots(float2 p, float cells, float share)
            {
                float2 q = float2(p.x + p.y, p.y - p.x) * cells * 0.5;
                return Edge(share * 0.72 - length(frac(q) - 0.5));
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float2 p = i.uv.xy * 2 - 1;
                float r = length(p);
                half4 c = i.color;
                int shape = (int)round(i.uv.z + _Shape);
                float seed = (i.uv.z + _Shape - shape) * 97, age = i.uv.w;
                half a = 1;
                if (shape == 0) { a = saturate(1 - r); a *= a; }
                else if (shape == 1)
                {
                    // About the same thickness on the screen for a small mark and for a wave across the store.
                    float w = clamp(fwidth(r) * 16, 0.05, 0.34);
                    a = smoothstep(1 - w, 1 - w * 0.2, r) * smoothstep(1, 1 - w * 0.12, r);
                }
                else if (shape == 2)
                {
                    // A needle: a sharp head and a long tail.
                    float w = p.y > 0.4 ? (1 - p.y) / 0.6 : (1 + p.y) / 1.4;
                    float d = w * 0.95 - abs(p.x);
                    a = Edge(d);
                    c.rgb = lerp(Ink, c.rgb, Edge(d - fwidth(p.x) * 1.2));
                }
                else if (shape == 3)
                {
                    // A cartoon puff: a torn cut-out with an ink line and printed shade. It is eaten from the edges.
                    float n = Noise(p * 2.6 + 3.7 + seed) * 0.62 + Noise(p * 6.5 + seed) * 0.38;
                    float body = (1 - r) - n * 0.42 - age * age * 0.45 - 0.05;
                    a = Edge(body);
                    float shade = 0.34 - body + (0.1 - p.y * 0.34 - p.x * 0.16);
                    c.rgb *= lerp(1, 0.6, saturate(Edge(shade - 0.3) + Dots(p, 13, saturate(shade * 2.6))));
                    c.rgb = lerp(c.rgb * 0.16, c.rgb, Edge(body - fwidth(r) * 1.6));
                }
                else if (shape == 4) a = Edge(1 - sqrt(abs(p.x)) - sqrt(abs(p.y)));
                else if (shape == 5)
                {
                    // A zone that will be hit: a rim, slow stripes and a wave that fills it until the blow.
                    half rim = smoothstep(0.9, 0.95, r) * smoothstep(1, 0.985, r);
                    half stripes = step(0.55, frac((p.x + p.y) * 3.2 - _Time.y * 0.8)) * 0.16 + 0.1;
                    half wave = smoothstep(max(_Fill, i.uv.w) + 0.01, max(_Fill, i.uv.w) - 0.02, r) * 0.3;
                    a = saturate(rim + (stripes + wave) * step(r, 0.95));
                }
                else if (shape == 7)
                {
                    // A crescent of one swing. The arc looks along +y, the head goes to -x, then the tail catches up.
                    // The inner side is torn into teeth: a katana has few long ones, a saw has many.
                    float ang = atan2(p.x, p.y) / 1.3;
                    float head = max(-1, 0.55 - age * 3.4), end = min(1, 1.9 - age * 2.6);
                    float u = saturate((ang - head) / max(0.05, end - head));
                    float teeth = lerp(4, 15, saturate(seed / 77.6 + 0.5));
                    float tooth = frac(ang * teeth * 0.5 + 0.3 + floor(age * 5) * 0.37);
                    float w = 0.5 * min(u / 0.22, (1 - u) / 0.78);
                    w = min(w, 0.4) * (1 - age * 0.35) * (1 - tooth * lerp(0.62, 0.4, saturate(teeth / 15)));
                    float v = 0.97 - r, d = min(v, w - v);
                    a = Edge(d) * step(head, ang) * step(ang, end);
                    c.rgb = lerp(c.rgb, Core, Edge(w * 0.42 - v));
                    c.rgb = lerp(Ink, c.rgb, Inside(d, fwidth(r)));
                }
                else if (shape == 8)
                {
                    a = Edge(0.92 - abs(p.x));
                    c.rgb = lerp(c.rgb, Core, Edge(0.3 - abs(p.x)));
                    c.rgb = lerp(Ink, c.rgb, Edge(0.92 - abs(p.x) - fwidth(p.x) * 1.2));
                }
                else if (shape == 9)
                {
                    float hex = Noise(p * 6 + i.uv.w * 3);
                    a = step(r, 1) * (smoothstep(0.55, 1, r) * 0.7 + 0.1 + hex * 0.08) * smoothstep(1, 0.96, r);
                }
                else if (shape == 10)
                {
                    float n = Noise(float2(p.x * 2.2, p.y * 1.7 - i.uv.w * 7)) * 0.6 + Noise(float2(p.x * 5, p.y * 3 - i.uv.w * 11)) * 0.4;
                    float body = 1 - length(float2(p.x * (1.25 + 0.5 * p.y), p.y * 0.85 + 0.12));
                    float heat = body - n * 0.35 * (1 + p.y);
                    a = Edge(heat - 0.1);
                    c.rgb = lerp(c.rgb * half3(0.75, 0.3, 0.3), lerp(c.rgb, half3(1.5, 1.25, 0.6), Edge(heat - 0.42)), Edge(heat - 0.22));
                    c.rgb = lerp(Ink, c.rgb, Edge(heat - 0.1 - fwidth(heat) * 1.6));
                }
                else if (shape == 11)
                {
                    // A torn star, drawn anew in every frame: white, then colored, then only the tips are left.
                    float s = floor(seed + 40) + floor(age * 3.9) * 5.3, rays = 9 + floor(frac(seed * 0.37) * 5);
                    float edge = StarEdge(p, rays, s, 0.36);
                    float hole = StarEdge(p, rays, s + 1.9, 0.3) * saturate(age * 1.9 - 0.7) * 1.15;
                    float d = min(edge - r, hole > 0 ? r - hole : 9);
                    a = Edge(d);
                    c.rgb = lerp(c.rgb, c.rgb * 0.6, Dots(p, 10, saturate((r / edge - 0.5) * 1.3)) * step(age, 0.6));
                    c.rgb = lerp(c.rgb, Core, Edge(edge * (age < 0.2 ? 0.86 : 0.5) - r) * step(age, 0.6));
                    c.rgb = lerp(Ink, c.rgb, Inside(d, fwidth(r)));
                    // The colors of the print come apart, like on a broken screen.
                    if (age < 0.55)
                    {
                        float2 l = p + float2(0.075, 0.02), k = p - float2(0.075, 0.02);
                        float left = Edge(StarEdge(l, rays, s, 0.36) - length(l)), right = Edge(StarEdge(k, rays, s, 0.36) - length(k));
                        half3 ghost = left > right ? half3(0.05, 1.1, 1.4) : half3(1.5, 0.08, 0.6);
                        c.rgb = lerp(ghost, c.rgb, a);
                        a = max(a, max(left, right) * step(hole, r));
                    }
                }
                else if (shape == 12)
                {
                    // A wave with torn sides. It gets thin and falls into pieces.
                    float turn = (atan2(p.y, p.x) / 6.2832 + 0.5) * 30, id = floor(turn);
                    float tooth = abs(frac(turn) - 0.5) * 2 * lerp(0.4, 1, Hash(float2(id, seed)));
                    float w = min(lerp(0.3, 0.05, age), fwidth(r) * 26);
                    float v = 0.99 - r - tooth * w * 0.45;
                    float body = w * (1 - tooth * 0.6), d = min(v, body - v);
                    a = Edge(d) * step(age * 1.25 - 0.45, Hash(float2(floor(turn / 2), seed + 2)));
                    c.rgb = lerp(c.rgb, Core, Edge(body * 0.4 - v));
                    c.rgb = lerp(Ink, c.rgb, Edge(d - fwidth(r) * 1.5));
                }
                else if (shape == 13)
                {
                    a = Edge(0.94 - r);
                    c.rgb = lerp(c.rgb, c.rgb * 1.7 + 0.08, Edge(0.3 - length(p - float2(-0.28, 0.3))));
                    c.rgb = lerp(Ink, c.rgb, Edge(0.7 - r));
                }
                else if (shape == 14)
                {
                    // Starts at the blow and leaves it: the near end is cut away frame by frame.
                    float from = lerp(-1, 0.75, age), y = p.y - from;
                    // A needle with a wide shoulder close to the blow.
                    float len = 1 - from, k = saturate(y / len);
                    float d = (k < 0.16 ? k / 0.16 : pow(saturate((1 - k) / 0.84), 1.35)) * 0.96 - abs(p.x);
                    a = Edge(d) * step(0, y);
                    c.rgb = lerp(c.rgb, Core, step(age, 0.2));
                    c.rgb = lerp(Ink, c.rgb, Edge(d - fwidth(p.x) * 1.4));
                }
                else if (shape == 15)
                {
                    // Dots on a grid, round as in print or square as on a screen. The far ones are smaller.
                    float2 q = float2(p.x + p.y, p.y - p.x) * 4.5, f = abs(frac(q) - 0.5), o = floor(q) + 0.5;
                    float share = saturate(1.05 - length(o) / 6.4) * (1 - age * 0.9) * lerp(0.75, 1.1, Hash(o + floor(age * 4) + seed));
                    a = Edge(share * 0.6 - (seed < 0 ? max(f.x, f.y) : length(f)));
                }
                else if (shape == 16)
                {
                    float d = 0.94 - max(abs(p.x), abs(p.y));
                    a = Edge(d);
                    c.rgb = lerp(c.rgb, Core, step(age, 0.25));
                    c.rgb = lerp(Ink, c.rgb, Edge(d - fwidth(p.x) * 1.5));
                }
                return half4(c.rgb, c.a * a);
            }
            ENDHLSL
        }
    }
}
