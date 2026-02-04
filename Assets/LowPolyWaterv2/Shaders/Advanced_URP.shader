Shader "URP/LowPolyWater/Advanced" {

Properties {
    // Lighting
    _Shadow("Shadow Bias", Range(0,1)) = 0.7
    _Color ("Color", Color) = (0,0.5,0.7,1)
    _Opacity ("Opacity", Range(0,1)) = 0.7
    _Specular ("Specular", Range(1,300)) = 70
    _SpecColor("Sun Color", Color) = (0.703,0.676,0.438,1)
    _Diffuse("Diffuse", Range(0,1)) = 0.5
    [Toggle] _PointLights("Enable Point Lights", Float) = 0
    [KeywordEnum(Flat, VertexLit, PixelLit)] _Shading("Shading", Float) = 0

    // Reflection
    [NoScaleOffset] _FresnelTex ("Fresnel (A) ", 2D) = "white" {}
    _FresPower ("Fresnel Exponent", Range(0,2)) = 1.5
    _FresColor ("Fresnel Color", Color) = (0.305,0.371,0.395,1)
    _Reflection ("Reflection", Range(0,2)) = 1.2
    _Refraction ("Refractive Distortion", Float) = 2
    _NormalOffset ("Normal Offset", Range(0,5)) = 1
    [Toggle] _Distort("Enable Distortion", Float) = 0
    _Distortion ("Reflective Distortion", Float) = 1
    [NoScaleOffset] _BumpTex("Distortion Map", 2D) = "bump" {}
    _BumpScale ("Distortion Scale", Float) = 35
    _BumpSpeed ("Distortion Speed", Float) = 0.2

    // Waves
    [KeywordEnum(Off, LowQuality, HighQuality)] _Waves("Enable Waves", Float) = 2
    _Length("Wave Length", Float) = 4
    _Stretch("Wave Stretch", Float) = 10
    _Speed("Wave Speed", Float) = 0.5
    _Height ("Wave Height", Float) = 0.5
    _Steepness ("Wave Steepness", Range(0,1)) = 0.2
    _Direction ("Wave Direction", Range(0,360)) = 180.0

    // Ripples
    _RSpeed("Ripple Speed", Float) = 1
    _RHeight ("Ripple Height", Float) = 0.25

    // Shore
    [Toggle] _EdgeBlend("Enable Foam", Float) = 0
    _ShoreColor("Foam Color", Color) = (1,1,1,1)
    _ShoreIntensity("Foam Intensity", Range(-1,1)) = 1
    _ShoreDistance("Foam Distance", Float) = 0.5
    [Toggle] _HQFoam("Enable HQ Foam", Float) = 0
    _FoamScale("Foam Scale", Float) = 20
    _FoamSpeed("Foam Speed", Float) = 0.3
    _FoamSpread("Foam Spread", Float) = 1
    [Toggle] _LightAbs("Enable Light Absorption", Float) = 0
    _Absorption ("Depth Transparency",Float) = 5
    _DeepColor ("Deep Water Color",Color) = (0,0.1,0.2,1)

    // Other
    _Scale("Global Scale", Float) = 1
    [NoScaleOffset] _NoiseTex("Noise Texture (A)", 2D) = "white" {}
    [Toggle] _Cull ("Show Surface Underwater", Float) = 0
    [Toggle] _ZWrite("Write to Depth Buffer", Float) = 0

    // Hidden
    [HideInInspector] _TransformScale_ ("_TransformScale_", Float) = 1
    [HideInInspector] _Scale_ ("_Scale_", Float) = 1
    [HideInInspector] _BumpScale_ ("_BumpScale_", Float) = 1
    [HideInInspector] _Cull_ ("_Cull_", Float) = 2
    [HideInInspector] _Direction_ ("_Direction_", Vector) = (0,0,0,0)
    [HideInInspector] _RHeight_ ("_RHeight_", Float) = 0.2
    [HideInInspector] _RSpeed_ ("_RSpeed_", Float) = 0.2
    [HideInInspector] _TexSize_("_TexSize_", Float) = 64
    [HideInInspector] _Speed_("_Speed_", Float) = 0
    [HideInInspector] _Height_("_Height_", Float) = 0
    [HideInInspector] _ReflectionTex("_ReflectionTex", 2D) = "" {}
    [HideInInspector] _RefractionTex("_RefractionTex", 2D) = "" {}
    [HideInInspector] _Time_("_Time_", float) = 0
    [HideInInspector] _EnableShadows("_EnableShadows", float) = 0
    [HideInInspector] _Sun("_Sun", Vector) = (0,0,0,0)
    [HideInInspector] _SunColor("_SunColor", Color) = (1,1,1,1)
}

SubShader {
    Tags { 
        "RenderType"="Transparent" 
        "Queue"="Transparent" 
        "RenderPipeline"="UniversalPipeline"
        "IgnoreProjector"="True"
    }
    LOD 200
    ZWrite [_ZWrite]
    Cull [_Cull_]
    
    Pass {
        Name "ForwardLit"
        Tags { "LightMode" = "UniversalForward" }
        Blend SrcAlpha OneMinusSrcAlpha

        HLSLPROGRAM
        #pragma target 3.5
        #pragma vertex vert
        #pragma fragment frag

        // URP keywords
        #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
        #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
        #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
        #pragma multi_compile_fragment _ _SHADOWS_SOFT
        #pragma multi_compile_fog

        // Shader features
        #pragma shader_feature_local _ _SHADING_VERTEXLIT _SHADING_PIXELLIT
        #pragma shader_feature_local _ _EDGEBLEND_ON
        #pragma shader_feature_local _ _HQFOAM_ON
        #pragma shader_feature_local _ _LIGHTABS_ON
        #pragma shader_feature_local _WAVES_OFF _WAVES_LOWQUALITY _WAVES_HIGHQUALITY
        #pragma shader_feature_local _ _DISTORT_ON
        #pragma shader_feature_local _ _POINTLIGHTS_ON

        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"

        CBUFFER_START(UnityPerMaterial)
            // Lighting
            float _Shadow;
            float4 _Color;
            float _Opacity;
            float _Specular;
            float4 _SpecColor;
            float _Diffuse;
            
            // Reflection
            float _FresPower;
            float4 _FresColor;
            float _Reflection;
            float _Refraction;
            float _NormalOffset;
            float _Distortion;
            float _BumpScale;
            float _BumpSpeed;
            
            // Waves
            float _Length;
            float _Stretch;
            float _Speed;
            float _Height;
            float _Steepness;
            float _Direction;
            
            // Ripples
            float _RSpeed;
            float _RHeight;
            
            // Shore
            float4 _ShoreColor;
            float _ShoreIntensity;
            float _ShoreDistance;
            float _FoamScale;
            float _FoamSpeed;
            float _FoamSpread;
            float _Absorption;
            float4 _DeepColor;
            
            // Other
            float _Scale;
            
            // Hidden
            float _TransformScale_;
            float _Scale_;
            float _BumpScale_;
            float4 _Direction_;
            float _RHeight_;
            float _RSpeed_;
            float _TexSize_;
            float _Speed_;
            float _Height_;
            float _Time_;
            float _EnableShadows;
            float4 _Sun;
            float4 _SunColor;
        CBUFFER_END

        TEXTURE2D(_FresnelTex);
        SAMPLER(sampler_FresnelTex);
        TEXTURE2D(_BumpTex);
        SAMPLER(sampler_BumpTex);
        TEXTURE2D(_NoiseTex);
        SAMPLER(sampler_NoiseTex);
        TEXTURE2D(_ReflectionTex);
        SAMPLER(sampler_ReflectionTex);
        TEXTURE2D(_RefractionTex);
        SAMPLER(sampler_RefractionTex);

        struct Attributes {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
            float4 tangentOS : TANGENT;
            float2 uv : TEXCOORD0;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };

        struct Varyings {
            float4 positionCS : SV_POSITION;
            float3 positionWS : TEXCOORD0;
            float3 normalWS : TEXCOORD1;
            float4 screenPos : TEXCOORD2;
            float2 uv : TEXCOORD3;
            float3 viewDirWS : TEXCOORD4;
            float fogFactor : TEXCOORD5;
            #if defined(_ADDITIONAL_LIGHTS) || defined(_ADDITIONAL_LIGHTS_VERTEX)
            float3 vertexLighting : TEXCOORD6;
            #endif
            UNITY_VERTEX_INPUT_INSTANCE_ID
            UNITY_VERTEX_OUTPUT_STEREO
        };

        // Wave functions
        float3 GerstnerWave(float3 position, float wavelength, float steepness, float2 direction, float speed, float time) {
            float k = 2.0 * PI / wavelength;
            float c = sqrt(9.8 / k);
            float2 d = normalize(direction);
            float f = k * (dot(d, position.xz) - c * time * speed);
            float a = steepness / k;
            
            float3 offset;
            offset.x = d.x * a * cos(f);
            offset.y = a * sin(f);
            offset.z = d.y * a * cos(f);
            
            return offset;
        }

        float3 CalculateWaves(float3 position, float time) {
            float3 wave = float3(0, 0, 0);
            
            #if !defined(_WAVES_OFF)
                float waveLength = _Length * _Scale_;
                float waveSteepness = _Steepness;
                float waveSpeed = _Speed_;
                float2 dir = _Direction_.xy;
                
                // Primary wave
                wave += GerstnerWave(position, waveLength, waveSteepness, dir, waveSpeed, time);
                
                #if defined(_WAVES_HIGHQUALITY)
                    // Additional waves for high quality
                    wave += GerstnerWave(position, waveLength * 0.7, waveSteepness * 0.7, float2(dir.y, -dir.x), waveSpeed * 1.2, time) * 0.5;
                    wave += GerstnerWave(position, waveLength * 1.3, waveSteepness * 0.5, float2(-dir.x, dir.y), waveSpeed * 0.8, time) * 0.3;
                #endif
                
                wave.y *= _Height_;
            #endif
            
            return wave;
        }

        Varyings vert(Attributes input) {
            Varyings output = (Varyings)0;
            
            UNITY_SETUP_INSTANCE_ID(input);
            UNITY_TRANSFER_INSTANCE_ID(input, output);
            UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

            float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
            
            // Apply waves
            float time = _Time.y + _Time_;
            float3 waveOffset = CalculateWaves(positionWS, time);
            positionWS += waveOffset;
            
            output.positionWS = positionWS;
            output.positionCS = TransformWorldToHClip(positionWS);
            output.normalWS = TransformObjectToWorldNormal(input.normalOS);
            output.screenPos = ComputeScreenPos(output.positionCS);
            output.uv = input.uv;
            output.viewDirWS = GetWorldSpaceViewDir(positionWS);
            output.fogFactor = ComputeFogFactor(output.positionCS.z);
            
            #if defined(_ADDITIONAL_LIGHTS_VERTEX)
                output.vertexLighting = VertexLighting(positionWS, output.normalWS);
            #endif
            
            return output;
        }

        half4 frag(Varyings input) : SV_Target {
            UNITY_SETUP_INSTANCE_ID(input);
            UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

            // Screen UV
            float2 screenUV = input.screenPos.xy / input.screenPos.w;
            
            // Depth
            float sceneDepth = LinearEyeDepth(SampleSceneDepth(screenUV), _ZBufferParams);
            float surfaceDepth = input.screenPos.w;
            float depthDifference = sceneDepth - surfaceDepth;
            
            // Base color
            half4 color = _Color;
            
            // Foam
            #if defined(_EDGEBLEND_ON)
                float foam = saturate(depthDifference / _ShoreDistance);
                foam = pow(foam, _FoamSpread);
                
                #if defined(_HQFOAM_ON)
                    float2 foamUV = input.positionWS.xz * _FoamScale;
                    float foamNoise = SAMPLE_TEXTURE2D(_NoiseTex, sampler_NoiseTex, foamUV + _Time.y * _FoamSpeed).a;
                    foam *= foamNoise;
                #endif
                
                foam = saturate(foam + _ShoreIntensity);
                color = lerp(_ShoreColor, color, foam);
            #endif
            
            // Light absorption
            #if defined(_LIGHTABS_ON)
                float waterDepth = saturate(depthDifference / _Absorption);
                color = lerp(color, _DeepColor, waterDepth);
            #endif
            
            // Fresnel
            float3 viewDirWS = normalize(input.viewDirWS);
            float3 normalWS = normalize(input.normalWS);
            float fresnel = pow(1.0 - saturate(dot(viewDirWS, normalWS)), _FresPower);
            float fresnelMask = SAMPLE_TEXTURE2D(_FresnelTex, sampler_FresnelTex, float2(fresnel, 0.5)).a;
            color.rgb = lerp(color.rgb, _FresColor.rgb, fresnelMask * _Reflection);
            
            // Lighting
            Light mainLight = GetMainLight();
            float3 lighting = mainLight.color * _Diffuse;
            
            #if defined(_SHADING_PIXELLIT) || defined(_SHADING_VERTEXLIT)
                float NdotL = saturate(dot(normalWS, mainLight.direction));
                lighting *= lerp(_Shadow, 1.0, NdotL);
                
                // Specular
                float3 halfDir = normalize(mainLight.direction + viewDirWS);
                float spec = pow(saturate(dot(normalWS, halfDir)), _Specular);
                lighting += _SpecColor.rgb * spec;
            #endif
            
            #if defined(_POINTLIGHTS_ON) && defined(_ADDITIONAL_LIGHTS)
                uint pixelLightCount = GetAdditionalLightsCount();
                for (uint lightIndex = 0; lightIndex < pixelLightCount; ++lightIndex) {
                    Light light = GetAdditionalLight(lightIndex, input.positionWS);
                    lighting += light.color * light.distanceAttenuation * saturate(dot(normalWS, light.direction));
                }
            #endif
            
            color.rgb *= lighting;
            
            // Opacity
            color.a *= _Opacity;
            
            // Fog
            color.rgb = MixFog(color.rgb, input.fogFactor);
            
            return color;
        }
        ENDHLSL
    }

    Pass {
        Name "ShadowCaster"
        Tags { "LightMode" = "ShadowCaster" }

        ZWrite On
        ZTest LEqual
        ColorMask 0
        Cull[_Cull_]

        HLSLPROGRAM
        #pragma target 3.5
        #pragma vertex ShadowPassVertex
        #pragma fragment ShadowPassFragment

        #pragma shader_feature_local _WAVES_OFF _WAVES_LOWQUALITY _WAVES_HIGHQUALITY

        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

        CBUFFER_START(UnityPerMaterial)
            float _Length;
            float _Stretch;
            float _Speed;
            float _Height;
            float _Steepness;
            float _Scale;
            float _Scale_;
            float _Height_;
            float _Speed_;
            float4 _Direction_;
            float _Time_;
        CBUFFER_END

        struct Attributes {
            float4 positionOS : POSITION;
            float3 normalOS : NORMAL;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };

        struct Varyings {
            float4 positionCS : SV_POSITION;
            UNITY_VERTEX_INPUT_INSTANCE_ID
            UNITY_VERTEX_OUTPUT_STEREO
        };

        float3 GerstnerWaveShadow(float3 position, float wavelength, float steepness, float2 direction, float speed, float time) {
            float k = 2.0 * PI / wavelength;
            float c = sqrt(9.8 / k);
            float2 d = normalize(direction);
            float f = k * (dot(d, position.xz) - c * time * speed);
            float a = steepness / k;
            
            float3 offset;
            offset.x = d.x * a * cos(f);
            offset.y = a * sin(f);
            offset.z = d.y * a * cos(f);
            
            return offset;
        }

        float3 CalculateWavesShadow(float3 position, float time) {
            float3 wave = float3(0, 0, 0);
            
            #if !defined(_WAVES_OFF)
                float waveLength = _Length * _Scale_;
                float waveSteepness = _Steepness;
                float waveSpeed = _Speed_;
                float2 dir = _Direction_.xy;
                
                wave += GerstnerWaveShadow(position, waveLength, waveSteepness, dir, waveSpeed, time);
                
                #if defined(_WAVES_HIGHQUALITY)
                    wave += GerstnerWaveShadow(position, waveLength * 0.7, waveSteepness * 0.7, float2(dir.y, -dir.x), waveSpeed * 1.2, time) * 0.5;
                    wave += GerstnerWaveShadow(position, waveLength * 1.3, waveSteepness * 0.5, float2(-dir.x, dir.y), waveSpeed * 0.8, time) * 0.3;
                #endif
                
                wave.y *= _Height_;
            #endif
            
            return wave;
        }

        Varyings ShadowPassVertex(Attributes input) {
            Varyings output;
            UNITY_SETUP_INSTANCE_ID(input);
            UNITY_TRANSFER_INSTANCE_ID(input, output);
            UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

            float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
            float time = _Time.y + _Time_;
            float3 waveOffset = CalculateWavesShadow(positionWS, time);
            positionWS += waveOffset;

            float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
            output.positionCS = TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, _MainLightPosition.xyz));

            #if UNITY_REVERSED_Z
                output.positionCS.z = min(output.positionCS.z, output.positionCS.w * UNITY_NEAR_CLIP_VALUE);
            #else
                output.positionCS.z = max(output.positionCS.z, output.positionCS.w * UNITY_NEAR_CLIP_VALUE);
            #endif

            return output;
        }

        half4 ShadowPassFragment(Varyings input) : SV_TARGET {
            return 0;
        }
        ENDHLSL
    }

    Pass {
        Name "DepthOnly"
        Tags { "LightMode" = "DepthOnly" }

        ZWrite On
        ColorMask 0
        Cull[_Cull_]

        HLSLPROGRAM
        #pragma target 3.5
        #pragma vertex DepthOnlyVertex
        #pragma fragment DepthOnlyFragment

        #pragma shader_feature_local _WAVES_OFF _WAVES_LOWQUALITY _WAVES_HIGHQUALITY

        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            float _Length;
            float _Stretch;
            float _Speed;
            float _Height;
            float _Steepness;
            float _Scale;
            float _Scale_;
            float _Height_;
            float _Speed_;
            float4 _Direction_;
            float _Time_;
        CBUFFER_END

        struct Attributes {
            float4 positionOS : POSITION;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };

        struct Varyings {
            float4 positionCS : SV_POSITION;
            UNITY_VERTEX_INPUT_INSTANCE_ID
            UNITY_VERTEX_OUTPUT_STEREO
        };

        float3 GerstnerWaveDepth(float3 position, float wavelength, float steepness, float2 direction, float speed, float time) {
            float k = 2.0 * PI / wavelength;
            float c = sqrt(9.8 / k);
            float2 d = normalize(direction);
            float f = k * (dot(d, position.xz) - c * time * speed);
            float a = steepness / k;
            
            float3 offset;
            offset.x = d.x * a * cos(f);
            offset.y = a * sin(f);
            offset.z = d.y * a * cos(f);
            
            return offset;
        }

        Varyings DepthOnlyVertex(Attributes input) {
            Varyings output = (Varyings)0;
            UNITY_SETUP_INSTANCE_ID(input);
            UNITY_TRANSFER_INSTANCE_ID(input, output);
            UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

            float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
            
            #if !defined(_WAVES_OFF)
                float time = _Time.y + _Time_;
                float waveLength = _Length * _Scale_;
                float waveSteepness = _Steepness;
                float waveSpeed = _Speed_;
                float2 dir = _Direction_.xy;
                
                float3 wave = GerstnerWaveDepth(positionWS, waveLength, waveSteepness, dir, waveSpeed, time);
                wave.y *= _Height_;
                positionWS += wave;
            #endif

            output.positionCS = TransformWorldToHClip(positionWS);
            return output;
        }

        half4 DepthOnlyFragment(Varyings input) : SV_TARGET {
            return 0;
        }
        ENDHLSL
    }
}

// Fallback SubShader for lower LOD
SubShader {
    Tags { 
        "RenderType"="Transparent" 
        "Queue"="Transparent" 
        "RenderPipeline"="UniversalPipeline"
    }
    LOD 100
    ZWrite [_ZWrite]
    Cull [_Cull_]
    
    Pass {
        Name "ForwardLit"
        Tags { "LightMode" = "UniversalForward" }
        Blend SrcAlpha OneMinusSrcAlpha

        HLSLPROGRAM
        #pragma target 2.0
        #pragma vertex vert
        #pragma fragment frag

        #pragma multi_compile_fog

        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            float4 _Color;
            float _Opacity;
        CBUFFER_END

        struct Attributes {
            float4 positionOS : POSITION;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };

        struct Varyings {
            float4 positionCS : SV_POSITION;
            float fogFactor : TEXCOORD0;
            UNITY_VERTEX_INPUT_INSTANCE_ID
            UNITY_VERTEX_OUTPUT_STEREO
        };

        Varyings vert(Attributes input) {
            Varyings output;
            UNITY_SETUP_INSTANCE_ID(input);
            UNITY_TRANSFER_INSTANCE_ID(input, output);
            UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

            output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
            output.fogFactor = ComputeFogFactor(output.positionCS.z);
            return output;
        }

        half4 frag(Varyings input) : SV_Target {
            half4 color = _Color;
            color.a *= _Opacity;
            color.rgb = MixFog(color.rgb, input.fogFactor);
            return color;
        }
        ENDHLSL
    }
}

Fallback "Universal Render Pipeline/Lit"
}
