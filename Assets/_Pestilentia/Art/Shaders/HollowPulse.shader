Shader "Pestilentia/HollowPulse"
{
    Properties
    {
        _BaseMap("Tissue",2D)="white" {}
        _Strength("Displacement",Float)=0
        _Lumen("Self illumination",Float)=0
        _Motion("Motion",Float)=1
        _Emit("Emission",Float)=1
        _Rise("Drift",Float)=0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
        Pass
        {
            Cull Off ZWrite On
            HLSLPROGRAM
            #pragma vertex vert
            #pragma target 3.5
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
            CBUFFER_START(UnityPerMaterial)
                float _Strength,_Lumen,_Motion,_Emit,_Rise;
            CBUFFER_END
            struct V { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; half3 lit:TEXCOORD1; float fog:TEXCOORD2; };
            V vert(float4 vertex:POSITION,float3 normal:NORMAL,float2 uv:TEXCOORD0)
            {
                V o;
                float3 p=TransformObjectToWorld(vertex.xyz);
                float phase=dot(p,float3(.83,1.55,.68));
                float pulse=sin(phase+_Time.y*1.43)*.68+cos(p.x*2-p.z+_Time.y*.87)*.32;
                p.xyz+=float3(.44,.86,.23)*pulse*_Motion*_Strength;
                p.y+=_Rise*_Motion*sin(_Time.y*1.17+phase*1.3);
                o.pos=TransformWorldToHClip(p);
                o.uv=uv;
                Light sun=GetMainLight();
                half nd=abs(dot(TransformObjectToWorldNormal(normal),sun.direction));
                o.lit=half3(.25,.24,.27)+sun.color*nd*.5+_Lumen*_Emit*(1+.17*pulse*_Motion);
                o.fog=ComputeFogFactor(o.pos.z);
                return o;
            }
            half4 frag(V i):SV_Target
            {
                half3 c=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv).rgb*i.lit;
                return half4(MixFog(c,i.fog),1);
            }
            ENDHLSL
        }
    }
}
