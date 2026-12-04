using UnityEngine;
/// Fishing off Saltmere Pier and the Stillwater jetty. Use casts a line; when the float dips, press Use again quickly to strike.
/// Catches are sold on the spot, so a quiet hour by the water pays a little.
public class Fishing : MonoBehaviour {
    public static Fishing I; enum St { Idle, Wait, Bite } St st; float timer,biteLeft,water; Vector3 standAt,bob; LineRenderer line; Transform floatT; bool lake; System.Random rng=new();
    static readonly (string n,int v,int w)[] Sea={("mackerel",6,30),("sea bass",14,14),("cod",11,16),("plaice",9,16),("crab",5,12),("very old boot",0,7),("tangle of weed",0,5)};
    static readonly (string n,int v,int w)[] Lake={("perch",5,30),("rainbow trout",12,18),("pike",18,8),("carp",9,18),("tin can",0,8),("tangle of weed",0,6)};
    void Awake(){ I=this; }
    public bool Busy=>st!=St.Idle;
    public void Use(Interact.Spot s){ var p=Player.I; if(st==St.Bite){ Catch(); return; } if(st==St.Wait){ Stop("You reel in. Nothing on the hook."); return; }
        lake=s.pos.x<0; water=lake?Country.Water:Country.Sea; var f=p.transform.forward; f.y=0; f.Normalize(); var at=p.transform.position+f*8.5f; float g=Country.I.Ground(at.x,at.z); if(g>water-.3f){ GameUI.I.Toast("Face the water to cast."); return; }
        bob=new Vector3(at.x,water+.02f,at.z); standAt=p.transform.position; st=St.Wait; timer=4+(float)rng.NextDouble()*12; Show(true); Sfx.Ui("click_003",.4f); GameUI.I.Toast($"You cast out. Wait for the float to dip, then press {Controls.Label(Act.Use)}."); }
    void Catch(){ var t=lake?Lake:Sea; int sum=0; foreach(var f in t) sum+=f.w; int q=rng.Next(sum); var c=t[0]; foreach(var f in t){ q-=f.w; if(q<0){ c=f; break; } }
        int n=PlayerPrefs.GetInt("fishCaught",0); if(c.v>0){ Save.D.money+=c.v; GameUI.I.Money(c.v); Save.Write(); PlayerPrefs.SetInt("fishCaught",n+1); Sfx.Ui("confirmation_001",.5f); Stop($"A {c.n}! Sold for ${c.v}. That's {n+1} caught."); } else Stop($"A {c.n}. Back it goes."); }
    void Stop(string msg){ st=St.Idle; Show(false); if(msg!=null) GameUI.I.Toast(msg); }
    void Show(bool on){ if(!line){ line=new GameObject("fishing line").AddComponent<LineRenderer>(); line.widthMultiplier=.012f; line.positionCount=12; line.material=new Material(Shader.Find("Sprites/Default")); line.startColor=line.endColor=new Color(.9f,.9f,.85f,.8f); line.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            var fl=GameObject.CreatePrimitive(PrimitiveType.Sphere); Destroy(fl.GetComponent<Collider>()); fl.transform.localScale=Vector3.one*.12f; fl.GetComponent<Renderer>().material=Catalog.I.M("xpaint"); fl.GetComponent<Renderer>().material.color=new Color(.9f,.2f,.15f); floatT=fl.transform; }
        line.gameObject.SetActive(on); floatT.gameObject.SetActive(on); }
    void Update(){ if(st==St.Idle) return; var p=Player.I; if(!p||(p.transform.position-standAt).sqrMagnitude>4||Drivable.Current){ Stop("You pack the line away."); return; }
        float dt=Time.deltaTime; float dip=0; if(st==St.Wait){ timer-=dt; if(timer<=0){ st=St.Bite; biteLeft=1.3f; Sfx.Ui("click_005",.6f); GameUI.I.Toast($"Bite! Press {Controls.Label(Act.Use)} now!"); } } else { biteLeft-=dt; dip=.18f; if(biteLeft<=0){ st=St.Wait; timer=3+(float)rng.NextDouble()*9; GameUI.I.Toast("It got away. Wait for the next one."); } }
        float t=Time.time; floatT.position=bob+Vector3.up*(Mathf.Sin(t*2.1f)*.025f-dip*(.6f+.4f*Mathf.Sin(t*30)));
        var cam=p.cam.transform; Vector3 tip=cam.position+cam.right*.35f+cam.forward*.9f+Vector3.up*.55f; for(int i=0;i<line.positionCount;i++){ float k=i/(line.positionCount-1f); var pt=Vector3.Lerp(tip,floatT.position,k); pt.y-=Mathf.Sin(k*Mathf.PI)*.6f; line.SetPosition(i,pt); } }
}
