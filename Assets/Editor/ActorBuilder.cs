using System; using System.Collections.Generic; using System.IO; using System.Linq; using UnityEditor; using UnityEditor.Animations; using UnityEngine; using Object=UnityEngine.Object;
/// Turns the Rocketbox people and the vehicle models into prefabs with City/Lit materials.
public static class ActorBuilder {
    static Func<Material,string,Material> save; static Shader lit;
    public static void Build(Catalog c,Func<Material,string,Material> s){ save=s; lit=Shader.Find("City/Lit"); People(c); Cars(c); c.uiFont=AssetDatabase.LoadAssetAtPath<Font>("Assets/Art/Poppins-Medium.ttf"); c.titleFont=AssetDatabase.LoadAssetAtPath<Font>("Assets/Art/Pacifico-Regular.ttf"); }
    static Material Mat(string name,Texture t,bool indoor,bool clip,float spec){ var m=new Material(lit); if(t) m.SetTexture("_BaseMap",t); m.SetFloat("_Spec",spec); m.SetFloat("_Snow",0); m.SetFloat("_Smoothness",.3f); m.SetFloat("_Indoor",indoor?1:0); if(clip){ m.EnableKeyword("_ALPHATEST_ON"); m.SetFloat("_AlphaTest",1); m.SetFloat("_Cull",0); m.SetFloat("_Cutoff",.35f); m.renderQueue=2450; } m.enableInstancing=true; return save(m,name); }
    static void People(Catalog c){
        c.people.Clear(); c.motions.Clear();
        AssetDatabase.DeleteAsset("Assets/Gen/People.controller"); var ac=AnimatorController.CreateAnimatorControllerAtPath("Assets/Gen/People.controller"); ac.AddParameter("rate",AnimatorControllerParameterType.Float); var sm=ac.layers[0].stateMachine;
        foreach(var g in AssetDatabase.FindAssets("t:Model",new[]{"Assets/Art/HumanAnim"})){
            var p=AssetDatabase.GUIDToAssetPath(g); var n=Path.GetFileNameWithoutExtension(p); var mi=(ModelImporter)AssetImporter.GetAtPath(p); var cl=mi.defaultClipAnimations; bool walk=n.Contains("walk");
            foreach(var x in cl){ x.name=n; x.loopTime=true; x.lockRootRotation=true; x.keepOriginalOrientation=true; x.lockRootHeightY=true; x.keepOriginalPositionY=true; x.lockRootPositionXZ=!walk; x.keepOriginalPositionXZ=true; }
            mi.clipAnimations=cl; mi.SaveAndReimport(); var clip=AssetDatabase.LoadAllAssetsAtPath(p).OfType<AnimationClip>().First(x=>!x.name.StartsWith("__"));
            var st=sm.AddState(n); st.motion=clip; if(walk){ st.speedParameterActive=true; st.speedParameter="rate"; } c.motions.Add(new Catalog.Motion{name=n,speed=new Vector2(clip.averageSpeed.x,clip.averageSpeed.z).magnitude,walk=walk}); if(n=="m_idle_neutral_01") sm.defaultState=st; }
        c.peopleAnim=ac;
        foreach(var d in Directory.GetDirectories("Assets/Art/Humans")){
            var n=Path.GetFileName(d); var fbx=AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Art/Humans/{n}/{n}.fbx"); var g=Object.Instantiate(fbx); g.name=n; var an=g.GetComponent<Animator>(); an.runtimeAnimatorController=ac; an.applyRootMotion=false; an.cullingMode=AnimatorCullingMode.AlwaysAnimate;
            var r=g.GetComponentInChildren<SkinnedMeshRenderer>(); r.quality=SkinQuality.Bone2; r.updateWhenOffscreen=false; r.lightProbeUsage=UnityEngine.Rendering.LightProbeUsage.Off; r.reflectionProbeUsage=UnityEngine.Rendering.ReflectionProbeUsage.Off;
            Material[] Set(bool ind)=>r.sharedMaterials.Select(m=>{ string k=m.name.ToLower().Contains("opacity")?"opacity":m.name.ToLower().Contains("head")?"head":"body"; var t=AssetDatabase.LoadAssetAtPath<Texture2D>($"Assets/Art/Humans/{n}/{n}_{k}.png"); return Mat($"ped_{n}_{k}{(ind?"_i":"")}",t,ind,k=="opacity",k=="head"?.10f:.05f); }).ToArray();
            var outd=Set(false); var ind2=Set(true); r.sharedMaterials=outd;
            c.people.Add(new Catalog.Person{prefab=PrefabUtility.SaveAsPrefabAsset(g,$"Assets/Gen/Prefabs/{n}.prefab"),female=n.StartsWith("Female"),indoor=ind2}); Object.DestroyImmediate(g); }
    }
    static readonly Color[] Paints={Hex("A8242B"),Hex("1F3F77"),Hex("E9E9E5"),Hex("24262A"),Hex("8F969C"),Hex("22523F"),Hex("B9BEC2"),Hex("5E7486"),Hex("6B2030"),Hex("C9B48A")};
    static Color Hex(string s)=>City.Hex(s);
    static void Cars(Catalog c){
        c.vehicles.Clear(); (string n,string ext,float len,bool flip,string wheel)[] defs={("Hatchback","obj",4.05f,false,"wheelsA"),("SUV","obj",4.75f,true,"wheelsB"),("Pickup","dae",5.5f,true,"wheelsC"),("Prius_Hybrid","obj",4.5f,false,"wheelsA"),("Bus","obj",11f,false,"wheelsB"),("Ambulance","obj",6.2f,false,"wheelsB"),("Firetruck","obj",8.6f,true,"wheelsB")};
        Directory.CreateDirectory("Assets/Gen/Mesh");
        foreach(var df in defs){
            var src=AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Art/Vehicles/{df.n}.{df.ext}"); var root=new GameObject("v_"+df.n); var tex=AssetDatabase.LoadAssetAtPath<Texture2D>($"Assets/Art/Vehicles/{df.n}_tex.png"); var wt=AssetDatabase.LoadAssetAtPath<Texture2D>($"Assets/Art/Vehicles/{df.wheel}.png");
            Material Body(Color col,string suf){ var m=new Material(lit); m.SetTexture("_BaseMap",tex); m.SetFloat("_Paint",1); m.SetColor("_PaintColor",col); m.SetFloat("_Smoothness",.85f); m.SetFloat("_Spec",.35f); m.SetFloat("_Refl",.9f); m.enableInstancing=true; return save(m,$"veh_{df.n}_{suf}"); }
            var paints=new List<Material>(); if(df.n=="Bus"){ paints.Add(Body(Hex("2E6B57"),"0")); paints.Add(Body(Hex("B03A2E"),"1")); paints.Add(Body(Hex("2B5C94"),"2")); } else if(df.n is "Ambulance" or "Firetruck") paints.Add(Body(Color.white,"0")); else for(int i=0;i<Paints.Length;i++) paints.Add(Body(Paints[i],i.ToString()));
            var taxi=df.n=="Prius_Hybrid"?Body(Hex("F0B323"),"taxi"):null;
            var wm=new Material(lit); wm.SetTexture("_BaseMap",wt); wm.SetFloat("_Smoothness",.4f); wm.enableInstancing=true; var wheelM=save(wm,"veh_"+df.wheel); var im=new Material(lit); im.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Vehicles/prius_int.png")); im.enableInstancing=true; var intM=save(im,"veh_interior"); var gm=new Material(Shader.Find("City/Glass")); gm.SetColor("_Tint",new Color(.10f,.13f,.15f,.55f)); var glassM=save(gm,"veh_glass");
            var mid=new GameObject("mid").transform; mid.SetParent(root.transform,false); var inst=Object.Instantiate(src,mid); inst.transform.localRotation=df.ext=="obj"?Quaternion.Euler(-90,0,0)*inst.transform.localRotation:inst.transform.localRotation; mid.localRotation=Quaternion.Euler(0,df.flip?180:0,0);
            Bounds B(){ var b=new Bounds(); bool f=true; foreach(var r in root.GetComponentsInChildren<Renderer>()){ if(f){b=r.bounds;f=false;} else b.Encapsulate(r.bounds);} return b; }
            var bb=B(); mid.localScale*=df.len/bb.size.z; bb=B(); mid.position-=new Vector3(bb.center.x,bb.min.y,bb.center.z); bb=B();
            foreach(var r in root.GetComponentsInChildren<MeshRenderer>().ToArray()){
                string nm=r.name.ToLower(); var ms=r.sharedMaterials;
                if(nm.StartsWith("wheel")){ r.sharedMaterial=wheelM; Pivot(r.transform,r.bounds.center,root.transform); }
                else if(nm.Contains("windows")){ r.sharedMaterial=glassM; r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off; }
                else if(nm.Contains("interior")||nm.Contains("steering")) r.sharedMaterial=intM;
                else if(df.n=="Firetruck"){ r.sharedMaterials=ms.Select(_=>paints[0]).ToArray(); r.name="body"; }
                else if(ms.Length>1){ // pickup: wheels share the body mesh, so cut them into front and rear axles
                    var mf=r.GetComponent<MeshFilter>(); var mesh=mf.sharedMesh; int wi=Array.FindIndex(ms,m=>m.name.ToLower().Contains("wheel")); var v=mesh.vertices; var l2w=r.transform.localToWorldMatrix; var t=mesh.GetTriangles(wi); var fr=new List<int>(); var re=new List<int>(); for(int k=0;k<t.Length;k+=3) (l2w.MultiplyPoint3x4(v[t[k]]).z>0?fr:re).AddRange(new[]{t[k],t[k+1],t[k+2]});
                    foreach(var (tri,nn) in new[]{(fr,"f"),(re,"r")}){ var m2=Object.Instantiate(mesh); m2.subMeshCount=1; m2.SetTriangles(tri,0); m2.Optimize(); var verts=tri.Select(q=>l2w.MultiplyPoint3x4(v[q])).ToArray(); var wb=new Bounds(verts[0],Vector3.zero); foreach(var q in verts) wb.Encapsulate(q); var bd=new Bounds(v[tri[0]],Vector3.zero); foreach(var q in tri) bd.Encapsulate(v[q]); m2.bounds=bd; SaveMesh(m2,df.n+"_w"+nn); var w=new GameObject("wheel"+nn,typeof(MeshFilter),typeof(MeshRenderer)); w.transform.SetParent(r.transform.parent,false); w.transform.SetPositionAndRotation(r.transform.position,r.transform.rotation); w.transform.localScale=r.transform.localScale; w.GetComponent<MeshFilter>().sharedMesh=m2; w.GetComponent<MeshRenderer>().sharedMaterial=wheelM; Pivot(w.transform,wb.center,root.transform); }
                    var b2=Object.Instantiate(mesh); var bt=mesh.GetTriangles(1-wi); b2.subMeshCount=1; b2.SetTriangles(bt,0); SaveMesh(b2,df.n+"_body"); mf.sharedMesh=b2; r.sharedMaterials=new[]{paints[0]}; r.name="body"; }
                else { r.sharedMaterial=paints[0]; r.name="body"; } }
            foreach(var r in root.GetComponentsInChildren<Renderer>()){ r.lightProbeUsage=UnityEngine.Rendering.LightProbeUsage.Off; r.reflectionProbeUsage=UnityEngine.Rendering.ReflectionProbeUsage.Off; }
            // find lamp positions on the real surface
            var cols=root.GetComponentsInChildren<MeshFilter>().Select(f=>{ var mc=f.gameObject.AddComponent<MeshCollider>(); mc.sharedMesh=f.sharedMesh; return mc; }).ToList(); root.transform.position=new Vector3(0,2000,0); Physics.SyncTransforms(); float hw=bb.size.x*.5f*(df.n is "Hatchback" or "Prius_Hybrid"?.66f:.72f), hh=Mathf.Min(df.n is "Bus"?.85f:.95f,bb.size.y*.46f);
            Vector3 Hit(float z,float yy){ return Physics.Raycast(new Vector3(hw,2000+yy,z*(df.len)),new Vector3(0,0,-z),out var h,df.len*2)?h.point-Vector3.up*2000:new Vector3(hw,yy,z*df.len*.48f); }
            var fl=Hit(1,hh); var rl=Hit(-1,hh*1.08f); foreach(var mc in cols) Object.DestroyImmediate(mc); root.transform.position=Vector3.zero;
            c.vehicles.Add(new Catalog.Vehicle{name=df.n,prefab=PrefabUtility.SaveAsPrefabAsset(root,$"Assets/Gen/Prefabs/v_{df.n}.prefab"),size=bb.size,paints=paints,taxi=taxi,front=fl,rear=rl}); Object.DestroyImmediate(root); }
    }
    static void SaveMesh(Mesh m,string n){ string p=$"Assets/Gen/Mesh/{n}.asset"; AssetDatabase.DeleteAsset(p); AssetDatabase.CreateAsset(m,p); }
    static void Pivot(Transform w,Vector3 c,Transform root){ var p=new GameObject("wheelpivot").transform; p.SetParent(root,false); p.position=c; w.SetParent(p,true); }
}
