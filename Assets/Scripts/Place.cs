using System.Collections.Generic; using UnityEngine;
/// One enterable building: what it is, where its door is, and the interior that streams in as you approach.
public class Place : MonoBehaviour {
    public string title, kind; public int sign; public float w,d,interiorDepth; public int floors; public bool twoStory; public int seed;
    public GameObject interior, fakeGlass; public Transform[] leaves; public List<Vector3> lampPos=new(); public Color lampCol=Color.white;
    public List<Rect> winRects=new();
    [System.NonSerialized] public float open; [System.NonSerialized] public bool visited, owned; public Bounds worldBounds;
    public bool Contains(Vector3 p){ var l=transform.InverseTransformPoint(p); return l.x>-w*.5f&&l.x<w*.5f&&l.z>.1f&&l.z<interiorDepth&&l.y>-.5f&&l.y<(twoStory?8f:4.2f); }
    public float Dist(Vector3 p)=>Mathf.Sqrt(worldBounds.SqrDistance(p));
    public void Show(bool on){ if(interior&&interior.activeSelf!=on){ interior.SetActive(on); fakeGlass.SetActive(!on); } }
}
