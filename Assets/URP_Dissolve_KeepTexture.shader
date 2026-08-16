Shader "Custom/URP_Dissolve_Directional_X"
{
    Properties
    {
        [MainTexture] _BaseMap("Base Texture", 2D) = "white" {}
        [MainColor] _BaseColor("Base Color Tint", Color) = (1,1,1,1)
        
        [Space(15)]
        [Header(Directional Dissolve Settings)]
        _NoiseMap("Noise Texture (Perturbation)", 2D) = "white" {}
        _NoiseStrength("Noise Edge Irregularity", Range(0.0, 1.0)) = 0.2
        
        [Space(10)]
        _DissolveProgress("Dissolve Progress (Right to Left)", Range(0.0, 1.0)) = 0.0
        _ObjectWidth("Object Width (Approx Size X)", Float) = 2.0
        
        [Space(15)]
        [Header(Glow Edge Settings)]
        [HDR] _EdgeColor("Edge Glow Color", Color) = (1, 0.5, 0, 1)
        _EdgeWidth("Edge Width", Range(0.0, 0.5)) = 0.1
    }
    SubShader
    {
        Tags { "RenderType"="TransparentCutout" "Queue"="AlphaTest" "RenderPipeline"="UniversalPipeline" }
        LOD 300

        // ==========================================
        // PASS 1: HIỂN THỊ VÀ NHẬN ÁNH SÁNG
        // ==========================================
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            
            // Biên dịch các tính năng đổ bóng của Unity URP
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL; 
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 positionOS : TEXCOORD1; 
                float3 positionWS : TEXCOORD2;
                float3 normalWS : TEXCOORD3;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            TEXTURE2D(_NoiseMap);
            SAMPLER(sampler_NoiseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _BaseColor;
                half4 _EdgeColor;
                float _NoiseStrength;
                float _DissolveProgress;
                float _ObjectWidth;
                float _EdgeWidth;
            CBUFFER_END

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.positionOS = v.positionOS.xyz; 
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.positionHCS = TransformWorldToHClip(o.positionWS);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                o.uv = TRANSFORM_TEX(v.uv, _BaseMap);
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                float noise = SAMPLE_TEXTURE2D(_NoiseMap, sampler_NoiseMap, i.uv).r;
                float halfWidth = max(_ObjectWidth * 0.5, 0.001);
                float normalizedX = (i.positionOS.x + halfWidth) / _ObjectWidth;
                float dissolveGradient = (1.0 - normalizedX) + (noise - 0.5) * _NoiseStrength;
                
                float clipValue = _DissolveProgress - dissolveGradient;
                clip(-clipValue);

                // Lấy màu gốc
                half4 texColor = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv) * _BaseColor;

                // Tính toán ánh sáng
                float4 shadowCoord = TransformWorldToShadowCoord(i.positionWS);
                Light mainLight = GetMainLight(shadowCoord);
                
                half NdotL = saturate(dot(normalize(i.normalWS), mainLight.direction));
                half3 diffuseLight = mainLight.color * NdotL * mainLight.shadowAttenuation;
                half3 ambientLight = SampleSH(i.normalWS);
                
                // Trộn ánh sáng vào vật thể
                half3 finalColor = texColor.rgb * (diffuseLight + ambientLight);

                if (-clipValue < _EdgeWidth)
                {
                    finalColor += _EdgeColor.rgb;
                }

                return half4(finalColor, texColor.a);
            }
            ENDHLSL
        }

        // ==========================================
        // PASS 2: IN BÓNG XUỐNG SÀN NHÀ
        // ==========================================
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 positionOS : TEXCOORD1;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            TEXTURE2D(_NoiseMap);
            SAMPLER(sampler_NoiseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                float _NoiseStrength;
                float _DissolveProgress;
                float _ObjectWidth;
            CBUFFER_END

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.positionHCS = TransformObjectToHClip(v.positionOS.xyz);
                o.uv = TRANSFORM_TEX(v.uv, _BaseMap);
                o.positionOS = v.positionOS.xyz;
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                float noise = SAMPLE_TEXTURE2D(_NoiseMap, sampler_NoiseMap, i.uv).r;
                float halfWidth = max(_ObjectWidth * 0.5, 0.001);
                float normalizedX = (i.positionOS.x + halfWidth) / _ObjectWidth;
                float dissolveGradient = (1.0 - normalizedX) + (noise - 0.5) * _NoiseStrength;
                
                float clipValue = _DissolveProgress - dissolveGradient;
                clip(-clipValue);

                return 0;
            }
            ENDHLSL
        }
    }
}