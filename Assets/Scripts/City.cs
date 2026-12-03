using System.Collections; using System.Collections.Generic; using System.Linq; using UnityEngine;
/// Generates the whole city from a seed: roads, sidewalks, buildings, park, plaza, street furniture.
public partial class City : MonoBehaviour {
    /// N blocks a side. The old town is the middle 4x4 (CoreHalf); Edge is where the outer pavement ends and the country begins.
    public const int N=8, C0=2, C1=6; public const float Pitch=78, Half=Pitch*N/2, CoreHalf=Pitch*2, Edge=Half+13, RoadH=7, Walk=4, CurbH=.15f;
    public static City I; public List<Place> places=new(); public float progress; public string status="";
    public List<Vector3> lamps=new(); public List<Vector3[]> parked=new(); public List<(string kind,Vector3 pos,Vector3 dir)> bigParked=new();
    /// The second city is the same grid, BX metres east (a whole number of blocks). Cur is the one the player is in or nearest.
    public const float BX=Pitch*36, Mid=BX/2; public static int Cur; public static float OX=>Cur*BX;
    public static string[] Names={"Alderton","Saltmere"};
    public static int Of(float x)=>x>Mid?1:0;
    /// x measured from the centre of whichever city it belongs to.
    public static float Loc(float x)=>x>Mid?x-BX:x;
    public static float Street(int i)=>i*Pitch-Half; public static float StreetX(int i)=>i*Pitch-Half+Cur*BX;
    /// Where roads leave the grids: city, the node just outside, the way out.
    public static readonly (int city,int x,int z,int d)[] Gates={ (0,N/2,N+1,0),(0,N+1,N/2,1),(0,N/2,-1,2),(0,-1,N/2,3),(0,N+1,5,1),(1,-1,N/2,3),(1,N/2,-1,2) };
    public static Vector3 GateAt(int g){ var q=Gates[g]; var d=Dir(q.d); return new((q.x-d.x)*Pitch-Half+q.city*BX,0,(q.z-d.y)*Pitch-Half); }
    /// On one of the roads crossing the outer pavement.
    public static bool GateRoad(Vector3 p){ int c=Of(p.x); float lx=Loc(p.x); if(Mathf.Max(Mathf.Abs(lx),Mathf.Abs(p.z))<=Half) return false; foreach(var q in Gates){ if(q.city!=c) continue; var d=Dir(q.d); if((d.x!=0?lx*d.x:p.z*d.y)>Half&&Mathf.Abs(d.x!=0?p.z-Street(q.z):lx-Street(q.x))<RoadH) return true; } return false; }
    Transform root; System.Random rng=new(20261), rngA, rngB=new(777);
    float F(float a,float b)=>a+(float)rng.NextDouble()*(b-a); int Rn(int a,int b)=>rng.Next(a,b); T Pick<T>(params T[] a)=>a[rng.Next(a.Length)];
    static readonly Color W=Color.white;
    public static Color Hex(string h){ ColorUtility.TryParseHtmlString("#"+h,out var c); return c; }
    static Color Dk(Color c,float k){ c*=k; c.a=1; return c; }
    public static readonly (string kind,int[] signs,bool two)[] Kinds={
        ("Bookstore",new[]{0,1,2,3},true),("Grocery",new[]{4,5,6,7},false),("Cafe",new[]{8,9,10},false),("Apartment",new[]{42,43,44,45},true),("Bakery",new[]{11,12},false),
        ("Clothing",new[]{17,18,19},false),("Electronics",new[]{20,21},false),("Restaurant",new[]{13,14,15,16},false),("Records",new[]{22,23},false),("Apartment",new[]{42,43,44,45},true),("Arcade",new[]{24},false),
        ("Furniture",new[]{25,26},true),("Florist",new[]{27,28},false),("Barber",new[]{29,30},false),("Toys",new[]{31,32},false),("Gallery",new[]{33,34},false),("Office",new[]{46,47},true),
        ("Library",new[]{35},true),("Hardware",new[]{36},false),("Laundry",new[]{37},false),("Hotel",new[]{38},true),("Bank",new[]{39},false),("Bar",new[]{40},false),("Pets",new[]{41},false) };
    public static string[] SignNames;
    public IEnumerator Generate(Transform r){
        I=this; root=r; MeshKit.ClearCache(); Interact.All.Clear(); SignNames=Resources.Load<TextAsset>("signs").text.Replace("\r","").Split('\n');
        rngA=rng; SignNames=SignNames.Take(64).Concat(Resources.Load<TextAsset>("signs2").text.Replace("\r","").Split('\n').Take(64)).Concat(Resources.Load<TextAsset>("signs3").text.Replace("\r","").Split('\n')).ToArray(); Cur=0;
        status="Paving the streets"; Roads(); yield return null;
        int k=0; var used=new Dictionary<string,int>();
        for(int x=C0;x<C1;x++) for(int z=C0;z<C1;z++){
            float cx=StreetX(x)+Pitch/2, cz=Street(z)+Pitch/2; status="Raising buildings"; progress=.04f+.12f*((x-C0)*4+z-C0)/16; Begin();
            if(x==3&&z==4) Park(cx,cz); else if(x==4&&z==3) Plaza(cx,cz); else Block(cx,cz,x-C0,z-C0,ref k,used);
            End(cx,cz); yield return null; }
        rng=rngB; var ob=Outer(); while(ob.MoveNext()) yield return null;
        StreetFurniture(); yield return null;
        string[] big={"Semi","Bus","Semi","Firetruck","Semi","Ambulance","Bus","Semi"}; for(int i=0;i<8;i++){ int e=i/2; float u=i%2==0?-39:39; Vector3 d=e==0?Vector3.right:e==1?Vector3.forward:e==2?Vector3.left:Vector3.back, o=new Vector3(d.z,0,-d.x); var bp=d*(u+(big[i]=="Semi"?5:0))+o*(CoreHalf+5.6f); bigParked.Add((big[i],bp,d)); bigParked.Add((big[i],bp+Vector3.right*BX,d)); } parked.RemoveAll(q=>bigParked.Exists(b=>(b.pos-q[0]).sqrMagnitude<19*19));
        var bits=new float[8]; for(int z=0;z<N;z++) for(int x=0;x<N;x++) if(Zone(x,z) is 'C' or 'S' or 'D' or 'I'&&!(x==3&&z==4)&&!(x==4&&z==3)) bits[z]+=1<<x; 
        // the second city, on its own random stream
        Cur=1; var rootA=root; root=new GameObject(Names[1]).transform; root.SetParent(rootA,false); rng=rngA=rngB=new System.Random(5150); status="Paving "+Names[1]; Roads(); yield return null; ob=Outer(); while(ob.MoveNext()) yield return null; StreetFurniture(); yield return null; root=rootA; var bits2=new float[16]; System.Array.Copy(bits,bits2,8); for(int z=0;z<N;z++) for(int x=0;x<N;x++) if(Zone(x,z) is 'S' or 'D' or 'I') bits2[8+z]+=1<<x; Cur=0; Shader.SetGlobalFloatArray("_CityBlocks",bits2);
        status="Growing the countryside"; yield return null; var co=gameObject.AddComponent<Country>(); var cg=co.Generate(this); while(cg.MoveNext()){ progress=.5f+.5f*co.progress; yield return null; }
        progress=1;
    }
    GameObject Node(string n,Transform p=null){ var g=new GameObject(n); g.transform.SetParent(p?p:root,false); return g; }
    static void Col(GameObject g,Vector3 c,Vector3 s){ var b=g.AddComponent<BoxCollider>(); b.center=c; b.size=s; }
    // ------------------------------------------------------------------ ground
    void Roads(){
        var g=Node("Ground"); float E=Edge; foreach(var q in Subway.Cut(Rect.MinMaxRect(-E+OX,-E,E+OX,E))) Col(g,new(q.center.x,-.5f,q.center.y),new(q.width,1,q.height));
        for(int x=0;x<=N;x++) for(int z=0;z<=N;z++){
            var t=Node("road"+x+z,g.transform); var mk=new MeshKit(); float sx=StreetX(x),sz=Street(z);
            void Flat(string m,float x0,float z0,float x1,float z1,float y)=>mk.Quad(m,new(x0,y,z0),new(x0,y,z1),new(x1,y,z1),new(x1,y,z0),W);
            Flat("asphalt",sx-RoadH,sz-RoadH,sx+RoadH,sz+RoadH,0);
            float L=Pitch-RoadH*2;
            bool cz0=z>=C0&&z<=C1, cx0=x>=C0&&x<=C1; if(x<N){ rng=cz0&&x>=C0&&x<C1?rngA:rngB; Flat("asphalt",sx+RoadH,sz-RoadH,sx+RoadH+L,sz+RoadH,0); Marks(mk,sx+RoadH,sz,L,true); }
            if(z<N){ rng=cx0&&z>=C0&&z<C1?rngA:rngB; Flat("asphalt",sx-RoadH,sz+RoadH,sx+RoadH,sz+RoadH+L,0); Marks(mk,sz+RoadH,sx,L,false); }
            for(int a=0;a<4;a++){ var d=Dir(a); if(!Arm(x,z,a)) continue;
                for(float q=-RoadH+.9f;q<RoadH-.5f;q+=1.1f){ if(d.x!=0){ float px=sx+d.x*(RoadH+1.6f); Flat("paint",px-1.3f,sz+q-.27f,px+1.3f,sz+q+.27f,.012f);} else { float pz=sz+d.y*(RoadH+1.6f); Flat("paint",sx+q-.27f,pz-1.3f,sx+q+.27f,pz+1.3f,.012f);} }
                // stop line for traffic arriving on this arm (drives on the right)
                if(d.x!=0){ float px=sx+d.x*(RoadH+3.6f), s=d.x; Flat("paint",px-.2f,Mathf.Min(sz,sz+s*RoadH*.55f),px+.2f,Mathf.Max(sz,sz+s*RoadH*.55f),.012f);} else { float pz=sz+d.y*(RoadH+3.6f), s=-d.y; Flat("paint",Mathf.Min(sx,sx+s*RoadH*.55f),pz-.2f,Mathf.Max(sx,sx+s*RoadH*.55f),pz+.2f,.012f);} }
            mk.Build(t.transform,false); }
        for(int x=0;x<N;x++) for(int z=0;z<N;z++){ var t=Node("walk"+x+z,g.transform); var mk=new MeshKit(); float cx=StreetX(x)+Pitch/2,cz=Street(z)+Pitch/2,h=(Pitch-RoadH*2)/2;
            Ground(mk,"sidewalk",cx-h,cz-h,cx+h,cz+h,CurbH,W);
            mk.Box("curb",new(cx,CurbH/2,cz),new(h*2+.02f,CurbH+.005f,h*2+.02f),W,15);
            for(int s=0;s<4;s++){ mk.Push(new(cx,0,cz),s*90); mk.Quad("curb",new(-h,CurbH+.012f,-h),new(-h+.3f,CurbH+.012f,-h+.3f),new(h-.3f,CurbH+.012f,-h+.3f),new(h,CurbH+.012f,-h),W); mk.Pop(); }
            mk.Build(t.transform,false); foreach(var q in Subway.Cut(Rect.MinMaxRect(cx-h,cz-h,cx+h,cz+h))) Col(t,new(q.center.x,CurbH/2,q.center.y),new(q.width,CurbH,q.height)); }
        rng=rngA; { var t=Node("outerwalk",g.transform); var mk=new MeshKit(); float o=Half+RoadH, w=Edge-o;
          // side s runs along +x turned by s quarter turns; gaps where a road goes through
          List<float> Gaps(int s){ var l=new List<float>(); foreach(var q in Gates) if(q.city==Cur&&q.d==(s+2)%4){ float gx=q.x*Pitch-Half,gz=q.z*Pitch-Half; l.Add(s==0?gx:s==1?-gz:s==2?-gx:gz); } l.Sort(); return l; }
          List<(float a,float b)> Runs(int s){ var l=new List<(float,float)>(); float a=-o-w; foreach(var u in Gaps(s)){ l.Add((a,u-RoadH)); a=u+RoadH; } l.Add((a,o)); return l; }
          Vector3 ctr=new(OX,0,0);
          for(int s=0;s<4;s++){ mk.Push(ctr,s*90); foreach(var (a,b) in Runs(s)){ int n=Mathf.CeilToInt((b-a)/60); for(int q=0;q<n;q++){ float u0=Mathf.Lerp(a,b,q/(float)n),u1=Mathf.Lerp(a,b,(q+1f)/n); mk.Quad("sidewalk",new(u0,CurbH,-o-w),new(u0,CurbH,-o),new(u1,CurbH,-o),new(u1,CurbH,-o-w),W); } mk.Box("curb",new((Mathf.Max(a,-o)+b)/2,CurbH/2,-o-.1f),new(b-Mathf.Max(a,-o),CurbH,.2f),W,18); mk.Box("curb",new((a+b)/2,-.25f,-o-w+.05f),new(b-a,.79f,.1f),W,1); }
            foreach(var u in Gaps(s)){ float g0=u-RoadH,g1=u+RoadH; mk.Quad("asphalt",new(g0,0,-o-w),new(g0,0,-o),new(g1,0,-o),new(g1,0,-o-w),W); mk.Quad("curb",new(g0,0,-o),new(g0,CurbH,-o),new(g0,CurbH,-o-w),new(g0,0,-o-w),W); mk.Quad("curb",new(g1,0,-o-w),new(g1,CurbH,-o-w),new(g1,CurbH,-o),new(g1,0,-o),W); } mk.Pop(); }
          mk.Build(t.transform,false);
          for(int s=0;s<4;s++){ var c=Node("edge",t.transform); c.transform.localPosition=ctr; c.transform.localEulerAngles=new(0,s*90,0); foreach(var (a,b) in Runs(s)) Col(c,new((a+b)/2,CurbH/2,-o-w/2),new(b-a,CurbH,w)); } }
    }
    /// Country roads and the highway leave the grid here.
    public static bool Gate(int x,int z){ foreach(var q in Gates) if(q.city==Cur&&q.x==x&&q.z==z) return true; return false; }
    /// Is there a street leaving node (x,z) in direction a?
    public static bool Arm(int x,int z,int a){ var d=Dir(a); int X=x+d.x,Z=z+d.y; return (X>=0&&Z>=0&&X<=N&&Z<=N)||Gate(X,Z); }
    static void Ground(MeshKit mk,string m,float x0,float z0,float x1,float z1,float y,Color c){ foreach(var q in Subway.Cut(Rect.MinMaxRect(x0,z0,x1,z1))) mk.Quad(m,new(q.xMin,y,q.yMin),new(q.xMin,y,q.yMax),new(q.xMax,y,q.yMax),new(q.xMax,y,q.yMin),c); }
    void Marks(MeshKit mk,float a,float c,float L,bool alongX){
        void R(string m,float s0,float s1,float o,float hw){ if(alongX) mk.Quad(m,new(s0,.012f,c+o-hw),new(s0,.012f,c+o+hw),new(s1,.012f,c+o+hw),new(s1,.012f,c+o-hw),W); else mk.Quad(m,new(c+o-hw,.012f,s0),new(c+o-hw,.012f,s1),new(c+o+hw,.012f,s1),new(c+o+hw,.012f,s0),W); }
        R("paintY",a+4,a+L-4,-.14f,.06f); R("paintY",a+4,a+L-4,.14f,.06f);
        for(float s=a+8;s<a+L-8;s+=6){ R("paint",s,s+.12f,-5.6f,1.2f); R("paint",s,s+.12f,5.6f,1.2f); }
        for(float s=a+8;s<a+L-13;s+=6) foreach(var o in new[]{-5.75f,5.75f}) if(rng.NextDouble()<(Mathf.Max(Mathf.Abs(c),Mathf.Abs(s+3))>CoreHalf+8?.2:.45)) parked.Add(new[]{ alongX?new Vector3(s+3,0,c+o):new Vector3(c+o,0,s+3), alongX?new Vector3(o<0?1:-1,0,0):new Vector3(0,0,o<0?-1:1) });
    }
    // ------------------------------------------------------------------ blocks
    void Block(float cx,float cz,int bx,int bz,ref int k,Dictionary<string,int> used){
        float h=(Pitch-RoadH*2)/2-Walk;
        for(int side=0;side<2;side++){
            float rem=h*2; float[] ws=new float[3]; ws[0]=F(16.5f,20f); ws[1]=F(16.5f,20f); ws[2]=rem-ws[0]-ws[1]; float u=-h;
            for(int j=0;j<3;j++){
                float w=ws[j]; var kd=Kinds[k%Kinds.Length]; k++; used.TryGetValue(kd.kind,out int n); used[kd.kind]=n+1;
                float centerU=u+w/2; u+=w;
                var g=Node("Building",blockRoot); g.transform.position=side==0?new Vector3(cx+centerU,CurbH,cz-h):new Vector3(cx-centerU,CurbH,cz+h); g.transform.eulerAngles=new(0,side==0?0:180,0);
                var p=g.AddComponent<Place>(); p.kind=kd.kind; p.sign=kd.signs[n%kd.signs.Length]; p.title=SignNames[p.sign]+(n>=kd.signs.Length?" "+(n/kd.signs.Length+1):""); p.w=w; p.d=20; p.twoStory=kd.two; p.seed=rng.Next();
                p.floors=Mathf.Max(kd.two?2:1,Rn(2,6)+((bx+bz)%3==0?Rn(1,4):0)); if(kd.kind=="Hotel"||kd.kind=="Office") p.floors=Rn(7,10);
                p.interiorDepth=kd.kind is "Grocery" or "Furniture" or "Library" or "Bookstore" or "Arcade" or "Hotel"?18.5f:kd.kind is "Apartment" or "Gallery" or "Office"?14.5f:12.5f;
                Building(p,j==0,j==2); places.Add(p); Proxy(p); } }
        Courtyard(cx,cz,h);
    }
    void Courtyard(float cx,float cz,float h){
        var g=Node("Courtyard",blockRoot); var mk=new MeshKit(); float zh=h-20;
        Ground(mk,"plaza",cx-h,cz-zh,cx+h,cz+zh,CurbH+.01f,new(.85f,.83f,.8f));
        for(int i=-1;i<=1;i++){ float x=cx+i*15; mk.Box("curb",new(x,CurbH+.2f,cz),new(6,.45f,3),W); mk.Quad("grass",new(x-2.8f,CurbH+.43f,cz-1.3f),new(x-2.8f,CurbH+.43f,cz+1.3f),new(x+2.8f,CurbH+.43f,cz+1.3f),new(x+2.8f,CurbH+.43f,cz-1.3f),W); Col(g,new(x,CurbH+.2f,cz),new(6,.5f,3)); Tree(g.transform,new(x,CurbH+.4f,cz),.85f); Bench(mk,g,new(x,CurbH,cz-2.3f),0); Bench(mk,g,new(x+1.5f,CurbH,cz+2.3f),180); }
        for(int i=0;i<3;i++){ var q=new Vector3(cx+F(-h+6,h-8),CurbH,cz+(rng.Next(2)==0?-1:1)*(zh-1)); Out("trashbag",g.transform,q,F(0,360)); if(i==0) Out("utility_box_01",g.transform,q+Vector3.right*2,q.z>cz?0:180); if(i==1&&!Subway.Blocked(q+Vector3.right*3)) Dumpster(mk,g,q+Vector3.right*3); }
        mk.Build(g.transform,true); Layer(g,8); }
    void Dumpster(MeshKit mk,GameObject g,Vector3 p){ mk.Box("xmetal",p+Vector3.up*.65f,new(2.2f,1.1f,1.1f),Hex("2F5D46")); mk.Box("xmetal",p+Vector3.up*1.25f,new(2.3f,.1f,1.2f),Hex("262B2A")); mk.Blob(p+Vector3.up*.02f,3f,1.9f); Col(g,p+Vector3.up*.7f,new(2.2f,1.4f,1.1f)); }
    // seat faces local -z, back is at +z
    void Bench(MeshKit mk,GameObject g,Vector3 p,float yaw){ if(Subway.Blocked(p)) return; mk.Push(p,yaw); for(int i=0;i<4;i++) mk.Box("xwood",new(0,.45f,-.2f+i*.14f),new(1.8f,.05f,.11f),W,63); for(int i=0;i<3;i++) mk.Box("xwood",new(0,.62f+i*.14f,.3f+i*.03f),new(1.8f,.1f,.04f),W); foreach(var s in new[]{-.8f,.8f}){ mk.Box("xmetal",new(s,.22f,.02f),new(.06f,.44f,.5f),Hex("222426")); mk.Box("xmetal",new(s,.7f,.36f),new(.06f,.6f,.05f),Hex("222426")); } mk.Pop(); mk.Blob(p,2.3f,1f,yaw);
        var q=Node("bench",g.transform); q.transform.position=p; q.transform.eulerAngles=new(0,yaw,0); Col(q,new(0,.25f,.05f),new(1.8f,.5f,.6f)); Interact.Add(q.transform,p+Vector3.up*.6f,"Sit on the bench","sit",Quaternion.Euler(0,yaw+180,0)); }
    GameObject Out(string n,Transform par,Vector3 p,float yaw,float s=1){ if(Subway.Blocked(p)) return null; var it=Catalog.I.Get(n); if(it==null||!it.prefab) return null; var g=Instantiate(it.prefab,par); g.transform.SetPositionAndRotation(p,Quaternion.Euler(0,yaw,0)); g.transform.localScale=Vector3.one*s; return g; }
    void Tree(Transform par,Vector3 p,float s){ string n=Pick("Tree_1","Tree_3","Tree_5","Tree_8","Birch_1","Birch_4"); var t=Out(n,par,p,F(0,360),s*F(.85f,1.15f)*(n.StartsWith("Birch")?.75f:1.1f)); if(t){ var c=Node("tc",par); c.transform.position=p; Col(c,new(0,1.5f,0),new(.5f,3,.5f)); } }
    void Park(float cx,float cz){
        var g=Node("Park",blockRoot); var mk=new MeshKit(); float h=(Pitch-RoadH*2)/2-Walk, y=CurbH+.02f;
        void Flat(string m,float x0,float z0,float x1,float z1,float yy)=>Ground(mk,m,cx+x0,cz+z0,cx+x1,cz+z1,yy,W);
        Flat("grass",-h,-h,h,h,y); Flat("plaza",-2,-h,2,h,y+.012f); Flat("plaza",-h,-2,-2,2,y+.012f); Flat("plaza",2,-2,h,2,y+.012f);
        for(int i=0;i<24;i++){ float a0=i*Mathf.PI/12,a1=(i+1)*Mathf.PI/12; Vector3 c=new(cx,y+.03f,cz); Vector3 d0=new(Mathf.Cos(a0),0,Mathf.Sin(a0)),d1=new(Mathf.Cos(a1),0,Mathf.Sin(a1));
            mk.Quad("plaza",c+d1*8f,c+d1*11f,c+d0*11f,c+d0*8f,W); mk.Quad("water",c,c+d1*8f,c+d0*8f,c+d0*.01f,W);
            float ya=-(a0+a1)/2*Mathf.Rad2Deg; mk.Push(c,ya); mk.Box("curb",new(8,.2f,0),new(.5f,.5f,2.15f),W); mk.Pop(); var cc=Node("pc",g.transform); cc.transform.position=c; cc.transform.eulerAngles=new(0,ya,0); Col(cc,new(8,.5f,0),new(.5f,1.3f,2.2f)); }
        mk.Cyl("curb",new(cx,y,cz),1.2f,1f,.7f,W,12); mk.Cyl("curb",new(cx,y+.7f,cz),.25f,.2f,1f,W,8); mk.Cyl("curb",new(cx,y+1.7f,cz),.5f,1.1f,.3f,W,12);
        for(int i=0;i<34;i++){ Vector3 p; int guard=0; do{ p=new(F(-h+2,h-2),0,F(-h+2,h-2)); } while((Mathf.Abs(p.x)<3.5f||Mathf.Abs(p.z)<3.5f||p.magnitude<13.5f)&&guard++<40); Tree(g.transform,new(cx+p.x,y,cz+p.z),F(1f,1.35f)); }
        for(int i=0;i<4;i++){ float a=i*90; Vector3 d=Quaternion.Euler(0,a,0)*Vector3.forward, r=Quaternion.Euler(0,a,0)*Vector3.right, c=new(cx,y,cz); foreach(var q in new[]{13.5f,20f}) Bench(mk,g,c+d*q+r*2.6f,a+90); Lamp(mk,g,c+d*17f-r*2.6f);
            Out("wooden_picnic_table",g.transform,c+d*19+r*13,a); for(int f=0;f<30;f++){ var fp=c+d*F(12.3f,24)+r*F(3.2f,4.4f); float fs=F(.09f,.14f); var fc=Color.HSVToRGB(Pick(.0f,.13f,.9f,.78f),.6f,.95f); if(Subway.Blocked(fp)) continue; mk.Cyl("xwhite",fp,.02f,.02f,.22f,Hex("4F7B3A"),3,false); mk.Box("xwhite",fp+Vector3.up*.25f,Vector3.one*fs,fc); } }
        mk.Build(g.transform,true); Interact.Add(g.transform,new(cx,y+1,cz-8),"Make a wish","The fountain keeps your coin, and your secret.",default); }
    void Plaza(float cx,float cz){
        var g=Node("Plaza",blockRoot); var mk=new MeshKit(); float h=(Pitch-RoadH*2)/2-Walk,y=CurbH+.02f; Vector3 c=new(cx,y,cz); Ground(mk,"plaza",cx-h,cz-h,cx+h,cz+h,y,W);
        for(int i=0;i<4;i++) mk.Box("x_stone",c+Vector3.up*(.2f+i*.4f),new(9-i*1.6f,.4f,9-i*1.6f),W); Col(g,c+Vector3.up*.8f,new(6,1.6f,6)); mk.Box("x_stone",c+Vector3.up*4.5f,new(1.8f,6,1.8f),W); mk.Box("x_stone",c+Vector3.up*7.6f,new(2.4f,.4f,2.4f),W); Col(g,c+Vector3.up*4,new(2,7,2)); Out("horse_statue_01",g.transform,c+Vector3.up*7.8f,0,14);
        for(int i=0;i<4;i++){ float a=i*90; Vector3 d=Quaternion.Euler(0,a,0)*Vector3.forward,r=Quaternion.Euler(0,a,0)*Vector3.right;
            for(int s=-1;s<=1;s+=2){ Vector3 p=c+d*15+r*(11*s); mk.Push(p,a); mk.Box("curb",new(0,.25f,0),new(3,.5f,3),W); mk.Quad("grass",new(-1.3f,.51f,-1.3f),new(-1.3f,.51f,1.3f),new(1.3f,.51f,1.3f),new(1.3f,.51f,-1.3f),W); mk.Pop(); Col(g,p+Vector3.up*.25f,new(3,.5f,3)); Tree(g.transform,p+Vector3.up*.5f,1); Bench(mk,g,c+d*10.5f+r*(6f*s),a); }
            Lamp(mk,g,c+d*18);
            Vector3 k=c+d*21.5f+r*14; mk.Push(k,a); Color aw=Pick(Hex("C8473B"),Hex("2F7A6B"),Hex("D69A2D"),Hex("3B5FA0")); for(int s=-1;s<=1;s+=2) for(int t=-1;t<=1;t+=2) mk.Box("xwood",new(s*1.9f,1.2f,t*1.1f),new(.1f,2.4f,.1f),W); mk.Box("xwood",new(0,.5f,-.6f),new(3.8f,1f,.9f),W);
            for(int q=0;q<8;q++){ Color cc=q%2==0?aw:Hex("F3EDE0"); float x0=-2.1f+q*.525f; mk.Quad("xwhite",new(x0,2.35f,-1.5f),new(x0,2.9f,0),new(x0+.525f,2.9f,0),new(x0+.525f,2.35f,-1.5f),cc); mk.Quad("xwhite",new(x0+.525f,2.35f,1.5f),new(x0+.525f,2.9f,0),new(x0,2.9f,0),new(x0,2.35f,1.5f),cc); mk.Quad("xwhite",new(x0,2.1f,-1.5f),new(x0,2.35f,-1.5f),new(x0+.525f,2.35f,-1.5f),new(x0+.525f,2.1f,-1.5f),cc); }
            for(int q=0;q<6;q++){ string f=Pick("f_orange","f_apple","f_tomato","f_pear","f_lemon","f_eggplant","f_pumpkin","f_cabbage"); for(int e=0;e<9;e++) mk.Prefab(f,new(-1.6f+q*.62f+(e%3)*.17f,1.0f,-.9f+(e/3)*.19f),F(0,360),.7f); } mk.Pop(); mk.Blob(k,5,3,a);
            var kc=Node("stall",g.transform); kc.transform.position=k; kc.transform.eulerAngles=new(0,a,0); Col(kc,new(0,.6f,-.4f),new(3.8f,1.2f,1.4f)); Interact.Add(kc.transform,k+Vector3.up,"Browse the stall","\"Picked this morning. Try the pears.\"",default); }
        mk.Build(g.transform,true); }
    void Lamp(MeshKit mk,GameObject g,Vector3 p){ Color m=Hex("26312E"); mk.Cyl("xmetal",p,.22f,.14f,.5f,m,8); mk.Cyl("xmetal",p+Vector3.up*.5f,.08f,.06f,3.4f,m,6); mk.Box("xmetal",p+Vector3.up*3.9f,new(.5f,.06f,.5f),m,63); mk.Cyl("xemis",p+Vector3.up*3.93f,.16f,.24f,.5f,Hex("FFE7B8"),6,false); mk.Cyl("xmetal",p+Vector3.up*4.43f,.32f,.02f,.25f,m,6); lamps.Add(p+Vector3.up*4.1f); Col(g,p+Vector3.up*1.5f,new(.3f,3,.3f)); }
    void StreetFurniture(){
        for(int x=0;x<N;x++) for(int z=0;z<N;z++){ var g=Node("Furniture"+x+z); g.layer=8; char zn=Zone(x,z); var mk=new MeshKit(); float cx=StreetX(x)+Pitch/2,cz=Street(z)+Pitch/2,h=(Pitch-RoadH*2)/2-.75f; Vector3 o=new(cx,CurbH,cz);
            for(int s=0;s<4;s++){ Quaternion q=Quaternion.Euler(0,s*90,0);
                for(int i=0;i<3;i++) if(i==1||zn!='H') Lamp(mk,g,o+q*new Vector3(-18+i*18,0,-h));
                for(int i=zn=='H'?1:0;i<(zn=='H'?3:zn=='I'?0:4);i++){ float u=-26+i*17.2f+F(-.6f,.6f); if(i==1||i==2) u+=i==1?-.5f:.5f; Vector3 p=o+q*new Vector3(u,0,-h+.05f); mk.Push(p,s*90); mk.Box("xmetal",new(0,.02f,0),new(1.3f,.03f,1.3f),Hex("3A3630")); mk.Pop(); Tree(g.transform,p,.8f); }
                { Vector3 p=o+q*new Vector3(F(4,7),0,-h+.1f); Color red=Hex("B8332B"); mk.Cyl("xmetal",p,.14f,.14f,.6f,red,8); mk.Cyl("xmetal",p+Vector3.up*.6f,.17f,.05f,.2f,red,8); mk.Push(p,s*90); mk.Box("xmetal",new(0,.42f,0),new(.46f,.13f,.13f),red); mk.Pop(); Col(g,p+Vector3.up*.4f,new(.4f,.8f,.4f)); }
                if(zn is 'H' or 'I'){ if(zn=='H'&&s%2==0) Bench(mk,g,o+q*new Vector3(F(-4.5f,-2.5f),0,-h+.35f),s*90); continue; }
                { Vector3 p=o+q*new Vector3(F(-14.5f,-12),0,-h+.2f); mk.Cyl("xmetal",p,.3f,.34f,.95f,Hex("2C3A35"),10); mk.Cyl("xmetal",p+Vector3.up*.95f,.36f,.2f,.15f,Hex("1E2724"),10); Col(g,p+Vector3.up*.5f,new(.6f,1,.6f)); mk.Blob(p,1.1f,1.1f); }
                if(s%2==0){ Vector3 p=o+q*new Vector3(13.5f,0,-h+.1f); mk.Push(p,s*90+180); mk.Box("xmetal",new(0,.6f,0),new(.5f,.9f,.45f),Pick(Hex("1F4E8C"),Hex("B8332B"),Hex("D9A326"))); mk.Box("xmetal",new(0,.1f,0),new(.1f,.2f,.1f),Color.black); mk.Pop(); Col(g,p+Vector3.up*.5f,new(.5f,1,.45f)); }
                Bench(mk,g,o+q*new Vector3(F(-4.5f,-2.5f),0,-h+.35f),s*90); }
            mk.Build(g.transform,true); Layer(g,8); }
        for(int x=0;x<=N;x++) for(int z=0;z<=N;z++) for(int a=0;a<4;a++){ var d=Dir(a); if(!Arm(x,z,(a+2)&3)) continue;
            var g=Node("Signal"); Vector3 f=new(d.x,0,d.y), r=new(d.y,0,-d.x); g.transform.position=new Vector3(StreetX(x),CurbH,Street(z))+f*(RoadH+.5f)+r*(RoadH+.5f); g.transform.rotation=Quaternion.LookRotation(f);
            var mk=new MeshKit(); Color m=Hex("2A2D2E"); mk.Cyl("xmetal",Vector3.zero,.1f,.08f,5.2f,m,7); mk.Box("xmetal",new(-2.6f,5.1f,0),new(5.3f,.1f,.1f),m,63); mk.Box("xmetal",new(-5.2f,4.75f,0),new(.4f,1.1f,.3f),Hex("1C1E1F"),63); mk.Build(g.transform,true); Col(g,new(0,2,0),new(.25f,4,.25f));
            g.AddComponent<Signal>().Init(a,x,z); Layer(g,8); }
    }
    /// 0 north(+z) 1 east(+x) 2 south 3 west
    public static Vector2Int Dir(int a)=>a==0?new(0,1):a==1?new(1,0):a==2?new(0,-1):new(-1,0);
    void Tower(MeshKit mk,Vector3 p,float w,float d,float h){ Color c=new(F(0,1),F(0,1),F(0,1)); int fl=Mathf.RoundToInt(h/3.4f); h=fl*3.4f; mk.Push(p);
        for(int s=0;s<4;s++){ float ww=s%2==0?w:d, dd=s%2==0?d:w; int bays=Mathf.Max(2,Mathf.RoundToInt(ww/2.8f)); mk.Push(Vector3.zero,s*90); mk.Quad("tower",new(-ww/2,0,-dd/2),new(-ww/2,h,-dd/2),new(ww/2,h,-dd/2),new(ww/2,0,-dd/2),c,new Rect(0,0,bays,fl)); mk.Pop(); }
        mk.Box("x_conc",new(0,h+.3f,0),new(w+.4f,.8f,d+.4f),new(.8f,.78f,.75f)); if(h>40) mk.Box("x_conc",new(0,h+3,0),new(w*.5f,5,d*.5f),new(.7f,.7f,.7f)); mk.Pop(); }
    // ------------------------------------------------------------------ building shell
    /// Saltmere is a harbor town: whitewash and pastel render, more of it the nearer you get to the water.
    static void Seaside(Place p,ref string wall,ref Color tint){ if(p.kind is "Warehouse"||p.floors>9) return; var r=new System.Random(p.seed); float near=Mathf.InverseLerp(BX-250,BX+230,p.transform.position.x); if(r.NextDouble()>.35f+.65f*near) return; wall=r.Next(4)==0?"x_siding":"x_plaster2"; string[] c={"FFFDF6","FFFFFF","FFF3DC","F6D9C4","F3C7B8","CFE6E4","BFDCE8","F7E6A8","D9E8CC","F4D3D8","E4DAF0"}; tint=Hex(c[r.Next(c.Length)])*(wall=="x_siding"?1f:1.18f); tint.a=1; }
    static readonly string[] Walls={"x_brick1","x_brick2","x_brick3","x_brick4","x_plaster1","x_plaster2","x_stone","x_tile","x_facade"};
    public void Building(Place p,bool leftEnd,bool rightEnd){
        var g=p.gameObject; var mk=new MeshKit(); float W2=p.w/2,G=4.2f,S=3.2f,H=G+(p.floors-1)*S,D=p.d; string wall=Pick(Walls); Color tint=Color.Lerp(W,Color.HSVToRGB(F(0,.13f),.18f,1),F(0,1)); if(p.transform.position.x>City.BX-City.Edge) Seaside(p,ref wall,ref tint);
        Color trim=Pick(Hex("E9E2D3"),Hex("2E3236"),Hex("6B4A34"),Hex("C9C2B4"),Hex("39453F")); Color store=Pick(Hex("20332E"),Hex("2A2F3A"),Hex("4A2326"),Hex("3A2B20"),Hex("1E3A52"),Hex("E6DFD0"),Hex("5B6B4E"),Hex("151618"));
        bool modern=p.kind is "Office" or "Electronics" or "Bank"||rng.Next(5)==0; float bay=modern?F(2.8f,3.4f):F(2.3f,3.0f);
        var fake=Node("FakeGlass",g.transform); var fk=new MeshKit(); p.fakeGlass=fake;
        const float dw=1.0f; float pier=.7f; float gx=W2-pier;
        mk.Box(wall,new(-W2+pier/2,G/2,.15f),new(pier,G,.3f),tint,15); mk.Box(wall,new(W2-pier/2,G/2,.15f),new(pier,G,.3f),tint,15);
        mk.Box("xwhite",new(0,3.55f,.12f),new(p.w-.02f,1.3f,.36f),store,63);
        mk.Box("xwhite",new(0,4.2f,.02f),new(p.w+.04f,.14f,.5f),trim,63);
        for(int s=-1;s<=1;s+=2){ float x0=s*dw,x1=s*gx; float mid=(x0+x1)/2,len=Mathf.Abs(x1-x0); mk.Box("xwhite",new(mid,.25f,.14f),new(len,.5f,.24f),store,31); mk.Box("xwhite",new(mid,.52f,.08f),new(len,.05f,.34f),trim,31);
            int n=Mathf.Max(1,Mathf.RoundToInt(len/2.0f)); for(int i=0;i<=n;i++){ float x=Mathf.Lerp(x0,x1,i/(float)n); mk.Box("xwhite",new(x,1.72f,.14f),new(.09f,2.45f,.14f),store,15); }
            mk.Box("xwhite",new(mid,2.25f,.14f),new(len,.05f,.1f),store,63);
            fk.Quad("shopwin",new(mid-len/2,.5f,.16f),new(mid-len/2,2.95f,.16f),new(mid+len/2,2.95f,.16f),new(mid+len/2,.5f,.16f),new(F(0,1),F(0,1),F(0,1)),new Rect(0,0,1,1)); }
        fk.Quad("shopwin",new(-dw,.0f,.22f),new(-dw,2.95f,.22f),new(dw,2.95f,.22f),new(dw,0,.22f),new(F(0,1),F(0,1),0),new Rect(0,0,1,1));
        mk.Box("xwhite",new(0,2.65f,.14f),new(dw*2,.1f,.14f),store,63);
        mk.Quad("xmetal",new(-dw,.012f,-.1f),new(-dw,.012f,.35f),new(dw,.012f,.35f),new(dw,.012f,-.1f),Hex("8C8A86"));
        { float sh=Mathf.Min(1.1f,(p.w-3)/4.4f),sw=sh*4; mk.Box("xwhite",new(0,3.55f,-.1f),new(sw+.16f,sh+.14f,.08f),trim,63); SignQuad(mk,"sign",p.sign,new(0,3.55f,-.15f),sw,sh); }
        if(rng.Next(3)!=0){ int b=p.kind switch{"Bookstore"=>50,"Library"=>50,"Cafe"=>49,"Bakery"=>49,"Restaurant"=>51,"Bar"=>52,"Hotel"=>61,"Grocery"=>53,_=>48}; if(p.kind=="Restaurant"&&p.sign!=13) b=48; float bx=W2-1f; mk.Push(new(bx,3.1f,-.75f),90); mk.Box("xmetal",Vector3.zero,new(1.15f,.36f,.1f),Hex("18191A"),63); SignQuad(mk,"sign",b,new(0,0,-.055f),1.08f,.28f); mk.Push(Vector3.zero,180); SignQuad(mk,"sign",b,new(0,0,-.055f),1.08f,.28f); mk.Pop(); mk.Pop(); mk.Box("xmetal",new(bx,3.1f,-.1f),new(.05f,.05f,.3f),Hex("18191A")); }
        if(rng.Next(2)==0&&!modern){ Color ac=Pick(Hex("A93A34"),Hex("2E6B57"),Hex("2F4F86"),Hex("C98A2B"),Hex("5A3A5E")),a2=rng.Next(2)==0?Hex("EFE8DA"):Dk(ac,.85f); for(int s=-1;s<=1;s+=2){ float x0=s*(dw+.15f),x1=s*gx; float a=Mathf.Min(x0,x1),b=Mathf.Max(x0,x1); int n=Mathf.Max(3,(int)((b-a)/.45f)); for(int i=0;i<n;i++){ float u0=Mathf.Lerp(a,b,i/(float)n),u1=Mathf.Lerp(a,b,(i+1)/(float)n); Color c=i%2==0?ac:a2; mk.Quad("xwhite",new(u0,2.55f,-1.25f),new(u0,2.93f,0),new(u1,2.93f,0),new(u1,2.55f,-1.25f),c); mk.Quad("xwhite",new(u1,2.55f,-1.25f),new(u1,2.92f,0),new(u0,2.92f,0),new(u0,2.55f,-1.25f),Dk(c,.7f)); mk.Quad("xwhite",new(u0,2.32f,-1.25f),new(u0,2.55f,-1.25f),new(u1,2.55f,-1.25f),new(u1,2.32f,-1.25f),c); } } }
        mk.Push(new(0,0,D),180); WallRun(mk,fk,p,wall,tint,trim,p.w,0,G,bay,false,modern); for(int f=1;f<p.floors;f++) WallRun(mk,fk,p,wall,tint,trim,p.w,G+(f-1)*S,S,bay,false,modern); mk.Pop();
        for(int sd=0;sd<2;sd++){ bool open=sd==0?leftEnd:rightEnd; mk.Push(new(sd==0?-W2:W2,0,D/2),sd==0?90:-90);
            if(open){ WallRun(mk,fk,p,wall,tint,trim,D,0,G,bay*1.2f,false,modern,true); for(int f=1;f<p.floors;f++) WallRun(mk,fk,p,wall,tint,trim,D,G+(f-1)*S,S,bay,false,modern); }
            else mk.Quad(wall,new(-D/2,G,0),new(-D/2,H,0),new(D/2,H,0),new(D/2,G,0),tint);
            mk.Pop(); }
        for(int f=1;f<p.floors;f++){ WallRun(mk,fk,p,wall,tint,trim,p.w,G+(f-1)*S,S,bay,f==1&&p.twoStory,modern); if(!modern&&f<p.floors-1&&f%2==0) mk.Box("xwhite",new(0,G+f*S,-.04f),new(p.w,.12f,.12f),trim,63); }
        if(p.floors>2&&!modern&&rng.Next(3)==0) for(int f=1;f<p.floors;f++){ float y=G+(f-1)*S+.55f; for(int s=-1;s<=1;s+=2){ float x=s*p.w*.25f; mk.Box("xmetal",new(x,y,-.5f),new(2.6f,.1f,1),Hex("34383A"),63); mk.Box("xmetal",new(x,y+.95f,-.97f),new(2.6f,.05f,.05f),Hex("24282A"),63); for(int i=0;i<9;i++) mk.Box("xmetal",new(x-1.28f+i*.32f,y+.5f,-.97f),new(.03f,.95f,.03f),Hex("24282A"),15); if(rng.Next(2)==0){ mk.Box("xwood",new(x+.5f,y+.25f,-.75f),new(.8f,.3f,.3f),W); for(int q=0;q<6;q++) mk.Box("xwhite",new(x+.2f+q*.12f,y+.47f,-.75f+F(-.1f,.1f)),Vector3.one*F(.12f,.2f),q%2==0?Hex("5E8A45"):Color.HSVToRGB(F(0,1),.6f,.9f)); } } }
        mk.Quad("roof",new(-W2,H,0),new(-W2,H,D),new(W2,H,D),new(W2,H,0),W); float ph=F(.6f,1.1f);
        mk.Box(wall,new(0,H+ph/2,.15f),new(p.w,ph,.3f),tint); mk.Box(wall,new(0,H+ph/2,D-.15f),new(p.w,ph,.3f),tint); mk.Box(wall,new(-W2+.15f,H+ph/2,D/2),new(.3f,ph,D),tint); mk.Box(wall,new(W2-.15f,H+ph/2,D/2),new(.3f,ph,D),tint);
        if(!modern){ mk.Box("xwhite",new(0,H+ph,-.12f),new(p.w+.1f,.18f,.6f),trim,63); mk.Box("xwhite",new(0,H+ph-.25f,-.06f),new(p.w+.05f,.3f,.3f),trim,63); for(float x=-W2+.5f;x<W2;x+=.9f) mk.Box("xwhite",new(x,H+ph-.5f,-.12f),new(.16f,.3f,.28f),trim,47); }
        else mk.Box("xmetal",new(0,H+ph,.1f),new(p.w+.06f,.1f,.5f),trim,63);
        int ac2=Rn(1,4); for(int i=0;i<ac2;i++){ Vector3 q=new(F(-W2+2,W2-2),H,F(4,D-4)); mk.Box("xmetal",q+Vector3.up*.6f,new(F(1.2f,2.2f),1.2f,F(1.2f,2)),Hex("A9ADAF")); mk.Cyl("xmetal",q+Vector3.up*1.2f,.45f,.45f,.12f,Hex("3A3D3F"),10); }
        if(rng.Next(3)==0&&p.floors>3){ Vector3 q=new(F(-3,3),H,D*.6f); for(int i=0;i<4;i++) mk.Box("xmetal",q+new Vector3(i%2*2-1,1.2f,i/2*2-1),new(.15f,2.4f,.15f),Hex("3A3028")); mk.Cyl("xwood",q+Vector3.up*2.4f,1.6f,1.6f,2.6f,Hex("B98E66"),14); mk.Cyl("xmetal",q+Vector3.up*5,1.8f,.05f,1,Hex("4A4440"),14); }
        p.leaves=new Transform[2]; for(int s=0;s<2;s++){ float sg=s==0?-1:1; var lf=Node("leaf"+s,g.transform); lf.transform.localPosition=new(sg*dw,0,.14f); var lk=new MeshKit(); Color dc=Dk(store,.9f); float m=-sg*dw/2;
            lk.Box("xwhite",new(m,.16f,0),new(dw,.32f,.06f),dc,63); lk.Box("xwhite",new(m,2.5f,0),new(dw,.2f,.06f),dc,63); lk.Box("xwhite",new(-sg*.05f,1.3f,0),new(.1f,2.6f,.06f),dc,15); lk.Box("xwhite",new(-sg*(dw-.05f),1.3f,0),new(.1f,2.6f,.06f),dc,15); lk.Box("xmetal",new(-sg*(dw-.16f),1.1f,0),new(.04f,.6f,.18f),Hex("C9A866"),63);
            lk.Quad("glass",new(m-dw/2,.32f,0),new(m-dw/2,2.4f,0),new(m+dw/2,2.4f,0),new(m+dw/2,.32f,0),W); if(s==1) SignQuad(lk,"sign",48,new(m,1.75f,-.02f),.5f,.13f); lk.Build(lf.transform,false); p.leaves[s]=lf.transform; }
        mk.Build(g.transform,true); fk.Build(fake.transform,false);
        Col(g,new((-W2-dw)/2,G/2,.15f),new(W2-dw,G,.3f)); Col(g,new((W2+dw)/2,G/2,.15f),new(W2-dw,G,.3f)); Col(g,new(0,(2.6f+G)/2,.15f),new(dw*2,G-2.6f,.3f));
        Col(g,new(-W2+.1f,H/2,D/2),new(.2f,H,D)); Col(g,new(W2-.1f,H/2,D/2),new(.2f,H,D)); Col(g,new(0,H/2,(p.interiorDepth+D)/2),new(p.w,H,D-p.interiorDepth));
        float up=p.twoStory?G+S-.1f:G; if(H-up>.05f) Col(g,new(0,(up+H)/2,p.interiorDepth/2),new(p.w,H-up,p.interiorDepth)); else Col(g,new(0,H,D/2),new(p.w,.1f,D));
        if(p.twoStory) Col(g,new(0,G+S/2,.15f),new(p.w,S,.3f));
        var bd=new Bounds(g.transform.TransformPoint(new(0,2,p.interiorDepth/2)),Vector3.zero); bd.Encapsulate(g.transform.TransformPoint(new(-W2,0,0))); bd.Encapsulate(g.transform.TransformPoint(new(W2,up,p.interiorDepth))); p.worldBounds=bd;
    }
    public static void SignQuad(MeshKit mk,string mat,int idx,Vector3 c,float w,float h){ if(idx>=192){ idx-=192; mat="sign4"; } else if(idx>=128){ idx-=128; mat="sign3"; } else if(idx>=64){ idx-=64; mat="sign2"; } float x=(idx%4)/4f,y=1-(idx/4+1)/16f; mk.Quad(mat,new(c.x-w/2,c.y-h/2,c.z),new(c.x-w/2,c.y+h/2,c.z),new(c.x+w/2,c.y+h/2,c.z),new(c.x+w/2,c.y-h/2,c.z),W,new Rect(x+.004f,y+.002f,.242f,.0585f)); }
    /// One storey of wall with recessed windows. Local frame: x right, faces -z.
    void WallRun(MeshKit mk,MeshKit fk,Place p,string wall,Color tint,Color trim,float w,float y,float h,float bay,bool real,bool modern,bool sideShop=false){
        int n=Mathf.Max(1,Mathf.FloorToInt((w-.8f)/bay)); float bw=w/n; float ww=modern?bw*.82f:bw*.5f, wh=modern?h*.68f:h*.56f, sill=modern?h*.14f:h*.25f; if(sideShop){ ww=bw*.55f; wh=1.9f; sill=1f; }
        const float rec=.16f; Color rv=Dk(trim,.8f), rv2=Dk(trim,.55f);
        for(int i=0;i<n;i++){ float c=-w/2+(i+.5f)*bw, a=c-bw/2,b=c+bw/2,l=c-ww/2,r=c+ww/2,s=y+sill,t=s+wh,e=y+h;
            mk.Quad(wall,new(a,y,0),new(a,e,0),new(l,e,0),new(l,y,0),tint); mk.Quad(wall,new(r,y,0),new(r,e,0),new(b,e,0),new(b,y,0),tint); mk.Quad(wall,new(l,y,0),new(l,s,0),new(r,s,0),new(r,y,0),tint); mk.Quad(wall,new(l,t,0),new(l,e,0),new(r,e,0),new(r,t,0),tint);
            mk.Quad("xwhite",new(l,s,0),new(l,t,0),new(l,t,rec),new(l,s,rec),rv); mk.Quad("xwhite",new(r,s,rec),new(r,t,rec),new(r,t,0),new(r,s,0),rv); mk.Quad("xwhite",new(l,t,rec),new(l,t,0),new(r,t,0),new(r,t,rec),rv2);
            if(!modern){ mk.Box("xwhite",new(c,s-.05f,-.02f),new(ww+.24f,.1f,rec*2+.1f),trim,63); mk.Box("xwhite",new(c,t+.09f,-.02f),new(ww+.2f,.18f,.1f),trim,63); mk.Box("xwhite",new(c,(s+t)/2,rec-.03f),new(ww,.05f,.05f),trim,49); mk.Box("xwhite",new(c,(s+t)/2,rec-.03f),new(.05f,wh,.05f),trim,13); }
            else { mk.Box("xmetal",new(c,s+wh*.3f,rec-.03f),new(ww,.05f,.05f),Hex("2A2D30"),49); mk.Box("xmetal",new(c,s-.03f,.02f),new(ww+.04f,.06f,.2f),Hex("2A2D30"),17); }
            var kit=real?fk:mk; var old=kit.M; kit.M=mk.M; kit.Quad("window",new(l,s,rec),new(l,t,rec),new(r,t,rec),new(r,s,rec),new(F(0,1),F(0,1),F(0,1)),new Rect(0,0,1,1)); kit.M=old;
            if(real) p.winRects.Add(new Rect(l,s,ww,wh));
            if(!modern&&!sideShop&&!real&&rng.Next(14)==0) mk.Box("xmetal",new(c,s+.25f,-.2f),new(.7f,.45f,.5f),Hex("B9BCBD"),63); }
    }
}
