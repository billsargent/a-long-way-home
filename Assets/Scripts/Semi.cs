using System.Collections.Generic; using UnityEngine;
/// Procedural semi tractor and box trailer. Tractor origin is its centre; trailer origin is its kingpin.
public static class Semi {
    public const float Hitch=-2.35f, TrailerBase=8.2f, TrailerBack=9.7f; public static readonly Vector3 CabSize=new(2.5f,3.9f,7.1f);
    static Mesh wheel, dual; static Color Hex(string s)=>City.Hex(s); static Color Dk(Color c,float k){ c*=k; c.a=1; return c; }
    static readonly Color Chrome=new(.82f,.84f,.86f), Black=new(.06f,.06f,.065f), Frame=new(.10f,.10f,.11f);
    /// Box whose top is shrunk and shifted: good enough for hoods, windscreens and fairings.
    public static void Taper(MeshKit k,string m,Vector3 c,Vector3 b,Vector2 top,float shiftZ,float h,Color col,bool glassFront=false){ float bx=b.x/2,bz=b.z/2,tx=top.x/2,tz=top.y/2; Vector3 P(float x,float y,float z)=>c+new Vector3(x,y,z);
        Vector3 a0=P(-bx,0,-bz),a1=P(bx,0,-bz),a2=P(bx,0,bz),a3=P(-bx,0,bz),t0=P(-tx,h,-tz+shiftZ),t1=P(tx,h,-tz+shiftZ),t2=P(tx,h,tz+shiftZ),t3=P(-tx,h,tz+shiftZ);
        k.Quad(m,a0,t0,t1,a1,col); k.Quad(m,a1,t1,t2,a2,col); k.Quad(m,a2,t2,t3,a3,col); k.Quad(m,a3,t3,t0,a0,col); k.Quad(m,t0,t3,t2,t1,col); }
    public static void XCyl(MeshKit k,string m,Vector3 c,float r,float len,Color col,int seg=14){ var o=k.M; k.M=o*Matrix4x4.TRS(c+Vector3.right*len*.5f,Quaternion.Euler(0,0,90),Vector3.one); k.Cyl(m,Vector3.zero,r,r,len,col,seg); k.Quad(m,new(-r,0,-r),new(-r,0,-r),new(-r,0,-r),new(-r,0,-r),col); k.M=o*Matrix4x4.TRS(c-Vector3.right*len*.5f,Quaternion.Euler(0,0,-90),Vector3.one); k.Cyl(m,Vector3.zero,r,r,.002f,col,seg); k.M=o; }
    public static void ZCyl(MeshKit k,string m,Vector3 c,float r,float len,Color col,int seg=14){ var o=k.M; k.M=o*Matrix4x4.TRS(c-Vector3.forward*len*.5f,Quaternion.Euler(90,0,0),Vector3.one); k.Cyl(m,Vector3.zero,r,r,len,col,seg); k.M=o*Matrix4x4.TRS(c+Vector3.forward*len*.5f,Quaternion.Euler(-90,0,0),Vector3.one); k.Cyl(m,Vector3.zero,r,r,.002f,col,seg); k.M=o; }
    static Transform Wheel(Transform par,float x,float z,bool dualTyre){
        var g=new GameObject("wheelpivot"); g.transform.SetParent(par,false); g.transform.localPosition=new(x,.5f,z); var k=new MeshKit(); float w=dualTyre?.6f:.3f, s=Mathf.Sign(x);
        XCyl(k,"xtyre",Vector3.zero,.5f,w,Black,18); XCyl(k,"xmetal",new(s*.012f,0,0),.29f,w,Chrome,14); XCyl(k,"xmetal",new(s*.05f,0,0),.12f,w,Dk(Chrome,.8f),10); for(int i=0;i<8;i++){ float a=i*Mathf.PI/4; k.Box("xmetal",new(s*(w/2+.02f),Mathf.Sin(a)*.2f,Mathf.Cos(a)*.2f),new(.04f,.045f,.045f),Dk(Chrome,.55f),63); }
        k.Build(g.transform,true); return g.transform; }
    public static Transform Cab(Transform par,int seed,out Transform[] wheels,out GameObject lamps){
        var root=new GameObject("Semi"); root.transform.SetParent(par,false); Color[] pal={Hex("A3222B"),Hex("1D4A85"),Hex("E9E8E2"),Hex("1F2226"),Hex("22614A"),Hex("C98A1E")}; Color c=pal[seed%pal.Length], c2=seed%2==0?Hex("F0EDE4"):Dk(c,.55f); var k=new MeshKit(); Color glass=new(.07f,.09f,.11f);
        // frame
        foreach(var s in new[]{-.42f,.42f}) k.Box("xmetal",new(s,.82f,-.3f),new(.12f,.26f,6.6f),Frame,63); k.Box("xmetal",new(0,.62f,2.4f),new(2f,.14f,.16f),Frame,63); foreach(var z in new[]{-1.75f,-3f}) k.Box("xmetal",new(0,.5f,z),new(1.9f,.16f,.16f),Frame,63);
        // hood
        Taper(k,"xpaint",new(0,.75f,2.42f),new(1.9f,0,2.0f),new(1.62f,1.75f),-.1f,1.22f,c); k.Box("xpaint",new(0,1.3f,1.42f),new(2.1f,1.0f,.3f),c);
        // fenders
        foreach(var s in new[]{-1f,1f}){ for(int i=0;i<6;i++){ float a0=Mathf.PI*i/6,a1=Mathf.PI*(i+1)/6; Vector3 q0=new(s*1.03f,.5f+Mathf.Sin(a0)*.66f,2.3f+Mathf.Cos(a0)*.72f),q1=new(s*1.03f,.5f+Mathf.Sin(a1)*.66f,2.3f+Mathf.Cos(a1)*.72f); Vector3 w=new(.22f,0,0); k.Quad("xpaint",q0-w,q1-w,q1+w,q0+w,c); k.Quad("xpaint",q0+w,q1+w,q1-w,q0-w,Dk(c,.3f)); }
            k.Box("xmetal",new(s*.86f,1.12f,3.42f),new(.3f,.24f,.1f),Chrome,63); k.Box("xwhite",new(s*.86f,1.12f,3.475f),new(.24f,.18f,.02f),Hex("DDE3E6"),63); k.Box("xwhite",new(s*1.02f,1.12f,3.43f),new(.07f,.14f,.05f),Hex("D9862B"),63); }
        // grille and bumper
        k.Box("xmetal",new(0,1.2f,3.4f),new(1.18f,1.05f,.1f),Chrome,63); for(int i=0;i<11;i++) k.Box("xmetal",new(-.5f+i*.1f,1.2f,3.455f),new(.035f,.92f,.03f),i%2==0?Dk(Chrome,.5f):Black,63); k.Box("xmetal",new(0,.5f,3.45f),new(2.45f,.36f,.2f),Chrome,63); k.Box("xmetal",new(0,.5f,3.56f),new(.6f,.16f,.02f),Frame,63);
        // cabin
        k.Box("xpaint",new(0,1.45f,.55f),new(2.3f,1.3f,1.6f),c); Taper(k,"xpaint",new(0,2.1f,.55f),new(2.3f,0,1.6f),new(2.12f,1.15f),-.2f,.85f,c);
        Taper(k,"xglass",new(0,2.17f,.62f),new(2.06f,0,1.5f),new(1.9f,1.06f),-.2f,.62f,glass); // windscreen block peeks through
        k.Quad("xglass",new(-1.0f,2.14f,1.365f),new(-.92f,2.8f,.985f),new(.92f,2.8f,.985f),new(1.0f,2.14f,1.365f),glass); // faces back for depth
        k.Quad("xglass",new(1.0f,2.14f,1.372f),new(.92f,2.8f,.992f),new(-.92f,2.8f,.992f),new(-1.0f,2.14f,1.372f),glass); k.Box("xpaint",new(0,2.46f,1.19f),new(.05f,.7f,.06f),c,63);
        foreach(var s in new[]{-1f,1f}){ float x=s*1.158f; Vector3 A=new(x,2.12f,.98f),B=new(s*1.082f,2.8f,.62f),C=new(s*1.082f,2.8f,-.02f),D=new(x,2.12f,-.02f); if(s<0) k.Quad("xglass",A,B,C,D,glass); if(s>0) k.Quad("xglass",D,C,B,A,glass); if(s<0) k.Quad("xglass",D+Vector3.left*.004f,C+Vector3.left*.004f,B+Vector3.left*.004f,A+Vector3.left*.004f,glass); else k.Quad("xglass",A+Vector3.right*.004f,B+Vector3.right*.004f,C+Vector3.right*.004f,D+Vector3.right*.004f,glass);
            k.Box("xmetal",new(s*1.165f,1.75f,.12f),new(.03f,.05f,.2f),Chrome,63); k.Box("xpaint",new(s*1.156f,1.5f,1.08f),new(.012f,1.15f,.02f),Dk(c,.45f),63); k.Box("xpaint",new(s*1.156f,1.5f,-.1f),new(.012f,1.15f,.02f),Dk(c,.45f),63); k.Box("xwhite",new(s*1.158f,1.25f,.5f),new(.01f,.12f,1.5f),c2,63);
            k.Box("xmetal",new(s*1.42f,2.35f,1.18f),new(.16f,.55f,.1f),Chrome,63); k.Box("xmetal",new(s*1.28f,2.55f,1.16f),new(.22f,.03f,.03f),Frame,63); k.Box("xmetal",new(s*1.28f,2.15f,1.16f),new(.22f,.03f,.03f),Frame,63);
            // tank, steps, stacks
            ZCyl(k,"xmetal",new(s*.98f,.66f,-.25f),.33f,1.7f,Chrome); foreach(var z in new[]{-.8f,.3f}) ZCyl(k,"xmetal",new(s*.98f,.66f,z),.345f,.06f,Dk(Chrome,.6f)); k.Box("xmetal",new(s*1.1f,.45f,1.05f),new(.3f,.05f,.6f),Dk(Chrome,.7f),63); k.Box("xmetal",new(s*1.1f,.8f,1.05f),new(.22f,.05f,.6f),Dk(Chrome,.7f),63);
            k.Cyl("xmetal",new(s*1.12f,1f,-1.72f),.085f,.085f,2.9f,Chrome,10); k.Cyl("xmetal",new(s*1.12f,1.5f,-1.72f),.12f,.12f,1.3f,Dk(Chrome,.8f),10);
            k.Box("xtyre",new(s*.95f,.55f,-3.72f),new(.6f,.6f,.03f),Black,63); for(int i=0;i<2;i++) k.Box("xmetal",new(s*.95f,1.06f,i==0?-1.75f:-3f),new(.64f,.04f,1.0f),Dk(Chrome,.5f),63); }
        // sleeper and roof fairing
        k.Box("xpaint",new(0,1.95f,-.85f),new(2.36f,2.3f,1.3f),c); k.Box("xwhite",new(0,1.25f,-.85f),new(2.372f,.12f,1.31f),c2,15); foreach(var s in new[]{-1f,1f}) k.Box("xglass",new(s*1.182f,2.4f,-.85f),new(.01f,.4f,.5f),glass,63);
        Taper(k,"xpaint",new(0,2.95f,-.28f),new(2.3f,0,2.4f),new(2.2f,1.0f),-.65f,.9f,c); for(int i=-2;i<=2;i++) k.Box("xemis",new(i*.4f,3.02f,.97f),new(.12f,.06f,.06f),new(1,.6f,.15f),63);
        // deck and fifth wheel
        k.Box("xmetal",new(0,.98f,-2.2f),new(1.1f,.04f,1.3f),Dk(Chrome,.55f),63); k.Cyl("xmetal",new(0,1.0f,Hitch),.42f,.42f,.12f,Frame,14); k.Box("xmetal",new(0,.95f,-3.65f),new(1.0f,.2f,.08f),Frame,63); foreach(var s in new[]{-.4f,.4f}) k.Box("xwhite",new(s,.95f,-3.7f),new(.16f,.12f,.03f),Hex("8E1216"),63);
        k.Blob(new(0,.01f,0),3.4f,8f); k.Build(root.transform,true);
        var wl=new List<Transform>(); foreach(var s in new[]{-1f,1f}){ wl.Add(Wheel(root.transform,s*1.02f,2.3f,false)); wl.Add(Wheel(root.transform,s*.92f,-1.75f,true)); wl.Add(Wheel(root.transform,s*.92f,-3f,true)); } wheels=wl.ToArray();
        lamps=new GameObject("lamps"); lamps.transform.SetParent(root.transform,false); foreach(var s in new[]{-1f,1f}) k.Box("xemis",new(s*.86f,1.12f,3.49f),new(.24f,.18f,.02f),new(1,.95f,.82f),63); k.Quad("beam",new(-2.6f,.03f,3.5f),new(-2.6f,.03f,16),new(2.6f,.03f,16),new(2.6f,.03f,3.5f),Color.white,new Rect(0,0,1,1)); k.Build(lamps.transform,false); return root.transform; }
    public static Transform Trailer(Transform par,int seed,out Transform[] wheels,out GameObject lamps){
        var root=new GameObject("Trailer"); root.transform.SetParent(par,false); var k=new MeshKit(); Color side=seed%3==0?Hex("F1EFE9"):seed%3==1?Hex("D9DEE2"):Hex("24303C"); float z0=.95f,z1=-TrailerBack,y0=1.2f,y1=4.0f,len=z0-z1,zc=(z0+z1)/2;
        k.Box("xpaint",new(0,(y0+y1)/2,zc),new(2.5f,y1-y0,len),side,63); for(float z=z1+.3f;z<z0;z+=.6f) foreach(var s in new[]{-1f,1f}) k.Box("xmetal",new(s*1.256f,(y0+y1)/2,z),new(.015f,y1-y0-.3f,.04f),Dk(side,.82f),63);
        foreach(var s in new[]{-1f,1f}){ k.Box("xmetal",new(s*1.25f,y0+.08f,zc),new(.05f,.16f,len),Dk(Chrome,.75f),63); k.Box("xmetal",new(s*1.25f,y1-.06f,zc),new(.05f,.12f,len),Dk(Chrome,.75f),63); for(float z=z1+.5f;z<z0;z+=1.6f) k.Box("xwhite",new(s*1.28f,y0+.08f,z),new(.01f,.07f,.4f),Hex("C22B22"),63); k.Box("xmetal",new(s*1.1f,.72f,-3.6f),new(.04f,.75f,4.4f),Dk(side,.75f),63); k.Box("xmetal",new(s*.55f,.75f,-1.5f),new(.12f,.95f,.12f),Frame,63); k.Box("xmetal",new(s*.55f,.3f,-1.5f),new(.26f,.04f,.3f),Frame,63); foreach(var z in new[]{-7.6f,-8.85f}) k.Box("xtyre",new(s*.95f,.62f,z-.62f),new(.55f,.55f,.02f),Black,63);
            // livery: one of the city's own shops
            int sign=(seed*7+3)%42; k.Push(new(s*1.272f,2.75f,-4.2f),s<0?90:-90); City.SignQuad(k,"sign",sign,Vector3.zero,6.4f,1.5f); k.Pop(); }
        k.Box("xmetal",new(0,1.05f,zc),new(.9f,.2f,len-1.2f),Frame,63); foreach(var z in new[]{-7.6f,-8.85f}) k.Box("xmetal",new(0,.5f,z),new(1.9f,.14f,.14f),Frame,63); k.Box("xmetal",new(0,.55f,z1+.1f),new(2.2f,.12f,.1f),Hex("D6D8D8"),63); foreach(var s in new[]{-.7f,.7f}) k.Box("xmetal",new(s,.85f,z1+.1f),new(.08f,.6f,.08f),Frame,63);
        // rear doors
        foreach(var s in new[]{-1f,1f}){ k.Box("xpaint",new(s*.61f,2.6f,z1-.02f),new(1.18f,2.6f,.04f),Dk(side,.95f),63); foreach(var q in new[]{.2f,.8f}) k.Box("xmetal",new(s*q,2.6f,z1-.06f),new(.035f,2.6f,.035f),Chrome,63); k.Box("xwhite",new(s*1.0f,1.12f,z1-.03f),new(.3f,.12f,.04f),Hex("8E1216"),63); } k.Blob(new(0,.01f,zc),3.2f,len+.8f); k.Build(root.transform,true);
        var wl=new List<Transform>(); foreach(var s in new[]{-1f,1f}) foreach(var z in new[]{-7.6f,-8.85f}) wl.Add(Wheel(root.transform,s*.92f,z,true)); wheels=wl.ToArray();
        lamps=new GameObject("lamps"); lamps.transform.SetParent(root.transform,false); foreach(var s in new[]{-1f,1f}) k.Box("xemis",new(s*1f,1.12f,z1-.06f),new(.3f,.12f,.02f),new(.75f,.04f,.03f),63); for(int i=-1;i<=1;i++) k.Box("xemis",new(i*.3f,3.94f,z1-.04f),new(.1f,.05f,.02f),new(.75f,.04f,.03f),63); k.Build(lamps.transform,false);
        var b=root.AddComponent<BoxCollider>(); b.center=new(0,2.3f,zc); b.size=new(2.4f,3.2f,len); return root.transform; }
    /// Open log bunks on a skeleton frame. Children "logs" and "boards" are its loads.
    public static Transform LogTrailer(Transform par,int seed,out Transform[] wheels,out GameObject lamps){
        var root=new GameObject("LogTrailer"); root.transform.SetParent(par,false); var k=new MeshKit(); float z0=.9f,z1=-TrailerBack,len=z0-z1,zc=(z0+z1)/2; Color fr=seed%2==0?Hex("B8382E"):Hex("2E5A3E");
        foreach(var s in new[]{-.45f,.45f}) k.Box("xmetal",new(s,1.12f,zc),new(.16f,.32f,len),fr,63); for(float z=z1+.5f;z<z0;z+=1.5f) k.Box("xmetal",new(0,1.1f,z),new(1,.14f,.14f),Frame,63);
        foreach(var z in new[]{.3f,-2.9f,-6.1f,-9.2f}){ k.Box("xmetal",new(0,1.36f,z),new(2.5f,.2f,.22f),Frame,63); foreach(var s in new[]{-1.2f,1.2f}) k.Box("xmetal",new(s,2.4f,z),new(.12f,2.1f,.14f),Chrome,63); }
        k.Box("xmetal",new(0,2.2f,z0),new(2.4f,1.9f,.1f),Dk(Chrome,.7f),63); foreach(var s in new[]{-1f,1f}){ k.Box("xmetal",new(s*.55f,.75f,-1.5f),new(.12f,.95f,.12f),Frame,63); foreach(var z in new[]{-7.6f,-8.85f}) k.Box("xtyre",new(s*.95f,.62f,z-.62f),new(.55f,.55f,.02f),Black,63); } foreach(var z in new[]{-7.6f,-8.85f}) k.Box("xmetal",new(0,.5f,z),new(1.9f,.14f,.14f),Frame,63); k.Box("xmetal",new(0,.6f,z1+.1f),new(2.2f,.12f,.1f),Hex("D6D8D8"),63); k.Blob(new(0,.01f,zc),3.2f,len+.8f); k.Build(root.transform,true);
        var wl=new List<Transform>(); foreach(var s in new[]{-1f,1f}) foreach(var z in new[]{-7.6f,-8.85f}) wl.Add(Wheel(root.transform,s*.92f,z,true)); wheels=wl.ToArray();
        lamps=new GameObject("lamps"); lamps.transform.SetParent(root.transform,false); foreach(var s in new[]{-1f,1f}) k.Box("xemis",new(s*.9f,1.0f,z1-.02f),new(.3f,.12f,.04f),new(.75f,.04f,.03f),63); k.Build(lamps.transform,false);
        var r=new System.Random(seed); var lg=new GameObject("logs").transform; lg.SetParent(root.transform,false); k.Push(new(0,1.46f,-4.45f),90); int[] row={5,5,5,4}; float y=0; for(int j=0;j<4;j++){ for(int i=0;i<row[j];i++){ float sh=.8f+.3f*(float)r.NextDouble(); Country.LogX(k,new(((float)r.NextDouble()-.5f)*.5f,.25f+y,(i-(row[j]-1)*.5f)*.45f),.2f+.04f*(float)r.NextDouble(),9.6f,new(sh,sh,sh)); } y+=.41f; } k.Pop(); k.Build(lg,true);
        var bd=new GameObject("boards").transform; bd.SetParent(root.transform,false); foreach(var z in new[]{-1.4f,-4.4f,-7.4f}) foreach(var s in new[]{-.55f,.55f}){ k.Push(new(s,1.44f,z),90); Country.Boards(k,Vector3.zero,2.7f,1.0f,5,r); k.Pop(); } k.Build(bd,true); SetLoad(root.transform,Country.Load.None);
        var b=root.AddComponent<BoxCollider>(); b.center=new(0,2.2f,zc); b.size=new(2.4f,2.4f,len); return root.transform; }
    public static void SetLoad(Transform tr,Country.Load l){ var a=tr?tr.Find("logs"):null; if(!a) return; a.gameObject.SetActive(l==Country.Load.Logs); tr.Find("boards").gameObject.SetActive(l==Country.Load.Boards); }
    /// Where the trailer's axle ends up when its kingpin is dragged to the new hitch point.
    public static void Follow(Vector3 hitch,ref Vector3 axle,Transform trailer){ var d=hitch-axle; d.y=0; if(d.sqrMagnitude<.01f) d=trailer.forward; d.Normalize(); axle=hitch-d*TrailerBase; trailer.SetPositionAndRotation(hitch,Quaternion.LookRotation(d)); }
}
