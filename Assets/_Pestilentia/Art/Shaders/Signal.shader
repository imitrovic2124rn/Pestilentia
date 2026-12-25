Shader "Pestilentia/Signal"
{
    Properties { _MainTex ("World", 2D) = "white" {} }
    SubShader
    {
        Tags { "Queue"="Overlay" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float4 _MainTex_TexelSize, _Tone, _Shadow, _LightTint, _Effects, _Ramp[4];
            struct Varying { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            Varying vert(appdata_img v)
            {
                Varying o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord;
                return o;
            }
            static const float bayer[16] = {0,8,2,10,12,4,14,6,3,11,1,9,15,7,13,5};
            float4 frag(Varying i) : SV_Target
            {
                float2 pixel = floor(i.uv * _MainTex_TexelSize.zw);
                float2 uv = (pixel + .5) / _MainTex_TexelSize.zw;
                float3 c = tex2D(_MainTex, uv).rgb * _Tone.z;
                #ifndef UNITY_COLORSPACE_GAMMA
                c = LinearToGammaSpace(c);
                #endif
                float3 weights = float3(.2126,.7152,.0722);
                float lum = saturate(dot(c,weights));
                c = (lerp(lum.xxx,c,_Tone.x)-.4)*_Tone.y+.4;
                c = c * lerp(1.0.xxx,_LightTint.rgb,lum) + _Shadow.rgb*(1-lum)*(1-lum);
                float2 edge = uv*2-1;
                c *= 1-_Effects.z*dot(edge,edge)*.65;
                if (_Effects.w>0)
                    c += (frac(52.982*frac(dot(pixel,float2(.06711,.005837))))-.5)*_Effects.w;
                uint2 cell = (uint2)floor(pixel/_Effects.y) & 3u;
                float noise = ((bayer[cell.x+4*cell.y]+.5)/16-.5)*_Effects.x;
                if (_Tone.w < 0)
                    c = _Ramp[(int)clamp(floor(dot(c,weights)*3+.5+noise),0,3)].rgb;
                else if (_Tone.w>0)
                    c = floor(c*_Tone.w+.5+noise)/_Tone.w;
                else c += noise/32;
                c = saturate(c);
                #ifndef UNITY_COLORSPACE_GAMMA
                c = GammaToLinearSpace(c);
                #endif
                return float4(c,1);
            }
            ENDHLSL
        }
    }
}
