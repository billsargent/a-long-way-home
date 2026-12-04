using System.Collections.Generic; using System.Linq; using UnityEngine;
/// The subway: timetable, trains, riding, fare gates and passengers. Geometry is in SubwayBuild.cs.
/// Station frame: origin at street level on the street's centre line, x toward the entrance (both sides by a half turn), z along the track.
[DefaultExecutionOrder(-50)]
public partial class Subway : MonoBehaviour {
    public static Subway I; public const float Floor=-5f, Track=1.75f, Edge=3.2f, PlatHalf=20f; public const int Fare=2;
    public class Stop { public string name; public float x,z; public Color col; public int line,idx,link=-1; public Stop(string n,float x,float z,string c,int line=0){ name=n; this.x=x; this.z=z; col=City.Hex(c); this.line=line; } public Vector3 Pos=>new(x,0,z); /// The side of the station that a passage to the other line opens from.
        public int LinkSide=>link<0?0:Stops[link].x>x?1:-1; }
    /// Each line in clockwise order.
    public static readonly Stop[] Stops={ new("Millgate",-78,-117,"2F6FB0"), new("City Park",-78,39,"3E8E4E"), new("Elm Hill",-78,117,"B0622F"), new("Foundry",78,117,"8A3F7A"), new("Market Plaza",78,-39,"C29A22"), new("Southbank",78,-117,"2C8C8A"),
        new("Birchwood",-234,-195,"5E8C3A",1), new("Westfield",-234,-117,"B5553A",1), new("Park West",-156,39,"3E8E4E",1), new("Hillcrest",-234,195,"7A5CA8",1), new("Iron Yards",234,195,"8A5A34",1), new("The Depot",234,117,"B08A1E",1), new("Plaza East",156,-39,"C29A22",1), new("Southgate",234,-195,"2F7FA0",1) };
    public class Line { public string name; public Vector2[] poly; public Color[] col; public Path centre; public Path[] track; public int[] stops; public float[] lap=new float[2]; public float[][] runs,dist; public int n;
        public Line(string name,float r,string a,string b,params Vector2[] poly){ this.name=name; this.poly=poly; col=new[]{City.Hex(a),City.Hex(b)}; centre=new(poly,r,0); track=new Path[]{ new(poly,r,-Track),new(poly,r,Track) }; }
        public int Nth(int dir,int k)=>stops[dir==0?((k%n)+n)%n:((n-k)%n+n)%n];
        public int Next(int dir,int st)=>stops[(Stops[st].idx+(dir==0?1:n-1))%n]; }
    /// The city line runs under the old town, the ring line round the outer districts. They meet at the park and the plaza.
    public static readonly Line[] Lines={ new("City line",26,"D2452F","2E6DB4",new(-78,-162),new(-78,162),new(78,162),new(78,-162)), new("Ring line",22,"3F9A52","8A56B0",new(-234,-300),new(-234,-7),new(-156,-7),new(-156,85),new(-234,85),new(-234,300),new(234,300),new(234,7),new(156,7),new(156,-85),new(234,-85),new(234,-300)) };
    static Line Of(int st)=>Lines[Stops[st].line];
    public static Quaternion SideRot(int sg)=>Quaternion.Euler(0,sg>0?0:180,0);
    public static Vector3 ToWorld(int st,int sg,Vector3 l)=>Stops[st].Pos+SideRot(sg)*l;
    public static Vector3 ToLocal(int st,int sg,Vector3 w)=>SideRot(sg)*(w-Stops[st].Pos);
    /// Stair openings in the ground.
    public static List<Rect> Holes(){ var l=new List<Rect>(); for(int i=0;i<Stops.Length;i++) foreach(int sg in new[]{1,-1}){ var a=ToWorld(i,sg,new(12,0,3.5f)); var b=ToWorld(i,sg,new(19.2f,0,6.1f)); l.Add(Rect.MinMaxRect(Mathf.Min(a.x,b.x),Mathf.Min(a.z,b.z),Mathf.Max(a.x,b.x),Mathf.Max(a.z,b.z))); } return l; }
    static List<Rect> holes;
    /// Splits a ground rectangle around the stair openings.
    public static List<Rect> Cut(Rect r){ holes??=Holes(); var cur=new List<Rect>{r}; foreach(var h in holes){ var nx=new List<Rect>(); foreach(var q in cur){ if(!q.Overlaps(h)){ nx.Add(q); continue; } float x0=Mathf.Max(q.xMin,h.xMin),x1=Mathf.Min(q.xMax,h.xMax),y0=Mathf.Max(q.yMin,h.yMin),y1=Mathf.Min(q.yMax,h.yMax); void A(float a,float b,float c,float d){ if(c-a>.001f&&d-b>.001f) nx.Add(Rect.MinMaxRect(a,b,c,d)); } A(q.xMin,q.yMin,x0,q.yMax); A(x1,q.yMin,q.xMax,q.yMax); A(x0,q.yMin,x1,y0); A(x0,y1,x1,q.yMax); } cur=nx; } return cur; }
    /// Keep trees and clutter off the entrances.
    public static bool Blocked(Vector3 p){ if(p.y<-1) return false; for(int i=0;i<Stops.Length;i++) foreach(int sg in new[]{1,-1}){ var l=ToLocal(i,sg,p); if(l.x>6.5f&&l.x<21&&l.z>2.6f&&l.z<8) return true; } return false; }
    // ------------------------------------------------------------------ track
    /// A closed track with rounded corners. o is the distance to the left of the way it runs (clockwise, so outward).
    public class Path { class Seg { public bool arc; public Vector3 p,f; public float r,len,s0,turn; } readonly List<Seg> segs=new(); public float L;
        public Path(Vector2[] v,float R,float o){ int n=v.Length; Vector3 V(int i){ var q=v[(i%n+n)%n]; return new(q.x,0,q.y); } for(int i=0;i<n;i++){ var f=(V(i+1)-V(i)).normalized; var left=new Vector3(-f.z,0,f.x); var f2=(V(i+2)-V(i+1)).normalized; float t=f.z*f2.x-f.x*f2.z>0?1:-1; var a=V(i)+f*R+left*o; float len=(V(i+1)-V(i)).magnitude-2*R; Add(new Seg{p=a,f=f,len=len}); float r=R+t*o; Add(new Seg{arc=true,p=a+f*len-left*t*r,f=f,r=r,turn=t,len=r*Mathf.PI*.5f}); } }
        void Add(Seg g){ g.s0=L; L+=g.len; segs.Add(g); }
        public Vector3 P(float s,out Vector3 f){ s=Mathf.Repeat(s,L); foreach(var g in segs){ float q=s-g.s0; if(q>g.len) continue; if(!g.arc){ f=g.f; return g.p+g.f*q; } float a=q/g.r; var left=new Vector3(-g.f.z,0,g.f.x)*g.turn; f=g.f*Mathf.Cos(a)-left*Mathf.Sin(a); return g.p+(left*Mathf.Cos(a)+g.f*Mathf.Sin(a))*g.r; } f=segs[0].f; return segs[0].p; }
        public float At(Stop t){ foreach(var g in segs){ if(g.arc) continue; var d=t.Pos-g.p; float k=Vector3.Dot(d,g.f); if(k>=0&&k<=g.len&&(d-g.f*k).magnitude<3) return g.s0+k; } Debug.LogError("no track at "+t.name); return 0; } }
    /// dir 0 runs clockwise on the inner track, 1 the other way on the outer one. Both keep their platform on the right.
    static Vector3 OnTrack(Line l,int dir,float s,out Vector3 f){ if(dir==0) return l.track[0].P(s,out f); var p=l.track[1].P(l.track[1].L-s,out f); f=-f; return p; }
    static float StopS(int dir,int st){ var l=Of(st); return dir==0?l.track[0].At(Stops[st]):l.track[1].L-l.track[1].At(Stops[st]); }
    /// Which side of a station a direction's platform is on.
    public static int SideOf(int dir,int st)=>(Stops[st].x<0)==(dir==0)?1:-1;
    public static int DirOf(int sg,int st)=>SideOf(0,st)==sg?0:1;
    // ------------------------------------------------------------------ timetable
     const float Vmax=17,Acc=1.5f,Dwell=15;
    static void Timetable(){ for(int i=0;i<Lines.Length;i++){ var l=Lines[i]; l.stops=Enumerable.Range(0,Stops.Length).Where(k=>Stops[k].line==i).ToArray(); l.n=l.stops.Length; for(int k=0;k<l.n;k++) Stops[l.stops[k]].idx=k; l.lap=new float[2]; l.runs=new[]{new float[l.n],new float[l.n]}; l.dist=new[]{new float[l.n],new float[l.n]};
        for(int d=0;d<2;d++) for(int k=0;k<l.n;k++){ float D=Mathf.Repeat(StopS(d,l.Nth(d,k+1))-StopS(d,l.Nth(d,k)),l.track[d].L); l.dist[d][k]=D; float ramp=Vmax*Vmax/Acc; l.runs[d][k]=D>ramp?2*Vmax/Acc+(D-ramp)/Vmax:2*Mathf.Sqrt(D/Acc); l.lap[d]+=Dwell+l.runs[d][k]; } }
        for(int a=0;a<Stops.Length;a++) for(int b=0;b<Stops.Length;b++) if(Stops[a].line!=Stops[b].line&&Stops[a].z==Stops[b].z&&Mathf.Abs(Mathf.Abs(Stops[a].x-Stops[b].x)-78)<1) Stops[a].link=b; }
    /// Where a train is at a given time. dwell is the time since it stopped, or -1 while moving.
    void Eval(Line l,int d,float t,out float s,out int at,out float dwell,out float v){ t=Mathf.Repeat(t,l.lap[d]); for(int k=0;k<l.n;k++){ float s0=StopS(d,l.Nth(d,k)); if(t<Dwell){ s=s0; at=l.Nth(d,k); dwell=t; v=0; return; } t-=Dwell; float T=l.runs[d][k],D=l.dist[d][k]; if(t<T||k==l.n-1){ t=Mathf.Min(t,T); float ta=Mathf.Min(Vmax/Acc,T*.5f), vm=Acc*ta; float x; if(t<ta){ x=.5f*Acc*t*t; v=Acc*t; } else if(t>T-ta){ float q=T-t; x=D-.5f*Acc*q*q; v=Acc*q; } else { x=.5f*Acc*ta*ta+vm*(t-ta); v=vm; } s=s0+x; at=l.Nth(d,k+1); dwell=-1; return; } t-=T; } s=0; at=0; dwell=-1; v=0; }
    /// Seconds until the next train stops here (0 while one is standing).
    public float Eta(int dir,int st){ var l=Of(st); float t0=0; for(int k=0;k<l.n;k++){ if(l.Nth(dir,k)==st) break; t0+=Dwell+l.runs[dir][k]; } float best=1e9f; foreach(var t in trains) if(t.dir==dir&&t.line==l){ float q=Mathf.Repeat(t0-(Now+t.phase),l.lap[dir]); if(l.lap[dir]-q<Dwell-2) return 0; best=Mathf.Min(best,q); } return best; }
    float Now=>Time.time+clockShift; public float clockShift;
    // ------------------------------------------------------------------ trains
    public const float CarGap=11.9f, CarHalf=5.75f, DoorZ=3f;
    public class Train { public Line line; public int dir; public float phase,s,v,dwell; public int at; public Transform[] cars=new Transform[3]; public List<(Transform t,float sg)> leaves=new(); public List<GameObject> riders=new(); public float open; public GameObject root; public UnityEngine.UI.Text[] next=new UnityEngine.UI.Text[3]; public bool near; public int lastAt=-1; public bool wasStopped; public float yaw; }
    public readonly List<Train> trains=new(); public bool Under,Deep; Transform player; AudioSource rumble,chime; System.Random rng=new(31); float F(float a,float b)=>a+(float)rng.NextDouble()*(b-a);
    public Train ride; int car; Vector3 lp; bool sitting; float carYaw; public int station=-1; float announce; GameObject tunnel; readonly GameObject[] below=new GameObject[Stops.Length]; readonly List<Vector3>[] lampsOf=new List<Vector3>[Stops.Length]; readonly Gate[] gates=new Gate[Stops.Length*2];
    class Gate { public int st,sg; public Transform[] panels; public BoxCollider col; public float open,until,npc; }
    class Board { public int st,dir; public UnityEngine.UI.Text t; } readonly List<Board> boards=new();
    public List<Vector3> Lamps=>station>=0?lampsOf[station]:null;
    public void Init(Transform p){ I=this; player=p; Timetable(); BuildAll();
        foreach(var l in Lines) for(int d=0;d<2;d++){ int c=l.n>6?4:3; for(int i=0;i<c;i++){ var t=NewTrain(l,d,i); t.phase=l.lap[d]*i/c+d*21; trains.Add(t); } }
        AudioSource S(AudioClip c,bool loop){ var a=new GameObject("subway audio").AddComponent<AudioSource>(); a.transform.SetParent(transform); a.clip=c; a.loop=loop; a.playOnAwake=false; a.spatialBlend=loop?1:0; a.minDistance=4; a.maxDistance=60; a.rolloffMode=AudioRolloffMode.Linear; a.dopplerLevel=.3f; a.volume=0; if(loop) a.Play(); return a; } rumble=S(Synth.Train(),true); chime=S(Synth.Chime(),false); chime.volume=.4f; crowd=new GameObject("subway crowd").transform; crowd.SetParent(transform); InitCrowd(); }
    void Update(){ var p=player.position; bool wasUnder=Under; Under=p.y<-1.8f; station=-1; float bd=1e9f; for(int i=0;i<Stops.Length;i++){ float m=(new Vector3(p.x,0,p.z)-Stops[i].Pos).magnitude; if(m<bd){ bd=m; if(m<46) station=i; } bool on=Under?m<110:m<44; if(on||(Under?m<190:m<75)) Make(i,on); if(below[i].activeSelf!=on) below[i].SetActive(on); }
        if(Under!=wasUnder) GameUI.Indoors=Under||Streamer.Current||Indoor.On; if(tunnel.activeSelf!=Under) tunnel.SetActive(Under);
        // once the stairs are out of sight, nothing above ground needs drawing
        bool deep=ride!=null; if(Under&&!deep&&p.y<-3.5f){ deep=true; if(station>=0) foreach(int sg in new[]{1,-1}){ var l=ToLocal(station,sg,p); if(l.x>19.2f) deep=false; } } if(Deep!=deep){ Deep=deep; var c=Player.I.cam; c.cullingMask=deep?1<<Layer:~0; c.clearFlags=deep?CameraClearFlags.SolidColor:CameraClearFlags.Skybox; c.backgroundColor=Color.black; }
        float dt=Mathf.Min(Time.deltaTime,.05f); Train loud=null; float ld=1e9f;
        foreach(var t in trains) Move(t,p,dt,ref loud,ref ld);
        if(loud!=null&&Under){ var c=ride==loud?loud.cars[car]:loud.cars[1]; rumble.transform.position=ride==loud?p:c.position+Vector3.up; float k=Mathf.Clamp01(loud.v/Vmax); rumble.volume=Mathf.Lerp(rumble.volume,(loud.v>.2f?.10f+.5f*k:0)*(ride==loud?.8f:1),1-Mathf.Exp(-4*dt)); rumble.pitch=.5f+.6f*k; } else rumble.volume=Mathf.Lerp(rumble.volume,0,1-Mathf.Exp(-4*dt));
        if(ride!=null) Carry(); else if(Under&&station>=0) Boarding(p);
        Gates(p,dt); Crowd(p,dt);
        if(Time.time>announce){ announce=Time.time+.5f; foreach(var b in boards) if(b.t.gameObject.activeInHierarchy){ float e=Eta(b.dir,b.st); string n=Stops[Of(b.st).Next(b.dir,b.st)].name; string s=$"{Of(b.st).name}  to {n}     <color=#FFC24A>{(e<=0?"boarding":e<25?"arriving":$"{Mathf.Max(1,Mathf.RoundToInt(e/60))} min")}</color>"; if(b.t.text!=s) b.t.text=s; } } }
    void Move(Train t,Vector3 p,float dt,ref Train loud,ref float ld){ Eval(t.line,t.dir,Now+t.phase,out t.s,out t.at,out t.dwell,out t.v); float bob=0; float best=1e9f;
        var mid=OnTrack(t.line,t.dir,t.s,out _); bool near=Under&&(mid-new Vector3(p.x,0,p.z)).sqrMagnitude<130*130; if(near&&t.root==null) Furnish(t); if(near!=t.near){ t.near=near; t.root.SetActive(near); } if(!near&&ride!=t) return;
        for(int i=0;i<3;i++){ float c=t.s+(1-i)*CarGap; var a=OnTrack(t.line,t.dir,c+4,out _); var b=OnTrack(t.line,t.dir,c-4,out _); var o=(a+b)*.5f; o.y=Floor+bob+.006f*Mathf.Sin(t.s*.9f+i)*Mathf.Clamp01(t.v*.2f); t.cars[i].SetPositionAndRotation(o,Quaternion.LookRotation(a-b)); best=Mathf.Min(best,(o-p).sqrMagnitude); } if(best<ld){ ld=best; loud=t; }
        float want=t.dwell>1&&t.dwell<Dwell-2.2f?1:0; float was=t.open; t.open=Mathf.MoveTowards(t.open,want,dt/.9f); if(was!=t.open){ float e=Mathf.SmoothStep(0,1,t.open)*.62f; foreach(var (l,sg) in t.leaves){ var q=l.localPosition; q.z=l.parent.localPosition.z*0+sg*(.325f+e); l.localPosition=q; } }
        if(was==0&&t.open>0&&best<30*30){ chime.pitch=1; chime.PlayOneShot(chime.clip,.5f); Alight(t); } if(was==1&&t.open<1&&best<30*30){ chime.pitch=.8f; chime.PlayOneShot(chime.clip,.5f); }
        bool st=t.dwell>=0; string nx=st?Stops[t.at].name:"Next stop   "+Stops[t.at].name; foreach(var x in t.next) if(x.text!=nx) x.text=nx;
        if(ride==t&&st!=t.wasStopped){ if(st) GameUI.I.Station(Stops[t.at].name,"Doors open on the right"); else GameUI.I.Toast("Next stop: "+Stops[t.at].name); } t.wasStopped=st; }
    // ------------------------------------------------------------------ riding
    bool DoorsOpen(Train t)=>t.open>.6f;
    static bool AtDoor(float z)=>Mathf.Abs(Mathf.Abs(z)-DoorZ)<.5f;
    void Boarding(Vector3 p){ foreach(int q in new[]{1,-1}){ var l=ToLocal(station,q,p); if(l.x<3.62f&&l.x>0&&l.y<-2){ bool open=false; foreach(var t in trains) if(t.near&&t.dwell>=0&&t.at==station&&SideOf(t.dir,station)==q&&t.open>0) open=true; if(!open) Player.I.Teleport(ToWorld(station,q,new(3.8f,Floor+.06f,l.z))); } }
        foreach(var t in trains){ if(!t.near||t.dwell<0||t.at!=station) continue; int sg=SideOf(t.dir,station); var l=ToLocal(station,sg,p); if(l.x>3.05f||l.x<0||l.y<Floor-1||l.y>-2) continue; for(int i=0;i<3;i++){ var q=t.cars[i].InverseTransformPoint(p); if(Mathf.Abs(q.z)<CarGap*.5f){ Board1(t,i,new(Mathf.Min(q.x,1.3f),0,q.z)); return; } } } }
    public void Board1(Train t,int c,Vector3 at){ if(t.root==null) Furnish(t); ride=t; car=c; lp=at; sitting=false; carYaw=t.cars[c].eulerAngles.y; Player.I.Ride(true); GameUI.I.Toast("Next stop: "+Stops[t.line.Next(t.dir,t.at)].name); }
    public void EndRide(){ if(ride==null) return; ride=null; sitting=false; Player.I.Ride(false); }
    /// Moves the player with the car, before the player's own input is applied.
    void Carry(){ var c=ride.cars[car]; float y=c.eulerAngles.y; Player.I.Turn(Mathf.DeltaAngle(carYaw,y)); carYaw=y; player.position=c.TransformPoint(lp); Physics.SyncTransforms(); }
    /// Player movement inside the train, in metres of world movement this frame.
    public void Walk(Vector3 move,bool use){ if(ride==null) return; var c=ride.cars[car]; var m=c.InverseTransformDirection(move);
        if(sitting){ GameUI.I.Prompt(Controls.Label(Act.Use),"Stand up"); if(use||m.magnitude>.02f){ sitting=false; lp.x=Mathf.Sign(lp.x)*.6f; lp.y=0; } player.position=c.TransformPoint(lp); return; }
        bool doors=DoorsOpen(ride); float z=lp.z+m.z, x=lp.x+m.x; bool door=AtDoor(z); if(Mathf.Abs(z)>CarHalf-.45f){ bool through=(z>0?car>0:car<2)&&Mathf.Abs(x)<.4f; if(!through) z=Mathf.Clamp(z,-CarHalf+.45f,CarHalf-.45f); else x=Mathf.Clamp(x,-.22f,.22f); if(Mathf.Abs(lp.z)>CarHalf-.45f&&through) x=Mathf.Clamp(x,-.22f,.22f); }
        if(Mathf.Abs(z)>CarHalf-.45f) x=Mathf.Clamp(x,-.22f,.22f); else { float lim=door?1.0f:.62f, hi=door&&doors?9:lim; if(Mathf.Abs(lp.x)>lim+.02f&&!(lp.x>0&&hi>2)&&!door){ z=lp.z; x=Mathf.Clamp(x,-1.0f,doors?9:1.0f); } else x=Mathf.Clamp(x,-lim,hi); }
        lp=new(x,0,z);
        if(Mathf.Abs(z)>CarGap*.5f){ int n=car+(z>0?-1:1); var w=c.TransformPoint(lp); car=n; c=ride.cars[car]; lp=c.InverseTransformPoint(w); lp.y=0; carYaw=c.eulerAngles.y; }
        player.position=c.TransformPoint(lp);
        if(lp.x>1.5f&&doors&&ride.dwell>=0){ EndRide(); return; }
        // seats along the walls, between the doors
        float seat=Mathf.Round((lp.z-.0f)/.55f)*.55f; bool seats=Mathf.Abs(lp.x)>.35f&&SeatZ(seat)&&!Taken(ride,car,Mathf.Sign(lp.x),seat); if(seats){ GameUI.I.Prompt(Controls.Label(Act.Use),"Sit down"); if(use){ sitting=true; lp=new(Mathf.Sign(lp.x)*1.02f,0,seat); Player.I.Face(c.eulerAngles.y-Mathf.Sign(lp.x)*90); } } else GameUI.I.Prompt(null,null); }
    public bool Sitting=>sitting;
    static bool SeatZ(float z)=>Mathf.Abs(z)<2.0f||(Mathf.Abs(z)>4.0f&&Mathf.Abs(z)<5.4f);
    static bool Taken(Train t,int c,float sx,float z){ foreach(var r in t.riders) if(r.activeSelf&&r.transform.parent==t.cars[c]&&Mathf.Sign(r.transform.localPosition.x)==sx&&Mathf.Abs(r.transform.localPosition.z-z)<.5f) return true; return false; }
    // ------------------------------------------------------------------ fares
    public void Pay(string gate){ var g=gates[int.Parse(gate)]; if(g.until>Time.time) return; int line=Stops[g.st].line; if(Time.time<ticketUntil&&ticketLine!=line&&Stops[g.st].link>=0){ ticketUntil=0; g.until=Time.time+6; GameUI.I.Toast("Your ticket covers the change of line."); return; } if(!Save.Spend(Fare)) return; ticketUntil=Time.time+600; ticketLine=line; g.until=Time.time+6; GameUI.I.Toast("Thank you. Mind the gap."); } float ticketUntil; int ticketLine;
    void Gates(Vector3 p,float dt){ foreach(var g in gates){ if(g==null||!below[g.st].activeInHierarchy) continue; var l=ToLocal(g.st,g.sg,p); bool band=Under&&l.z<-1.4f&&l.z>-5.1f, inside=band&&l.x<19.35f&&l.x>17.4f, mid=band&&Mathf.Abs(l.x-19.4f)<.75f&&!g.col.enabled; bool pass=g.until>Time.time||inside||mid; if(g.until>Time.time&&band&&l.x<18.2f) g.until=0; g.col.enabled=!pass; g.open=Mathf.MoveTowards(g.open,pass||g.npc>Time.time?1:0,dt*4); foreach(var t in g.panels) t.localPosition=new(t.localPosition.x,Floor+.95f-g.open*.85f,t.localPosition.z); } }
    // ------------------------------------------------------------------ passengers
    class Walker { public GameObject g; public CapsuleCollider col; public Animator a; public Catalog.Motion walk,idle; public List<Vector3> path=new(); public int st,sg; public Vector3 l; public System.Action<Walker> done; public bool waiting,on; public int state=-1; public float v; }
    readonly List<Walker> walkers=new(); Transform crowd; int crowdAt=-1; float nextWalkIn;
    void InitCrowd(){ for(int i=0;i<14;i++){ var w=new Walker(); w.g=Catalog.I.Spawn(i*5+2,crowd,true,"walk",rng,out w.walk); Destroy(w.g.GetComponent<global::Loop>()); w.a=w.g.GetComponent<Animator>(); var il=Catalog.I.Motions(Catalog.I.people[(i*5+2)%Catalog.I.people.Count].female,"idle"); w.idle=il[rng.Next(il.Count)]; var cc=w.col=w.g.AddComponent<CapsuleCollider>(); cc.center=new(0,.9f,0); cc.height=1.75f; cc.radius=.25f; var mk=new MeshKit(); mk.Blob(Vector3.zero,.9f,.9f); mk.Build(w.g.transform,false); w.v=w.walk.speed*F(.95f,1.15f); SetLayer(w.g.transform); w.g.SetActive(false); walkers.Add(w); } }
    Walker Free(){ foreach(var w in walkers) if(!w.on) return w; return null; }
    Walker Put(int st,int sg,Vector3 l,float yaw){ var w=Free(); if(w==null) return null; w.on=true; w.waiting=false; w.st=st; w.sg=sg; w.l=l; w.path.Clear(); w.done=null; w.state=-1; w.g.SetActive(true); w.g.transform.SetPositionAndRotation(ToWorld(st,sg,l),SideRot(sg)*Quaternion.Euler(0,yaw,0)); return w; }
    void Off(Walker w){ w.on=false; w.g.SetActive(false); }
    bool Spot(int st,int sg,out Vector3 q){ for(int k=0;k<30;k++){ q=new(F(4.5f,6.4f),Floor,F(-17,17)); if(q.z>-6&&q.z<-.5f) continue; bool ok=Mathf.Abs(q.x-5.2f)>.7f||!OnColumn(q.z); foreach(var w in walkers) if(w.on&&w.st==st&&w.sg==sg&&(w.l-q).sqrMagnitude<1.4f) ok=false; if(ok) return true; } q=new(6,Floor,10); return false; }
    static bool OnColumn(float z){ foreach(var c in Cols) if(Mathf.Abs(z-c)<.8f) return true; return false; }
    static readonly float[] Cols={-16,-8,8,16};
    void Wait(Walker w){ w.waiting=true; w.path.Clear(); }
    void ToPlatform(Walker w){ Spot(w.st,w.sg,out var q); float lane=rng.Next(2)==0?-4.05f:-2.45f; w.path.Add(new(21.5f,Floor,lane)); w.path.Add(new(18.5f,Floor,lane)); w.path.Add(new(7.2f,Floor,-3.25f)); w.path.Add(q); w.done=Wait; }
    void ToStreet(Walker w){ float lane=rng.Next(2)==0?-4.05f:-2.45f; w.path.Add(new(7.2f,Floor,-3.25f)); w.path.Add(new(17.8f,Floor,lane)); w.path.Add(new(21.6f,Floor,lane)); w.path.Add(new(21.8f,Floor,4.8f)); w.path.Add(new(20.5f,Floor,4.6f)); w.path.Add(new(12.1f,.15f,4.6f)); w.path.Add(new(9.6f,.15f,4.8f)); w.path.Add(new(9.6f,.15f,4.8f+(rng.Next(2)==0?24:-28))); w.done=Off; }
    /// A floor height for walkers: hall and platform, stairs, or street.
    public static float StairY(float x)=>x>20.4f?Floor:x<12.2f?.15f:Mathf.Lerp(.15f,Floor,(x-12.2f)/8.2f);
    void Crowd(Vector3 p,float dt){ bool busy=station>=0&&(Under||below[station].activeSelf); int want=busy?station:-1; if(want!=crowdAt){ crowdAt=want; foreach(var w in walkers) if(w.on&&w.st!=want) Off(w); if(want>=0){ foreach(int sg in new[]{1,-1}) for(int i=0;i<4;i++) if(Spot(want,sg,out var q)){ var w=Put(want,sg,q,-90+F(-40,40)); if(w!=null) Wait(w); } nextWalkIn=Time.time+4; } }
        if(crowdAt>=0&&Under&&Time.time>nextWalkIn){ nextWalkIn=Time.time+F(6,13); int sg=rng.Next(2)==0?1:-1; var l=ToLocal(crowdAt,sg,p); int n=0; foreach(var w in walkers) if(w.on) n++; if(n<11&&l.x<17){ var w=Put(crowdAt,sg,new(22.5f,Floor,4),180); if(w!=null) ToPlatform(w); } }
        foreach(var t in trains) if(t.near&&t.dwell>1.8f&&t.dwell<6&&t.at==crowdAt&&t.open>.8f){ int sg=SideOf(t.dir,crowdAt); int n=0; foreach(var w in walkers) if(w.on&&w.sg==sg&&!w.waiting&&w.done==Aboard) n++; foreach(var w in walkers){ if(n>=3) break; if(!w.on||w.sg!=sg||!w.waiting) continue; float bz=0,b=99; for(int c=-1;c<=1;c++) foreach(var dz in new[]{-DoorZ,DoorZ}){ float z=c*CarGap+dz; if(Mathf.Abs(z-w.l.z)<b){ b=Mathf.Abs(z-w.l.z); bz=z; } } w.waiting=false; w.path.Add(new(4.1f,Floor,bz+F(-.3f,.3f))); w.path.Add(new(2.1f,Floor,bz)); w.done=Aboard; n++; } }
        foreach(var w in walkers) if(w.on) Step(w,p,dt); }
    void Aboard(Walker w){ foreach(var t in trains) if(t.near&&t.dwell>=0&&t.at==w.st&&SideOf(t.dir,w.st)==w.sg){ var off=t.riders.FindAll(r=>!r.activeSelf&&(ride!=t||(r.transform.position-player.position).sqrMagnitude>1.2f)); if(off.Count>0) off[rng.Next(off.Count)].SetActive(true); } Off(w); }
    void Alight(Train t){ if(t.at!=crowdAt) return; int sg=SideOf(t.dir,t.at), n=rng.Next(1,4); var on=t.riders.FindAll(r=>r.activeSelf); while(n-->0&&on.Count>2){ int k=rng.Next(on.Count); var r=on[k]; on.RemoveAt(k); var l=ToLocal(t.at,sg,r.transform.position); float bz=0,b=99; for(int c=-1;c<=1;c++) foreach(var dz in new[]{-DoorZ,DoorZ}){ float z=c*CarGap+dz; if(Mathf.Abs(z-l.z)<b){ b=Mathf.Abs(z-l.z); bz=z; } } var w=Put(t.at,sg,new(1.9f,Floor,bz),90); if(w==null) return; r.SetActive(false); w.path.Add(new(4.4f,Floor,bz+F(-.2f,.2f))); w.path.Add(new(6.6f,Floor,Mathf.Lerp(bz,-3.2f,.3f))); ToStreet(w); } }
    void Step(Walker w,Vector3 p,float dt){ float v=0;
        if(w.path.Count>0){ if(w.done==Aboard&&w.l.x>3.6f){ bool ok=false; foreach(var t in trains) if(t.near&&t.at==w.st&&SideOf(t.dir,w.st)==w.sg&&t.dwell>=0&&t.open>.75f) ok=true; if(!ok){ w.path.Clear(); Spot(w.st,w.sg,out var q); w.path.Add(q); w.done=Wait; } }
            var d=w.path[0]-w.l; d.y=0; float m=d.magnitude; if(m<.18f){ w.path.RemoveAt(0); if(w.path.Count==0) w.done?.Invoke(w); if(!w.on) return; } else { v=w.v; var dir=d/m; var pl=ToLocal(w.st,w.sg,p); var o=pl-w.l; if(Mathf.Abs(o.y)<1.4f){ o.y=0; if(o.magnitude<.9f&&Vector3.Dot(o.normalized,dir)>.4f) v=0; } var side=Vector3.zero; foreach(var q in walkers) if(q!=w&&q.on&&q.st==w.st&&q.sg==w.sg){ var e=q.l-w.l; e.y=0; float k=e.magnitude; if(k<.01f) continue; if(k<.62f) side-=e/k*(.62f-k)*4; if(k<.9f&&Vector3.Dot(e/k,dir)>.75f&&q.path.Count>0&&walkers.IndexOf(q)<walkers.IndexOf(w)) v*=.35f; else if(k<1.3f&&Vector3.Dot(e/k,dir)>.6f&&q.path.Count==0) side+=new Vector3(dir.z,0,-dir.x)*(Vector3.Dot(e,new Vector3(dir.z,0,-dir.x))>0?-.7f:.7f); }
                if(w.l.x>3.8f&&w.l.x<8) foreach(var cz in Cols){ var e=new Vector3(5.2f,0,cz)-w.l; e.y=0; float k=e.magnitude; if(k<1f&&Vector3.Dot(e,dir)>0) side+=new Vector3(dir.z,0,-dir.x)*(Vector3.Dot(e,new Vector3(dir.z,0,-dir.x))>0?-1:1)*(1.2f-k)*1.5f; }
                if(w.l.x<4||(w.l.x>8&&w.l.x<20.4f)) side*=.15f; w.l+=dir*Mathf.Min(m,v*dt)+Vector3.ClampMagnitude(side,1)*dt; var face=SideRot(w.sg)*dir; w.g.transform.rotation=Quaternion.Slerp(w.g.transform.rotation,Quaternion.LookRotation(face),1-Mathf.Exp(-7*dt)); } }
        bool stair=w.l.z>2.5f&&w.l.x<21; w.l.y=stair&&w.l.x>8?StairY(w.l.x):w.l.y>-1&&w.l.x<12?.15f:Floor; if(Mathf.Abs(w.l.x-19.4f)<1.1f&&w.l.z<-1) foreach(var g in gates) if(g!=null&&g.st==w.st&&g.sg==w.sg) g.npc=Time.time+.4f;
        w.col.enabled=w.path.Count==0; w.g.transform.position=ToWorld(w.st,w.sg,w.l); int s=v>.2f?1:0; if(s!=w.state){ w.a.CrossFadeInFixedTime(s==1?w.walk.name:w.idle.name,w.state<0?0:.2f); w.state=s; } w.a.SetFloat("rate",s==1?v/w.walk.speed:1); }
}
