using System.Collections.Generic; using System.IO; using System.Linq; using UnityEditor; using UnityEngine;
public static class CatalogBuilder {
    static Shader lit; static Dictionary<string,Material> made;
    static string[] outdoor={"/Cars/","/Trees/","/Street/"};
    [MenuItem("CityWalk/Rebuild Catalog")] public static string Build(){
        lit=Shader.Find("City/Lit"); made=new();
        Directory.CreateDirectory("Assets/Gen/Mats"); Directory.CreateDirectory("Assets/Gen/Prefabs"); Directory.CreateDirectory("Assets/Resources");
        var cat=AssetDatabase.LoadAssetAtPath<Catalog>("Assets/Resources/Catalog.asset");
        if(!cat){ cat=ScriptableObject.CreateInstance<Catalog>(); AssetDatabase.CreateAsset(cat,"Assets/Resources/Catalog.asset"); }
        cat.items.Clear(); cat.mats.Clear(); cat.clips.Clear();
        var log=new System.Text.StringBuilder();
        foreach(var g in AssetDatabase.FindAssets("t:Model",new[]{"Assets/Art"})){
            var p=AssetDatabase.GUIDToAssetPath(g); if(p.Contains("/People/")&&!p.Contains("/Posed/")) continue;
            var it=MakePrefab(p); if(it==null) continue; cat.items.Add(it);
            log.Append($"{it.name} {it.size.x:F2}x{it.size.y:F2}x{it.size.z:F2} t{it.tris}\n");
        }
        BuildMaterials(cat); People(cat);
        foreach(var g in AssetDatabase.FindAssets("t:AudioClip",new[]{"Assets/Art"})) cat.clips.Add(AssetDatabase.LoadAssetAtPath<AudioClip>(AssetDatabase.GUIDToAssetPath(g)));
        EditorUtility.SetDirty(cat); AssetDatabase.SaveAssets();
        File.WriteAllText("Logs/catalog.txt",log.ToString());
        return cat.items.Count+" items, "+cat.mats.Count+" mats";
    }
    static Material Save(Material m,string n){ var path="Assets/Gen/Mats/"+n+".mat"; var old=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(old){ old.shader=m.shader; old.CopyPropertiesFromMaterial(m); old.shaderKeywords=m.shaderKeywords; old.enableInstancing=m.enableInstancing; old.renderQueue=m.renderQueue; EditorUtility.SetDirty(old); return old; }
        AssetDatabase.CreateAsset(m,path); return m; }
    static Texture2D FindTex(string dir,string name,string model,string mat){
        var ph=dir+"/textures"; 
        if(Directory.Exists(ph)&&dir.Contains("/PH/")){
            var fs=Directory.GetFiles(ph).Where(f=>!f.EndsWith(".meta")&&(f.Contains("diff")||f.Contains("col")||f.Contains("_Leaves"))).Select(f=>f.Replace('\\','/')).ToList();
            if(fs.Count==0) return null;
            string key=mat.ToLower().Replace(" ","_");
            var best=fs.FirstOrDefault(f=>f.Contains("_Leaves"));
            if(best==null) best=fs.OrderByDescending(f=>Common(Path.GetFileNameWithoutExtension(f).ToLower(),key)).First();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(best);
        }
        return null;
    }
    static int Common(string a,string b){ int s=0; foreach(var t in b.Split('_','-','.')) if(t.Length>0&&a.Split('_','-','.').Contains(t)) s+=t.Length; return s; }
    static Catalog.Item MakePrefab(string p){
        var src=AssetDatabase.LoadAssetAtPath<GameObject>(p); if(!src) return null;
        string name=Path.GetFileNameWithoutExtension(p); if(p.Contains("/Cars/Kenney/")) name="k_"+name; if(p.Contains("/Food/")) name="f_"+name; if(p.Contains("/Arcade/")) name="a_"+name; if(p.Contains("/Street/"))name="s_"+name;
        bool indoor=!outdoor.Any(p.Contains); string dir=Path.GetDirectoryName(p).Replace('\\','/');
        var root=new GameObject(name); var go=Object.Instantiate(src,root.transform); go.name="m";
        foreach(var c in go.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
        foreach(var c in go.GetComponentsInChildren<LODGroup>()) Object.DestroyImmediate(c);
        int tris=0; Bounds b=default; bool first=true;
        foreach(var r in go.GetComponentsInChildren<Renderer>()){
            var ms=r.sharedMaterials;
            for(int i=0;i<ms.Length;i++) ms[i]=Conv(ms[i],name,dir,indoor,p);
            r.sharedMaterials=ms; if(first){b=r.bounds;first=false;} else b.Encapsulate(r.bounds);
            var mf=r.GetComponent<MeshFilter>(); if(mf&&mf.sharedMesh) for(int i=0;i<mf.sharedMesh.subMeshCount;i++) tris+=(int)mf.sharedMesh.GetIndexCount(i)/3;
            r.shadowCastingMode=indoor?UnityEngine.Rendering.ShadowCastingMode.Off:UnityEngine.Rendering.ShadowCastingMode.On;
            r.lightProbeUsage=UnityEngine.Rendering.LightProbeUsage.Off; r.reflectionProbeUsage=UnityEngine.Rendering.ReflectionProbeUsage.Off;
        }
        if(first){ Object.DestroyImmediate(root); return null; }
        go.transform.position-=new Vector3(b.center.x,b.min.y,b.center.z);
        var pf=PrefabUtility.SaveAsPrefabAsset(root,"Assets/Gen/Prefabs/"+name+".prefab"); Object.DestroyImmediate(root);
        return new Catalog.Item{name=name,prefab=pf,size=b.size,tris=tris};
    }
    static Material Conv(Material s,string model,string dir,bool indoor,string path){
        string mn=s?s.name:"none"; string key=(dir.Contains("/PH/")||dir.EndsWith("/Cars")?model+"_":Path.GetFileName(dir)+"_")+mn.Replace('/','_').Replace('.','_').Replace(':','_').Replace('|','_'); 
        if(made.TryGetValue(key,out var r)) return r;
        var m=new Material(lit); Texture t=FindTex(dir,mn,model,mn);
        if(!dir.Contains("/PH/")){
            if(s){ if(s.HasProperty("_BaseMap")) t=s.GetTexture("_BaseMap"); if(!t&&s.HasProperty("_MainTex")) t=s.GetTexture("_MainTex"); if(s.HasProperty("_BaseColor")) m.SetColor("_BaseColor",s.GetColor("_BaseColor")); }
        }
        if(dir.Contains("/Trees")){
            string l=mn.ToLower(); string f= l.Contains("leave")? (l.Contains("birch")?"Birch_Leaves_Green":l.Contains("pine")?"Pine_Leaves":"Tree_Leaves") : (l.Contains("birch")?"Birch_Bark":"Tree_Bark");
            t=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Trees/"+f+".png"); if(!t)t=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Trees/"+f+".jpg");
            m.SetColor("_BaseColor",Color.white);
            if(f.Contains("Leaves")){ m.EnableKeyword("_ALPHATEST_ON"); m.SetFloat("_AlphaTest",1); m.SetFloat("_Cull",0); m.SetFloat("_Wind",1); m.renderQueue=2450; m.SetFloat("_Spec",.03f); m.SetColor("_BaseColor",new Color(.95f,.95f,.85f)); }
        }
        if(t&&t.name.Contains("_Leaves")&&dir.Contains("/PH/")){ m.EnableKeyword("_ALPHATEST_ON"); m.SetFloat("_AlphaTest",1); m.SetFloat("_Cull",0); m.renderQueue=2450; }
        if(t) m.SetTexture("_BaseMap",t);
        if(dir.EndsWith("/Cars")){ string q=mn.ToLower(); Texture2D CT(string n)=>AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Cars/Tex/"+n+".png"); if(model=="Taxi")t=CT("TaxiTexture"); else if(model=="CopCar")t=CT("CopTexture"); else if(model=="RaceCar")t=CT("RaceCarTexture"); else if(model=="BasicCar"||model.StartsWith("SimpleCar"))t=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Gen/car0.png"); else { Color c=q.Contains("window")?new Color(.12f,.16f,.2f):q.Contains("white")?Color.white*.95f:q.Contains("red")?new Color(.75f,.1f,.1f):q.Contains("yellow")?new Color(.95f,.7f,.1f):q.Contains("light")?new Color(1,.95f,.8f):q=="top"?new Color(.92f,.92f,.9f):q=="bottom"?new Color(.1f,.35f,.6f):new Color(.14f,.14f,.15f); if(model=="TrafficCone")c=new Color(.9f,.35f,.08f); m.SetColor("_BaseColor",c);} if(t)m.SetTexture("_BaseMap",t); }
        if(dir.Contains("/Cars")){ m.SetFloat("_Smoothness",.75f); m.SetFloat("_Spec",.35f); m.SetFloat("_Refl",.7f); }
        m.SetFloat("_Indoor",indoor?1:0); m.enableInstancing=true;
        r=Save(m,key); made[key]=r; return r;
    }
    /// The pack's idle is a fighting stance, so build a relaxed one from the bind pose: arms down, slow breathing.
    static AnimationClip MakeIdle(AnimationClip pose){
        var g=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/People/character-large.fbx")); var rt=g.GetComponentsInChildren<Transform>().First(x=>x.name=="Root"); pose.SampleAnimation(rt.gameObject,0);
        Transform B(string n)=>rt.GetComponentsInChildren<Transform>().FirstOrDefault(x=>x.name==n);
        foreach(var s in new[]{"Left","Right"}){ var a=B(s+"Arm"); var fa=B(s+"ForeArm"); if(a&&fa){ var dir=(fa.position-a.position).normalized; var want=(Vector3.down+(s=="Left"?1:-1)*new Vector3(Mathf.Sign(dir.x)*(s=="Left"?1:-1)*.28f,0,0)).normalized; a.rotation=Quaternion.FromToRotation(dir,want)*a.rotation; var h=B(s+"Hand"); if(h){ var d2=(h.position-fa.position).normalized; fa.rotation=Quaternion.FromToRotation(d2,(Vector3.down+g.transform.forward*.22f).normalized)*fa.rotation; } } }
        var clip=new AnimationClip{name="RelaxedIdle"}; 
        foreach(var t in rt.GetComponentsInChildren<Transform>()){ if(t==rt) continue; var path=AnimationUtility.CalculateTransformPath(t,rt); var q=t.localRotation; bool br=t.name is "Spine" or "Chest" or "Head" or "Neck"; var q2=br?q*Quaternion.Euler(1.6f,0,t.name=="Head"?2f:0):q;
            void C(string prop,float v,float v2){ var cv=new AnimationCurve(new Keyframe(0,v),new Keyframe(1.6f,v2),new Keyframe(3.2f,v)); clip.SetCurve(path,typeof(Transform),prop,cv); }
            C("localRotation.x",q.x,q2.x); C("localRotation.y",q.y,q2.y); C("localRotation.z",q.z,q2.z); C("localRotation.w",q.w,q2.w); C("localPosition.x",t.localPosition.x,t.localPosition.x); C("localPosition.y",t.localPosition.y,t.localPosition.y); C("localPosition.z",t.localPosition.z,t.localPosition.z); }
        var st=AnimationUtility.GetAnimationClipSettings(clip); st.loopTime=true; AnimationUtility.SetAnimationClipSettings(clip,st); Object.DestroyImmediate(g);
        AssetDatabase.DeleteAsset("Assets/Gen/RelaxedIdle.anim"); AssetDatabase.CreateAsset(clip,"Assets/Gen/RelaxedIdle.anim"); return clip; }
    static void People(Catalog c){
        c.people.Clear();
        var ac=UnityEditor.Animations.AnimatorController.CreateAnimatorControllerAtPath("Assets/Gen/People.controller");
        ac.AddParameter("speed",AnimatorControllerParameterType.Float);
        AnimationClip Clip(string f,string n){ var p="Assets/Art/People/"+f+".fbx"; var mi=(ModelImporter)AssetImporter.GetAtPath(p); var cl=mi.defaultClipAnimations; foreach(var x in cl){ x.loopTime=true; } mi.clipAnimations=cl; mi.SaveAndReimport(); return AssetDatabase.LoadAllAssetsAtPath(p).OfType<AnimationClip>().First(x=>x.name.EndsWith(n)&&!x.name.StartsWith("__")); }
        var sm=ac.layers[0].stateMachine; var idle=sm.AddState("Idle"); idle.motion=MakeIdle(Clip("idle","Targeting Pose")); var walk=sm.AddState("Walk"); walk.motion=Clip("walk","Walk"); walk.speedParameterActive=true; ac.AddParameter("rate",AnimatorControllerParameterType.Float); walk.speedParameter="rate";
        var t1=idle.AddTransition(walk); t1.AddCondition(UnityEditor.Animations.AnimatorConditionMode.Greater,.1f,"speed"); t1.hasExitTime=false; t1.duration=.2f; var t2=walk.AddTransition(idle); t2.AddCondition(UnityEditor.Animations.AnimatorConditionMode.Less,.1f,"speed"); t2.hasExitTime=false; t2.duration=.2f;
        c.peopleAnim=ac;
        foreach(var n in new[]{"character-large","character-feminine"}){
            var root=new GameObject(n); var g=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/People/"+n+".fbx"),root.transform); g.name="m";
            foreach(var a in root.GetComponentsInChildren<Animator>()) Object.DestroyImmediate(a);
            var rt=root.GetComponentsInChildren<Transform>().First(x=>x.name=="Root"); var an=rt.gameObject.AddComponent<Animator>(); an.runtimeAnimatorController=ac; an.applyRootMotion=false; an.cullingMode=AnimatorCullingMode.AlwaysAnimate;
            var sr=root.GetComponentInChildren<SkinnedMeshRenderer>(); float h=sr.bounds.size.y; root.transform.localScale=Vector3.one; g.transform.localScale*=1.74f/h; sr.quality=SkinQuality.Bone2; sr.sharedMaterial=c.mats.First(x=>x.name=="ped0").mat;
            c.people.Add(PrefabUtility.SaveAsPrefabAsset(root,"Assets/Gen/Prefabs/"+n+".prefab")); Object.DestroyImmediate(root); }
        c.uiFont=AssetDatabase.LoadAssetAtPath<Font>("Assets/Art/Poppins-Medium.ttf"); c.titleFont=AssetDatabase.LoadAssetAtPath<Font>("Assets/Art/Pacifico-Regular.ttf");
    }
    static void BuildMaterials(Catalog c){ MatLib.Build(c,Save); }
}
