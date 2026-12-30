Shader "Pestilentia/SporeSky"
{
    Properties { _Air("Air",Color)=(.32,.46,.47,1) _Drift("Drift",Float)=1 _Offset("Skyline",Float)=0 }
    SubShader
    {
        Tags {"Queue"="Background" "RenderPipeline"="UniversalPipeline" "RenderType"="Background"}
        Pass
        {
            ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            half4 _Air;float _Offset,_Drift;
            struct V {float4 clip:SV_POSITION;float3 direction:TEXCOORD0;};
            V vert(float4 vertex:POSITION)
            {
                V o;
                o.direction=vertex.xyz;
                o.clip=TransformWorldToHClip(_WorldSpaceCameraPos+vertex.xyz);
                o.clip.z=UNITY_RAW_FAR_CLIP_VALUE*o.clip.w;
                return o;
            }
            half4 frag(V i):SV_Target
            {
                float3 d=normalize(i.direction);
                float h=saturate(d.y);
                float a=atan2(d.x,d.z)+_Offset;
                float altitude=floor(h*36)/36;
                half3 sky=lerp(half3(.19,.225,.21),half3(.008,.024,.053),saturate(altitude*1.55));
                float lane=d.y+.048*sin(a*4)+.02*sin(a*9+_Time.y*.035*_Drift);
                half vapour=saturate(1-abs(lane-.31)*6);
                sky+=half3(.12,.048,.036)*vapour*step(.24,sin(lane*93+a*2+sin(a*16)));
                float3 axis=normalize(float3(.47,.5,1));
                float r=distance(d,axis);
                float band=dot(d-axis,float3(-.32,.94,-.32));
                sky+=half3(.13,.10,.072)*saturate(1-r*2.6);
                if(r<.173)
                {
                    float light=saturate((distance(d,normalize(axis+float3(.052,.035,0)))-.142)*21);
                    sky=lerp(half3(.091,.127,.16),half3(.66,.42,.24),light);
                    sky*=.91+.075*sin(band*135+sin(band*72));
                }
                if(abs(band)<.008 && r<.34 && (band<0 || r>.173))sky+=half3(.17,.12,.08);
                float ridge=.14+.049*sin(a*7)+.025*cos(a*19)+.016*sin(a*41);
                if(d.y<ridge)sky=half3(.077,.111,.123);
                if(d.y<ridge*.65+.04*sin(a*13))sky=half3(.043,.071,.078);
                return half4(sky*_Air.rgb,1);
            }
            ENDHLSL
        }
    }
}
