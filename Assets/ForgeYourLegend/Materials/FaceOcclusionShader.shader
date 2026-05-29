Shader "Custom/FaceOcclusion"
{
    SubShader
    {
        Tags { "Queue"="Geometry-10" "RenderType"="Opaque" }
        Pass
        {
            ZWrite On
            ColorMask 0
        }
    }
}