// ScreenGlitch.shader
// Unity Universal Render Pipeline — Unlit fullscreen UI shader
// Attach to a Material on a full-screen RawImage (Canvas overlay).
// 
// Features:
//   • Horizontal tear / scanline displacement
//   • Chromatic aberration (RGB channel split)
//   • Random block corruption
//   • Overall opacity control (driven by GlitchEffectController.cs)
//
// Compatible: Unity 2021.3+ URP

Shader "Synesthesia/ScreenGlitch"
{
    Properties
    {
        _MainTex       ("Screen Texture",     2D)     = "white" {}

        // ── Tear displacement ──────────────────────────────────
        _TearStrength  ("Tear Strength",      Range(0,0.2)) = 0.04
        _TearSpeed     ("Tear Speed",         Range(0,30))  = 10.0
        _TearFrequency ("Tear Frequency",     Range(1,60))  = 18.0

        // ── Chromatic aberration ───────────────────────────────
        _ChromaOffset  ("Chromatic Offset",   Range(0,0.05)) = 0.008

        // ── Block corruption ───────────────────────────────────
        _BlockIntensity("Block Intensity",    Range(0,0.2)) = 0.03
        _BlockSize     ("Block Size",         Range(0.01,0.2)) = 0.06

        // ── Master ────────────────────────────────────────────
        _Opacity       ("Opacity",            Range(0,1))   = 1.0
        _GlitchColor   ("Tint Color",         Color)        = (1,1,1,1)
    }

    SubShader
    {
        Tags
        {
            "RenderType"      = "Transparent"
            "Queue"           = "Transparent+100"
            "RenderPipeline"  = "UniversalPipeline"
            "PreviewType"     = "Plane"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            Name "ScreenGlitch"

            HLSLPROGRAM
            #pragma vertex   vert
            #pragma fragment frag
            #pragma multi_compile_fog

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            // ── Vertex ───────────────────────────────────────
            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv          : TEXCOORD0;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float  _TearStrength;
                float  _TearSpeed;
                float  _TearFrequency;
                float  _ChromaOffset;
                float  _BlockIntensity;
                float  _BlockSize;
                float  _Opacity;
                float4 _GlitchColor;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv          = TRANSFORM_TEX(IN.uv, _MainTex);
                return OUT;
            }

            // ── Pseudo-random ─────────────────────────────────
            float rand(float2 seed)
            {
                return frac(sin(dot(seed, float2(12.9898, 78.233))) * 43758.5453123);
            }

            float rand1(float seed)
            {
                return frac(sin(seed * 127.1) * 311.7);
            }

            // ── Fragment ─────────────────────────────────────
            half4 frag(Varyings IN) : SV_Target
            {
                float2 uv = IN.uv;

                // ── Horizontal Tear ───────────────────────────
                float time       = _Time.y;
                float row        = floor(uv.y * _TearFrequency);
                float rowRand    = rand(float2(row, floor(time * _TearSpeed)));
                float tearActive = step(0.72, rowRand);            // ~28% of rows affected
                float tearShift  = (rowRand * 2.0 - 1.0) * _TearStrength * tearActive;
                uv.x            += tearShift;

                // ── Block Corruption ─────────────────────────
                float2 blockCoord = floor(uv / _BlockSize);
                float  blockTime  = floor(time * 8.0);
                float  blockRand  = rand(blockCoord + blockTime);
                float  blockOn    = step(1.0 - _BlockIntensity * 5.0, blockRand);
                float2 blockUV    = (blockRand * 2.0 - 1.0) * _BlockIntensity * blockOn;

                float2 sampleUV   = saturate(uv + blockUV);

                // ── Chromatic Aberration ──────────────────────
                float  chromaX    = _ChromaOffset * (1.0 + tearActive * 2.0);
                float  chromaY    = _ChromaOffset * 0.3;

                float2 uvR = saturate(sampleUV + float2( chromaX,  chromaY));
                float2 uvG = sampleUV;
                float2 uvB = saturate(sampleUV + float2(-chromaX, -chromaY));

                half r = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uvR).r;
                half g = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uvG).g;
                half b = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uvB).b;
                half a = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, sampleUV).a;

                half4 col = half4(r, g, b, a);

                // ── Block brightness artifact ─────────────────
                col.rgb += blockOn * rand(blockCoord + blockTime * 0.33) * 0.06;

                // ── Apply tint + master opacity ───────────────
                col     *= _GlitchColor;
                col.a    = _Opacity * _GlitchColor.a;

                return col;
            }
            ENDHLSL
        }
    }

    FallBack "Hidden/InternalErrorShader"
}
