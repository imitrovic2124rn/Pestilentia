Shader "Pestilentia/Instrument"
{
    Properties
    {
        [PerRendererData] _WorldDepth ("Use physical depth", Float) = 0
        _MainTex ("Wear", 2D) = "white" {}
        _Color ("Finish", Color) = (1,1,1,1)
        _Glow ("Emission", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-90" }
        Pass
        {
            ZTest LEqual ZWrite On Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float4 _Color;
            float _Glow, _WorldDepth;
            struct V { float4 pos:SV_POSITION; float3 n:TEXCOORD0; float2 uv:TEXCOORD1; };
            V vert(appdata_base v)
            {
                V o;
                o.pos=UnityObjectToClipPos(v.vertex);
                // Reserve the nearest depth band for the camera-mounted mechanism.
                #if defined(UNITY_REVERSED_Z)
                    o.pos.z=lerp(o.pos.w,o.pos.z,lerp(.012,1,_WorldDepth));
                #else
                    o.pos.z=lerp(UNITY_NEAR_CLIP_VALUE*o.pos.w,o.pos.z,lerp(.012,1,_WorldDepth));
                #endif
                o.n=mul((float3x3)UNITY_MATRIX_V,UnityObjectToWorldNormal(v.normal));
                o.uv=v.texcoord;
                return o;
            }
            half4 frag(V i):SV_Target
            {
                float3 n=normalize(i.n);
                float key=saturate(dot(n,normalize(float3(-.55,.8,.4))));
                float rim=pow(saturate(dot(n,normalize(float3(.75,.6,.15)))),5);
                float wear=tex2D(_MainTex,i.uv).r;
                float3 color=_Color.rgb*(.43+key*1.45+rim*.8)*(.55+wear*5);
                float edge=pow(saturate(1-abs(n.z)),4);
                float bevel=pow(saturate(dot(n,normalize(float3(-.23,.8,.57)))),22);
                color+=float3(.06,.095,.088)*edge+float3(.23,.18,.12)*bevel*(.6+wear)+float3(.16,.13,.085)*rim+_Color.rgb*_Glow;
                return half4(color,1);
            }
            ENDHLSL
        }
    }
}
