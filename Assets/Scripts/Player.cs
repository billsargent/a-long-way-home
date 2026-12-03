using UnityEngine; using UnityEngine.InputSystem;
/// First-person walker: WASD + mouse (or gamepad), Shift to jog, Space to hop, E to use.
[RequireComponent(typeof(CharacterController))]
public class Player : MonoBehaviour {
    public static Player I; public Camera cam; CharacterController cc; float yaw,pitch,vy,bob,stepDist; Vector3 vel; public float sens=.11f; public bool frozen=true; bool seated; Vector3 standPos; Interact.Spot spot; float boost; AudioSource feet; float eye=1.64f;
    void Awake(){ I=this; cc=GetComponent<CharacterController>(); feet=gameObject.AddComponent<AudioSource>(); feet.spatialBlend=0; sens=PlayerPrefs.GetFloat("sens",.11f); yaw=transform.eulerAngles.y; }
    public bool Seated=>seated; public bool riding; public void Ride(bool on){ riding=on; cc.enabled=!on; vel=Vector3.zero; vy=0; seated=false; } public void Turn(float d){ yaw+=d; transform.rotation=Quaternion.Euler(0,yaw,0); }
    public bool driving; public void Drive(bool on){ driving=on; cc.enabled=!on; vel=Vector3.zero; seated=false; GameUI.I.Prompt(null,null); }
    public void Boost(float s)=>boost=s; public void Face(float y){ yaw=y; pitch=0; }
    public void Teleport(Vector3 p){ if(Country.I) Country.I.Prime(p); if(Drivable.Current){ var d=Drivable.Current; d.Exit(); if(Drivable.Current) return; } if(Subway.I) Subway.I.EndRide(); cc.enabled=false; transform.position=p; cc.enabled=true; vel=Vector3.zero; vy=0; seated=false; }
    void Update(){
        if(driving||frozen) return; var k=Keyboard.current; var m=Mouse.current; var g=Gamepad.current; float dt=Mathf.Min(Time.deltaTime,.05f);
        Vector2 look=Vector2.zero; if(m!=null&&Cursor.lockState==CursorLockMode.Locked) look+=m.delta.ReadValue()*sens; if(g!=null) look+=g.rightStick.ReadValue()*150*dt*(sens/.11f);
        yaw+=look.x; pitch=Mathf.Clamp(pitch-look.y,-85,85);
        Vector2 mv=Vector2.zero; if(k!=null){ if(k.wKey.isPressed||k.upArrowKey.isPressed) mv.y+=1; if(k.sKey.isPressed||k.downArrowKey.isPressed) mv.y-=1; if(k.dKey.isPressed||k.rightArrowKey.isPressed) mv.x+=1; if(k.aKey.isPressed||k.leftArrowKey.isPressed) mv.x-=1; } if(g!=null) mv+=g.leftStick.ReadValue(); mv=Vector2.ClampMagnitude(mv,1);
        bool run=(k!=null&&k.leftShiftKey.isPressed)||(g!=null&&g.leftStickButton.isPressed); bool use=(k!=null&&k.eKey.wasPressedThisFrame)||(g!=null&&g.buttonWest.wasPressedThisFrame); bool jump=(k!=null&&k.spaceKey.wasPressedThisFrame)||(g!=null&&g.buttonSouth.wasPressedThisFrame);
        boost=Mathf.Max(0,boost-dt); transform.rotation=Quaternion.Euler(0,yaw,0);
        if(seated){ eye=Mathf.Lerp(eye,1.2f,1-Mathf.Exp(-8*dt)); cam.transform.localPosition=new(0,eye,0); cam.transform.localRotation=Quaternion.Euler(pitch,0,0); GameUI.I.Prompt("E","Stand up"); if(use||mv.magnitude>.5f||jump){ seated=false; cc.enabled=false; transform.position=standPos; cc.enabled=true; } return; }
        if(riding){ float rs=(run?3.4f:2.2f); vel=Vector3.Lerp(vel,transform.rotation*new Vector3(mv.x,0,mv.y)*rs,1-Mathf.Exp(-11*dt)); bool sit=Subway.I.Sitting; eye=Mathf.Lerp(eye,sit?1.15f:1.64f,1-Mathf.Exp(-8*dt)); cam.transform.localPosition=new(0,eye,0); cam.transform.localRotation=Quaternion.Euler(pitch,0,0); Subway.I.Walk(vel*dt,use); return; }
        float sp=(run?6.2f:3.1f)*(boost>0?1.35f:1); Vector3 want=transform.rotation*new Vector3(mv.x,0,mv.y)*sp; vel=Vector3.Lerp(vel,want,1-Mathf.Exp(-(want.sqrMagnitude>.1f?11:14)*dt));
        bool gr=cc.isGrounded; if(gr&&vy<0) vy=transform.position.y<.1f?-5:-2.5f; if(jump&&gr) vy=4.4f; vy-=13*dt; cc.Move((vel+Vector3.up*vy)*dt); { var tp=transform.position; if(Mathf.Max(Mathf.Abs(tp.x),Mathf.Abs(tp.z))>1565){ cc.enabled=false; transform.position=new(Mathf.Clamp(tp.x,-1564,1564),tp.y,Mathf.Clamp(tp.z,-1564,1564)); cc.enabled=true; } float og=Country.Outside(tp.x,tp.z)>2?Country.GroundAt(tp):-27; if(tp.y<og-3){ if(og>-20) Teleport(new(tp.x,og+1,tp.z)); else Teleport(new(0,1,-City.Half+11)); } }
        float hs=new Vector2(cc.velocity.x,cc.velocity.z).magnitude; if(gr&&hs>.4f){ bob+=hs*dt; stepDist+=hs*dt; if(stepDist>(run?2.0f:1.45f)){ stepDist=0; var c=Catalog.I.Clip("footstep0"+Random.Range(0,10)); if(c){ feet.pitch=Random.Range(.9f,1.1f); feet.PlayOneShot(c,(run?.34f:.22f)*(GameUI.Indoors?1:.75f)); } } }
        eye=Mathf.Lerp(eye,1.64f,1-Mathf.Exp(-8*dt)); float amp=Mathf.Clamp01(hs/3)*.016f; cam.transform.localPosition=new(Mathf.Sin(bob*2.15f)*amp*.6f,eye+Mathf.Sin(bob*4.3f)*amp,0); cam.transform.localRotation=Quaternion.Euler(pitch,0,0); cam.fieldOfView=Mathf.Lerp(cam.fieldOfView,run&&hs>4?74:68,dt*5);
        spot=Interact.Find(cam.transform.position,cam.transform.forward); Drivable car=null; float cd=1.9f; if(!GameUI.Indoors) foreach(var q in Drivable.All){ if((q.transform.position-transform.position).sqrMagnitude>400||(q.npc&&Traffic.I.SpeedOf(q)>3f)) continue; float e=q.Reach(transform.position); if(e<cd){ cd=e; car=q; } }
        if(spot!=null&&car==null) GameUI.I.Prompt("E",Label(spot)); else if(car!=null) GameUI.I.Prompt("F","Drive the "+car.label); else GameUI.I.Prompt(null,null); if(car!=null&&Drivable.CanSwitch&&((k!=null&&k.fKey.wasPressedThisFrame)||(g!=null&&g.buttonNorth.wasPressedThisFrame))){ car.Enter(); return; } if(use&&spot!=null&&!Home.Placing) Use(spot);
        if(k!=null&&k.yKey.wasPressedThisFrame) Weather.I.Cycle(); if(k!=null&&k.tKey.wasPressedThisFrame){ DayNight.I.hour=Mathf.Repeat(Mathf.Floor(DayNight.I.hour/3+1)*3,24); GameUI.I.Toast(GameUI.Clock()); }
    }
    static string Label(Interact.Spot s){ int c=Shop.Cost(s); return c>0?$"{s.prompt}   ${c}":s.prompt; }
    void Use(Interact.Spot s){ Sfx.Ui("click_001",.35f); var ui=GameUI.I; if(s.result=="fare"){ Subway.I.Pay(s.payload); return; } if(s.result=="vend"){ if(Save.Spend(3)){ boost=20; Sfx.Ui("machine_01",.5f); ui.Toast("It dropped on the second try."); } return; } if(s.payload=="shop"&&Streamer.Current){ ui.OpenShop(Streamer.Current.kind,Streamer.Current.title,s.result); return; } int cost=Shop.Cost(s); if(cost>0&&!Save.Spend(cost)) return; switch(s.result){
        case "sleep": Home.Sleep(); break; case "lease": if(Streamer.Current) ui.OpenLease(Streamer.Current); break; case "home": Home.I.Use(s); break; case "farm": ui.OpenFarm(Country.I.farms.Find(f=>f.name==s.payload)); break; case "coop": ui.OpenCoop(); break;
        case "sit": standPos=transform.position; seated=true; cc.enabled=false; var p=s.pos; transform.position=new(p.x,p.y-.55f,p.z); cc.enabled=true; Face(s.rot.eulerAngles.y); break;
        case "read": Sfx.Ui("bookOpen",.8f); ui.Read(Interact.Passages[Random.Range(0,Interact.Passages.Length)]); break;
        case "coffee": boost=45; Sfx.Ui("machine_01",.5f); ui.Toast("Excellent. You feel quicker for a while."); break;
        case "snack": boost=20; ui.Toast(new[]{"Still warm. Worth it.","Crunchy. Suspiciously good.","You'll think about this one later.","Eaten standing up, as intended."}[Random.Range(0,4)]); break;
        case "music": FindAnyObjectByType<Ambience>().Play(Random.Range(0,4)); ui.Toast("The needle drops."); break;
        case "arcade": int sc=Random.Range(120,99990); int hi=PlayerPrefs.GetInt("arcade",0); if(sc>hi){ PlayerPrefs.SetInt("arcade",sc); ui.Toast($"NEW HIGH SCORE  {sc:N0}"); } else ui.Toast($"Game over.  {sc:N0}   (best {hi:N0})"); break;
        default: ui.Toast(s.result); break; } }
    void OnControllerColliderHit(ControllerColliderHit h){}
}
