Shader "Custom/URP/TorchFlame"
{
    Properties
    {
        [MainTexture] _BaseMap("Flame Mask / Atlas", 2D) = "white" {}
        [HDR] _CoreColor("Inner Core Color", Color) = (1.35, 0.92, 0.22, 1.0)
        [HDR] _MidColor("Mid Flame Color", Color) = (1.15, 0.38, 0.03, 1.0)
        [HDR] _TipColor("Outer / Tip Color", Color) = (0.90, 0.12, 0.01, 1.0)
        _EmissionGain("Emission Flicker Gain", Float) = 1.0
        _WobbleAmount("Tip Wobble Amount", Range(0.0, 0.1)) = 0.026
        _WobbleSpeed("Flame Speed", Float) = 9.0
        _Seed("Instance Seed", Float) = 0.0
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "IgnoreProjector" = "True"
        }

        Pass
        {
            Name "ForwardFlame"
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _CoreColor;
                half4 _MidColor;
                half4 _TipColor;
                float _EmissionGain;
                float _WobbleAmount;
                float _WobbleSpeed;
                float _Seed;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 localFlame : TEXCOORD1; // x = centered width (-1..1), y = height (0..1)
                float fogFactor : TEXCOORD2;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                UNITY_SETUP_INSTANCE_ID(IN);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);

                float3 posOS = IN.positionOS.xyz;

                // Normalized flame space: y in [0..1] from brazier base (0.02) to tip (0.42), x in [-1..1]
                float h = saturate((posOS.y - 0.025) / 0.395);
                float wx = clamp(posOS.x / 0.12, -1.0, 1.0);
                float t = _Time.y * _WobbleSpeed + _Seed;

                // Gentle flame-tip dance: base (h=0) stays 100% locked inside the brazier
                float sway = sin(t) * 0.65 + sin(t * 2.17 + 1.3) * 0.35;
                float stretch = sin(t * 1.53 + 0.7) * 0.6 + cos(t * 2.71) * 0.4;
                posOS.x += sway * _WobbleAmount * (h * h);
                posOS.y += stretch * (_WobbleAmount * 0.9) * h;

                VertexPositionInputs posInputs = GetVertexPositionInputs(posOS);
                OUT.positionCS = posInputs.positionCS;
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                OUT.localFlame = float3(wx, h, t);
                OUT.fogFactor = ComputeFogFactor(posInputs.positionCS.z);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(IN);

                half4 tex = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv);

                float wx = IN.localFlame.x;
                float h = IN.localFlame.y;
                float t = IN.localFlame.z;

                // Upward-rising internal flame turbulence (masked by tex.a so quad edges stay 100% invisible)
                float wave1 = sin(h * 10.0 - t * 2.2 + wx * 3.5);
                float wave2 = sin(h * 19.0 - t * 3.6 - wx * 5.2);
                float tongue = (wave1 * 0.6 + wave2 * 0.4) * h;

                half baseMask = pow(saturate(tex.a), 0.8);
                half density = saturate(baseMask * (1.18 + tongue * 0.38));
                half alpha = saturate(density * 1.2);
                clip(alpha - 0.01);

                // Heat field: hottest at bottom-center, cooling to orange -> red at edges & tip
                half radial = saturate(1.0 - abs(wx) * 0.75);
                half heat = saturate(density * radial * (1.22 - h * 0.68) + tongue * 0.14 * baseMask);

                // 3-stop fire gradient: Tip Red-Orange -> Mid Torch Orange -> Hot Yellow Core
                half3 fireCol = lerp(_TipColor.rgb, _MidColor.rgb, saturate(heat * 2.0));
                fireCol = lerp(fireCol, _CoreColor.rgb, saturate((heat - 0.48) * 2.4));

                // Live emissive flicker gain from FlameFlicker.cs
                fireCol *= max(0.5, _EmissionGain);

                fireCol = MixFog(fireCol, IN.fogFactor);
                return half4(fireCol, alpha);
            }
            ENDHLSL
        }
    }
}
