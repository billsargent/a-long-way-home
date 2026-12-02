// Job markers, route ribbon and soft particles. _Mode 0 soft disc, 1 vertical fade, 2 scrolling chevrons.
Shader "City/Fx"
{
    Properties{ _Color("Color",Color)=(1,1,1,1) _Mode("Mode",Float)=0 _Dst("Dst",Float)=10 }
    SubShader{ Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent+20"}
        Pass{ Tags{"LightMode"="UniversalForward"} Blend SrcAlpha [_Dst] ZWrite Off Cull Off Offset -1,-1
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial) half4 _Color; float _Mode; float _Dst; CBUFFER_END
            struct A{float4 p:POSITION;float2 uv:TEXCOORD0;half4 c:COLOR;}; struct V{float4 p:SV_POSITION;float2 uv:TEXCOORD0;half4 c:COLOR;};
            V vert(A i){V o;o.p=TransformObjectToHClip(i.p.xyz);o.uv=i.uv;o.c=i.c*_Color;return o;}
            half4 frag(V i):SV_Target{ half4 c=i.c; float2 q=i.uv*2-1;
                if(_Mode<.5){ half r=saturate(1-dot(q,q)); c.a*=r*r; }
                else if(_Mode<1.5){ half y=saturate(1-i.uv.y); c.a*=y*y; }
                else { float s=frac(i.uv.y*.28-_Time.y*1.1+abs(q.x)*.28); c.a*=step(s,.45)*.85+.12; }
                return c; }
            ENDHLSL
        } }
}
