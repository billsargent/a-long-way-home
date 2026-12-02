Shader "City/Lit"
{
    Properties{
        [MainTexture]_BaseMap("Base",2D)="white"{}
        [MainColor]_BaseColor("Color",Color)=(1,1,1,1)
        [Normal]_BumpMap("Normal",2D)="bump"{}
        _Smoothness("Smoothness",Range(0,1))=0.25
        _Spec("Spec",Range(0,1))=0.15
        _Refl("Reflect",Range(0,1))=0
        _Emission("Emission (x texture)",Float)=0
        _NightEmission("Night emission",Float)=0
        _Indoor("Indoor",Range(0,1))=0
        _Cutoff("Cutoff",Range(0,1))=0.4
        _Wind("Wind",Float)=0
        _Paint("Car paint mask in alpha",Float)=0
        _PaintColor("Paint",Color)=(1,1,1,1)
        [Enum(UnityEngine.Rendering.CullMode)]_Cull("Cull",Float)=2
        [Toggle(_NORMALMAP)]_UseNormal("Normal map",Float)=0
        [Toggle(_ALPHATEST_ON)]_AlphaTest("Alpha test",Float)=0
    }
    SubShader{
        Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry"}
        HLSLINCLUDE
        #include "CityCommon.hlsl"
        TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
        TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);
        CBUFFER_START(UnityPerMaterial)
        float4 _BaseMap_ST; half4 _BaseColor; half4 _PaintColor; half _Paint,_Smoothness,_Spec,_Refl,_Emission,_NightEmission,_Indoor,_Cutoff,_Wind,_Cull,_UseNormal,_AlphaTest;
        CBUFFER_END
        float3 Windy(float3 wp, float3 os){
            float k=_Wind*saturate(os.y*0.25);
            wp.xz += k*0.12*float2(sin(_Time.y*1.3+wp.x*0.6+wp.y),cos(_Time.y*1.1+wp.z*0.7+wp.y));
            return wp;
        }
        ENDHLSL
        Pass{
            Name "ForwardLit" Tags{"LightMode"="UniversalForward"}
            Cull [_Cull]
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma shader_feature_local _NORMALMAP
            #pragma shader_feature_local_fragment _ALPHATEST_ON
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            struct A{float4 p:POSITION;float3 n:NORMAL;float4 t:TANGENT;float2 uv:TEXCOORD0;half4 c:COLOR;UNITY_VERTEX_INPUT_INSTANCE_ID};
            struct V{float4 p:SV_POSITION;float2 uv:TEXCOORD0;float3 wp:TEXCOORD1;half3 n:TEXCOORD2;half4 t:TEXCOORD3;half fog:TEXCOORD4;half4 c:COLOR;};
            V vert(A i){
                UNITY_SETUP_INSTANCE_ID(i);
                V o; float3 wp=TransformObjectToWorld(i.p.xyz);
                if(_Wind>0) wp=Windy(wp,i.p.xyz);
                o.wp=wp; o.p=TransformWorldToHClip(wp); o.n=TransformObjectToWorldNormal(i.n);
                o.t=half4(TransformObjectToWorldDir(i.t.xyz),i.t.w*GetOddNegativeScale());
                o.uv=TRANSFORM_TEX(i.uv,_BaseMap); o.fog=ComputeFogFactor(o.p.z); o.c=i.c; return o;
            }
            half4 frag(V i, bool front:SV_IsFrontFace):SV_Target{
                half4 b=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv);
                #ifdef _ALPHATEST_ON
                clip(b.a*_BaseColor.a-_Cutoff);
                #endif
                half3 alb=b.rgb*_BaseColor.rgb*i.c.rgb; alb*=lerp(half3(1,1,1),_PaintColor.rgb,b.a*_Paint);
                half3 n=SafeNormalize(i.n); if(!front) n=-n;
                #ifdef _NORMALMAP
                half3 tn=UnpackNormal(SAMPLE_TEXTURE2D(_BumpMap,sampler_BumpMap,i.uv));
                half3 bt=cross(n,i.t.xyz)*i.t.w;
                n=normalize(tn.x*i.t.xyz+tn.y*bt+tn.z*n);
                #endif
                half3 v=GetWorldSpaceNormalizeViewDir(i.wp);
                half gloss=exp2(_Smoothness*9+1);
                half lum=dot(b.rgb,half3(.3,.6,.1));
                half spec=_Spec*(0.4+lum);
                float4 sc=TransformWorldToShadowCoord(i.wp);
                Light m=GetMainLight(sc);
                half indoorUp=n.y*0.5+0.5;
                half3 amb=lerp(SampleSH(n),_CityIndoorAmb.rgb*lerp(0.72,1.12,indoorUp)*(1+0.10*n.x-0.07*n.z),_Indoor);
                half3 col=alb*amb;
                half ndl=saturate(dot(n,m.direction));
                half3 lc=m.color*(m.shadowAttenuation*ndl);
                #ifdef _ALPHATEST_ON
                lc=m.color*m.shadowAttenuation*saturate(dot(n,m.direction)*0.5+0.4)*0.9;
                #endif
                half3 h=SafeNormalize(m.direction+v);
                col+=lc*(alb+spec*pow(max(saturate(dot(n,h)),1e-4),gloss)*(1+_Smoothness*3));
                #if defined(_ADDITIONAL_LIGHTS)
                InputData inputData=(InputData)0; inputData.positionWS=i.wp; inputData.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(i.p);
                uint pc=GetAdditionalLightsCount();
                LIGHT_LOOP_BEGIN(pc)
                    Light l=GetAdditionalLight(lightIndex,i.wp);
                    half nl=saturate(dot(n,l.direction)*0.85+0.15);
                    half3 hh=SafeNormalize(l.direction+v);
                    col+=l.color*(l.distanceAttenuation*nl)*(alb+spec*pow(max(saturate(dot(n,hh)),1e-4),gloss));
                LIGHT_LOOP_END
                #endif
                if(_Refl>0){
                    half fr=0.06+0.94*pow(max(1-saturate(dot(n,v)),1e-4),5);
                    half3 rd=reflect(-v,n);
                    col=lerp(col,lerp(CitySky(rd),_CityIndoorAmb.rgb,_Indoor),_Refl*fr);
                }
                col+=alb*(_Emission+_NightEmission*_CityNight);
                col=min(max(col,0),24); // keeps one bad normal from blowing up bloom
                col=MixFog(col,i.fog);
                return half4(col,1);
            }
            ENDHLSL
        }
        Pass{
            Name "ShadowCaster" Tags{"LightMode"="ShadowCaster"}
            ColorMask 0 Cull [_Cull]
            HLSLPROGRAM
            #pragma vertex vs
            #pragma fragment fs
            #pragma shader_feature_local_fragment _ALPHATEST_ON
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            struct A{float4 p:POSITION;float3 n:NORMAL;float2 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
            struct V{float4 p:SV_POSITION;float2 uv:TEXCOORD0;};
            V vs(A i){UNITY_SETUP_INSTANCE_ID(i);V o;float3 wp=TransformObjectToWorld(i.p.xyz);if(_Wind>0)wp=Windy(wp,i.p.xyz);
                o.p=ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(wp,TransformObjectToWorldNormal(i.n),_LightDirection)));
                o.uv=TRANSFORM_TEX(i.uv,_BaseMap);return o;}
            half4 fs(V i):SV_Target{
                #ifdef _ALPHATEST_ON
                clip(SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv).a-_Cutoff);
                #endif
                return 0;}
            ENDHLSL
        }
        Pass{
            Name "DepthOnly" Tags{"LightMode"="DepthOnly"}
            ColorMask R Cull [_Cull]
            HLSLPROGRAM
            #pragma vertex vs
            #pragma fragment fs
            #pragma shader_feature_local_fragment _ALPHATEST_ON
            #pragma multi_compile_instancing
            struct A{float4 p:POSITION;float2 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
            struct V{float4 p:SV_POSITION;float2 uv:TEXCOORD0;};
            V vs(A i){UNITY_SETUP_INSTANCE_ID(i);V o;float3 wp=TransformObjectToWorld(i.p.xyz);if(_Wind>0)wp=Windy(wp,i.p.xyz);o.p=TransformWorldToHClip(wp);o.uv=TRANSFORM_TEX(i.uv,_BaseMap);return o;}
            half4 fs(V i):SV_Target{
                #ifdef _ALPHATEST_ON
                clip(SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv).a-_Cutoff);
                #endif
                return 0;}
            ENDHLSL
        }
    }
}
