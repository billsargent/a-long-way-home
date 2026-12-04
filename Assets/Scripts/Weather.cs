using System.Collections.Generic; using UnityEngine;
/// Weather: picks a state, blends toward it, and feeds sky, shading, precipitation, sound, grip and people.
public class Weather : MonoBehaviour {
    public static Weather I; public enum Kind { Clear,Cloudy,Rain,Storm,Fog,Snow }
    public static readonly string[] Names={"Clear","Cloudy","Rain","Storm","Fog","Snow"};
    public Kind kind; public int choice=-1; // -1 automatic
    public float overcast,rain,snowfall,fog,wet,snow,wind,flash; float next,bolt=6,thunderAt=-1,thunderVol; Vector3 off; Mesh mesh; Material mat; AudioSource rainA,windA,boom; AudioLowPassFilter lpf; System.Random rng;
    public static float Overcast=>I?I.overcast:0; public static float Rain=>I?I.rain:0;
    /// Artificial dusk: lamps and shop lights come on under heavy cloud.
    public static float Gloom=>I?Mathf.Max(I.rain*.36f,Mathf.Max(I.fog*.28f,I.snowfall*.2f)):0;
    /// 1 on dry road, lower when wet or snowy.
    public static float Grip=>I?Mathf.Min(1-.28f*I.wet,1-.45f*I.snow):1;
    static readonly int Wet=Shader.PropertyToID("_CityWet"),Rn=Shader.PropertyToID("_CityRain"),Sn=Shader.PropertyToID("_CitySnow"),Oc=Shader.PropertyToID("_CityOvercast"),Po=Shader.PropertyToID("_PrecipOff"),Pv=Shader.PropertyToID("_PrecipVel"),Pn=Shader.PropertyToID("_PrecipNear"),Wi=Shader.PropertyToID("_CityWind");
    public void Init(){ I=this; rng=new System.Random(System.Environment.TickCount); choice=PlayerPrefs.GetInt("weather",-1); kind=choice>=0?(Kind)choice:Roll(); next=Hold(); Snap();
        const int N=3600; var v=new Vector3[N*4]; var u=new Vector2[N*4]; var t=new int[N*6]; var r=new System.Random(4); for(int i=0;i<N;i++){ var s=new Vector3((float)r.NextDouble(),(float)r.NextDouble(),(float)r.NextDouble()); for(int k=0;k<4;k++){ v[i*4+k]=s; u[i*4+k]=new(k>1?1:0,k==1||k==2?1:0); } int b=i*4; t[i*6]=b; t[i*6+1]=b+1; t[i*6+2]=b+2; t[i*6+3]=b; t[i*6+4]=b+2; t[i*6+5]=b+3; }
        mesh=new Mesh{ vertices=v,uv=u,triangles=t,bounds=new Bounds(Vector3.zero,Vector3.one*2000) }; mat=new Material(Resources.Load<Shader>("CityPrecip"));
        AudioSource S(string n,AudioClip c){ var g=new GameObject(n); g.transform.SetParent(transform); var a=g.AddComponent<AudioSource>(); a.clip=c; a.loop=c!=null; a.volume=0; a.spatialBlend=0; if(c) a.Play(); return a; }
        rainA=S("rain",Synth.Rain()); lpf=rainA.gameObject.AddComponent<AudioLowPassFilter>(); lpf.cutoffFrequency=22000; windA=S("wind",Synth.Wind()); boom=S("thunder",null); boom.clip=Synth.Thunder(); }
    // Odds per season, out of 100, for clear, cloudy, rain, storm, fog and snow.
    static readonly int[][] Odds={ new[]{38,22,22,6,8,4}, new[]{55,20,12,9,4,0}, new[]{30,24,22,8,14,2}, new[]{26,24,8,3,11,28} };
    Kind Roll(){ var o=Odds[Season.Current]; int q=rng.Next(100); for(int i=0;i<o.Length;i++){ q-=o[i]; if(q<0) return (Kind)i; } return Kind.Clear; }
    float Hold()=>2.5f+(float)rng.NextDouble()*4.5f; // game hours
    public void Choose(int c){ choice=c; PlayerPrefs.SetInt("weather",c); if(c>=0) kind=(Kind)c; else { kind=Roll(); next=Hold(); } if(GameUI.I) GameUI.I.Toast(c<0?"Weather: changing on its own":"Weather: "+Names[c]); }
    public void Cycle(){ Choose(((int)kind+1)%6); }
    void Targets(out float oc,out float ra,out float sf,out float fo,out float wi){ oc=kind switch{ Kind.Clear=>0,Kind.Cloudy=>.6f,Kind.Fog=>.75f,Kind.Storm=>1,_=>.9f }; ra=kind==Kind.Rain?.6f:kind==Kind.Storm?1:0; sf=kind==Kind.Snow?1:0; fo=kind==Kind.Fog?1:0; wi=kind==Kind.Storm?1:kind==Kind.Snow?.45f:kind==Kind.Rain?.3f:kind==Kind.Cloudy?.2f:.1f; }
    /// Jumps straight to the current state.
    public void Snap(){ Targets(out overcast,out rain,out snowfall,out fog,out wind); wet=rain>0?1:0; snow=snowfall; }
    float lastHour=-1;
    void Update(){ float dt=Time.deltaTime; var d=DayNight.I; if(lastHour>=0&&choice<0){ next-=Mathf.Repeat(d.hour-lastHour,24); if(next<=0){ next=Hold(); kind=Roll(); } } lastHour=d.hour;
        Targets(out var oc,out var ra,out var sf,out var fo,out var wi); overcast=Mathf.MoveTowards(overcast,oc,dt/14); bool ready=overcast>oc-.3f; rain=Mathf.MoveTowards(rain,ready?ra:0,dt/10); snowfall=Mathf.MoveTowards(snowfall,ready?sf:0,dt/10); fog=Mathf.MoveTowards(fog,fo,dt/16); wind=Mathf.MoveTowards(wind,wi,dt/10);
        wet=Mathf.MoveTowards(wet,rain>.05f?1:snow>.05f&&snowfall<.05f?.6f:0,dt/(rain>.05f?18:75)); snow=Mathf.MoveTowards(snow,snowfall>.1f?1:0,dt/(snowfall>.1f?45:rain>.1f?20:80));
        if(kind==Kind.Storm&&rain>.6f){ bolt-=dt; if(bolt<=0){ bolt=5+(float)rng.NextDouble()*13; flash=1; thunderAt=Time.time+.5f+(float)rng.NextDouble()*2.6f; thunderVol=.75f-(thunderAt-Time.time)*.15f; } }
        flash=Mathf.Max(0,flash-dt*2.6f); if(thunderAt>0&&Time.time>thunderAt){ thunderAt=-1; boom.pitch=.8f+(float)rng.NextDouble()*.35f; boom.PlayOneShot(boom.clip,thunderVol*(GameUI.Indoors?.5f:1)); boom.volume=1; }
        Shader.SetGlobalFloat(Wet,wet); Shader.SetGlobalFloat(Rn,rain); Shader.SetGlobalFloat(Sn,snow); Shader.SetGlobalFloat(Oc,overcast); Shader.SetGlobalFloat(Wi,1+wind*3);
        bool ind=GameUI.Indoors; float k=1-Mathf.Exp(-3*dt); rainA.volume=Mathf.Lerp(rainA.volume,rain*(ind?.22f:.5f),k); lpf.cutoffFrequency=Mathf.Lerp(lpf.cutoffFrequency,ind||(Drivable.Current&&Drivable.Current.Cockpit)?900:14000,k); windA.volume=Mathf.Lerp(windA.volume,Mathf.Max(0,wind-.2f)*(ind?.08f:.42f),k);
        bool sn=snowfall>rain; float amt=sn?snowfall:rain; if(amt<=.01f||!Camera.main) return; var vel=sn?new Vector3(.5f+wind,-1.5f,.3f):new Vector3(wind*2.4f,-11f,wind*1.1f); off+=vel*dt; mat.renderQueue=3030;
        Shader.SetGlobalVector(Po,new Vector4(off.x,off.y,off.z,sn?amt:amt*.95f)); Shader.SetGlobalVector(Pv,new Vector4(vel.x,vel.y,vel.z,sn?1:0)); Shader.SetGlobalFloat(Pn,Drivable.Current&&Drivable.Current.Cockpit?3.2f:.5f);
        Graphics.DrawMesh(mesh,Matrix4x4.identity,mat,0,null,0,null,false,false); }
}
/// An umbrella in a pedestrian's right hand; the arm is posed to hold it.
public class Umbrella : MonoBehaviour {
    Transform up,lo,hand,canopy; float open; public SkinnedMeshRenderer body; float threshold; static readonly string[] Cols={"23262B","1E2E4A","7A1F27","2E5A44","C9A227","5B5F66","8C3B6B"};
    public static void Give(GameObject g,SkinnedMeshRenderer sr,int i){ Transform F(string n){ foreach(var t in g.GetComponentsInChildren<Transform>()) if(t.name.EndsWith(n)) return t; return null; } var a=F("R UpperArm"); var b=F("R Forearm"); var c=F("R Hand"); if(!a||!b||!c) return; var u=g.AddComponent<Umbrella>(); u.up=a; u.lo=b; u.hand=c; u.body=sr; u.threshold=.12f+(i%5)*.07f; var k=new GameObject("umbrella"); k.transform.SetParent(g.transform,false); u.canopy=k.transform; var mk=new MeshKit(); var col=City.Hex(Cols[i%Cols.Length]); mk.Cyl("xmetal",new(0,-.12f,0),.011f,.011f,1.0f,City.Hex("2A2A2C"),5);
        for(int s=0;s<8;s++){ float a0=s*Mathf.PI/4,a1=(s+1)*Mathf.PI/4; Vector3 P(float an,float r,float y)=>new(Mathf.Cos(an)*r,y,Mathf.Sin(an)*r); var top=new Vector3(0,.9f,0); var m0=P(a0,.34f,.83f); var m1=P(a1,.34f,.83f); var e0=P(a0,.56f,.66f); var e1=P(a1,.56f,.66f); var dk=col*(s%2==0?1:.9f); dk.a=1; mk.Quad("xwhite",m0,top,top+Vector3.up*.001f,m1,dk); mk.Quad("xwhite",m1,top,top+Vector3.up*.001f,m0,dk*.6f); mk.Quad("xwhite",e0,m0,m1,e1,dk); mk.Quad("xwhite",e1,m1,m0,e0,dk*.6f); } mk.Build(k.transform,false); foreach(var r in k.GetComponentsInChildren<MeshRenderer>()) r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off; k.SetActive(false); }
    static void Aim(Transform b,Transform c,Vector3 dir,float w){ var cur=c.position-b.position; b.rotation=Quaternion.Slerp(Quaternion.identity,Quaternion.FromToRotation(cur,dir),w)*b.rotation; }
    void LateUpdate(){ open=Mathf.MoveTowards(open,Weather.Rain>threshold?1:0,Time.deltaTime*1.4f); bool on=open>.01f&&body.enabled; if(canopy.gameObject.activeSelf!=on) canopy.gameObject.SetActive(on); if(!on) return; var f=transform.forward; var r=transform.right; Aim(up,lo,-Vector3.up*.85f+f*.4f-r*.05f,open); Aim(lo,hand,Vector3.up*.75f+f*.6f-r*.35f,open); canopy.position=hand.position+Vector3.up*.02f; canopy.rotation=Quaternion.Euler(5,transform.eulerAngles.y,0); float s=Mathf.Max(.05f,open); canopy.localScale=new(s,Mathf.Lerp(.7f,1,open),s); }
}
