// A patch of grass and crops that follows the camera. Height and kind come from the country maps.
Shader "City/Grass"
{
    SubShader{
        Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry+10"}
        Pass{
            Tags{"LightMode"="UniversalForward"} Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #include "CityCommon.hlsl"
            TEXTURE2D_FLOAT(_CityHeight); TEXTURE2D(_CityMask); TEXTURE2D(_CityFarm); SAMPLER(sampler_CityMask); SAMPLER(sampler_linear_clamp); float _CityWind; float4 _GrassTile; // size, fade start, fade end
            CBUFFER_START(UnityPerMaterial)
            float4 _Dummy;
            CBUFFER_END
            struct A{float4 p:POSITION;float4 d:TEXCOORD0;}; // p.xz in 0..1 tile, d: side offset x,z  up 0..1  random
            struct V{float4 p:SV_POSITION;half3 c:TEXCOORD0;half fog:TEXCOORD1;float3 wp:TEXCOORD2;};
            V vert(A i){ V o; float T=_GrassTile.x; float2 cam=_WorldSpaceCameraPos.xz; float2 b=i.p.xz*T; b=b+floor((cam-b)/T+.5)*T;
                float2 hv=(b+1600)/5; float2 hf=frac(hv); int2 hi=(int2)floor(hv); hi=clamp(hi,0,int2(1119,639));
                float a0=LOAD_TEXTURE2D_LOD(_CityHeight,hi,0).r,b0=LOAD_TEXTURE2D_LOD(_CityHeight,hi+int2(1,0),0).r,c0=LOAD_TEXTURE2D_LOD(_CityHeight,hi+int2(0,1),0).r,d0=LOAD_TEXTURE2D_LOD(_CityHeight,hi+int2(1,1),0).r;
                float y=hf.x+hf.y<1?a0+(b0-a0)*hf.x+(c0-a0)*hf.y:d0+(c0-d0)*(1-hf.x)+(b0-d0)*(1-hf.y);
                half4 m=SAMPLE_TEXTURE2D_LOD(_CityMask,sampler_CityMask,(b+1600)/float2(5600,3200),0); float D=distance(b,cam); float fade=1-smoothstep(_GrassTile.y,_GrassTile.z,D); float rnd=i.d.w;
                half4 fm=LOAD_TEXTURE2D_LOD(_CityFarm,clamp(int2((b+1600)*.64),0,2047),0); float kd=round(fm.b*3), on=step(.5,fm.a); float crop=smoothstep(.004,.02,fm.g)*on; float4 kw=float4(kd==0,kd==1,kd==2,kd==3); float ripe=smoothstep(.7,1,fm.g), corn=crop*max(kw.y,kw.w), grass=1-on;
                float ht=grass*m.a*(1.1+.9*rnd)*step(.06,m.a); ht+=crop*dot(kw,float4(.95,2.2,.62,1.75))*(.06+.94*fm.g)*(.8+.3*rnd)*lerp(1,step(.35,frac(rnd*17.3)),corn); ht+=on*(1-crop)*(1-step(.5,fm.r))*.16*(.5+rnd); ht*=fade; float wd=lerp(1,2.4,max(corn,crop*kw.z));
                float up=i.d.z; float bend=up*up; float t=_Time.y*(1.2+.5*_CityWind); float2 sway=float2(sin(t+b.x*.35+b.y*.2),cos(t*.8+b.y*.4))*.12*_CityWind*bend*ht;
                float3 w=float3(b.x,y,b.y); w.xz+=i.d.xy*wd*(1-up*.85)*step(.01,ht)+sway+i.d.xy*up*wd*1.5*ht; w.y+=up*ht;
                o.wp=w; o.p=TransformWorldToHClip(w); o.fog=ComputeFogFactor(o.p.z);
                half mac=ValueNoise(b*.013)*.6+ValueNoise(b*.051)*.4; half3 g=lerp(half3(.13,.20,.045),half3(.30,.33,.09),mac*.7+rnd*.3); half3 cg=lerp(half3(.15,.30,.06),half3(.11,.24,.05),kw.y); cg=lerp(cg,kw.x*half3(.60,.45,.17)+kw.y*half3(.42,.36,.13)+kw.z*half3(.44,.33,.15)+kw.w*half3(.20,.27,.06),ripe); cg=lerp(cg,half3(.95,.66,.06),kw.w*step(.72,up)*smoothstep(.45,.75,fm.g)); g=lerp(g,cg,crop); g=lerp(g,half3(.55,.45,.22),on*(1-crop)); float fl=grass*step(.985,frac(rnd*91.7))*step(.8,up); g=lerp(g,lerp(half3(.85,.75,.2),half3(.75,.6,.85),step(.5,frac(rnd*31))),fl);
                g=SeasonGrass(g); g*=lerp(.45,1.1,up); g=lerp(g,half3(.6,.63,.68),_CitySnow*.8*up); g*=1-.25*_CityWet; Light l=GetMainLight(); o.c=g*(SampleSH(half3(0,1,0))+l.color*saturate(l.direction.y*.8+.12)); return o; }
            half4 frag(V i):SV_Target{
                Light l=GetMainLight(TransformWorldToShadowCoord(i.wp)); half3 c=i.c*lerp(.45,1,l.shadowAttenuation); return half4(MixFog(c,i.fog),1); }
            ENDHLSL
        }
    }
}
