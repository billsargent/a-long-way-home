// Soft contact shadow under props and cars. Multiplies, so it is nearly free.
Shader "City/Blob"
{
    Properties{ _Strength("Strength",Range(0,1))=.55 _Box("Box",Range(0,1))=1 }
    SubShader{
        Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent-100"}
        Pass{
            Tags{"LightMode"="UniversalForward"} Blend DstColor Zero ZWrite Off Offset -1,-1
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "CityCommon.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half _Strength,_Box;
            CBUFFER_END
            struct A{float4 p:POSITION;float2 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
            struct V{float4 p:SV_POSITION;float2 uv:TEXCOORD0;};
            V vert(A i){UNITY_SETUP_INSTANCE_ID(i);V o;o.p=TransformObjectToHClip(i.p.xyz);o.uv=i.uv;return o;}
            half4 frag(V i):SV_Target{
                float2 q=abs(i.uv*2-1);
                float2 e=saturate((1-q)*3.2);
                half a=e.x*e.y; a=a*a*(3-2*a);
                return 1-a*_Strength;
            }
            ENDHLSL
        }
    }
}
