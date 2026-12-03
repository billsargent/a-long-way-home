using System.Collections.Generic; using UnityEngine;
/// One enterable building: what it is, where its door is, and the interior that is built as you approach and dropped when you leave.
public class Place : MonoBehaviour {
    public string title, kind; public int sign; public float w,d,interiorDepth; public int floors; public bool twoStory; public int seed;
    public GameObject interior, fakeGlass; public Transform[] leaves; public List<Vector3> lampPos=new(); public Color lampCol=Color.white;
    public List<Rect> winRects=new();
    // houses
    [System.NonSerialized] public List<Rect>[] holes; [System.NonSerialized] public string roofMat; [System.NonSerialized] public float roofH,setback; [System.NonSerialized] public Color lampTint=Color.white;
    /// hollow places (barns, the chapel) are always there and have no streamed interior. lane/walk replace the usual kerb positions.
    [System.NonSerialized] public bool hollow; [System.NonSerialized] public Vector3? lane,walk;
    [System.NonSerialized] public float open; [System.NonSerialized] public bool visited, owned; public Bounds worldBounds;
    public bool Contains(Vector3 p){ var l=transform.InverseTransformPoint(p); return l.x>-w*.5f&&l.x<w*.5f&&l.z>.1f&&l.z<interiorDepth&&l.y>-.5f&&l.y<(twoStory?8f:4.2f); }
    public float Dist(Vector3 p)=>Mathf.Sqrt(worldBounds.SqrDistance(p));
    public void Ensure(){ if(!interior&&!hollow) Interiors.Build(this); }
    public void Show(bool on){ if(interior&&interior.activeSelf!=on){ interior.SetActive(on); fakeGlass.SetActive(!on); } }
    /// Throws the generated room away again.
    public void Scrap(){ if(!interior) return; var t=interior.transform; Interact.All.RemoveAll(s=>!s.root||s.root==t||s.root.IsChildOf(t)); foreach(Transform c in t){ var mf=c.GetComponent<MeshFilter>(); if(mf&&c.GetComponent<MeshRenderer>()&&mf.sharedMesh&&mf.sharedMesh.name=="") Destroy(mf.sharedMesh); } if(fakeGlass) fakeGlass.SetActive(true); interior.SetActive(false); Destroy(interior); interior=null; lampPos.Clear(); }
}
