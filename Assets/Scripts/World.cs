using System.Collections.Generic; using UnityEngine; using UnityEngine.Rendering;
/// Sun, sky, fog, indoor ambience and the pooled street/room lights.
public class DayNight : MonoBehaviour {
    public static DayNight I; public float hour=9.5f, minutesPerDay=24; public bool running=true; public Light sun; public Transform player; Light[] lamps=new Light[10], rooms=new Light[6];
    static readonly int Top=Shader.PropertyToID("_CitySkyTop"),Hor=Shader.PropertyToID("_CitySkyHor"),Gnd=Shader.PropertyToID("_CityGround"),Ind=Shader.PropertyToID("_CityIndoorAmb"),Nig=Shader.PropertyToID("_CityNight"),SD=Shader.PropertyToID("_CitySunDir"),SC=Shader.PropertyToID("_CitySunCol");
    Gradient top=G("05070F","0A1230",.0f, "0A1230",.22f,"4A5F95",.26f,"3F86D6",.36f,"3A82D8",.64f,"5C6FA6",.74f,"0C1434",.80f), hor=G("0B1020","141C38",.0f,"2A2A48",.22f,"F2A877",.26f,"C9DDF0",.36f,"CBDDEE",.64f,"F39A62",.745f,"1C2242",.81f), sunc=G("000000","8FA6D8",.0f,"8FA6D8",.22f,"FFB27A",.27f,"FFF1DA",.38f,"FFEED2",.62f,"FF9A58",.735f,"8FA6D8",.81f);
    static Gradient G(string _a,string c0,float t0,params object[] r){ var k=new List<GradientColorKey>{ new(City.Hex(c0),t0) }; for(int i=0;i<r.Length;i+=2) k.Add(new(City.Hex((string)r[i]),(float)r[i+1])); var g=new Gradient(); while(k.Count>8) k.RemoveAt(k.Count-1); g.SetKeys(k.ToArray(),new[]{new GradientAlphaKey(1,0)}); return g; }
    public float Night { get; private set; }
    public void Init(Transform pl,Light s){ I=this; player=pl; sun=s;
        for(int i=0;i<lamps.Length;i++) lamps[i]=L("lamp"+i,13,Color.white); for(int i=0;i<rooms.Length;i++) rooms[i]=L("room"+i,8.5f,Color.white);
        RenderSettings.skybox=Catalog.I.M("sky"); RenderSettings.ambientMode=AmbientMode.Trilight; RenderSettings.fog=true; RenderSettings.fogMode=FogMode.ExponentialSquared; RenderSettings.fogDensity=.0034f; Apply(); }
    Light L(string n,float range,Color c){ var l=new GameObject(n).AddComponent<Light>(); l.transform.SetParent(transform); l.type=LightType.Point; l.range=range; l.color=c; l.shadows=LightShadows.None; l.enabled=false; return l; }
    float next; void Update(){ if(running) hour=Mathf.Repeat(hour+Time.deltaTime*24/(minutesPerDay*60),24); Apply(); if(Time.time>next){ next=Time.time+.25f; Pool(); } }
    public void Apply(){ float t=hour/24; Color a=top.Evaluate(t),h=hor.Evaluate(t),s=sunc.Evaluate(t); float el=Mathf.Sin((t-.25f)*Mathf.PI*2); Night=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.16f,-.08f,el)); bool day=el>-.06f;
        float elev=day?Mathf.Max(6,el*58):35; float az=day?(t-.25f)*250-110:70; sun.transform.rotation=Quaternion.Euler(elev,az,0); sun.color=s; sun.intensity=day?Mathf.Lerp(.0f,1.75f,Mathf.InverseLerp(-.06f,.25f,el)):.16f; sun.shadowStrength=day?.92f:.6f;
        Shader.SetGlobalColor(Top,a.linear); Shader.SetGlobalColor(Hor,h.linear); Shader.SetGlobalColor(Gnd,Color.Lerp(City.Hex("6E6A63"),City.Hex("0A0B12"),Night).linear); Shader.SetGlobalFloat(Nig,Night); Shader.SetGlobalColor(Ind,(Color.Lerp(new Color(.66f,.62f,.56f),new Color(.40f,.35f,.30f),Night)).linear*1.35f); Shader.SetGlobalVector(SD,-sun.transform.forward); Shader.SetGlobalColor(SC,day?(s*Mathf.InverseLerp(-.06f,.1f,el)).linear:new Color(.35f,.4f,.5f)*.4f);
        RenderSettings.ambientSkyColor=Color.Lerp(a,h,.45f)*Mathf.Lerp(1.05f,1.5f,Night); RenderSettings.ambientEquatorColor=Color.Lerp(h*.72f,City.Hex("2A2A3C"),Night); RenderSettings.ambientGroundColor=Color.Lerp(City.Hex("6B6256"),City.Hex("1A1820"),Night); RenderSettings.fogColor=Color.Lerp(h,a,.15f); }
    void Pool(){ Vector3 p=player.position; var cam=Camera.main?Camera.main.transform.forward:Vector3.forward; var c=City.I;
        bool ln=Night>.25f&&!GameUI.Indoors; if(!ln) foreach(var l in lamps) l.enabled=false; else { var cand=new List<(float d,Vector3 v)>(); foreach(var v in c.lamps){ float d=(v-p).sqrMagnitude; if(d<55*55) cand.Add((d*(Vector3.Dot(v-p,cam)<-4?3f:1f),v)); } cand.Sort((x,y)=>x.d.CompareTo(y.d)); for(int i=0;i<lamps.Length;i++){ bool on=i<cand.Count; lamps[i].enabled=on; if(on){ lamps[i].transform.position=cand[i].v-Vector3.up*.2f; lamps[i].color=City.Hex("FFC98A"); lamps[i].intensity=26*Night; } } }
        Place best=null; float bd=14; foreach(var q in c.places){ if(!q.interior||!q.interior.activeSelf) continue; float d=q.Dist(p); if(d<bd){ bd=d; best=q; } }
        if(!best) foreach(var l in rooms) l.enabled=false; else { var lp=best.transform.InverseTransformPoint(p); var cand=new List<(float d,Vector3 v)>(); foreach(var v in best.lampPos) cand.Add(((v-lp).sqrMagnitude+Mathf.Abs(v.y-lp.y)*6,v)); cand.Sort((x,y)=>x.d.CompareTo(y.d)); for(int i=0;i<rooms.Length;i++){ bool on=i<cand.Count; rooms[i].enabled=on; if(on){ rooms[i].transform.position=best.transform.TransformPoint(cand[i].v); rooms[i].color=best.lampCol; rooms[i].intensity=4.4f; } } } }
}
/// Streams interiors by distance, swings doors, tracks which place you are in.
public class Streamer : MonoBehaviour {
    Transform pl; float next; public static Place Current; public System.Action<Place> onEnter; public static int MaxRooms=9; public static float Range=30;
    readonly List<Place> near=new();
    public void Init(Transform p)=>pl=p;
    void Update(){ var c=City.I; Vector3 p=pl.position;
        if(Time.time>next){ next=Time.time+.15f; near.Clear(); var cand=new List<(float d,Place q)>(); Vector3 f=Camera.main.transform.forward;
            foreach(var q in c.places){ float d=q.Dist(p); if(d<Range+6){ var to=q.worldBounds.center-p; bool behind=Vector3.Dot(to,f)<-12; bool back=q.transform.InverseTransformPoint(p).z>q.interiorDepth+1; float lim=Range+(q.interior.activeSelf?5:0); if(d<lim&&(!back||d<.5f)) cand.Add((d+(behind?14:0),q)); } if(d<16) near.Add(q); }
            cand.Sort((a,b)=>a.d.CompareTo(b.d)); var on=new HashSet<Place>(); for(int i=0;i<cand.Count&&i<MaxRooms;i++) on.Add(cand[i].q); foreach(var q in c.places) q.Show(on.Contains(q));
            Place now=null; foreach(var q in near) if(q.Contains(p)){ now=q; break; } if(now!=Current){ Current=now; GameUI.Indoors=now; if(now) onEnter?.Invoke(now); } }
        foreach(var q in near){ var l=q.transform.InverseTransformPoint(p); bool o=Mathf.Abs(l.x)<1.8f&&Mathf.Abs(l.z)<2.6f&&Mathf.Abs(l.y)<3; float was=q.open; q.open=Mathf.MoveTowards(q.open,o?1:0,Time.deltaTime*2.4f); if(was==0&&q.open>0) Sfx.At(q.transform.position+Vector3.up,"doorOpen_1",.5f,q.kind is "Apartment" or "Office"?null:"bell_01"); if(was>0&&q.open==0) Sfx.At(q.transform.position+Vector3.up,"doorClose_1",.45f); float e=Mathf.SmoothStep(0,1,q.open)*92; q.leaves[0].localEulerAngles=new(0,e,0); q.leaves[1].localEulerAngles=new(0,-e,0); if(q.open>0){ q.leaves[0].localEulerAngles=new(0,-e,0); q.leaves[1].localEulerAngles=new(0,e,0); } } }
}
public static class Sfx {
    static AudioSource[] src; static int k;
    public static void At(Vector3 p,string clip,float vol,string second=null){ if(src==null||!src[0]){ src=new AudioSource[8]; for(int i=0;i<8;i++){ var g=new GameObject("sfx"); src[i]=g.AddComponent<AudioSource>(); src[i].spatialBlend=1; src[i].minDistance=2; src[i].maxDistance=25; src[i].rolloffMode=AudioRolloffMode.Linear; } } var c=Catalog.I.Clip(clip); var s=src[k++%8]; s.transform.position=p; if(c) s.PlayOneShot(c,vol); if(second!=null){ var c2=Catalog.I.Clip(second); if(c2) s.PlayOneShot(c2,vol*.45f); } }
    public static void Ui(string clip,float vol=.5f){ var c=Catalog.I.Clip(clip); if(c&&Camera.main) AudioSource.PlayClipAtPoint(c,Camera.main.transform.position,vol); }
}
/// Procedural loops, so the build needs no large audio files.
public static class Synth {
    const int R=22050;
    static AudioClip Make(string n,float sec,System.Func<int,float> f,int fade=2000){ int N=(int)(sec*R); var d=new float[N+fade]; for(int i=0;i<d.Length;i++) d[i]=f(i); var o=new float[N]; for(int i=0;i<N;i++) o[i]=d[i]; for(int i=0;i<fade;i++){ float k=i/(float)fade; o[i]=d[i]*k+d[N+i]*(1-k); } var c=AudioClip.Create(n,N,1,R,false); c.SetData(o,0); return c; }
    public static AudioClip Engine(){ var r=new System.Random(1); float lp=0; return Make("engine",2,i=>{ float t=i/(float)R; lp+=((float)r.NextDouble()*2-1-lp)*.08f; return .35f*Mathf.Sin(t*2*Mathf.PI*55)+.2f*Mathf.Sin(t*2*Mathf.PI*110+Mathf.Sin(t*2*Mathf.PI*27.5f))+.1f*Mathf.Sin(t*2*Mathf.PI*165)+lp*.9f; }); }
    public static AudioClip CityBed(){ var r=new System.Random(2); float a=0,b=0; return Make("city",12,i=>{ float t=i/(float)R; float w=(float)r.NextDouble()*2-1; a+=(w-a)*.012f; b+=(w-b)*.11f; float sw=.6f+.25f*Mathf.Sin(t*2*Mathf.PI/6)+.15f*Mathf.Sin(t*2*Mathf.PI/4); return a*2.6f*sw+b*.05f; },8000); }
    public static AudioClip Birds(){ var r=new System.Random(3); int N=14*R; var ev=new List<(int s,float f0,float f1,int len,float v)>(); for(int k=0;k<26;k++){ int s=r.Next(N-R); int n=r.Next(2,6); float f=2300+r.Next(2400); for(int j=0;j<n;j++) ev.Add((s+j*(1500+r.Next(900)),f+r.Next(-200,200),f+r.Next(-700,900),900+r.Next(900),.05f+.12f*(float)r.NextDouble())); } var o=new float[N]; foreach(var e in ev){ float ph=0; for(int i=0;i<e.len&&e.s+i<N;i++){ float k=i/(float)e.len; ph+=2*Mathf.PI*Mathf.Lerp(e.f0,e.f1,k)/R; o[e.s+i]+=Mathf.Sin(ph)*Mathf.Sin(k*Mathf.PI)*e.v; } } var c=AudioClip.Create("birds",N,1,R,false); c.SetData(o,0); return c; }
    public static AudioClip Crickets(){ return Make("crickets",4,i=>{ float t=i/(float)R; float g=Mathf.Clamp01(Mathf.Sin(t*2*Mathf.PI*1.5f)*2-.6f)*(.5f+.5f*Mathf.Sin(t*2*Mathf.PI*32)); return Mathf.Sin(t*2*Mathf.PI*4200)*g*.06f; },200); }
    public static AudioClip Room(){ var r=new System.Random(4); float a=0; return Make("room",5,i=>{ float t=i/(float)R; a+=((float)r.NextDouble()*2-1-a)*.02f; return a*.7f+.02f*Mathf.Sin(t*2*Mathf.PI*120); }); }
    /// Soft shop music: slow electric-piano chords and a wandering melody. seed picks the tune.
    public static AudioClip Music(int seed){ var r=new System.Random(seed); int[][] prog={new[]{0,4,7,11},new[]{9,12,16,19},new[]{5,9,12,16},new[]{7,11,14,17}}; int shift=r.Next(-4,4); float beat=.62f+.14f*(float)r.NextDouble(); int bars=8; int N=(int)(bars*4*beat*R); var o=new float[N];
        void Note(float at,int semi,float len,float v,bool soft){ float f=220*Mathf.Pow(2,(semi+shift)/12f); int s=(int)(at*R),L=(int)(len*R); for(int i=0;i<L;i++){ int q=(s+i)%N; float t=i/(float)R; float env=Mathf.Min(1,t*(soft?25:90))*Mathf.Exp(-t*(soft?1.1f:2.6f)); o[q]+=v*env*(Mathf.Sin(2*Mathf.PI*f*t)+.35f*Mathf.Sin(4*Mathf.PI*f*t)*Mathf.Exp(-t*3)+.12f*Mathf.Sin(6*Mathf.PI*f*t)*Mathf.Exp(-t*6)); } }
        int[] scale={0,2,4,7,9,12,14,16}; for(int b=0;b<bars;b++){ var ch=prog[(b+seed%2*2)%4]; foreach(var n in ch) Note(b*4*beat,n,4*beat*1.3f,.055f,true); Note(b*4*beat,ch[0]-12,3*beat,.10f,true); Note((b*4+2.5f)*beat,ch[0]-12,1.4f*beat,.07f,true); for(int q=0;q<8;q++) if(r.NextDouble()<.38) Note((b*4+q*.5f)*beat,scale[r.Next(scale.Length)]+12,1.6f,.05f,false); }
        var c=AudioClip.Create("music"+seed,N,1,R,false); c.SetData(o,0); return c; }
}
public class Ambience : MonoBehaviour {
    AudioSource city,birds,crick,room,music; readonly AudioClip[] tunes=new AudioClip[4]; int want=-1; public static float MusicVol=.55f;
    AudioSource S(AudioClip c){ var a=gameObject.AddComponent<AudioSource>(); a.clip=c; a.loop=true; a.volume=0; a.playOnAwake=false; if(c) a.Play(); return a; }
    public void Init(){ city=S(Synth.CityBed()); birds=S(Synth.Birds()); crick=S(Synth.Crickets()); room=S(Synth.Room()); music=S(null); for(int i=0;i<4;i++) tunes[i]=Synth.Music(11+i*7); }
    public void Play(int i){ want=i%4; music.clip=tunes[want]; music.Play(); }
    void Update(){ var d=DayNight.I; if(!d) return; bool ind=GameUI.Indoors; float k=1-Mathf.Exp(-3*Time.deltaTime), n=d.Night; void V(AudioSource a,float v)=>a.volume=Mathf.Lerp(a.volume,v,k); V(city,ind?.10f:.42f); V(birds,ind?.02f:.35f*(1-n)); V(crick,ind?0:.3f*n); V(room,ind?.3f:0); var p=Streamer.Current; bool m=p&&!(p.kind is "Library" or "Gallery" or "Office" or "Bank" or "Laundry"); if(m){ int t=Mathf.Abs(p.seed)%4; if(music.clip==null||(want<0&&music.clip!=tunes[t])){ music.clip=tunes[t]; music.Play(); } if(p.kind=="Apartment"&&want<0) m=false; } else if(!p) want=-1; V(music,m?MusicVol*.5f:0); }
}
