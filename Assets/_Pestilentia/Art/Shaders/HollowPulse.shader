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
            struct V { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; half3 lit:TEXCOORD1; float fog:TEXCOORD2; half2 wet:TEXCOORD3; };
            V vert(float4 vertex:POSITION,float3 normal:NORMAL,float2 uv:TEXCOORD0)
            {
                V o;
                float3 p=TransformObjectToWorld(vertex.xyz);
                float phase=dot(p,float3(.83,1.55,.68));
                float age=_Time.y*_Motion;
                float pulse=sin(phase+age*1.43)*.68+cos(p.x*2-p.z+age*.87)*.32;
                float wave=saturate(.5+.5*sin(phase*.51-age*1.73));
                pulse+=.33*wave*wave*wave;
                p.xyz+=float3(.44,.86,.23)*pulse*_Motion*_Strength;
                p.y+=_Rise*_Motion*sin(_Time.y*1.17+phase*1.3);
                o.pos=TransformWorldToHClip(p);
                o.uv=uv;
                Light sun=GetMainLight();
                half3 n=TransformObjectToWorldNormal(normal);
                half3 view=GetWorldSpaceNormalizeViewDir(p);
                half key=dot(n,sun.direction);
                half grazing=1-saturate(abs(dot(n,view)));
                half sky=.5+.5*n.y;
                half variation=.92+.08*sin(p.x*.64+p.z*.4+sin(p.y));
                o.lit=(lerp(half3(.155,.124,.15),half3(.27,.32,.32),sky)
                    +sun.color*(.12*abs(key)+.49*saturate(key)))*variation
                    +_Lumen*_Emit*(1+(.17*pulse+.21*wave*wave)*_Motion);
                o.wet=half2(grazing*grazing*grazing,saturate(dot(reflect(-sun.direction,n),view)));
                o.fog=ComputeFogFactor(o.pos.z);
                return o;
            }
            half4 frag(V i):SV_Target
            {
                half3 c=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv).rgb*i.lit;
                half grain=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv*3.73+.17).g;
                c*=.9+.24*grain;
                c+=half3(.036,.072,.062)*i.wet.x*(.35+grain)+half3(.19,.15,.097)*pow(abs(i.wet.y),18)*grain;
                return half4(MixFog(c,i.fog),1);
            }
            ENDHLSL
        }
    }
}
