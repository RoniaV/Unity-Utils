Shader "Tool Templates/Tint"
{
    Properties
    {
        _Tint ("Tint", Color) = (0, 0.75, 1, 1)
        [TemplateStrength] _Strength ("Strength", Float) = 1
    }
    SubShader
    {
        Pass
        {
            CGPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "UnityCG.cginc"

            float4 _Tint;
            float _Strength;

            float4 Vertex(float4 vertex : POSITION) : SV_POSITION
            {
                return UnityObjectToClipPos(vertex);
            }

            float4 Fragment() : SV_Target
            {
                return lerp(float4(1, 1, 1, 1), _Tint, _Strength);
            }
            ENDCG
        }
    }
    CustomEditor "ToolTemplates.Specialized.TintInspector"
}
