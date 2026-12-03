// Country ground: grass, soil, rock and woodland floor blended by a map.
Shader "City/Terrain"
{
    Properties{ _Grass("Grass",2D)="white"{} _Soil("Soil",2D)="white"{} _Rock("Rock",2D)="white"{} _Wood("Wood",2D)="white"{} }
    SubShader{
        Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry"}
        Pass{
            Name "ForwardLit" Tags{"LightMode"="UniversalForward"}
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fog
            #include "CityCommon.hlsl"
            TEXTURE2D(_Grass); SAMPLER(sampler_Grass); TEXTURE2D(_Soil); TEXTURE2D(_Rock); TEXTURE2D(_Wood); TEXTURE2D(_CityMask); TEXTURE2D(_CityFarm); SAMPLER(sampler_CityMask);
            CBUFFER_START(UnityPerMaterial)
            float4 _Grass_ST;
            CBUFFER_END
            struct A{float4 p:POSITION;float3 n:NORMAL;};
            struct V{float4 p:SV_POSITION;float3 wp:TEXCOORD0;half3 n:TEXCOORD1;half fog:TEXCOORD2;};
            V vert(A i){ V o; o.wp=TransformObjectToWorld(i.p.xyz); o.p=TransformWorldToHClip(o.wp); o.n=TransformObjectToWorldNormal(i.n); o.fog=ComputeFogFactor(o.p.z); return o; }
            #define S(t,s) SAMPLE_TEXTURE2D(t,sampler_Grass,uv*(s)).rgb
            half4 frag(V i):SV_Target{
                float2 uv=i.wp.xz; half3 n=normalize(i.n); half4 m=SAMPLE_TEXTURE2D(_CityMask,sampler_CityMask,(uv+1600)/float2(5600,3200));
                float dist=distance(i.wp,_WorldSpaceCameraPos); half far=saturate(dist/160);
                half mac=ValueNoise(uv*.013)*.6+ValueNoise(uv*.051)*.4; half mic=ValueNoise(uv*.9);
                half3 g=lerp(S(_Grass,.28),S(_Grass,.061),.35+.5*far); g=lerp(g,half3(.26,.27,.13),saturate((dist-90)/420)*.75); g=g*half3(.50,.76,.40)*1.12; g*=lerp(half3(.80,.95,.84),half3(1.22,1.10,.86),mac)*lerp(.88,1.1,ValueNoise(uv*.0041+9)); g=lerp(g,dot(g,half3(.3,.6,.1))*half3(.82,1.02,.56),far*.25);
                half3 soil=S(_Soil,.22)*half3(1.0,.86,.72); half beach=step(3060,uv.x);  half fur=.8+.2*sin((uv.x+uv.y*.0)*4.2); soil*=lerp(1,fur,saturate(m.r*1.4-.4)*(1-far)); soil=lerp(soil,half3(.6,.5,.34)*(.82+.45*S(_Soil,.22).g),beach);
                half3 wd=lerp(S(_Wood,.24),S(_Wood,.07),far*.6)*half3(.62,.72,.52); half3 rk=lerp(S(_Rock,.12),S(_Rock,.03),far*.6); rk=lerp(rk,dot(rk,half3(.3,.6,.1))*half3(1.25,1.22,1.16),.72);
                half jag=(mic-.5)*.35*(1-far); half3 alb=g; alb=lerp(alb,wd,smoothstep(.25,.75,m.b+jag)); alb=lerp(alb,soil,smoothstep(.3,.7,m.r+jag)); half4 fm=SAMPLE_TEXTURE2D(_CityFarm,sampler_CityMask,(uv+1600)/3200); half4 fp=LOAD_TEXTURE2D_LOD(_CityFarm,clamp(int2((uv+1600)*.64+(mic-.5)*.5),0,2047),0); fm.gb=fp.gb; half fk=fm.b*3; half4 kw=saturate(1-abs(fk-half4(0,1,2,3))); half rows=.82+.18*sin((uv.x*.8+uv.y*.6)*5.2)*(1-far); half3 stub=half3(.47,.39,.20)*(.8+.4*mic)*rows; half3 till=soil*half3(.82,.76,.72)*rows; half3 cg=lerp(half3(.15,.27,.07),kw.x*half3(.56,.43,.18)+kw.y*half3(.34,.31,.12)+kw.z*half3(.40,.31,.15)+kw.w*half3(.55,.44,.08),smoothstep(.6,1,fm.g))*(.8+.4*mic); half3 fc=lerp(lerp(stub,till,smoothstep(.3,.7,fm.r)),cg,smoothstep(.03,.4,fm.g)*lerp(.65,.95,far)); alb=lerp(alb,fc,smoothstep(.3,.7,fm.a+jag*.5));
                half rw=smoothstep(.35,.7,m.g+jag); rw=max(rw,smoothstep(.72,.6,n.y)); alb=lerp(alb,rk,rw);
                half wet=_CityWet; alb*=1-.3*wet; half cap=smoothstep(172,205,i.wp.y+mac*24)*smoothstep(.55,.8,n.y);
                half sn=max(cap*.9,smoothstep(.5,.85,n.y+(mic-.5)*.3)*saturate(_CitySnow*1.7-(1-mic)*.6)); alb=lerp(alb,half3(.60,.63,.69)*lerp(.9,1.06,mic),sn);
                Light l=GetMainLight(TransformWorldToShadowCoord(i.wp)); half3 col=alb*(SampleSH(n)+l.color*(l.shadowAttenuation*saturate(dot(n,l.direction))));
                #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData=(InputData)0; inputData.positionWS=i.wp; inputData.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(i.p); uint pc=GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(pc)
                    Light q=GetAdditionalLight(lightIndex,i.wp); col+=q.color*(q.distanceAttenuation*saturate(dot(n,q.direction)*.85+.15))*alb;
                LIGHT_LOOP_END
                #endif
                return half4(MixFog(col,i.fog),1);
            }
            ENDHLSL
        }
        Pass{ Name "DepthOnly" Tags{"LightMode"="DepthOnly"} ColorMask R
            HLSLPROGRAM
            #pragma vertex vs
            #pragma fragment fs
            #include "CityCommon.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Grass_ST;
            CBUFFER_END
            float4 vs(float4 p:POSITION):SV_POSITION{ return TransformObjectToHClip(p.xyz); }
            half4 fs():SV_Target{ return 0; }
            ENDHLSL
        }
    }
}
