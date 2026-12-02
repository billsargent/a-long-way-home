using System.Collections.Generic; using UnityEngine;
/// Signal phases: one approach is green at a time, so turning traffic never conflicts.
public class Signal : MonoBehaviour {
    const float Green=7.5f, Yellow=2f, WalkTime=12f, Total=Green*4+WalkTime; int dir,ix,iz; MeshRenderer[] lamps=new MeshRenderer[3]; int shown=-1; static readonly MaterialPropertyBlock pb=null;
    static Mesh quad; static Material[] on,off;
    /// 0 green, 1 yellow, 2 red. dir = travel direction of the car.
    static float T(int x,int z)=>Mathf.Repeat(Time.time+((x*3+z*5)%4)*4.1f,Total);
    public static int State(int dir,int x,int z){ float t=T(x,z); if(t>=Green*4||(int)(t/Green)!=dir) return 2; return t%Green>Green-Yellow?1:0; }
    /// All traffic is held: pedestrians may step off now (only early on, so they clear the road in time).
    public static bool Walk(int x,int z){ float t=T(x,z)-Green*4; return t>1.2f&&t<3.2f; }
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
        I=this; player=pl; lampGroups.Clear(); string[] names={"Hatchback","Prius_Hybrid","SUV","Hatchback","Pickup","Taxi","Prius_Hybrid","Hatchback","Bus","Prius_Hybrid","Taxi","Pickup","SUV","Hatchback","Ambulance"}; var rng=new System.Random(5);
        for(int i=0;i<Count;i++){ string n=i==14?"Ambulance":names[i%14]; var c=new Car(); c.t=Make(n,i,transform,out c.len,out c.wheels); { var bx=c.t.gameObject.AddComponent<BoxCollider>(); var sz=Catalog.I.vehicles.Find(x=>x.name==c.t.name).size; bx.center=new(0,sz.y*.5f+.1f,0); bx.size=new(sz.x*.82f,sz.y-.2f,sz.z*.96f); } c.max=8f+(float)rng.NextDouble()*3; Place(c,rng); cars.Add(c); }
        foreach(var pk in City.I.parked){ int q=rng.Next(5); var t=Make(q==0?"Pickup":q==1?"SUV":q<4?"Hatchback":"Prius_Hybrid",rng.Next(100),transform,out _,out _,true); t.position=pk[0]; t.rotation=Quaternion.LookRotation(pk[1]); var b=t.gameObject.AddComponent<BoxCollider>(); b.center=new(0,.8f,0); b.size=new(1.9f,1.6f,4.4f); }
        foreach(var g in lampGroups) g.SetActive(false);
        engine=Synth.Engine(); pool=new AudioSource[3]; for(int i=0;i<3;i++){ var a=new GameObject("engine"+i).AddComponent<AudioSource>(); a.transform.SetParent(transform); a.clip=engine; a.loop=true; a.spatialBlend=1; a.minDistance=3; a.maxDistance=35; a.rolloffMode=AudioRolloffMode.Linear; a.volume=0; a.dopplerLevel=.4f; a.Play(); pool[i]=a; }
    }
    static Transform Make(string n,int i,Transform par,out float len,out Transform[] wheels,bool parkedCar=false){
        bool taxi=n=="Taxi"; if(taxi) n="Prius_Hybrid"; var v=Catalog.I.vehicles.Find(x=>x.name==n); var root=new GameObject(n); root.transform.SetParent(par,false); var g=Instantiate(v.prefab,root.transform); len=v.size.z; var pm=taxi?v.taxi:v.paints[(i*7+i/3)%v.paints.Count]; var wl=new List<Transform>();
        foreach(var r in g.GetComponentsInChildren<MeshRenderer>()) if(r.name=="body") r.sharedMaterial=pm; else if(r.name.Contains("teering")||r.name.Contains("nterior")) r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        foreach(Transform t in g.transform) if(t.name=="wheelpivot") wl.Add(t); wheels=wl.ToArray();
        var mk=new MeshKit(); mk.Blob(new(0,.01f,0),v.size.x+.7f,v.size.z+.9f);
        if(taxi){ mk.Box("xemis",new(0,v.size.y+.06f,0),new(.62f,.15f,.24f),new(1,.82f,.3f),63); }
        mk.Build(root.transform,false); if(parkedCar) return root.transform; var lamp=new GameObject("lamps"); lamp.transform.SetParent(root.transform,false); lampGroups.Add(lamp);
        foreach(var s in new[]{-1f,1f}){ var f=v.front; var b=v.rear; mk.Box("xemis",new(s*f.x,f.y,f.z-.005f),new(.24f,.09f,.05f),new(1,.95f,.82f),63); mk.Box("xemis",new(s*b.x,b.y,b.z+.005f),new(.2f,.1f,.05f),new(.75f,.04f,.03f),63); }
        { float z=v.front.z; mk.Quad("beam",new(-2.2f,.03f,z),new(-2.2f,.03f,z+11),new(2.2f,.03f,z+11),new(2.2f,.03f,z),Color.white,new Rect(0,0,1,1)); }
        mk.Build(lamp.transform,false); return root.transform; }
    void Place(Car c,System.Random r){ for(int k=0;k<60;k++){ c.x=r.Next(City.N+1); c.z=r.Next(City.N+1); c.d=r.Next(4); var q=City.Dir(c.d); if(!In(c.x+q.x,c.z+q.y)) continue; c.s=(float)r.NextDouble()*(Seg-8); c.pos=P(c.x,c.z,c.d,c.s); bool ok=true; foreach(var o in cars) if(o!=c&&(o.pos-c.pos).sqrMagnitude<150) ok=false; if(player&&(player.position-c.pos).sqrMagnitude<400&&cars.Count>=Count) ok=false; if(ok) break; } c.turning=false; c.v=0; c.fwd=V(c.d); c.t.position=c.pos; c.t.rotation=Quaternion.LookRotation(c.fwd); c.stuck=0; }
    static readonly List<GameObject> lampGroups=new(); bool lit;
    readonly System.Random rr=new(9);
    void Update(){
        float dt=Mathf.Min(Time.deltaTime,.05f); Vector3 pp=player.position;
        foreach(var c in cars){
            float want=c.max, look=3f+c.v*.9f+c.v*c.v*.06f;
            // obstacles ahead
            float gap=999; foreach(var o in cars){ if(o==c) continue; var dv=o.pos-c.pos; if(dv.sqrMagnitude>900) continue; float f=Vector3.Dot(dv,c.fwd); if(f<=0) continue; float lat=Mathf.Abs(dv.x*c.fwd.z-dv.z*c.fwd.x); if(lat>2.1f) continue; float face=Vector3.Dot(o.fwd,c.fwd); if(face<-.4f) continue; gap=Mathf.Min(gap,f-(c.len+o.len)*.5f); }
            gap=Mathf.Min(gap,PathGap(c,pp,look)); if(Peds.I) foreach(var q in Peds.I.positions) gap=Mathf.Min(gap,PathGap(c,q,look));
            if(gap<look+2) want=gap<2.1f?0:Mathf.Min(want,(gap-2f)*.9f);
            if(!c.turning){ var q=City.Dir(c.d); int nx=c.x+q.x,nz=c.z+q.y; float rem=Seg-c.s-c.len*.5f; if(Signal.State(c.d,nx,nz)!=0&&rem<look+6&&rem>-.5f&&!(Signal.State(c.d,nx,nz)==1&&rem<4&&c.v>5)) want=Mathf.Min(want,Mathf.Max(0,rem-.4f)*.9f); else if(rem<14) want=Mathf.Min(want,6.5f); } else want=Mathf.Min(want,5.5f);
            c.v=Mathf.MoveTowards(c.v,want,(want<c.v?(gap<3?22f:11f):3.2f)*dt); float step=c.v*dt; if(want<.1f&&c.v<.15f) c.v=0;
            if(c.v<.1f) c.stuck+=dt; else c.stuck=0;
            if(c.turning){ c.tt+=step/c.tl; float t=Mathf.Clamp01(c.tt); c.pos=Vector3.Lerp(Vector3.Lerp(c.p0,c.p1,t),Vector3.Lerp(c.p1,c.p2,t),t); var dr=Vector3.Lerp(c.p1-c.p0,c.p2-c.p1,t); if(dr.sqrMagnitude>.01f) c.fwd=dr.normalized; if(c.tt>=1){ c.turning=false; var q=City.Dir(c.d); c.x+=q.x; c.z+=q.y; c.d=c.nd; c.s=0; } }
            else { c.s+=step; c.pos=P(c.x,c.z,c.d,c.s); c.fwd=V(c.d); if(c.s>=Seg){ var q=City.Dir(c.d); int nx=c.x+q.x,nz=c.z+q.y; int[] opt={c.d,c.d,(c.d+1)&3,(c.d+3)&3}; int nd=-1; for(int k=0;k<14;k++){ int o=opt[rr.Next(4)]; var e=City.Dir(o); if(In(nx+e.x,nz+e.y)){ nd=o; break; } } if(nd<0) for(int o=0;o<4;o++){ var e=City.Dir(o); if(o!=((c.d+2)&3)&&In(nx+e.x,nz+e.y)) nd=o; }
                c.nd=nd; c.turning=true; c.tt=0; c.p0=P(c.x,c.z,c.d,Seg); c.p2=P(nx,nz,nd,0); c.p1=nd==c.d?(c.p0+c.p2)*.5f:Node(nx,nz)+R(c.d)*Lane+R(nd)*Lane; if(nd!=c.d){ c.p1=Node(nx,nz)+R(c.d)*Lane+R(nd)*Lane; c.tl=((c.p1-c.p0).magnitude+(c.p2-c.p1).magnitude)*.82f; } else c.tl=(c.p2-c.p0).magnitude; } }
            if(c.wheels!=null){ float sp=step/.33f*Mathf.Rad2Deg; foreach(var w in c.wheels) w.Rotate(sp,0,0,Space.Self); }
            float far=(c.pos-pp).sqrMagnitude; if((far>150*150||c.stuck>110)&&far>80*80) Place(c,rr);
            c.t.SetPositionAndRotation(c.pos,Quaternion.Slerp(c.t.rotation,Quaternion.LookRotation(c.fwd),1-Mathf.Exp(-12*dt)));
        }
        bool n=DayNight.I.Night>.15f; if(n!=lit||Time.frameCount<3){ lit=n; foreach(var g in lampGroups) if(g) g.SetActive(n); }
        // nearest engines
        for(int i=0;i<pool.Length;i++){ Car best=null; float bd=1600; foreach(var c in cars){ float m=(c.pos-pp).sqrMagnitude; bool used=false; for(int j=0;j<i;j++) if((pool[j].transform.position-c.pos-Vector3.up).sqrMagnitude<.5f) used=true; if(!used&&m<bd){ bd=m; best=c; } } if(best!=null){ pool[i].transform.position=best.pos+Vector3.up; pool[i].pitch=.65f+best.v*.07f; pool[i].volume=Mathf.Lerp(pool[i].volume,(.12f+best.v*.02f)*(GameUI.Indoors?.3f:1),.1f); } else pool[i].volume*=.9f; }
    }
    /// Where the car's centre will be after d more metres, following its turn.
    Vector3 PathPoint(Car c,float d){ if(!c.turning) return c.pos+c.fwd*d; float rem=(1-c.tt)*c.tl; if(d<rem){ float t=c.tt+d/c.tl; return Vector3.Lerp(Vector3.Lerp(c.p0,c.p1,t),Vector3.Lerp(c.p1,c.p2,t),t); } return c.p2+V(c.nd)*(d-rem); }
    /// Free distance before someone on the road is in the car's path.
    float PathGap(Car c,Vector3 p,float look){ var dv=p-c.pos; float reach=c.len*.5f+look+3; if(dv.x*dv.x+dv.z*dv.z>reach*reach) return 999; if(Mathf.Abs(p.y)>2.5f) return 999;
        float gx=Mathf.Abs(Mathf.Repeat(p.x+City.Half+City.Pitch/2,City.Pitch)-City.Pitch/2),gz=Mathf.Abs(Mathf.Repeat(p.z+City.Half+City.Pitch/2,City.Pitch)-City.Pitch/2); if(gx>City.RoadH+.5f&&gz>City.RoadH+.5f) return 999;
        float w=c.len>8?2.0f:1.75f; for(float d=c.len*.5f-.2f;d<reach;d+=.6f){ var q=PathPoint(c,d)-p; if(q.x*q.x+q.z*q.z<w*w) return Mathf.Max(0,d-c.len*.5f+.6f); } return 999; }
}
/// Pedestrians walk the sidewalk ring of each block and cross with the signals.
public class Peds : MonoBehaviour {
    public static Peds I; Transform player; public readonly List<Vector3> positions=new(); public int Count=46;
    class P { public Transform t; public Animator a; public int bx,bz,k,px,pz,pk; public Vector3 from,to; public float v,off,cur; public bool cross; public int cx,cz; public bool waiting; public float pause; public SkinnedMeshRenderer sr; public Catalog.Motion walk,idle; public int st=-1; }
    readonly List<P> l=new(); System.Random r=new(77); float Fr()=>(float)r.NextDouble();
    const float H=(City.Pitch-City.RoadH*2)/2-2.4f;
    static Vector3 Corner(int bx,int bz,int k){ float cx=City.Street(bx)+City.Pitch/2,cz=City.Street(bz)+City.Pitch/2; float sx=k is 1 or 2?1:-1, sz=k is 2 or 3?1:-1; return new(cx+sx*H,City.CurbH,cz+sz*H); } // 0 SW 1 SE 2 NE 3 NW
    public void Init(Transform pl){ I=this; player=pl; for(int i=0;i<Count;i++){ var p=new P(); var g=Catalog.I.Spawn(i,transform,false,"walk",r,out p.walk); Destroy(g.GetComponent<Loop>()); p.t=g.transform; p.a=g.GetComponent<Animator>(); p.sr=g.GetComponentInChildren<SkinnedMeshRenderer>(); var il=Catalog.I.Motions(Catalog.I.people[i%Catalog.I.people.Count].female,"idle"); p.idle=il[r.Next(il.Count)]; p.t.localScale=Vector3.one*(.96f+Fr()*.07f); p.v=p.walk.speed*(.92f+Fr()*.2f); p.off=.35f+Fr()*1.3f; var cc=g.AddComponent<CapsuleCollider>(); cc.center=new(0,.9f,0); cc.height=1.75f; cc.radius=.26f; var bl=new MeshKit(); bl.Blob(Vector3.zero,.95f,.95f); bl.Build(p.t,false); Spawn(p,0); l.Add(p); positions.Add(p.t.position); } }
    void Spawn(P p,float minD){ for(int q=0;q<40;q++){ p.bx=r.Next(City.N); p.bz=r.Next(City.N); p.k=r.Next(4); p.px=p.bx; p.pz=p.bz; p.pk=p.k; p.from=Corner(p.bx,p.bz,p.k); int nk=(p.k+(r.Next(2)==0?1:3))&3; p.to=Corner(p.bx,p.bz,nk); p.k=nk; var pos=Vector3.Lerp(p.from,p.to,Fr()); p.cross=false; p.waiting=false; float d=(pos-player.position).magnitude; bool clear=true; foreach(var o in l) if(o!=p&&(o.t.position-pos).sqrMagnitude<2.2f) clear=false; if(clear&&d>minD&&d<105){ p.t.position=pos; p.cur=0; Face(p,1); return; } } p.t.position=Vector3.Lerp(p.from,p.to,Fr()); }
    Vector3 Side(P p){ var d=(p.to-p.from).normalized; return new Vector3(d.z,0,-d.x)*p.off*.5f; }
    void Face(P p,float k){ var d=p.to+Side(p)-p.t.position; d.y=0; if(d.sqrMagnitude>.01f) p.t.rotation=Quaternion.Slerp(p.t.rotation,Quaternion.LookRotation(d),k); }
    void Next(P p){ p.from=Corner(p.bx,p.bz,p.k); if(r.NextDouble()<.4){ // cross to a neighbouring block at this corner
            bool alongX=r.Next(2)==0; int dx=alongX?(p.k is 1 or 2?1:-1):0, dz=alongX?0:(p.k is 2 or 3?1:-1); int nx=p.bx+dx,nz=p.bz+dz; if(nx>=0&&nz>=0&&nx<City.N&&nz<City.N){ // street node at this corner
                p.cx=p.bx+(p.k is 1 or 2?1:0); p.cz=p.bz+(p.k is 2 or 3?1:0);
                p.bx=nx; p.bz=nz; p.k=alongX?(p.k==1?0:p.k==0?1:p.k==2?3:2):(p.k==3?0:p.k==0?3:p.k==2?1:2); p.to=Corner(nx,nz,p.k); p.cross=true; p.waiting=true; return; } }
        int nk=(p.k+(r.Next(2)==0?1:3))&3; var to=Corner(p.bx,p.bz,nk); if(p.px==p.bx&&p.pz==p.bz&&nk==p.pk){ nk=(nk+2)&3; to=Corner(p.bx,p.bz,nk); } p.px=p.bx; p.pz=p.bz; p.pk=p.k; p.k=nk; p.to=to; p.cross=false; }
    const float Body=.62f;
    void Update(){ float dt=Mathf.Min(Time.deltaTime,.05f); Vector3 pp=player.position;
        for(int i=0;i<l.Count;i++){ var p=l[i]; float v=p.v; Vector3 at=p.t.position;
            if(p.waiting){ if(Signal.Walk(p.cx,p.cz)) p.waiting=false; else v=0; } else if(p.cross) v=Mathf.Max(v,1.75f);
            Vector3 line=p.to-p.from; line.y=0; line.Normalize(); if(Vector3.Dot(p.to-at,line)<.5f){ Next(p); line=p.to-p.from; line.y=0; line.Normalize(); }
            Vector3 right=new(line.z,0,-line.x); var dv=p.to+Side(p)*(p.cross?.8f:1f)-at; dv.y=0; Vector3 head=dv.normalized;
            if(p.pause>0){ p.pause-=dt; v=0; } else if(!p.cross&&Fr()<.0005f) p.pause=2+Fr()*5;
            // steer around anyone ahead, queue behind slower walkers, never overlap
            float side=0; Vector3 push=Vector3.zero;
            void Near(Vector3 q,Vector3 qf,float qv,bool isPlayer){ var o=q-at; o.y=0; float m=o.magnitude; if(m>2.6f||m<.001f) return;
                if(m<Body) push-=o/m*(Body-m);
                float f=Vector3.Dot(o,head); if(f<=.05f) return; float lat=Vector3.Dot(o,right); if(Mathf.Abs(lat)>.8f) return;
                bool same=Vector3.Dot(qf,head)>.4f&&qv>.2f; float w=(2.6f-m)/2.6f; side+=(lat>0.02f?-1f:lat<-.02f?1f:1f)*w*(same?.7f:1.5f);
                if(f<1.0f&&Mathf.Abs(lat)<.48f) v=same?Mathf.Min(v,qv*.9f):Mathf.Min(v,f<.75f?(isPlayer?0:.25f):v*.6f); }
            for(int j=0;j<l.Count;j++) if(j!=i) Near(positions[j],l[j].t.forward,l[j].cur,false); Near(pp,player.forward,0,true);
            float off=Vector3.Dot(at-p.from,right), lim=p.cross?1.2f:1.15f; if(off>lim) side=Mathf.Min(side,-.4f); if(off<-lim) side=Mathf.Max(side,.4f);
            Vector3 dir=(head+right*Mathf.Clamp(side,-1.1f,1.1f)).normalized; if(v>0) p.t.rotation=Quaternion.Slerp(p.t.rotation,Quaternion.LookRotation(dir),1-Mathf.Exp(-5*dt));
            p.cur=Mathf.MoveTowards(p.cur,v,2.5f*dt); var pos=at+dir*p.cur*dt+Vector3.ClampMagnitude(push,.3f)*Mathf.Min(1,8*dt);
            float gx=Mathf.Abs(Mathf.Repeat(pos.x+City.Half+City.Pitch/2,City.Pitch)-City.Pitch/2),gz=Mathf.Abs(Mathf.Repeat(pos.z+City.Half+City.Pitch/2,City.Pitch)-City.Pitch/2); float ty=gx<City.RoadH||gz<City.RoadH?0:City.CurbH; pos.y=Mathf.MoveTowards(at.y,ty,dt*1.2f);
            p.t.position=pos; positions[i]=pos; float dist=(pos-pp).magnitude; if(dist>110){ Spawn(p,45); positions[i]=p.t.position; }
            bool vis=dist<75; if(p.sr.enabled!=vis) p.sr.enabled=vis; p.a.enabled=vis; if(vis){ int want=p.cur>.12f?1:0; if(p.st!=want){ p.a.CrossFadeInFixedTime(want==1?p.walk.name:p.idle.name,p.st<0?0:.25f,0,p.st<0?Fr()*.9f:0); p.st=want; } p.a.SetFloat("rate",Mathf.Max(.35f,p.cur/(p.walk.speed*p.t.localScale.x))); } else p.st=-1; p.sr.shadowCastingMode=dist<25?UnityEngine.Rendering.ShadowCastingMode.On:UnityEngine.Rendering.ShadowCastingMode.Off; } }
}
