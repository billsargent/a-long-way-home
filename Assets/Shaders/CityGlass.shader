Shader "City/Glass"
{
    Properties{ _Tint("Tint",Color)=(.75,.85,.88,.10) }
    SubShader{
        Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent"}
        Pass{
            Tags{"LightMode"="UniversalForward"} Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "CityCommon.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _Tint;
            CBUFFER_END
            struct A{float4 p:POSITION;float3 n:NORMAL;};
            struct V{float4 p:SV_POSITION;float3 wp:TEXCOORD1;float3 n:TEXCOORD2;half fog:TEXCOORD3;};
            V vert(A i){V o;o.wp=TransformObjectToWorld(i.p.xyz);o.p=TransformWorldToHClip(o.wp);o.n=TransformObjectToWorldNormal(i.n);o.fog=ComputeFogFactor(o.p.z);return o;}
            half4 frag(V i, bool ff:SV_IsFrontFace):SV_Target{
                float3 n=SafeNormalize(i.n); if(!ff)n=-n; float3 v=GetWorldSpaceNormalizeViewDir(i.wp);
                half fr=pow(max(1-saturate(dot(n,v)),1e-4),4);
                half3 rd=reflect(-v,n);
                half3 sky=CitySky(rd);
                half outside=ff?1:0.25; half ug=saturate(-i.wp.y*.8); sky=lerp(sky,half3(.10,.11,.12),ug);
                half a=saturate(_Tint.a+fr*.6*outside);
                half3 col=lerp(_Tint.rgb*lerp(0.25+0.5*(1-_CityNight),.2,ug),sky,saturate(fr*1.2+.35)*outside);
                return half4(min(max(lerp(MixFog(col,i.fog),col,ug),0),24),saturate(a));
            }
            ENDHLSL
        }
    }
}
