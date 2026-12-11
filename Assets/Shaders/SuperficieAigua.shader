Shader "Rescue/SuperficieAigua"
{
    Properties
    {
        _BaseColor("Aigua profunda", Color) = (0.025,0.28,0.3,1)
        _Cresta("Reflexos", Color) = (0.26,0.68,0.57,1)
        _Amplitud("Alçada de l'ona (m)", Range(0,0.15)) = 0.06
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _Cresta;
                float _Amplitud;
            CBUFFER_END
            struct Entrada { float4 positionOS : POSITION; };
            struct Sortida { float4 positionCS : SV_POSITION; float3 mon : TEXCOORD0; half boira : TEXCOORD1; };
            Sortida Vertex(Entrada v)
            {
                Sortida o;
                float3 p = TransformObjectToWorld(v.positionOS.xyz);
                p.y += sin(p.x * 0.85 + _Time.y * 0.7) * cos(p.z * 0.48 - _Time.y * 0.5) * _Amplitud;
                o.mon = p; o.positionCS = TransformWorldToHClip(p); o.boira = ComputeFogFactor(o.positionCS.z);
                return o;
            }
            half4 Fragment(Sortida i) : SV_Target
            {
                float2 p = i.mon.xz;
                float onada = sin(p.x * 1.7 + sin(p.y * 0.7 - _Time.y * 0.4) * 1.5 + _Time.y * 0.6);
                float detall = sin(p.y * 1.1 + sin(p.x * 0.9) - _Time.y * 0.4);
                float escuma = smoothstep(0.94,1.0,onada * detall);
                half3 color = lerp(_BaseColor.rgb, _Cresta.rgb, 0.15 + escuma * 0.55 + onada * 0.06);
                return half4(MixFog(color,i.boira),1);
            }
            ENDHLSL
        }
    }
}
