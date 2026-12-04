using System.Collections.Generic; using System.IO; using System.Linq; using UnityEditor; using UnityEngine;
public static class CatalogBuilder {
    static Shader lit; static Dictionary<string,Material> made;
    static string[] outdoor={"/Cars/","/Trees/","/Street/"};
    [MenuItem("Long Way Home/Rebuild Catalog")] public static string Build(){
        lit=Shader.Find("City/Lit"); made=new();
        Directory.CreateDirectory("Assets/Gen/Mats"); Directory.CreateDirectory("Assets/Gen/Prefabs"); Directory.CreateDirectory("Assets/Resources");
        var cat=AssetDatabase.LoadAssetAtPath<Catalog>("Assets/Resources/Catalog.asset");
        if(!cat){ cat=ScriptableObject.CreateInstance<Catalog>(); AssetDatabase.CreateAsset(cat,"Assets/Resources/Catalog.asset"); }
        cat.items.Clear(); cat.mats.Clear(); cat.clips.Clear();
        var log=new System.Text.StringBuilder();
        foreach(var g in AssetDatabase.FindAssets("t:Model",new[]{"Assets/Art"})){
            var p=AssetDatabase.GUIDToAssetPath(g); if(p.Contains("/Humans/")||p.Contains("/HumanAnim/")||p.Contains("/Vehicles/")||p.Contains("/Animals/")) continue;
            var it=MakePrefab(p); if(it==null) continue; cat.items.Add(it);
            log.Append($"{it.name} {it.size.x:F2}x{it.size.y:F2}x{it.size.z:F2} t{it.tris}\n");
        }
        foreach(var f in Directory.GetFiles("Assets/Art/Animals","*.glb")){ var it=Animal(f.Replace('\\','/')); if(it!=null){ cat.items.Add(it); log.Append($"{it.name} {it.size.x:F2}x{it.size.y:F2}x{it.size.z:F2} t{it.tris}\n"); } }
        BuildMaterials(cat); ActorBuilder.Build(cat,Save);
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
            if(f.Contains("Leaves")){ m.SetFloat("_Decid",f.Contains("Pine")?0:1); m.EnableKeyword("_ALPHATEST_ON"); m.SetFloat("_AlphaTest",1); m.SetFloat("_Cull",0); m.SetFloat("_Wind",1); m.renderQueue=2450; m.SetFloat("_Spec",.03f); m.SetColor("_BaseColor",new Color(.80f,.86f,.72f)); }
        }
        if(t&&t.name.Contains("_Leaves")&&dir.Contains("/PH/")){ m.EnableKeyword("_ALPHATEST_ON"); m.SetFloat("_AlphaTest",1); m.SetFloat("_Cull",0); m.renderQueue=2450; }
        if(t) m.SetTexture("_BaseMap",t);
        if(dir.EndsWith("/Cars")){ string q=mn.ToLower(); Texture2D CT(string n)=>AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Cars/Tex/"+n+".png"); if(model=="Taxi")t=CT("TaxiTexture"); else if(model=="CopCar")t=CT("CopTexture"); else if(model=="RaceCar")t=CT("RaceCarTexture"); else if(model=="BasicCar"||model.StartsWith("SimpleCar"))t=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Gen/car0.png"); else { Color c=q.Contains("window")?new Color(.12f,.16f,.2f):q.Contains("white")?Color.white*.95f:q.Contains("red")?new Color(.75f,.1f,.1f):q.Contains("yellow")?new Color(.95f,.7f,.1f):q.Contains("light")?new Color(1,.95f,.8f):q=="top"?new Color(.92f,.92f,.9f):q=="bottom"?new Color(.1f,.35f,.6f):new Color(.14f,.14f,.15f); if(model=="TrafficCone")c=new Color(.9f,.35f,.08f); m.SetColor("_BaseColor",c);} if(t)m.SetTexture("_BaseMap",t); }
        if(dir.Contains("/Cars")){ m.SetFloat("_Smoothness",.75f); m.SetFloat("_Spec",.35f); m.SetFloat("_Refl",.7f); }
        m.SetFloat("_Indoor",indoor?1:0); m.enableInstancing=true;
        r=Save(m,key); made[key]=r; return r;
    }
    static Catalog.Item Animal(string p){
        var src=AssetDatabase.LoadAssetAtPath<GameObject>(p); if(!src) return null; string kind=Path.GetFileNameWithoutExtension(p); float want=kind switch{ "Cow"=>1.6f,"Bull"=>1.75f,"Horse" or "WhiteHorse"=>2.1f,"Donkey"=>1.7f,"Sheep"=>1.05f,"Alpaca"=>1.75f,"Pig"=>.85f,"Deer"=>1.55f,"Stag"=>2.1f,"Fox"=>.75f,"Dog"=>.8f,_=>1.5f };
        var root=new GameObject("animal_"+kind); var go=Object.Instantiate(src,root.transform); go.name="m"; int tris=0; Bounds b=default; bool first=true;
        foreach(var r in go.GetComponentsInChildren<Renderer>()){ var ms=r.sharedMaterials; for(int i=0;i<ms.Length;i++){ string key="animal_"+kind+"_"+(ms[i]?ms[i].name:"none").Replace('.','_').Replace(' ','_'); if(!made.TryGetValue(key,out var m)){ var c=Color.white; if(ms[i]) foreach(var pn in new[]{"baseColorFactor","_BaseColor","_Color"}) if(ms[i].HasProperty(pn)){ c=ms[i].GetColor(pn); break; } m=new Material(lit); m.SetColor("_BaseColor",c); m.SetFloat("_Smoothness",.15f); m.SetFloat("_Spec",.04f); m.enableInstancing=true; m=Save(m,key); made[key]=m; } ms[i]=m; } r.sharedMaterials=ms; if(first){ b=r.bounds; first=false; } else b.Encapsulate(r.bounds); var sm=r as SkinnedMeshRenderer; if(sm&&sm.sharedMesh) tris+=sm.sharedMesh.triangles.Length/3; r.lightProbeUsage=UnityEngine.Rendering.LightProbeUsage.Off; r.reflectionProbeUsage=UnityEngine.Rendering.ReflectionProbeUsage.Off; if(sm) sm.quality=SkinQuality.Bone2; }
        if(first){ Object.DestroyImmediate(root); return null; } float k=want/b.size.y; go.transform.localScale*=k; go.transform.position=-new Vector3(b.center.x,b.min.y,b.center.z)*k; var pf=PrefabUtility.SaveAsPrefabAsset(root,"Assets/Gen/Prefabs/animal_"+kind+".prefab"); Object.DestroyImmediate(root); return new Catalog.Item{ name="animal_"+kind,prefab=pf,size=b.size*k,tris=tris }; }
    static void BuildMaterials(Catalog c){ MatLib.Build(c,Save); }
}
