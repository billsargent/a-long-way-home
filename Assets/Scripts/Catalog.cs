using System.Collections.Generic; using UnityEngine;
/// Every prefab, material and clip the runtime city generator needs. Built by CityWalk > Rebuild Catalog.
public class Catalog : ScriptableObject {
    [System.Serializable] public class Item { public string name; public GameObject prefab; public Vector3 size; public int tris; }
    [System.Serializable] public class Mat { public string name; public Material mat; }
    public List<Item> items=new(); public List<Mat> mats=new(); public List<AudioClip> clips=new();
    public List<GameObject> people=new(); public RuntimeAnimatorController peopleAnim; public Font uiFont, titleFont;
    Dictionary<string,Item> d; Dictionary<string,Material> m; Dictionary<string,AudioClip> a;
    static Catalog inst; public static Catalog I { get { if(!inst){ inst=Resources.Load<Catalog>("Catalog"); } return inst; } }
    public Item Get(string n){ if(d==null||d.Count!=items.Count){ d=new(); foreach(var i in items) d[i.name]=i; } d.TryGetValue(n,out var r); return r; }
    public Material M(string n){ if(m==null||m.Count!=mats.Count){ m=new(); foreach(var i in mats) m[i.name]=i.mat; } if(!m.TryGetValue(n,out var r)){ Debug.LogWarning("no material "+n); return null; } return r; }
    public AudioClip Clip(string n){ if(a==null){ a=new(); foreach(var c in clips) if(c) a[c.name]=c; } a.TryGetValue(n,out var r); return r; }
}
