using UnityEngine; using UnityEngine.UI;
/// Light hunger and energy. Both drain with in-game time; food, coffee, showers and sleep top them up.
/// Running low only slows you down and stops you jogging, with a nudge now and then. Nothing else is ever blocked.
/// Relaxed mode (Settings) switches all of it off: no drain, no slowdown, no nudges, no bars.
public class Needs : MonoBehaviour {
    public static Needs I; public float food=80, energy=85; float lastHour=-1, nudgeAt, savedAt; Image foodBar,energyBar; GameObject hud;
    const float FoodPerHour=100/20f, EnergyPerHour=100/22f;
    static int relaxed=-1; public static bool Relaxed{ get{ if(relaxed<0) relaxed=PlayerPrefs.GetInt("relaxed",0); return relaxed==1; } set{ relaxed=value?1:0; PlayerPrefs.SetInt("relaxed",relaxed); } }
    public static string Label=>Relaxed?"Food & rest: off":"Food & rest: on";
    public static bool CanJog=>!I||Relaxed||I.food>6&&I.energy>6;
    public static float Pace=>!I||Relaxed?1:(I.food<6?.85f:1)*(I.energy<6?.85f:1);
    void Awake(){ I=this; food=PlayerPrefs.GetFloat("food",80); energy=PlayerPrefs.GetFloat("energy",85); }
    public static void Eat(float f,float e=0){ if(!I) return; I.food=Mathf.Clamp(I.food+f,0,100); I.energy=Mathf.Clamp(I.energy+e,0,100); I.Save(); }
    /// Hours spent asleep: energy comes back, a little food goes.
    public static void Rest(float hours){ if(!I) return; I.energy=Mathf.Clamp(I.energy+hours*14,0,100); I.food=Mathf.Clamp(I.food-hours*1.5f,0,100); I.lastHour=DayNight.I?DayNight.I.hour:-1; I.Save(); }
    void Save(){ PlayerPrefs.SetFloat("food",food); PlayerPrefs.SetFloat("energy",energy); savedAt=Time.unscaledTime; }
    void Update(){ var d=DayNight.I; if(!d||!GameUI.I) return; if(lastHour>=0){ float dh=Mathf.Repeat(d.hour-lastHour,24); if(dh<6&&!Player.I.frozen&&!Relaxed){ food=Mathf.Max(0,food-dh*FoodPerHour); energy=Mathf.Max(0,energy-dh*EnergyPerHour); } } lastHour=d.hour;
        if(Time.unscaledTime>savedAt+15) Save();
        if(Time.unscaledTime>nudgeAt&&!Player.I.frozen&&!Relaxed){ string s=food<6?"You're starving. Find something to eat.":energy<6?"You're exhausted. Get some sleep.":food<22?"Your stomach rumbles. A snack would help.":energy<20?"You're flagging. Coffee or bed?":null; if(s!=null){ GameUI.I.Toast(s); nudgeAt=Time.unscaledTime+150; } }
        if(!hud) Build(); if(hud){ bool show=GameUI.I.HudVisible&&!Relaxed; if(hud.activeSelf!=show) hud.SetActive(show); foodBar.fillAmount=food/100; energyBar.fillAmount=energy/100; foodBar.color=food<22?new Color(.92f,.4f,.3f):new Color(.95f,.75f,.35f); energyBar.color=energy<20?new Color(.92f,.4f,.3f):new Color(.55f,.8f,.95f); } }
    void Build(){ var parent=GameUI.I.HudRoot; if(!parent) return; var g=new GameObject("needs",typeof(RectTransform)); var r=(RectTransform)g.transform; r.SetParent(parent,false); r.anchorMin=r.anchorMax=Vector2.one; r.offsetMin=new(-262,-240); r.offsetMax=new(-32,-192); hud=g;
        Image Bar(string label,float y){ var row=new GameObject(label,typeof(RectTransform)); var rr=(RectTransform)row.transform; rr.SetParent(r,false); rr.anchorMin=new(0,1); rr.anchorMax=new(1,1); rr.offsetMin=new(0,y-18); rr.offsetMax=new(0,y);
            var t=new GameObject("t",typeof(RectTransform)).AddComponent<Text>(); var tr=(RectTransform)t.transform; tr.SetParent(rr,false); tr.anchorMin=Vector2.zero; tr.anchorMax=new(0,1); tr.offsetMin=Vector2.zero; tr.offsetMax=new(70,0); t.font=Catalog.I.uiFont; t.fontSize=15; t.text=label; t.color=new(1,.97f,.9f,.8f); t.alignment=TextAnchor.MiddleLeft; t.raycastTarget=false; t.verticalOverflow=VerticalWrapMode.Overflow; t.horizontalOverflow=HorizontalWrapMode.Overflow;
            var bg=new GameObject("bg",typeof(RectTransform)).AddComponent<Image>(); var br=(RectTransform)bg.transform; br.SetParent(rr,false); br.anchorMin=new(0,.5f); br.anchorMax=new(1,.5f); br.offsetMin=new(72,-4); br.offsetMax=new(0,4); bg.color=new(0,0,0,.35f); bg.raycastTarget=false;
            var f=new GameObject("f",typeof(RectTransform)).AddComponent<Image>(); var fr=(RectTransform)f.transform; fr.SetParent(br,false); fr.anchorMin=Vector2.zero; fr.anchorMax=Vector2.one; fr.offsetMin=fr.offsetMax=Vector2.zero; f.sprite=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,4,4),Vector2.one*.5f); f.type=Image.Type.Filled; f.fillMethod=Image.FillMethod.Horizontal; f.raycastTarget=false; return f; }
        foodBar=Bar("Food",0); energyBar=Bar("Energy",-24); }
}
public partial class GameUI {
    public bool HudVisible=>hud&&hud.activeSelf&&!map.activeSelf&&!pause.activeSelf&&!phone.activeSelf&&!reader.activeSelf&&!(helpPanel&&helpPanel.activeSelf)&&!(controlsPanel&&controlsPanel.activeSelf);
    public Transform HudRoot=>hud?hud.transform:null;
}
