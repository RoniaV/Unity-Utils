// Draws an object only where it is hidden behind other geometry (ZTest Greater), after the opaque and transparent objects.
// Useful to show a silhouette of a character or object behind walls.
// It uses the fixed function pipeline, so it works in the Built-in Render Pipeline only.
// Note: _Color is declared but this pass does not use it.
Shader "Custom/OccludedMask"
{
    Properties
    {
        _Color ("Color", Color) = (1, 1, 1, 1)
        _MainTex ("Base (RGB) Gloss (A)", 2D) = "white" {}
    }

    SubShader
    {
        Tags { "Queue" = "Transparent+1" }

        Pass
        {
            ZWrite On
            ZTest Greater
            Lighting On
            SetTexture [_MainTex] {}
        }
    }

    Fallback "Specular", 1
}
