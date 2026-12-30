Shader "Pestilentia/Strata"
{
    Properties
    {
        _BaseMap("Pigment",2D)="white"{}
        _Seed("Offset",Float)=0
        _Variation("Variation",Float)=1
        _Wet("Moisture",Float)=0
        _Climate("Air",Color)=(1,1,1,1)
        _Cull("Cull",Float)=2
        _Cutoff("Cutoff",Float)=0
        _BaseColor("Base",Color)=(1,1,1,1)
    }
    SubShader
    {
        Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry"}
        Pass
        {
            Tags{"LightMode"="UniversalForward"}
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            CBUFFER_START(UnityPerMaterial)
            float _Seed,_Variation,_Wet; half4 _Climate;
            CBUFFER_END
            struct V { float4 clip:SV_POSITION; float3 p:TEXCOORD0; half3 n:TEXCOORD1; float2 uv:TEXCOORD2; half fog:TEXCOORD3; half shade:TEXCOORD4; };
            V vert(float4 vertex:POSITION,half3 normal:NORMAL,float2 uv:TEXCOORD0,half4 contact:COLOR)
            {
                V o;
                o.p=TransformObjectToWorld(vertex.xyz);o.n=TransformObjectToWorldNormal(normal);
                o.clip=TransformWorldToHClip(o.p);
                o.fog=ComputeFogFactor(o.clip.z);o.shade=contact.r;
                o.uv=uv+_Seed*_Variation;
                return o;
            }
            half4 frag(V i):SV_Target
            {
                float2 uv=i.uv;
                half3 detail=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,uv.yx*.273+float2(.27,.64)).rgb;
                half3 color=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,uv*.74+detail.rg*.075*_Variation).rgb;
                half3 n=normalize(i.n);
                half sky=saturate(n.y*.5+.5);
                half broad=sin(i.p.x*.53+_Seed+sin(i.p.y*.41+i.p.z*.19))+sin(i.p.z*.68-i.p.y*.92);
                half var=clamp(.76+detail.g*1.55+broad*.13,.6,1.46);
                half3 lit=lerp(half3(.14,.115,.135),half3(.44,.52,.53),sky)*_Climate.rgb;
                Light sun=GetMainLight(TransformWorldToShadowCoord(i.p));
                lit+=sun.color*saturate(dot(n,sun.direction))*(.12+.57*sun.shadowAttenuation);
                #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData=(InputData)0;
                inputData.positionWS=i.p;
                inputData.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(i.clip);
                uint count=GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(count)
                    Light l=GetAdditionalLight(lightIndex,i.p);
                    lit+=l.color*l.distanceAttenuation*saturate(dot(n,l.direction));
                LIGHT_LOOP_END
                #endif
                half edge=1-saturate(dot(n,GetWorldSpaceNormalizeViewDir(i.p)));
                half3 wet=half3(.026,.063,.067)*edge*edge*_Wet*(.45+detail.g);
                half3 c=(color*lit*lerp(1,var,_Variation)+wet)*i.shade;
                return half4(MixFog(c,i.fog),1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
