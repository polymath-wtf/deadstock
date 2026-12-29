// Adds many pictures of one film frame together: motion blur, focus and smooth edges at once.
Shader "Hidden/TD/CineFilm"
{
    Properties { _MainTex ("Picture", 2D) = "black" {} }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        CGINCLUDE
        #include "UnityCG.cginc"
        sampler2D _MainTex;
        float _Weight;
        float4 frag(v2f_img i) : SV_Target { return float4(max(0, tex2D(_MainTex, i.uv).rgb) * _Weight, 1); }
        ENDCG
        Pass { Blend One One CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            ENDCG }
        Pass { Blend Off CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            ENDCG }
    }
}
