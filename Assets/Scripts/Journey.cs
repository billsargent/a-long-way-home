using UnityEngine; using UnityEngine.UI; using System.Collections;
/// Map travel: a quick fade to black and back, and the clock moves on by roughly how long the trip would take.
public partial class GameUI {
    Image fadeImg; public static bool Travelling;
    IEnumerator Journey(Vector3 to,float yaw){ if(Travelling) yield break; Travelling=true; var pl=Player.I; float dist=Vector3.Distance(new Vector3(pl.transform.position.x,0,pl.transform.position.z),new Vector3(to.x,0,to.z));
        if(!fadeImg){ var r=R("fade",root,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero); fadeImg=r.gameObject.AddComponent<Image>(); fadeImg.raycastTarget=false; r.SetAsLastSibling(); }
        fadeImg.gameObject.SetActive(true); pl.frozen=true;
        for(float k=0;k<1;k+=Time.unscaledDeltaTime/.28f){ fadeImg.color=new Color(0,0,0,k); yield return null; } fadeImg.color=Color.black;
        pl.Teleport(to); pl.Face(yaw); int mins=dist<40?0:Mathf.RoundToInt(4+dist/7f/60f); // a short wait, then about 25 km/h door to door
        if(mins>0&&DayNight.I) DayNight.I.hour=Mathf.Repeat(DayNight.I.hour+mins/60f,24);
        yield return null; yield return null; // let the world settle around the new spot
        for(float k=1;k>0;k-=Time.unscaledDeltaTime/.4f){ fadeImg.color=new Color(0,0,0,k); yield return null; } fadeImg.gameObject.SetActive(false);
        if(!map.activeSelf&&!pause.activeSelf&&!phone.activeSelf) pl.frozen=false; Travelling=false;
        if(mins>0) Toast(mins<60?$"You get there about {mins} minutes later.":$"You get there about {mins/60} hour{(mins>=120?"s":"")} later."); }
}
