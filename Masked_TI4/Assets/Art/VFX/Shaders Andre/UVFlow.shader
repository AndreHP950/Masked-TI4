Shader "VFX/UV Flow Distort"
{
    // Shader de UV: rolagem + distorcao por noise.
    Properties
    {
        _Textura ("Textura do padrao (o desenho que se move)", 2D) = "white" {}
        _TexturaRuido ("Textura de ruido (cria o efeito de ondulacao)", 2D) = "gray" {}
        [HDR] _CorA ("Cor das partes escuras", Color) = (0.1,0.4,1,1)
        [HDR] _CorB ("Cor das partes claras", Color) = (0.8,0.2,1,1)
        _Velocidade ("Velocidade (xy = padrao, zw = ruido)", Vector) = (0.1,0.2,-0.05,0.1)
        _Distorcao ("Intensidade da ondulacao", Range(0,0.5)) = 0.1
        _Degraus ("Quantidade de faixas de cor (0 = suave)", Range(0,10)) = 4
        _Opacidade ("Opacidade geral", Range(0,1)) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_Textura); SAMPLER(sampler_Textura);
            TEXTURE2D(_TexturaRuido); SAMPLER(sampler_TexturaRuido);
            CBUFFER_START(UnityPerMaterial)
                float4 _Textura_ST, _TexturaRuido_ST, _Velocidade; float4 _CorA, _CorB;
                float _Distorcao, _Degraus, _Opacidade;
            CBUFFER_END
            struct Attributes { float4 posOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 posCS : SV_POSITION; float2 uv : TEXCOORD0; };
            Varyings vert(Attributes i)
            {
                Varyings o; o.posCS = TransformObjectToHClip(i.posOS.xyz); o.uv = i.uv; return o;
            }
            half4 frag(Varyings i) : SV_Target
            {
                float2 nuv = i.uv * _TexturaRuido_ST.xy + _TexturaRuido_ST.zw + _Velocidade.zw * _Time.y;
                float2 d = (SAMPLE_TEXTURE2D(_TexturaRuido, sampler_TexturaRuido, nuv).rg - 0.5) * 2 * _Distorcao;
                float2 muv = i.uv * _Textura_ST.xy + _Textura_ST.zw + _Velocidade.xy * _Time.y + d;
                float m = SAMPLE_TEXTURE2D(_Textura, sampler_Textura, muv).r;
                if (_Degraus > 0.5) m = floor(m * _Degraus) / _Degraus;
                return half4(lerp(_CorA.rgb, _CorB.rgb, m), _Opacidade * saturate(m + 0.2));
            }
            ENDHLSL
        }
    }
}
