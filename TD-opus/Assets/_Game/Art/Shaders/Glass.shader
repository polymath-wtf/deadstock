// Glass, holograms, clouds. COLOR.a is the opacity, TEXCOORD0 is (gloss, glow, pulse, scan lines).
Shader "TD/Glass"
{
    Properties
    {
        _Tint ("Tint", Color) = (1,1,1,1)
        _Rim ("Rim", Range(0, 2)) = 0.7
        [Enum(UnityEngine.Rendering.BlendMode)] _Dst ("Destination blend", Float) = 10
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 2
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" }
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha [_Dst]
            ZWrite Off
            Cull [_Cull]
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _Tint;
                half _Rim;
                half _Dst;
                half _Cull;
            CBUFFER_END
            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; half4 color : COLOR; float4 look : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; half3 normalWS : TEXCOORD1; half4 color : COLOR; half4 look : TEXCOORD2; half fog : TEXCOORD3; };
            Varyings Vert(Attributes v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                o.color = v.color * _Tint;
                o.look = v.look;
                o.fog = ComputeFogFactor(o.positionCS.z);
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                half3 n = normalize(i.normalWS), view = GetWorldSpaceNormalizeViewDir(i.positionWS);
                half rim = pow(1 - saturate(abs(dot(n, view))), 2.5) * _Rim;
                half3 light = lerp(SampleSH(n) + _MainLightColor.rgb * (0.35 + 0.65 * saturate(dot(n, _MainLightPosition.xyz))), 1 + i.look.y * 2.4, saturate(i.look.y));
                half scan = lerp(1, 0.65 + 0.35 * step(0.5, frac(i.positionWS.y * 14 - _Time.y * 1.4)), i.look.w);
                half blink = lerp(1, 0.8 + 0.2 * sin(_Time.y * 7 + i.positionWS.x), i.look.z);
                half3 c = i.color.rgb * light * scan * blink + rim * i.color.rgb;
                return half4(MixFog(c, i.fog), saturate(i.color.a * scan + rim * i.color.a));
            }
            ENDHLSL
        }
    }
}
