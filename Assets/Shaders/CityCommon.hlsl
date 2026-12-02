#ifndef CITY_COMMON
#define CITY_COMMON
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
// Time-of-day globals, driven by DayNight.cs
half4 _CitySkyTop, _CitySkyHor, _CityGround, _CityIndoorAmb;
half _CityNight;
half3 CitySky(half3 r){
    half3 up = lerp(_CitySkyHor.rgb,_CitySkyTop.rgb,saturate(r.y*1.6));
    return r.y>0? up : lerp(_CitySkyHor.rgb,_CityGround.rgb,saturate(-r.y*5));
}
float Hash21(float2 p){ p=frac(p*float2(123.34,456.21)); p+=dot(p,p+45.32); return frac(p.x*p.y); }
#endif
