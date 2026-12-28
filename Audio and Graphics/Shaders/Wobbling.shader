// Makes a texture wobble like a hand-drawn animation: the UVs are distorted using a flow map, and the distortion
// changes in 4 steps per cycle (stop motion look). Unlit and transparent.
// For the Built-in Render Pipeline.
//
// Properties: _MainTex is the texture to show, _FlowMap is a grayscale texture (red channel) that drives the distortion,
// _Strength is how much the UVs are displaced, _Speed is how fast the steps change and _Color tints the texture.
Shader "Custom/Wobbling"
{
    Properties
    {
        _MainTex ("Main Texture", 2D) = "white" {}
        [NoScaleOffset] _FlowMap ("FlowMap", 2D) = "white" {}
        _Strength ("Strength", Float) = 0.05
        _Speed ("Speed", Float) = 4
        _Color ("Color", Color) = (1, 1, 1, 1)
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "BuiltInMaterialType" = "Unlit"
        }

        Cull Off
        ZTest LEqual
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha

        Pass
        {
            Name "FORWARD"
            Tags { "LightMode" = "ForwardBase" }
            ColorMask RGB

            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            sampler2D _FlowMap;
            float _Strength;
            float _Speed;
            float4 _Color;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_OUTPUT(v2f, o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            float3 FlowNormal(float2 uv)
            {
                // Builds a direction from the slope of the flow map: the red channel is read as a height
                // (it is not a normal map) by comparing it with the pixels next to it
                const float sampleDistance = 0.0125;
                float height = tex2D(_FlowMap, uv).r;
                float heightU = tex2D(_FlowMap, uv + float2(sampleDistance, 0)).r;
                float heightV = tex2D(_FlowMap, uv + float2(0, sampleDistance)).r;

                return normalize(float3((height - heightU) * 8.0,
                                        (height - heightV) * 8.0, 1.0));
            }

            half4 frag(v2f i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);

                // The flow map is moved in steps of 0.25 that repeat every 4 steps, which gives the stop motion look
                float frameOffset = floor(fmod(_Time.y * _Speed, 4.0)) / 4.0;
                float2 flowUV = i.uv + float2(frameOffset, frameOffset);
                float3 flowNormal = FlowNormal(flowUV);

                // The tiling and offset of the main texture are applied after the distortion
                float2 distortedUV = i.uv + flowNormal.xy * _Strength;
                float2 mainUV = distortedUV * _MainTex_ST.xy + _MainTex_ST.zw;

                // The alpha of the color also multiplies the alpha of the texture
                return tex2D(_MainTex, mainUV) * _Color;
            }
            ENDCG
        }

        // The object casts a solid shadow (its transparency is not taken into account)
        Pass
        {
            Name "SHADOWCASTER"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On
            ColorMask 0

            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vertShadow
            #pragma fragment fragShadow
            #pragma multi_compile_shadowcaster
            #pragma multi_compile_instancing

            #include "UnityCG.cginc"

            struct v2fShadow
            {
                V2F_SHADOW_CASTER;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            v2fShadow vertShadow(appdata_base v)
            {
                v2fShadow o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_OUTPUT(v2fShadow, o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                TRANSFER_SHADOW_CASTER_NORMALOFFSET(o)
                return o;
            }

            float4 fragShadow(v2fShadow i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                SHADOW_CASTER_FRAGMENT(i)
            }
            ENDCG
        }
    }

    Fallback Off
}
