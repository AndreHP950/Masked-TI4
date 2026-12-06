Shader "VFX/Volumetric Fog (Fullscreen)"
{
    // Fog volumetrica estilo INSIDE: a luz principal E todas as luzes adicionais (spot, point)
    // espalham na nevoa, criando feixes visiveis (farois, lanternas, janelas).
    // Uso: URP Renderer > Add Renderer Feature > Full Screen Pass Renderer Feature
    //      Material com este shader, Injection Point = Before Rendering Post Processing,
    //      Requirements = Depth. No URP Asset: Depth Texture ligado, Additional Lights = Per Pixel,
    //      e Cast Shadows ligado nas luzes adicionais se quiser feixes bloqueados por objetos.
    Properties
    {
        _CorNevoa ("Cor da nevoa (tom do ar)", Color) = (0.55,0.65,0.7,1)
        _Densidade ("Densidade da nevoa (quao grossa e)", Range(0,0.2)) = 0.03
        _NevoaAmbiente ("Brilho proprio da nevoa (sem luz)", Range(0,1)) = 0.1
        _Direcionalidade ("Foco do espalhamento (alto = brilha so olhando pra luz)", Range(0,0.95)) = 0.6
        _IntensidadeLuzPrincipal ("Forca da luz principal (sol/lua)", Range(0,10)) = 1
        _IntensidadeLuzesExtras ("Forca das outras luzes (farois, lanternas)", Range(0,20)) = 4
        _LimiteBrilho ("Limite do brilho perto da lampada (menor = mais suave)", Range(0.1,20)) = 2
        _DistanciaMaxima ("Ate onde a nevoa e calculada", Float) = 40
        _Passos ("Qualidade (mais passos = mais bonito e mais pesado)", Range(8,128)) = 64
        _QuedaAltura ("Nevoa mais baixa que alta (maior = rente ao chao)", Range(0,1)) = 0.05
        _EscalaRuido ("Tamanho das nuvens de nevoa (menor = maiores)", Float) = 0.15
        _ForcaRuido ("Quanto a nevoa e irregular", Range(0,1)) = 0.5
        _VelocidadeVento ("Movimento da nevoa (vento x, y, z)", Vector) = (0.5,0,0.2,0)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        ZTest Always ZWrite Off Cull Off
        Pass
        {
            Name "VolumetricFog"
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            float4 _CorNevoa, _VelocidadeVento;
            float _Densidade, _NevoaAmbiente, _Direcionalidade, _IntensidadeLuzPrincipal, _IntensidadeLuzesExtras;
            float _LimiteBrilho, _DistanciaMaxima, _Passos, _QuedaAltura, _EscalaRuido, _ForcaRuido;

            float hash(float3 p) { p = frac(p * 0.3183099 + 0.1); p *= 17.0; return frac(p.x * p.y * p.z * (p.x + p.y + p.z)); }
            float vnoise(float3 x)
            {
                float3 i = floor(x), f = frac(x); f = f * f * (3 - 2 * f);
                return lerp(lerp(lerp(hash(i), hash(i + float3(1,0,0)), f.x), lerp(hash(i + float3(0,1,0)), hash(i + float3(1,1,0)), f.x), f.y),
                            lerp(lerp(hash(i + float3(0,0,1)), hash(i + float3(1,0,1)), f.x), lerp(hash(i + float3(0,1,1)), hash(i + float3(1,1,1)), f.x), f.y), f.z);
            }
            float HG(float cosT, float g)
            {
                float g2 = g * g;
                return (1 - g2) / (4 * PI * pow(1 + g2 - 2 * g * cosT, 1.5));
            }
            float Dither(float2 p) { return frac(52.9829189 * frac(dot(p, float2(0.06711056, 0.00583715)))); }

            half4 frag(Varyings i) : SV_Target
            {
                float2 uv = i.texcoord;
                half4 scene = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);
                float rawDepth = SampleSceneDepth(uv);
                float3 wpos = ComputeWorldSpacePosition(uv, rawDepth, UNITY_MATRIX_I_VP);

                float3 camPos = _WorldSpaceCameraPos;
                float3 toPix = wpos - camPos;
                float dist = min(length(toPix), _DistanciaMaxima);
                float3 rd = normalize(toPix);

                Light main = GetMainLight();
                float mainPhase = HG(dot(rd, main.direction), _Direcionalidade) * _IntensidadeLuzPrincipal;

                InputData inputData = (InputData)0;
                inputData.normalizedScreenSpaceUV = uv;
                half4 shadowMask = half4(1, 1, 1, 1);

                int steps = (int)_Passos;
                float stepLen = dist / steps;
                float t = stepLen * Dither(uv * _ScreenParams.xy);
                float3 lightAcc = 0;
                float trans = 1;

                for (int s = 0; s < steps; s++)
                {
                    float3 p = camPos + rd * t;
                    float dens = _Densidade * exp(-max(p.y, 0) * _QuedaAltura);
                    dens *= lerp(1, vnoise(p * _EscalaRuido + _Time.y * _VelocidadeVento.xyz), _ForcaRuido);

                    float3 inscatter = 0;

                    float shadow = MainLightRealtimeShadow(TransformWorldToShadowCoord(p));
                    inscatter += main.color * shadow * mainPhase;

                #if defined(_ADDITIONAL_LIGHTS) || defined(_ADDITIONAL_LIGHTS_VERTEX) || defined(_CLUSTER_LIGHT_LOOP)
                    inputData.positionWS = p;
                    uint lightCount = GetAdditionalLightsCount();
                    LIGHT_LOOP_BEGIN(lightCount)
                        Light l = GetAdditionalLight(lightIndex, p, shadowMask);
                        float ph = min(HG(dot(rd, l.direction), _Direcionalidade), 1.5);
                        float att = min(l.distanceAttenuation, _LimiteBrilho);
                        inscatter += l.color * att * l.shadowAttenuation * ph * _IntensidadeLuzesExtras;
                    LIGHT_LOOP_END
                #endif

                    lightAcc += trans * dens * stepLen * inscatter;
                    trans *= exp(-dens * stepLen);
                    t += stepLen;
                }

                float3 fog = lightAcc * _CorNevoa.rgb + (1 - trans) * _CorNevoa.rgb * _NevoaAmbiente;
                return half4(scene.rgb * trans + fog, scene.a);
            }
            ENDHLSL
        }
    }
}