Shader "Custom/URP_StarFresnel"
{
    Properties
    {
        _BaseColor ("Core Color", Color) = (0.85, 0.92, 1.0, 1)
        [HDR] _EmissionColor ("Fresnel Rim Emission", Color) = (1.5, 2.2, 3.0, 1)
        _FresnelPower ("Fresnel Power", Range(0.5, 8.0)) = 2.5
        _PulseSpeed ("Shimmer Speed", Range(0.0, 10.0)) = 2.5
        _BaseAlpha ("Core Transparency", Range(0.1, 1.0)) = 0.45
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off

        Pass
        {
            Name "StarFresnelPass"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 positionWS  : TEXCOORD0;
                float3 normalWS    : TEXCOORD1;
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _EmissionColor;
                float _FresnelPower;
                float _PulseSpeed;
                float _BaseAlpha;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs posInputs = GetVertexPositionInputs(IN.positionOS.xyz);
                OUT.positionHCS = posInputs.positionCS;
                OUT.positionWS = posInputs.positionWS;
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float3 N = normalize(IN.normalWS);
                float3 V = normalize(GetWorldSpaceNormalizeViewDir(IN.positionWS));

                float fresnel = pow(1.0 - saturate(dot(N, V)), _FresnelPower);
                float shimmer = 0.8 + 0.2 * sin(_Time.y * _PulseSpeed + IN.positionWS.y * 4.0);

                float3 finalColor = _BaseColor.rgb * 0.4 + _EmissionColor.rgb * fresnel * shimmer;
                float finalAlpha = saturate(_BaseAlpha + fresnel * 0.55);

                return half4(finalColor, finalAlpha);
            }
            ENDHLSL
        }
    }
}