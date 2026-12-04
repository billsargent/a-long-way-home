// Country ground: grass, soil, rock and woodland floor blended by a map.
Shader "City/Terrain"
{
    Properties{ _Grass("Grass",2D)="white"{} _Soil("Soil",2D)="white"{} _Rock("Rock",2D)="white"{} _Wood("Wood",2D)="white"{} _Grass2("Meadow",2D)="white"{} _Sand("Sand",2D)="white"{} _Snow("Snow",2D)="white"{} _Scree("Scree",2D)="white"{} _Leaf("Leaves",2D)="white"{} }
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
            TEXTURE2D(_Grass); SAMPLER(sampler_Grass); TEXTURE2D(_Soil); TEXTURE2D(_Rock); TEXTURE2D(_Wood); TEXTURE2D(_Grass2); TEXTURE2D(_Sand); TEXTURE2D(_Snow); TEXTURE2D(_Scree); TEXTURE2D(_Leaf); TEXTURE2D(_CityMask); TEXTURE2D(_CityFarm); SAMPLER(sampler_CityMask);
            CBUFFER_START(UnityPerMaterial)
            float4 _Grass_ST;
            CBUFFER_END
            struct A{float4 p:POSITION;float3 n:NORMAL;};
            struct V{float4 p:SV_POSITION;float3 wp:TEXCOORD0;half3 n:TEXCOORD1;half fog:TEXCOORD2;};
            V vert(A i){ V o; o.wp=TransformObjectToWorld(i.p.xyz); o.p=TransformWorldToHClip(o.wp); o.n=TransformObjectToWorldNormal(i.n); o.fog=ComputeFogFactor(o.p.z); return o; }
            #define S(t,s) SAMPLE_TEXTURE2D_GRAD(t,sampler_Grass,uv*(s),dx*(s),dy*(s)).rgb
            #define SR(t,s) SAMPLE_TEXTURE2D_GRAD(t,sampler_Grass,ur*(s),rx*(s),ry*(s)).rgb
            half Lum(half3 c){ return dot(c,half3(.3,.6,.1)); }
            // Pasture patchwork, the same cells CountryGreen.cs plants hedges round.
            float2 Parcel(float2 p){ return float2(p.x*.934+p.y*.358,p.y*.934-p.x*.358)/132; }
            half4 frag(V i):SV_Target{
                float2 uv=i.wp.xz; half3 n=normalize(i.n); half4 m=SAMPLE_TEXTURE2D(_CityMask,sampler_CityMask,(uv+1600)/float2(5600,3200));
                float dist=distance(i.wp,_WorldSpaceCameraPos); half far=saturate(dist/160); float2 dx=ddx(uv),dy=ddy(uv),ur=float2(uv.x*.8-uv.y*.6,uv.x*.6+uv.y*.8),rx=ddx(ur),ry=ddy(ur);
                half mac=ValueNoise(uv*.013)*.6+ValueNoise(uv*.051)*.4; half mic=ValueNoise(uv*.9); half big=ValueNoise(uv*.0041+9);
                half3 g1=lerp(S(_Grass,.28),SR(_Grass,.061),.35+.5*far); g1=lerp(g1,half3(.26,.27,.13),saturate((dist-90)/420)*.75); half3 g=g1*half3(.50,.76,.40)*1.12; g*=lerp(half3(.80,.95,.84),half3(1.22,1.10,.86),mac)*lerp(.88,1.1,big); g=lerp(g,Lum(g)*half3(.82,1.02,.56),far*.25);
                half dry=smoothstep(.45,.72,ValueNoise(uv*.0092+31)*.55+mac*.3+mic*.15); half3 g2=lerp(S(_Grass2,.16),SR(_Grass2,.043),.3+.5*far); g2=lerp(g2,half3(.29,.25,.155),saturate((dist-120)/500)*.7); g=lerp(g,g2*half3(.98,1.08,.84),dry*.75);
                g=SeasonGrass(g); { float2 pc=Parcel(uv+6*(float2(mac,big)-.5)),id=floor(pc),pf=frac(pc); float ph=Hash21(id+17); half on=step(.42,ph)*(1-smoothstep(.15,.4,m.b))*step(uv.x,2900)*smoothstep(.965,.985,n.y)*(1-smoothstep(45,60,i.wp.y)); float k=frac(ph*37.7); float2 ed=min(pf,1-pf); half in_=smoothstep(.012,.03,min(ed.x,ed.y)); half3 t=k<.28?half3(1.08,1.06,.84):k<.5?half3(.80,.98,.72):k<.7?half3(1.16,1.10,.90):k<.85?half3(.92,1.12,.66):half3(1.1,.98,.92); half mow=1+.06*sin((k<.5?pf.x:pf.y)*132*.9)*step(.5,frac(ph*91))*(1-far*.6); g*=lerp(half3(1,1,1),lerp(half3(.62,.68,.55),t*mow,in_),on); }
                half3 soil=S(_Soil,.22)*half3(.92,.86,.78); half beach=step(3060,uv.x); half fur=.8+.2*sin((uv.x+uv.y*.0)*4.2); soil*=lerp(1,fur,saturate(m.r*1.4-.4)*(1-far)); if(beach>.5){ half3 sd=lerp(S(_Sand,.21),SR(_Sand,.05),.35+.4*far); half wl=smoothstep(.5,-1.1,i.wp.y); soil=sd*half3(1.12,1.0,.80)*lerp(1,.62,wl)*(.94+.12*mac); } else if(uv.x<-800){ soil=lerp(soil,S(_Scree,.19)*half3(.85,.8,.72),.55*smoothstep(.35,.65,mac)); }
                half3 wd=lerp(S(_Wood,.24),SR(_Wood,.07),far*.6)*half3(.62,.72,.52); half3 lf=lerp(S(_Leaf,.2),SR(_Leaf,.06),far*.6); wd=lerp(wd,lf*half3(.80,.82,.62),smoothstep(.35,.65,ValueNoise(uv*.037+5)*.6+mic*.4)); wd=lerp(wd,g*.8,.30*smoothstep(.45,.8,mac));
                half3 rk=0; half rw=smoothstep(.35,.7,m.g+(mic-.5)*.35*(1-far)); rw=max(rw,smoothstep(.72,.6,n.y));
                if(rw>.01){ // cliffs take their texture from the side, so nothing stretches
                    float3 q=i.wp; float2 ux=float2(q.z,q.y)*.055,uz=float2(q.x,q.y)*.055; float3 qx=ddx(q),qy=ddy(q); half3 w=pow(abs(n),4); w/=w.x+w.y+w.z; half3 side=SAMPLE_TEXTURE2D_GRAD(_Rock,sampler_Grass,ux,qx.zy*.055,qy.zy*.055).rgb*w.x+SAMPLE_TEXTURE2D_GRAD(_Rock,sampler_Grass,uz,qx.xy*.055,qy.xy*.055).rgb*w.z; half3 fl=lerp(S(_Rock,.12),SR(_Rock,.03),far*.6);
                    rk=side+fl*w.y; half3 grey=Lum(rk)*half3(1.14,1.09,1.02); rk=lerp(rk,grey,.72)*lerp(.86,1.16,ValueNoise(uv*.02+i.wp.y*.03)); rk*=.94+.10*sin(i.wp.y*.33+mac*9); half sc=smoothstep(.70,.86,n.y)*smoothstep(.3,.6,mac+mic*.2); rk=lerp(rk,lerp(S(_Scree,.16),SR(_Scree,.04),far*.6)*half3(.92,.88,.80),sc*.8); }
                half jag=(mic-.5)*.35*(1-far); half3 alb=g; alb=lerp(alb,wd,smoothstep(.25,.75,m.b+jag)); alb=lerp(alb,soil,smoothstep(.3,.7,m.r+jag)); half4 fm=SAMPLE_TEXTURE2D(_CityFarm,sampler_CityMask,(uv+1600)/3200); half4 fp=LOAD_TEXTURE2D_LOD(_CityFarm,clamp(int2((uv+1600)*.64+(mic-.5)*.5),0,2047),0); fm.gb=fp.gb; half fk=fm.b*3; half4 kw=saturate(1-abs(fk-half4(0,1,2,3))); half rows=.82+.18*sin((uv.x*.8+uv.y*.6)*5.2)*(1-far); half3 stub=half3(.47,.39,.20)*(.8+.4*mic)*rows; half3 till=soil*half3(.82,.76,.72)*rows; half3 cg=lerp(half3(.15,.27,.07),kw.x*half3(.56,.43,.18)+kw.y*half3(.34,.31,.12)+kw.z*half3(.40,.31,.15)+kw.w*half3(.55,.44,.08),smoothstep(.6,1,fm.g))*(.8+.4*mic); half3 fc=lerp(lerp(stub,till,smoothstep(.3,.7,fm.r)),cg,smoothstep(.03,.4,fm.g)*lerp(.65,.95,far)); alb=lerp(alb,fc,smoothstep(.3,.7,fm.a+jag*.5));
                alb=lerp(alb,rk,rw);
                half wet=_CityWet; alb*=1-.3*wet; half cap=smoothstep(172,205,i.wp.y+mac*24)*smoothstep(.55,.8,n.y);
                half sn=max(cap*.9,smoothstep(.5,.85,n.y+(mic-.5)*.3)*saturate(_CitySnow*1.7-(1-mic)*.6)); if(sn>.01) alb=lerp(alb,half3(.60,.63,.69)*lerp(.9,1.06,mic)*lerp(1,Lum(lerp(S(_Snow,.13),SR(_Snow,.031),.5))/.52,.55),sn);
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
