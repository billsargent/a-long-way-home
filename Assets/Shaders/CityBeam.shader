// Headlight pool painted on the road. Additive, only visible at night.
Shader "City/Beam"
{
    SubShader{ Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent-90"}
        Pass{ Tags{"LightMode"="UniversalForward"} Blend One One ZWrite Off Offset -1,-1
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "CityCommon.hlsl"
            struct A{float4 p:POSITION;float2 uv:TEXCOORD0;}; struct V{float4 p:SV_POSITION;float2 uv:TEXCOORD0;};
            V vert(A i){V o;o.p=TransformObjectToHClip(i.p.xyz);o.uv=i.uv;return o;}
            half4 frag(V i):SV_Target{ half x=abs(i.uv.x*2-1); half y=saturate(i.uv.y); half w=lerp(.35,1,y); half a=saturate(1-x/w); a*=a*saturate(y*6)*pow(max(1-y,1e-3),1.6); return half4(half3(1,.9,.7)*a*.42*_CityNight,1); }
            ENDHLSL
        } }
}
