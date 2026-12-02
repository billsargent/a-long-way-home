using System.Collections.Generic; using UnityEngine; using UnityEngine.Rendering;
/// Collects geometry per material and bakes it into one mesh each, so a whole shop is a handful of draw calls.
public class MeshKit {
    class Buf { public List<Vector3> v=new(), n=new(); public List<Vector4> t=new(); public List<Vector2> u=new(); public List<Color32> c=new(); public List<int> i=new(); }
    readonly Dictionary<Material,Buf> bufs=new();
    public Matrix4x4 M=Matrix4x4.identity;
    readonly Stack<Matrix4x4> st=new();
    public void Push(Vector3 p,float yaw=0){ st.Push(M); M=M*Matrix4x4.TRS(p,Quaternion.Euler(0,yaw,0),Vector3.one); }
    public void Pop(){ M=st.Pop(); }
    Buf B(Material m){ if(!bufs.TryGetValue(m,out var b)) bufs[m]=b=new Buf(); return b; }
    static Material Mat(string n)=>Catalog.I.M(n);
    static Color32 Lin(Color c){ var l=c.linear; l.a=c.a; return l; }
    static Vector2 Plan(Vector3 p,Vector3 n){ float x=Mathf.Abs(n.x),y=Mathf.Abs(n.y),z=Mathf.Abs(n.z);
        return y>x&&y>z? new Vector2(p.x,p.z) : x>z? new Vector2(p.z,p.y) : new Vector2(p.x,p.y); }
    /// a,b,c,d go clockwise seen from the front: bottom-left, top-left, top-right, bottom-right.
    public void Quad(string mat,Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color col,Rect? uv=null,Color? bottom=null){
        var bf=B(Mat(mat)); int s=bf.v.Count;
        Vector3 n=Vector3.Cross(b-a,c-a); if(n.sqrMagnitude<1e-12f) n=Vector3.Cross(c-a,d-a); n.Normalize(); Vector3 wn=M.MultiplyVector(n); Vector3 tg=M.MultiplyVector((d-a).normalized);
        bf.v.Add(M.MultiplyPoint3x4(a)); bf.v.Add(M.MultiplyPoint3x4(b)); bf.v.Add(M.MultiplyPoint3x4(c)); bf.v.Add(M.MultiplyPoint3x4(d));
        for(int k=0;k<4;k++){ bf.n.Add(wn); bf.t.Add(new Vector4(tg.x,tg.y,tg.z,-1)); }
        Color32 l=Lin(col), lb=bottom.HasValue?Lin(bottom.Value):l; bf.c.Add(lb); bf.c.Add(l); bf.c.Add(l); bf.c.Add(lb);
        if(uv.HasValue){ var r=uv.Value; bf.u.Add(new(r.xMin,r.yMin)); bf.u.Add(new(r.xMin,r.yMax)); bf.u.Add(new(r.xMax,r.yMax)); bf.u.Add(new(r.xMax,r.yMin)); }
        else { bf.u.Add(Plan(a,n)); bf.u.Add(Plan(b,n)); bf.u.Add(Plan(c,n)); bf.u.Add(Plan(d,n)); }
        bf.i.Add(s); bf.i.Add(s+1); bf.i.Add(s+2); bf.i.Add(s); bf.i.Add(s+2); bf.i.Add(s+3);
    }
    /// faces: 1 front(-z) 2 back 4 left 8 right 16 top 32 bottom
    public void Box(string mat,Vector3 c,Vector3 sz,Color col,int faces=31,Rect? frontUv=null,bool allUv=false){
        Vector3 h=sz*.5f; float x0=c.x-h.x,x1=c.x+h.x,y0=c.y-h.y,y1=c.y+h.y,z0=c.z-h.z,z1=c.z+h.z;
        Rect? r=allUv?frontUv:null; if(frontUv.HasValue&&!allUv) r=new Rect(frontUv.Value.xMin+frontUv.Value.width*.06f,frontUv.Value.yMin+frontUv.Value.height*.06f,.0005f,.0005f);
        if((faces&1)!=0) Quad(mat,new(x0,y0,z0),new(x0,y1,z0),new(x1,y1,z0),new(x1,y0,z0),col,frontUv);
        if((faces&2)!=0) Quad(mat,new(x1,y0,z1),new(x1,y1,z1),new(x0,y1,z1),new(x0,y0,z1),col,r);
        if((faces&4)!=0) Quad(mat,new(x0,y0,z1),new(x0,y1,z1),new(x0,y1,z0),new(x0,y0,z0),col,r);
        if((faces&8)!=0) Quad(mat,new(x1,y0,z0),new(x1,y1,z0),new(x1,y1,z1),new(x1,y0,z1),col,r);
        if((faces&16)!=0) Quad(mat,new(x0,y1,z0),new(x0,y1,z1),new(x1,y1,z1),new(x1,y1,z0),col,r);
        if((faces&32)!=0) Quad(mat,new(x0,y0,z1),new(x0,y0,z0),new(x1,y0,z0),new(x1,y0,z1),col,r);
    }
    public void Cyl(string mat,Vector3 b,float r0,float r1,float h,Color col,int seg=10,bool cap=true,Rect? uv=null){
        Vector3 up=Vector3.up*h;
        for(int i=0;i<seg;i++){ float a0=i*Mathf.PI*2/seg,a1=(i+1)*Mathf.PI*2/seg; Vector3 d0=new(Mathf.Cos(a0),0,Mathf.Sin(a0)),d1=new(Mathf.Cos(a1),0,Mathf.Sin(a1));
            Rect? ur=null; if(uv.HasValue){ var u=uv.Value; ur=new Rect(u.x+u.width*((i*2f/seg)%1f),u.y,u.width*2f/seg,u.height); }
            Quad(mat,b+d0*r0,b+d0*r1+up,b+d1*r1+up,b+d1*r0,col,ur);
            if(cap&&r1>0&&i%2==0){ float a2=(i+2)*Mathf.PI*2/seg; Vector3 d2=new(Mathf.Cos(a2),0,Mathf.Sin(a2)); Quad(mat,b+up,b+up+d2*r1,b+up+d1*r1,b+up+d0*r1,col,uv.HasValue?new Rect(uv.Value.x+.01f,uv.Value.y+.004f,.001f,.001f):null); } } }
    /// Vertical wall with soft darkening at floor and ceiling. p0 is on the viewer's left.
    public void Wall(string mat,Vector3 p0,Vector3 p1,float h,Color c){
        float k=Mathf.Min(.5f,h*.3f); Vector3 u=Vector3.up; Color dk=c*.72f; dk.a=1; Color d2=c*.86f; d2.a=1;
        Quad(mat,p0,p0+u*k,p1+u*k,p1,c,null,dk);
        Quad(mat,p0+u*k,p0+u*(h-k),p1+u*(h-k),p1+u*k,c);
        Quad(mat,p0+u*(h-k),p0+u*h,p1+u*h,p1+u*(h-k),d2,null,c);
    }
    public void Blob(Vector3 c,float w,float d,float yaw=0){ Push(c,yaw); w*=.5f; d*=.5f; Quad("blob",new(-w,0.012f,-d),new(-w,0.012f,d),new(w,0.012f,d),new(w,0.012f,-d),Color.white,new Rect(0,0,1,1)); Pop(); }
    static readonly Dictionary<GameObject,List<(Mesh m,Matrix4x4 x,Material[] mt)>> cache=new();
    static readonly Dictionary<Mesh,(Vector3[] v,Vector3[] n,Vector2[] u)> arrays=new();
    /// Highest vertex of a readable prefab in prefab space (used to sit hair on heads).
    public static Vector3 TopOf(string name){ if(tops.TryGetValue(name,out var r)) return r; r=Vector3.zero; var it=Catalog.I.Get(name); if(it!=null) foreach(var mf in it.prefab.GetComponentsInChildren<MeshFilter>()) if(mf.sharedMesh.isReadable){ var m=it.prefab.transform.worldToLocalMatrix*mf.transform.localToWorldMatrix; foreach(var v in mf.sharedMesh.vertices){ var p=m.MultiplyPoint3x4(v); if(p.y>r.y) r=p; } } return tops[name]=r; }
    static readonly Dictionary<string,Vector3> tops=new();
    public static void ClearCache(){ cache.Clear(); arrays.Clear(); }
    /// Bakes a readable prefab straight into the kit.
    public void Prefab(string name,Vector3 p,float yaw,float scale,System.Func<Material,Color> tint=null){
        var it=Catalog.I.Get(name); if(it==null||!it.prefab) return;
        if(!cache.TryGetValue(it.prefab,out var l)){ l=new(); foreach(var r in it.prefab.GetComponentsInChildren<MeshRenderer>()){ var mf=r.GetComponent<MeshFilter>(); if(mf&&mf.sharedMesh&&mf.sharedMesh.isReadable) l.Add((mf.sharedMesh,it.prefab.transform.worldToLocalMatrix*r.transform.localToWorldMatrix,r.sharedMaterials)); } cache[it.prefab]=l; }
        var X=M*Matrix4x4.TRS(p,Quaternion.Euler(0,yaw,0),Vector3.one*scale);
        foreach(var (m,x,mt) in l){ var y=X*x; var nm=y.inverse.transpose;
            if(!arrays.TryGetValue(m,out var ar)) arrays[m]=ar=(m.vertices,m.normals,m.uv);
            bool flip=y.determinant<0;
            for(int s=0;s<m.subMeshCount&&s<mt.Length;s++){ if(!mt[s]) continue; var b=B(mt[s]); var map=new Dictionary<int,int>(); Color32 c=tint!=null?Lin(tint(mt[s])):new Color32(255,255,255,255); var tr=m.GetTriangles(s);
                for(int k=0;k<tr.Length;k++){ int q=tr[flip? k-k%3+(2-k%3):k]; if(!map.TryGetValue(q,out int o)){ o=b.v.Count; map[q]=o; b.v.Add(y.MultiplyPoint3x4(ar.v[q])); b.n.Add(nm.MultiplyVector(ar.n[q]).normalized); b.t.Add(new(1,0,0,1)); b.u.Add(ar.u.Length>q?ar.u[q]:Vector2.zero); b.c.Add(c); } b.i.Add(o); } } }
    }
    public int Build(Transform parent,bool shadows){
        int tris=0;
        foreach(var kv in bufs){ var b=kv.Value; if(b.i.Count==0) continue;
            var g=new GameObject(kv.Key.name); g.transform.SetParent(parent,false);
            var m=new Mesh{ indexFormat=b.v.Count>65000?IndexFormat.UInt32:IndexFormat.UInt16 };
            m.SetVertices(b.v); m.SetNormals(b.n); if(kv.Key.IsKeywordEnabled("_NORMALMAP")) m.SetTangents(b.t); m.SetUVs(0,b.u); m.SetColors(b.c); m.SetTriangles(b.i,0,true); m.UploadMeshData(true);
            g.AddComponent<MeshFilter>().sharedMesh=m; var r=g.AddComponent<MeshRenderer>(); r.sharedMaterial=kv.Key;
            string sn=kv.Key.shader.name; r.shadowCastingMode=shadows&&sn=="City/Lit"?ShadowCastingMode.On:ShadowCastingMode.Off;
            r.lightProbeUsage=LightProbeUsage.Off; r.reflectionProbeUsage=ReflectionProbeUsage.Off; tris+=b.i.Count/3; }
        bufs.Clear(); return tris;
    }
}
