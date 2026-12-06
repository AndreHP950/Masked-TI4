Shader "VFX/Dissolve Glow"
{
    // Shader de Efeito: dissolve com borda brilhante.
    // Pode ser manual (_Dissolver) ou automatico (animado pelo tempo, sem script).
    Properties
    {
        _MapaBase ("Textura", 2D) = "white" {}
        _CorBase ("Cor base", Color) = (1,1,1,1)
        _EscalaRuido ("Tamanho das manchas do dissolve (maior = manchas menores)", Float) = 6
        _LarguraBorda ("Largura da borda brilhante", Range(0,0.3)) = 0.06
        [HDR] _CorBorda ("Cor da borda brilhante", Color) = (4,1.2,0.2,1)
        _CorSombra ("Cor da sombra", Color) = (0.4,0.35,0.55,1)

        [Header(Dissolve Manual)]
        _Dissolver ("Quanto ja dissolveu (0 = inteiro, 1 = sumiu). Usado quando o automatico esta desligado", Range(0,1)) = 0.3

        [Header(Dissolve Automatico)]
        [Toggle] _Automatico ("Animar sozinho", Float) = 1
        [Enum(Loop,0,PingPong,1)] _ModoAuto ("Modo (Loop = reinicia, PingPong = vai e volta)", Float) = 1
        _Velocidade ("Velocidade (varreduras por segundo. 0.5 = 2s)", Range(0.01,5)) = 0.5
        _DissolverMin ("Valor minimo (inicio)", Range(0,1)) = 0
        _DissolverMax ("Valor maximo (fim)", Range(0,1)) = 1
        _Pausa ("Pausa nas pontas (0 = sem pausa, 0.4 = bastante)", Range(0,0.45)) = 0.1
        _DeslocamentoTempo ("Deslocamento de tempo (segundos). Use para desincronizar objetos", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="TransparentCutout" "Queue"="AlphaTest" "RenderPipeline"="UniversalPipeline" }
        Cull Off

        // Compartilhado pelos dois passes: garante o mesmo dissolve na cor e na sombra
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            float4 _MapaBase_ST; float4 _CorBase, _CorBorda, _CorSombra;
            float _EscalaRuido, _Dissolver, _LarguraBorda;
            float _Automatico, _ModoAuto, _Velocidade, _DissolverMin, _DissolverMax, _Pausa, _DeslocamentoTempo;
        CBUFFER_END

        float hash(float3 p) { p = frac(p * 0.3183099 + 0.1); p *= 17.0; return frac(p.x * p.y * p.z * (p.x + p.y + p.z)); }
        float vnoise(float3 x)
        {
            float3 i = floor(x), f = frac(x); f = f * f * (3 - 2 * f);
            return lerp(lerp(lerp(hash(i), hash(i + float3(1,0,0)), f.x), lerp(hash(i + float3(0,1,0)), hash(i + float3(1,1,0)), f.x), f.y),
                        lerp(lerp(hash(i + float3(0,0,1)), hash(i + float3(1,0,1)), f.x), lerp(hash(i + float3(0,1,1)), hash(i + float3(1,1,1)), f.x), f.y), f.z);
        }

        // Retorna o quanto ja dissolveu (0 a 1), manual ou animado pelo tempo
        float GetDissolve()
        {
            if (_Automatico < 0.5) return _Dissolver;

            float t = (_Time.y + _DeslocamentoTempo) * _Velocidade;
            float v;
            if (_ModoAuto < 0.5)
            {
                // Loop: 0 -> 1, segura no fim e reinicia
                v = saturate(frac(t) / max(1.0 - _Pausa, 0.001));
            }
            else
            {
                // PingPong: 0 -> 1 -> 0, com pausa nas duas pontas
                float tri = 1.0 - abs(frac(t * 0.5) * 2.0 - 1.0);
                v = saturate((tri - _Pausa) / max(1.0 - 2.0 * _Pausa, 0.001));
            }
            return lerp(_DissolverMin, _DissolverMax, v);
        }
        ENDHLSL

        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            TEXTURE2D(_MapaBase); SAMPLER(sampler_MapaBase);
            struct Attributes { float4 posOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; };
            struct Varyings { float4 posCS : SV_POSITION; float2 uv : TEXCOORD0; float3 posOS : TEXCOORD1; float3 nWS : TEXCOORD2; };

            Varyings vert(Attributes i)
            {
                Varyings o; o.posCS = TransformObjectToHClip(i.posOS.xyz);
                o.uv = TRANSFORM_TEX(i.uv, _MapaBase); o.posOS = i.posOS.xyz;
                o.nWS = TransformObjectToWorldNormal(i.normalOS); return o;
            }
            half4 frag(Varyings i, bool face : SV_IsFrontFace) : SV_Target
            {
                float n = vnoise(i.posOS * _EscalaRuido) * 0.65 + vnoise(i.posOS * _EscalaRuido * 2.3) * 0.35;
                float d = n - GetDissolve() * 1.1;
                clip(d);
                float3 nrm = normalize(i.nWS) * (face ? 1 : -1);
                Light l = GetMainLight();
                float band = smoothstep(0, 0.05, dot(nrm, l.direction));
                half3 c = SAMPLE_TEXTURE2D(_MapaBase, sampler_MapaBase, i.uv).rgb * _CorBase.rgb;
                c = lerp(c * _CorSombra.rgb, c, band) * l.color;
                float edge = 1 - smoothstep(0, _LarguraBorda, d);
                return half4(lerp(c, _CorBorda.rgb, edge), 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ColorMask 0
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            struct Attributes { float4 posOS : POSITION; };
            struct Varyings { float4 posCS : SV_POSITION; float3 posOS : TEXCOORD0; };
            Varyings vert(Attributes i) { Varyings o; o.posCS = TransformObjectToHClip(i.posOS.xyz); o.posOS = i.posOS.xyz; return o; }
            half4 frag(Varyings i) : SV_Target
            {
                float n = vnoise(i.posOS * _EscalaRuido) * 0.65 + vnoise(i.posOS * _EscalaRuido * 2.3) * 0.35;
                clip(n - GetDissolve() * 1.1);
                return 0;
            }
            ENDHLSL
        }
    }
}