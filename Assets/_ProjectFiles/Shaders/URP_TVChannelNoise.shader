Shader "Custom/URP_TVChannelNoise"
{
    Properties
    {
        [Header(Colors and CRT Glow)]
        _DarkColor ("Dark Screen Color", Color) = (0.03, 0.04, 0.06, 1)
        _LightColor ("Static Bright Color", Color) = (0.78, 0.86, 0.95, 1)
        _EmissionStrength ("Emission Glow Multiplier", Range(0, 5)) = 1.6

        [Header(1. Scattered Pixel Snow)]
        _SnowGrid ("Snow Resolution (X, Y)", Vector) = (200, 150, 0, 0)
        _SnowSpeed ("Snow Flicker Speed", Float) = 45.0
        _SnowAmount ("Scattered Snow Strength", Range(0, 1)) = 0.8

        [Header(2. Rolling Horizontal Bars (From v1))]
        _BarCount ("Rolling Bar Frequency", Float) = 2.5
        _BarSpeed ("Rolling Bar Speed", Float) = 0.55
        _BarIntensity ("Rolling Bar Brightness", Range(0, 1)) = 0.45

        [Header(3. Horizontal Signal Dropouts and Streaks)]
        _DropoutScale ("Dropout Band Count", Float) = 10.0
        _DropoutScrollSpeed ("Dropout Band Scroll Speed", Float) = 0.8
        _HiddenAmount ("Dark Band Dropout Amount", Range(0, 1)) = 0.45
        _StreakAmount ("Horizontal Static Streaks", Range(0, 1)) = 0.55
        _TearIntensity ("Horizontal Row Tear Jitter", Range(0, 0.08)) = 0.02

        [Header(4. CRT Scanlines)]
        _ScanlineDensity ("Scanline Count", Float) = 180.0
        _ScanlineStrength ("Scanline Darkness", Range(0, 1)) = 0.3
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Geometry"
        }

        Pass
        {
            Name "ForwardUnlit"
            Tags { "LightMode" = "UniversalForward" }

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
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _DarkColor;
                half4 _LightColor;
                float _EmissionStrength;

                float4 _SnowGrid;
                float _SnowSpeed;
                float _SnowAmount;

                float _BarCount;
                float _BarSpeed;
                float _BarIntensity;

                float _DropoutScale;
                float _DropoutScrollSpeed;
                float _HiddenAmount;
                float _StreakAmount;
                float _TearIntensity;

                float _ScanlineDensity;
                float _ScanlineStrength;
            CBUFFER_END

            // Aperiodic hash: crisp scattered pixels with zero grid repetition
            float Hash31(float3 p3)
            {
                p3 = frac(p3 * 0.1031);
                p3 += dot(p3, p3.zyx + 31.32);
                return frac((p3.x + p3.y) * p3.z);
            }

            // 1D value noise along Y only (creates horizontal bands, never 2D liquid blobs)
            float BandNoise1D(float y, float seed)
            {
                float i = floor(y);
                float f = frac(y);
                f = f * f * (3.0 - 2.0 * f);

                float a = Hash31(float3(i, seed, 1.7));
                float b = Hash31(float3(i + 1.0, seed, 1.7));
                return lerp(a, b, f);
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float2 uv = IN.uv;

                // 1. Horizontal Tracking Tear (jerks random scanline rows left/right)
                float tearRow = floor(uv.y * 75.0);
                float tearFrame = floor(_Time.y * 22.0);
                float tearRand = Hash31(float3(tearRow, tearFrame, 5.13));
                float tearMask = step(0.89, tearRand);
                uv.x += (tearRand - 0.5) * 2.0 * _TearIntensity * tearMask;

                // 2. Scattered Pixel Snow (true random salt-and-pepper static)
                float2 snowCell = floor(uv * _SnowGrid.xy);
                float snowFrame = floor(_Time.y * _SnowSpeed);
                float snow = Hash31(float3(snowCell, snowFrame));
                snow = smoothstep(0.2, 0.85, snow) * _SnowAmount;

                // 3. Wide Horizontal Static Streaks (short analog interference dashes)
                float2 streakCell = floor(uv * float2(_SnowGrid.x * 0.22, _SnowGrid.y));
                float streakRand = Hash31(float3(streakCell, snowFrame + 41.0));
                float streaks = smoothstep(0.82, 0.98, streakRand) * _StreakAmount;

                // 4. Horizontal Signal-Dropout Bands (hides/reveals static in scrolling horizontal strips)
                float bandY = uv.y * _DropoutScale + _Time.y * _DropoutScrollSpeed;
                float slowTimeSeed = floor(_Time.y * 4.0) * 0.15;
                float bandSignal = BandNoise1D(bandY, 2.0) * 0.7 + BandNoise1D(bandY * 2.7, 9.0 + slowTimeSeed) * 0.3;
                float bandVisibility = lerp(0.15, 1.0, smoothstep(_HiddenAmount - 0.2, _HiddenAmount + 0.2, bandSignal));

                // 5. Rolling Hum Bars + Sharp Tracking Bands (from v1)
                float barScroll = uv.y * _BarCount + _Time.y * _BarSpeed;
                float broadBar = pow(0.5 + 0.5 * sin(barScroll * 6.2831853), 5.0);

                float sharpBandRow = floor((uv.y + _Time.y * (_BarSpeed * 0.45)) * 36.0);
                float sharpBandRand = Hash31(float3(sharpBandRow, floor(_Time.y * 14.0), 8.3));
                float sharpBar = step(0.80, sharpBandRand) * sharpBandRand;

                float rollingBars = saturate(broadBar * 0.75 + sharpBar * 0.65) * _BarIntensity;

                // 6. Combine Scattered Snow/Streaks (masked by horizontal bands) + Rolling Bars
                float combined = saturate((snow + streaks) * bandVisibility + rollingBars);

                // 7. CRT Scanlines
                float scanline = 0.5 + 0.5 * sin(uv.y * _ScanlineDensity * 6.2831853);
                combined *= lerp(1.0, scanline, _ScanlineStrength);

                // 8. Cold Horror Tint + HDR Bloom Output
                half3 finalColor = lerp(_DarkColor.rgb, _LightColor.rgb, combined);
                finalColor *= _EmissionStrength;

                return half4(finalColor, 1.0);
            }
            ENDHLSL
        }
    }
}