// Handmade low-poly look. No textures: the mesh carries everything.
// COLOR.rgb is the paint, COLOR.a is glow. TEXCOORD0 is (gloss, metal, pulse, sway).
Shader "TD/World"
{
    Properties
    {
        _Tint ("Tint", Color) = (1,1,1,1)
        _Flash ("Flash, alpha is the amount", Color) = (1,1,1,0)
        _Glow ("Glow", Range(0, 8)) = 2.6
        _Rim ("Rim", Range(0, 1)) = 0.18
        _Dissolve ("Dissolve", Range(0, 1)) = 0
        _Figure ("Figure, gets the extra light of the style", Range(0, 1)) = 0
        _Behind ("Color of a figure behind a wall", Color) = (1,1,1,0.5)
        [IntRange] _Mask ("Stencil of figures", Range(0, 255)) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            half4 _Tint;
            half4 _Flash;
            half _Glow;
            half _Rim;
            half _Dissolve;
            half _Figure;
            half4 _Behind;
            half _Mask;
        CBUFFER_END
        half4 _FigureLight;
        // The drawn frame of a great blow: x, z, radius and the number of the frame, 0 is none.
        float4 _Impact;
        half4 _ImpactColor;

        struct Attributes
        {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
            half4 color : COLOR;
            float4 look : TEXCOORD0;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };

        // Leaves and flags move in the wind. The sway is painted per vertex.
        float3 WorldPos(Attributes v)
        {
            float3 p = TransformObjectToWorld(v.positionOS.xyz);
            float phase = p.x * 0.7 + p.z * 0.9;
            p.xz += v.look.w * float2(sin(_Time.y * 1.7 + phase), cos(_Time.y * 1.3 + phase * 1.3)) * 0.09;
            return p;
        }

        float Hash(float3 p)
        {
            p = frac(p * 0.3183099 + 0.1);
            p *= 17;
            return frac(p.x * p.y * p.z * (p.x + p.y + p.z));
        }

        // The store around a blow turns into two flat colors for a moment, the second frame swaps them.
        half3 Impact(half3 c, float3 p, float2 screen)
        {
            if (_Impact.w < 0.5) return c;
            float2 v = p.xz - _Impact.xy;
            float r = length(v) / _Impact.z, seg = (atan2(v.y, v.x) / 6.2832 + 0.5) * 34, id = floor(seg), f = abs(frac(seg) - 0.5) * 2;
            float edge = lerp(lerp(0.75, 1, Hash(float3(id, 1.3, _Impact.w))), 0.62, f);
            // The rim is printed with dots.
            float2 cell = frac(float2(screen.x + screen.y, screen.y - screen.x) / 13) - 0.5;
            if (length(cell) > (edge - r) * 5) return c;
            float from = lerp(0.3, 0.62, Hash(float3(id, 7.1, _Impact.w)));
            half ray = step(f, saturate((r - from) * 1.6));
            const half3 ink = half3(0.012, 0.01, 0.03), bright = half3(1.25, 1.2, 1.1);
            bool first = _Impact.w < 1.5;
            half3 ground = first ? lerp(ink, _ImpactColor.rgb, ray) : lerp(_ImpactColor.rgb, bright, ray);
            return _Figure > 0.5 ? (first ? bright : ink) : ground;
        }

        void Dissolve(float3 positionOS)
        {
            if (_Dissolve > 0) clip(Hash(floor(positionOS * 14)) - _Dissolve);
        }
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Stencil { Ref [_Mask] Pass Replace }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half3 normalWS : TEXCOORD1;
                half4 color : COLOR;
                half4 look : TEXCOORD2;
                float4 posOSFog : TEXCOORD3;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            Varyings Vert(Attributes v)
            {
                Varyings o = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v, o);
                o.positionWS = WorldPos(v);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                o.color = v.color;
                o.look = v.look;
                float3 origin = TransformObjectToWorld(float3(0, 0, 0));
                // Tubes blink: a slow breath plus rare dropouts, different for every prop.
                half seed = frac(origin.x * 0.37 + origin.z * 0.73);
                half breath = 0.85 + 0.15 * sin(_Time.y * 2.5 + seed * 30);
                half drop = step(0.965, frac(sin(floor(_Time.y * 11 + seed * 100) * 12.9898) * 43758.5453));
                o.look.z = lerp(1, breath * (1 - 0.8 * drop), v.look.z);
                o.posOSFog = float4(v.positionOS.xyz, ComputeFogFactor(o.positionCS.z));
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                Dissolve(i.posOSFog.xyz);
                half3 paint = i.color.rgb * _Tint.rgb;

                InputData d = (InputData)0;
                d.positionWS = i.positionWS;
                d.positionCS = i.positionCS;
                d.normalWS = normalize(i.normalWS);
                d.viewDirectionWS = GetWorldSpaceNormalizeViewDir(i.positionWS);
                d.shadowCoord = TransformWorldToShadowCoord(i.positionWS);
                d.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionCS);
                d.shadowMask = half4(1, 1, 1, 1);
                // A cool sky from above, a bounce of the floor from below: flat ambient would kill the shape.
                half up = d.normalWS.y * 0.5 + 0.5;
                d.bakedGI = SampleSH(d.normalWS) * lerp(0.62, 1.18, up);

                SurfaceData s = (SurfaceData)0;
                s.albedo = paint;
                s.metallic = i.look.y;
                s.smoothness = i.look.x;
                s.occlusion = 1;
                s.alpha = 1;
                half rim = pow(1 - saturate(dot(d.normalWS, d.viewDirectionWS)), 3) * _Rim * up;
                s.emission = paint * (i.color.a * _Glow * i.look.z) + rim * (paint * 0.5 + 0.35) * SampleSH(half3(0, 1, 0));
                // Characters have to be read at a glance in any style.
                s.emission += (paint * (0.4 + 0.6 * up) + rim * 1.5) * _FigureLight.rgb * _Figure;

                half4 c = UniversalFragmentPBR(d, s);
                c.rgb = lerp(c.rgb, _Flash.rgb, _Flash.a);
                c.rgb = MixFog(c.rgb, i.posOSFog.w);
                c.rgb = Impact(c.rgb, i.positionWS, i.positionCS.xy);
                return half4(c.rgb, 1);
            }
            ENDHLSL
        }

        // A figure behind a wall or a shelf is a flat shape. Only the figure material has this pass on.
        Pass
        {
            Name "Behind"
            Tags { "LightMode" = "SRPDefaultUnlit" }
            ZTest Greater
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            Stencil { Ref [_Mask] Comp NotEqual Pass Replace }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionOS : TEXCOORD0; };
            Varyings Vert(Attributes v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                o.positionCS = TransformWorldToHClip(WorldPos(v));
                o.positionOS = v.positionOS.xyz;
                return o;
            }
            half4 Frag(Varyings i) : SV_Target { Dissolve(i.positionOS); return _Behind; }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ColorMask 0
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            float3 _LightPosition;
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionOS : TEXCOORD0; };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                float3 p = WorldPos(v), n = TransformObjectToWorldNormal(v.normalOS);
                #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                float3 dir = normalize(_LightPosition - p);
                #else
                float3 dir = _LightDirection;
                #endif
                o.positionCS = ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(p, n, dir)));
                o.positionOS = v.positionOS.xyz;
                return o;
            }
            half4 Frag(Varyings i) : SV_Target { Dissolve(i.positionOS); return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionOS : TEXCOORD0; };
            Varyings Vert(Attributes v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                o.positionCS = TransformWorldToHClip(WorldPos(v));
                o.positionOS = v.positionOS.xyz;
                return o;
            }
            half4 Frag(Varyings i) : SV_Target { Dissolve(i.positionOS); return i.positionCS.z; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            struct Varyings { float4 positionCS : SV_POSITION; half3 normalWS : TEXCOORD0; float3 positionOS : TEXCOORD1; };
            Varyings Vert(Attributes v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                o.positionCS = TransformWorldToHClip(WorldPos(v));
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                o.positionOS = v.positionOS.xyz;
                return o;
            }
            half4 Frag(Varyings i) : SV_Target { Dissolve(i.positionOS); return half4(NormalizeNormalPerPixel(i.normalWS), 0); }
            ENDHLSL
        }
    }
}
