using System.Collections.Generic; using UnityEngine;
/// Every prefab, material and clip the runtime city generator needs. Built by Long Way Home > Rebuild Catalog.
public class Catalog : ScriptableObject {
    [System.Serializable] public class Item { public string name; public GameObject prefab; public Vector3 size; public int tris; }
    [System.Serializable] public class Mat { public string name; public Material mat; }
    public List<Item> items=new(); public List<Mat> mats=new(); public List<AudioClip> clips=new();
    [System.Serializable] public class Person { public GameObject prefab; public bool female; public Material[] indoor; }
    [System.Serializable] public class Motion { public string name; public float speed; public bool walk; }
    [System.Serializable] public class Vehicle { public string name; public GameObject prefab; public Vector3 size,front,rear; public List<Material> paints; public Material taxi; }
    public List<Person> people=new(); public List<Motion> motions=new(); public List<Vehicle> vehicles=new();
    public List<Motion> Motions(bool female,string kind)=>motions.FindAll(m=>m.name.StartsWith(female?"f_":"m_")&&m.name.Contains(kind)&&(kind!="idle"||!m.name.Contains("sit")));
    /// Spawns a person playing a motion at a random point in its loop.
    public GameObject Spawn(int who,Transform parent,bool indoorLook,string kind,System.Random r,out Motion mo){ var p=people[who%people.Count]; var g=Object.Instantiate(p.prefab,parent); var sr=g.GetComponentInChildren<SkinnedMeshRenderer>(); if(indoorLook){ sr.sharedMaterials=p.indoor; sr.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off; } var l=Motions(p.female,kind); mo=l[r.Next(l.Count)]; var a=g.GetComponent<Animator>(); a.SetFloat("rate",1); g.AddComponent<Loop>().Set(mo.name,(float)r.NextDouble()); return g; } public RuntimeAnimatorController peopleAnim; public Font uiFont, titleFont;
    Dictionary<string,Item> d; Dictionary<string,Material> m; Dictionary<string,AudioClip> a;
    static Catalog inst; public static Catalog I { get { if(!inst){ inst=Resources.Load<Catalog>("Catalog"); } return inst; } }
    public Item Get(string n){ if(d==null||d.Count!=items.Count){ d=new(); foreach(var i in items) d[i.name]=i; } d.TryGetValue(n,out var r); return r; }
    public Material M(string n){ if(m==null||m.Count!=mats.Count){ m=new(); foreach(var i in mats) m[i.name]=i.mat; } if(!m.TryGetValue(n,out var r)){ Debug.LogWarning("no material "+n); return null; } return r; }
    public AudioClip Clip(string n){ if(a==null){ a=new(); foreach(var c in clips) if(c) a[c.name]=c; } a.TryGetValue(n,out var r); return r; }
}

/// Restarts a looping animation state whenever the object is switched back on (interiors stream in and out).
public class Loop : MonoBehaviour { public string state; public float at; public void Set(string s,float t){ state=s; at=t; if(isActiveAndEnabled) OnEnable(); } void OnEnable(){ if(string.IsNullOrEmpty(state)) return; var a=GetComponent<Animator>(); a.SetFloat("rate",1); a.Play(state,0,at); } }
