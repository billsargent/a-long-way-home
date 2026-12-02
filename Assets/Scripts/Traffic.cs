using System.Collections.Generic; using UnityEngine;
/// Signal phases: one approach is green at a time, so turning traffic never conflicts.
public class Signal : MonoBehaviour {
    const float Cycle=8f, Yellow=2f; int dir,ix,iz; MeshRenderer[] lamps=new MeshRenderer[3]; int shown=-1; static readonly MaterialPropertyBlock pb=null;
    static Mesh quad; static Material[] on,off;
    /// 0 green, 1 yellow, 2 red. dir = travel direction of the car.
    public static int State(int dir,int x,int z){ float t=Time.time+((x*3+z*5)%4)*2.6f; int ph=(int)(t/Cycle)%4; if(ph!=dir) return 2; return t%Cycle>Cycle-Yellow?1:0; }
    public void Init(int d,int x,int z){ dir=d; ix=x; iz=z;
        if(on==null||!on[0]){ on=new Material[3]; off=new Material[3]; var sh=Catalog.I.M("xemis"); Color[] c={new(.15f,1f,.45f),new(1f,.75f,.1f),new(1f,.15f,.1f)}; for(int i=0;i<3;i++){ on[i]=new Material(sh); on[i].SetColor("_BaseColor",c[i]); on[i].SetFloat("_Emission",2.2f); on[i].SetFloat("_NightEmission",1.2f); off[i]=new Material(sh); var k=c[i]*.16f; k.a=1; off[i].SetColor("_BaseColor",k); off[i].SetFloat("_Emission",0); off[i].SetFloat("_NightEmission",.1f);} }
        for(int i=0;i<3;i++){ var g=GameObject.CreatePrimitive(PrimitiveType.Sphere); if(Application.isPlaying) Destroy(g.GetComponent<Collider>()); else DestroyImmediate(g.GetComponent<Collider>()); g.transform.SetParent(transform,false); g.transform.localPosition=new(-5.2f,4.43f+i*.32f,-.15f); g.transform.localScale=new(.25f,.25f,.1f); lamps[i]=g.GetComponent<MeshRenderer>(); lamps[i].shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off; lamps[i].sharedMaterial=off[i]; } }
    void Update(){ int s=State(dir,ix,iz); if(s==shown) return; shown=s; for(int i=0;i<3;i++) lamps[i].sharedMaterial=i==s?on[i]:off[i]; }
}
public class Traffic : MonoBehaviour {
    public static Traffic I; public Transform player;
    class Car { public Transform t; public int x,z,d; public float s,v,max; public bool turning; public Vector3 p0,p1,p2; public float tl,tt; public int nd; public float len; public Transform[] wheels; public float stuck; public Vector3 pos,fwd; public AudioSource au; public float idle; }
    readonly List<Car> cars=new(); AudioSource[] pool; AudioClip engine;
    public int Count=34; const float Lane=1.9f, Seg=City.Pitch-2*Stop, Stop=City.RoadH+4.2f;
    public struct Dyn { public Vector3 p; }
    static Vector3 V(int d){ var q=City.Dir(d); return new(q.x,0,q.y); }
    static Vector3 R(int d){ var q=City.Dir(d); return new(q.y,0,-q.x); }
    static bool In(int x,int z)=>x>=0&&z>=0&&x<=City.N&&z<=City.N;
    static Vector3 Node(int x,int z)=>new(City.Street(x),0,City.Street(z));
    /// Point on the lane leaving node (x,z) in direction d, s metres past the intersection box.
    static Vector3 P(int x,int z,int d,float s)=>Node(x,z)+V(d)*(Stop+s)+R(d)*Lane;
    public void Init(Transform pl){
        I=this; player=pl; string[] names={"SimpleCarHigh","SimpleCarShort","SimpleCarHigh","SimpleCarShort","BasicCar","Taxi","SimpleCarHigh","CopCar","Ambulance","SimpleCarShort","Taxi"}; var rng=new System.Random(5);
        for(int i=0;i<Count;i++){ string n=i%12==7?"Bus":names[i%names.Length]; var c=new Car(); c.t=Make(n,i,transform); c.len=n=="Bus"?9.5f:n=="Ambulance"?5.2f:4.2f; c.max=8f+(float)rng.NextDouble()*3; Place(c,rng); cars.Add(c); }
        foreach(var pk in City.I.parked){ var t=Make(names[rng.Next(5)],rng.Next(100),transform); t.position=pk[0]; t.rotation=Quaternion.LookRotation(pk[1]); var b=t.gameObject.AddComponent<BoxCollider>(); b.center=new(0,.8f,0); b.size=new(1.9f,1.6f,4.1f); }
        engine=Synth.Engine(); pool=new AudioSource[3]; for(int i=0;i<3;i++){ var a=new GameObject("engine"+i).AddComponent<AudioSource>(); a.transform.SetParent(transform); a.clip=engine; a.loop=true; a.spatialBlend=1; a.minDistance=3; a.maxDistance=35; a.rolloffMode=AudioRolloffMode.Linear; a.volume=0; a.dopplerLevel=.4f; a.Play(); pool[i]=a; }
    }
    static Transform Make(string n,int i,Transform par){
        var it=Catalog.I.Get(n); var root=new GameObject(n); root.transform.SetParent(par,false); var g=Instantiate(it.prefab,root.transform);
        if(n=="Bus"){ g.transform.localScale=Vector3.one*2.25f; g.transform.localEulerAngles=new(0,-90,0); }
        else if(n=="Ambulance") g.transform.localScale=Vector3.one*.9f;
        else if(n.StartsWith("SimpleCar")||n=="BasicCar"){ g.transform.localScale=Vector3.one*.97f; var m=Catalog.I.M("car"+(i*5+i/3)%8); foreach(var r in g.GetComponentsInChildren<MeshRenderer>()) if(!r.name.ToLower().Contains("wheel")) r.sharedMaterial=m; }
        foreach(var r in g.GetComponentsInChildren<MeshRenderer>()) r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.On;
        // head and tail lights + contact shadow
        var mk=new MeshKit(); Vector3 sz=n=="Bus"?new(2.5f,1,9.2f):new(1.9f,1,n=="Ambulance"?5.1f:4f); mk.Blob(new(0,.01f,0),sz.x+1.0f,sz.z+1.2f);
        foreach(var s in new[]{-.62f,.62f}){ mk.Box("xemis",new(s*sz.x/1.9f,.68f,sz.z/2-.02f),new(.26f,.13f,.06f),new(1,.95f,.8f),63); mk.Box("xemis",new(s*sz.x/1.9f,.72f,-sz.z/2+.02f),new(.24f,.12f,.06f),new(1,.08f,.05f),63); }
        mk.Build(root.transform,false); return root.transform; }
    void Place(Car c,System.Random r){ for(int k=0;k<60;k++){ c.x=r.Next(City.N+1); c.z=r.Next(City.N+1); c.d=r.Next(4); var q=City.Dir(c.d); if(!In(c.x+q.x,c.z+q.y)) continue; c.s=(float)r.NextDouble()*(Seg-8); c.pos=P(c.x,c.z,c.d,c.s); bool ok=true; foreach(var o in cars) if(o!=c&&(o.pos-c.pos).sqrMagnitude<150) ok=false; if(player&&(player.position-c.pos).sqrMagnitude<400&&cars.Count>=Count) ok=false; if(ok) break; } c.turning=false; c.v=0; c.fwd=V(c.d); c.t.position=c.pos; c.t.rotation=Quaternion.LookRotation(c.fwd); c.stuck=0; }
    readonly System.Random rr=new(9);
    void Update(){
        float dt=Mathf.Min(Time.deltaTime,.05f); Vector3 pp=player.position;
        foreach(var c in cars){
            float want=c.max, look=3f+c.v*.9f+c.v*c.v*.06f;
            // obstacles ahead
            float gap=999; foreach(var o in cars){ if(o==c) continue; var dv=o.pos-c.pos; if(dv.sqrMagnitude>900) continue; float f=Vector3.Dot(dv,c.fwd); if(f<=0) continue; float lat=Mathf.Abs(dv.x*c.fwd.z-dv.z*c.fwd.x); if(lat>2.1f) continue; float face=Vector3.Dot(o.fwd,c.fwd); if(face<-.4f) continue; gap=Mathf.Min(gap,f-(c.len+o.len)*.5f); }
            gap=Mathf.Min(gap,Ahead(c,pp,1.6f)); if(Peds.I) foreach(var q in Peds.I.positions) gap=Mathf.Min(gap,Ahead(c,q,1.35f));
            if(gap<look+2) want=Mathf.Min(want,Mathf.Max(0,(gap-2f)*.9f));
            if(!c.turning){ var q=City.Dir(c.d); int nx=c.x+q.x,nz=c.z+q.y; float rem=Seg-c.s-c.len*.5f; if(Signal.State(c.d,nx,nz)!=0&&rem<look+6&&rem>-.5f&&!(Signal.State(c.d,nx,nz)==1&&rem<4&&c.v>5)) want=Mathf.Min(want,Mathf.Max(0,rem-.4f)*.9f); else if(rem<14) want=Mathf.Min(want,6.5f); } else want=Mathf.Min(want,5.5f);
            c.v=Mathf.MoveTowards(c.v,want,(want<c.v?11f:3.2f)*dt); float step=c.v*dt; if(want<.1f&&c.v<.15f) c.v=0;
            if(c.v<.1f) c.stuck+=dt; else c.stuck=0;
            if(c.turning){ c.tt+=step/c.tl; float t=Mathf.Clamp01(c.tt); c.pos=Vector3.Lerp(Vector3.Lerp(c.p0,c.p1,t),Vector3.Lerp(c.p1,c.p2,t),t); var dr=Vector3.Lerp(c.p1-c.p0,c.p2-c.p1,t); if(dr.sqrMagnitude>.01f) c.fwd=dr.normalized; if(c.tt>=1){ c.turning=false; var q=City.Dir(c.d); c.x+=q.x; c.z+=q.y; c.d=c.nd; c.s=0; } }
            else { c.s+=step; c.pos=P(c.x,c.z,c.d,c.s); c.fwd=V(c.d); if(c.s>=Seg){ var q=City.Dir(c.d); int nx=c.x+q.x,nz=c.z+q.y; int[] opt={c.d,c.d,(c.d+1)&3,(c.d+3)&3}; int nd=-1; for(int k=0;k<14;k++){ int o=opt[rr.Next(4)]; var e=City.Dir(o); if(In(nx+e.x,nz+e.y)){ nd=o; break; } } if(nd<0) for(int o=0;o<4;o++){ var e=City.Dir(o); if(o!=((c.d+2)&3)&&In(nx+e.x,nz+e.y)) nd=o; }
                c.nd=nd; c.turning=true; c.tt=0; c.p0=P(c.x,c.z,c.d,Seg); c.p2=P(nx,nz,nd,0); c.p1=nd==c.d?(c.p0+c.p2)*.5f:Node(nx,nz)+R(c.d)*Lane+R(nd)*Lane; if(nd!=c.d){ c.p1=Node(nx,nz)+R(c.d)*Lane+R(nd)*Lane; c.tl=((c.p1-c.p0).magnitude+(c.p2-c.p1).magnitude)*.82f; } else c.tl=(c.p2-c.p0).magnitude; } }
            float far=(c.pos-pp).sqrMagnitude; if((far>150*150||c.stuck>45)&&far>80*80) Place(c,rr);
            c.t.SetPositionAndRotation(c.pos,Quaternion.Slerp(c.t.rotation,Quaternion.LookRotation(c.fwd),1-Mathf.Exp(-12*dt)));
        }
        // nearest engines
        for(int i=0;i<pool.Length;i++){ Car best=null; float bd=1600; foreach(var c in cars){ float m=(c.pos-pp).sqrMagnitude; bool used=false; for(int j=0;j<i;j++) if((pool[j].transform.position-c.pos-Vector3.up).sqrMagnitude<.5f) used=true; if(!used&&m<bd){ bd=m; best=c; } } if(best!=null){ pool[i].transform.position=best.pos+Vector3.up; pool[i].pitch=.65f+best.v*.07f; pool[i].volume=Mathf.Lerp(pool[i].volume,(.12f+best.v*.02f)*(GameUI.Indoors?.3f:1),.1f); } else pool[i].volume*=.9f; }
    }
    float Ahead(Car c,Vector3 p,float w){ var dv=p-c.pos; if(dv.sqrMagnitude>400||Mathf.Abs(dv.y)>2.5f) return 999; float f=Vector3.Dot(dv,c.fwd); if(f<=0) return 999; float lat=Mathf.Abs(dv.x*c.fwd.z-dv.z*c.fwd.x); return lat<w?f-c.len*.5f-.6f:999; }
}
/// Pedestrians walk the sidewalk ring of each block and cross with the signals.
public class Peds : MonoBehaviour {
    public static Peds I; Transform player; public readonly List<Vector3> positions=new(); public int Count=46;
    class P { public Transform t; public Animator a; public int bx,bz,k,px,pz,pk; public Vector3 from,to; public float v,off; public bool cross; public int crossDir,cx,cz; public bool waiting; public float pause; public SkinnedMeshRenderer sr; }
    readonly List<P> l=new(); System.Random r=new(77); float Fr()=>(float)r.NextDouble();
    const float H=(City.Pitch-City.RoadH*2)/2-2.4f;
    static Vector3 Corner(int bx,int bz,int k){ float cx=City.Street(bx)+City.Pitch/2,cz=City.Street(bz)+City.Pitch/2; float sx=k is 1 or 2?1:-1, sz=k is 2 or 3?1:-1; return new(cx+sx*H,City.CurbH,cz+sz*H); } // 0 SW 1 SE 2 NE 3 NW
    public void Init(Transform pl){ I=this; player=pl; for(int i=0;i<Count;i++){ var p=new P(); var g=Instantiate(Catalog.I.people[i%2],transform); p.t=g.transform; p.a=g.GetComponentInChildren<Animator>(); p.sr=g.GetComponentInChildren<SkinnedMeshRenderer>(); p.sr.sharedMaterial=Catalog.I.M("ped"+((i%2==0?new[]{0,1,3,4,5,7,8,9,11}[i/2%9]:new[]{2,6,10,2,6,10}[i/2%6]))); p.t.localScale=Vector3.one*(.95f+Fr()*.12f); p.v=.85f+Fr()*.4f; p.off=(Fr()-.5f)*2f; var bl=new MeshKit(); bl.Blob(Vector3.zero,.95f,.95f); bl.Build(p.t,false); Spawn(p,0); l.Add(p); positions.Add(p.t.position); } }
    void Spawn(P p,float minD){ for(int q=0;q<40;q++){ p.bx=r.Next(City.N); p.bz=r.Next(City.N); p.k=r.Next(4); p.px=p.bx; p.pz=p.bz; p.pk=p.k; p.from=Corner(p.bx,p.bz,p.k); int nk=(p.k+(r.Next(2)==0?1:3))&3; p.to=Corner(p.bx,p.bz,nk); p.k=nk; var pos=Vector3.Lerp(p.from,p.to,Fr()); p.cross=false; p.waiting=false; float d=(pos-player.position).magnitude; if(d>minD&&d<105){ p.t.position=pos; Face(p,1); return; } } p.t.position=Vector3.Lerp(p.from,p.to,Fr()); }
    Vector3 Side(P p){ var d=(p.to-p.from).normalized; return new Vector3(d.z,0,-d.x)*p.off*.5f; }
    void Face(P p,float k){ var d=p.to+Side(p)-p.t.position; d.y=0; if(d.sqrMagnitude>.01f) p.t.rotation=Quaternion.Slerp(p.t.rotation,Quaternion.LookRotation(d),k); }
    void Next(P p){ p.from=Corner(p.bx,p.bz,p.k); if(r.NextDouble()<.4){ // cross to a neighbouring block at this corner
            bool alongX=r.Next(2)==0; int dx=alongX?(p.k is 1 or 2?1:-1):0, dz=alongX?0:(p.k is 2 or 3?1:-1); int nx=p.bx+dx,nz=p.bz+dz; if(nx>=0&&nz>=0&&nx<City.N&&nz<City.N){ // street node at this corner
                p.cx=p.bx+(p.k is 1 or 2?1:0); p.cz=p.bz+(p.k is 2 or 3?1:0);
                // crossing in x walks over the arm that runs along z. cars arriving on that arm travel toward the node.
                p.crossDir=alongX?(p.k is 2 or 3?2*0+2:0):(p.k is 1 or 2?3:1); p.crossDir=alongX?(p.k is 2 or 3?0:2):(p.k is 1 or 2?1:3);
                p.bx=nx; p.bz=nz; p.k=alongX?(p.k==1?0:p.k==0?1:p.k==2?3:2):(p.k==3?0:p.k==0?3:p.k==2?1:2); p.to=Corner(nx,nz,p.k); p.cross=true; p.waiting=true; return; } }
        int nk=(p.k+(r.Next(2)==0?1:3))&3; var to=Corner(p.bx,p.bz,nk); if(p.px==p.bx&&p.pz==p.bz&&nk==p.pk){ nk=(nk+2)&3; to=Corner(p.bx,p.bz,nk); } p.px=p.bx; p.pz=p.bz; p.pk=p.k; p.k=nk; p.to=to; p.cross=false; }
    void Update(){ float dt=Mathf.Min(Time.deltaTime,.05f); Vector3 pp=player.position;
        for(int i=0;i<l.Count;i++){ var p=l[i]; float v=p.v;
            if(p.waiting){ // arm nearest this corner: cars approaching the node from our side of it, travelling opposite
                int d=(p.crossDir+2)&3; if(Signal.State(d,p.cx,p.cz)==2&&Signal.State(p.crossDir,p.cx,p.cz)==2) p.waiting=false; else v=0; }
            var to=p.to+Side(p)*(p.cross?.5f:1f); var dv=to-p.t.position; dv.y=0; if(dv.magnitude<.5f){ Next(p); dv=p.to-p.t.position; dv.y=0; }
            var f=p.t.forward; var pd=pp-p.t.position; pd.y=0; if(pd.sqrMagnitude<1.4f&&Vector3.Dot(pd.normalized,f)>.5f) v=0;
            if(p.pause>0){ p.pause-=dt; v=0; } else if(Fr()<.0006f) p.pause=2+Fr()*5;
            if(v>0) Face(p,1-Mathf.Exp(-6*dt)); var pos=p.t.position+(v>0?dv.normalized*v*dt:Vector3.zero);
            float gx=Mathf.Abs(Mathf.Repeat(pos.x+City.Half+City.Pitch/2,City.Pitch)-City.Pitch/2),gz=Mathf.Abs(Mathf.Repeat(pos.z+City.Half+City.Pitch/2,City.Pitch)-City.Pitch/2); float ty=gx<City.RoadH||gz<City.RoadH?0:City.CurbH; pos.y=Mathf.MoveTowards(pos.y,ty,dt*1.2f);
            p.t.position=pos; positions[i]=pos; float dist=(pos-pp).magnitude; if(dist>110) Spawn(p,45);
            bool vis=dist<75; if(p.sr.enabled!=vis) p.sr.enabled=vis; p.a.enabled=vis; if(vis){ p.a.SetFloat("speed",v); p.a.SetFloat("rate",p.v/(.75f*p.t.localScale.x)); } p.sr.shadowCastingMode=dist<25?UnityEngine.Rendering.ShadowCastingMode.On:UnityEngine.Rendering.ShadowCastingMode.Off; } }
}
