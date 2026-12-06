Shader "VFX/Geometry Wobble"
{
    // Shader de Geometria: deforma vertices (ondas e pulso).
    Properties
    {
        _CorBase ("Cor da base", Color) = (0.4,0.9,0.4,1)
        _CorTopo ("Cor do topo", Color) = (0.8,1,0.5,1)
        _AlturaGradiente ("Altura do objeto (para o degrade base > topo)", Float) = 1
        _AmplitudeOnda ("Forca do balanco", Range(0,1)) = 0.1
        _FrequenciaOnda ("Tamanho das ondas (maior = mais ondas)", Range(0,20)) = 4
        _VelocidadeOnda ("Velocidade do balanco", Range(0,10)) = 2
        _DirecaoOnda ("Direcao do vento (x e z)", Vector) = (1,0,0.5,0)
        _Pulso ("Pulsar (infla e desinfla o objeto)", Range(0,0.5)) = 0.05
        _PrenderBase ("Prender a base no chao (0 = tudo se move)", Range(0,1)) = 1
        _CorSombra ("Cor da sombra", Color) = (0.3,0.35,0.5,1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Cull Off
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _CorBase, _CorTopo, _CorSombra, _DirecaoOnda;
                float _AlturaGradiente, _AmplitudeOnda, _FrequenciaOnda, _VelocidadeOnda, _Pulso, _PrenderBase;
            CBUFFER_END
            struct Attributes { float4 posOS : POSITION; float3 normalOS : NORMAL; };
            struct Varyings { float4 posCS : SV_POSITION; float3 normalWS : TEXCOORD0; float h : TEXCOORD1; };
            Varyings vert(Attributes i)
            {
                Varyings o;
                float3 p = i.posOS.xyz;
                float3 wp = TransformObjectToWorld(p);
                float mask = lerp(1, saturate(p.y / max(_AlturaGradiente, 0.001)), _PrenderBase);
                float phase = dot(wp.xz, _DirecaoOnda.xz) * _FrequenciaOnda + _Time.y * _VelocidadeOnda;
                p.x += sin(phase) * _AmplitudeOnda * mask;
                p.z += cos(phase * 0.8) * _AmplitudeOnda * mask;
                p += i.normalOS * (sin(_Time.y * _VelocidadeOnda) * 0.5 + 0.5) * _Pulso;
                o.posCS = TransformObjectToHClip(p);
                o.normalWS = TransformObjectToWorldNormal(i.normalOS);
                o.h = saturate(i.posOS.y / max(_AlturaGradiente, 0.001));
                return o;
            }
            half4 frag(Varyings i, bool face : SV_IsFrontFace) : SV_Target
            {
                float3 n = normalize(i.normalWS) * (face ? 1 : -1);
                Light l = GetMainLight();
                float band = smoothstep(0.0, 0.05, dot(n, l.direction));
                half3 c = lerp(_CorBase.rgb, _CorTopo.rgb, i.h);
                return half4(lerp(c * _CorSombra.rgb, c, band) * l.color, 1);
            }
            ENDHLSL
        }
    }
}
