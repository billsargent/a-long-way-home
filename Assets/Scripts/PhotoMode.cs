using UnityEngine; using UnityEngine.UI; using UnityEngine.InputSystem; using UnityEngine.Rendering; using UnityEngine.Rendering.Universal; using System.Collections;
/// Photo mode: P freezes the world, hides the HUD and frees the camera so you can line up a shot.
/// Fly a short way from where you stood, zoom, nudge the time of day, add a look or a focus blur, and save a PNG to Pictures.
[DefaultExecutionOrder(2000)]
public class PhotoMode : MonoBehaviour {
    public static PhotoMode I; public static bool On; public static int LeftFrame=-10;
    Camera cam; Transform camParent; Vector3 camLocalPos, home, pos; Quaternion camLocalRot; float fov0, fov, yaw, pitch, hour0, scale0; bool hints=true, blur, saving, running0;
    int look; static readonly string[] Looks={"None","Warm","Black & white","Faded film","Cool night"};
    GameObject ui; Text hintT, msgT; float msgUntil; Volume vol; ColorAdjustments ca; Vignette vig; DepthOfField dof; FilmGrain grain; WhiteBalance wb;
    const float Reach=60;
    void Awake(){ I=this; }
    public static bool Blocking=>On||LeftFrame>=Time.frameCount-1;
    void Update(){ var k=Keyboard.current; var g=Gamepad.current;
        if(!On){ if(Controls.Down(Act.Photo)&&GameUI.I&&GameUI.I.CanPhoto) Enter(); return; }
        if(saving) return;
        bool exit=Controls.KeyDown(Act.Photo)||(k!=null&&k.escapeKey.wasPressedThisFrame)||(g!=null&&(g.buttonEast.wasPressedThisFrame||g.startButton.wasPressedThisFrame));
        if(exit){ Exit(); return; }
        float dt=Mathf.Min(Time.unscaledDeltaTime,.05f);
        // look
        var m=Mouse.current; Vector2 l=Vector2.zero; if(m!=null) l+=m.delta.ReadValue()*(Player.I?Player.I.sens:.11f)*(fov/60f); if(g!=null) l+=g.rightStick.ReadValue()*120*dt*(fov/60f);
        yaw+=l.x; pitch=Mathf.Clamp(pitch-l.y,-88,88);
        // move
        Vector3 mv=Vector3.zero; if(k!=null){ if(k.wKey.isPressed) mv.z+=1; if(k.sKey.isPressed) mv.z-=1; if(k.dKey.isPressed) mv.x+=1; if(k.aKey.isPressed) mv.x-=1; if(k.eKey.isPressed||k.spaceKey.isPressed) mv.y+=1; if(k.qKey.isPressed||k.leftCtrlKey.isPressed) mv.y-=1; }
        if(g!=null){ var s=g.leftStick.ReadValue(); mv.x+=s.x; mv.z+=s.y; mv.y+=g.rightTrigger.ReadValue()-g.leftTrigger.ReadValue(); }
        float sp=(k!=null&&k.leftShiftKey.isPressed)||(g!=null&&g.leftStickButton.isPressed)?9:3;
        var rot=Quaternion.Euler(pitch,yaw,0); var flat=Quaternion.Euler(0,yaw,0);
        pos+=(flat*new Vector3(mv.x,0,mv.z)+Vector3.up*mv.y)*sp*dt;
        var off=pos-home; if(off.magnitude>Reach) pos=home+off.normalized*Reach;
        if(!GameUI.Indoors) pos.y=Mathf.Max(pos.y,Drivable.GroundY(pos)+.25f);
        // zoom
        float z=0; if(m!=null) z-=m.scroll.ReadValue().y*.02f; if(g!=null){ if(g.rightShoulder.isPressed) z-=40*dt; if(g.leftShoulder.isPressed) z+=40*dt; }
        fov=Mathf.Clamp(fov+z*Mathf.Max(1,fov/12),12,95);
        // time of day, look, blur, hints
        var d=DayNight.I; if(d&&k!=null){ if(k.leftBracketKey.isPressed) d.hour=Mathf.Repeat(d.hour-dt*2,24); if(k.rightBracketKey.isPressed) d.hour=Mathf.Repeat(d.hour+dt*2,24); }
        if(d&&g!=null){ if(g.dpad.left.isPressed) d.hour=Mathf.Repeat(d.hour-dt*2,24); if(g.dpad.right.isPressed) d.hour=Mathf.Repeat(d.hour+dt*2,24); }
        if((k!=null&&k.fKey.wasPressedThisFrame)||(g!=null&&g.buttonNorth.wasPressedThisFrame)){ look=(look+1)%Looks.Length; Apply(); }
        if((k!=null&&k.gKey.wasPressedThisFrame)||(g!=null&&g.buttonWest.wasPressedThisFrame)){ blur=!blur; Apply(); }
        if((k!=null&&k.hKey.wasPressedThisFrame)||(g!=null&&g.dpad.up.wasPressedThisFrame)){ hints=!hints; }
        if((k!=null&&(k.enterKey.wasPressedThisFrame||k.f12Key.wasPressedThisFrame))||(m!=null&&m.leftButton.wasPressedThisFrame)||(g!=null&&g.buttonSouth.wasPressedThisFrame)){ StartCoroutine(Snap()); return; }
        cam.transform.SetPositionAndRotation(pos,rot);
        if(blur&&dof){ float fd=Physics.Raycast(pos,rot*Vector3.forward,out var hit,400,~0,QueryTriggerInteraction.Ignore)?hit.distance:60; dof.focusDistance.value=Mathf.Lerp(dof.focusDistance.value,fd,1-Mathf.Exp(-10*dt)); dof.focalLength.value=Mathf.Lerp(28,140,Mathf.InverseLerp(70,15,fov)); }
        Hint(); }
    void LateUpdate(){ if(!On||!cam) return; cam.transform.SetPositionAndRotation(pos,Quaternion.Euler(pitch,yaw,0)); cam.fieldOfView=fov; }
    void Hint(){ ui.SetActive(true); hintT.gameObject.SetActive(hints); string tm=DayNight.I?GameUI.Clock():"";
        hintT.text=$"<b>PHOTO MODE</b>   {tm}\nWASD move   Q/E down/up   Shift faster   Mouse look   Scroll zoom ({fov:0}°)\n[ ] time of day   F look: {Looks[look]}   G focus blur: {(blur?"on":"off")}   H hide this\nEnter or click to save   {Controls.KeyName(Controls.KeyOf(Act.Photo))} or Esc to leave";
        float a=Mathf.Clamp01((msgUntil-Time.unscaledTime)*1.5f); msgT.color=new Color(1,.97f,.9f,a); }
    void Enter(){ cam=Player.I.cam; if(!cam) return; On=true; camParent=cam.transform.parent; camLocalPos=cam.transform.localPosition; camLocalRot=cam.transform.localRotation; fov0=cam.fieldOfView; fov=fov0;
        pos=home=cam.transform.position; var e=cam.transform.eulerAngles; yaw=e.y; pitch=e.x>180?e.x-360:e.x; cam.transform.SetParent(null,true);
        scale0=Time.timeScale; Time.timeScale=0; if(DayNight.I){ hour0=DayNight.I.hour; running0=DayNight.I.running; DayNight.I.running=false; }
        Player.I.frozen=true; GameUI.I.ShowHud(false); Build(); look=0; blur=false; Apply(); msgUntil=0; Hint(); Sfx.Ui("click_003",.4f); }
    void Exit(){ On=false; LeftFrame=Time.frameCount; if(cam){ cam.transform.SetParent(camParent,false); cam.transform.localPosition=camLocalPos; cam.transform.localRotation=camLocalRot; cam.fieldOfView=fov0; }
        Time.timeScale=scale0<=0?1:scale0; if(DayNight.I){ DayNight.I.hour=hour0; DayNight.I.running=running0; } look=0; blur=false; Apply(); if(ui) ui.SetActive(false); GameUI.I.ShowHud(true); Player.I.frozen=false; Sfx.Ui("click_003",.3f); }
    IEnumerator Snap(){ saving=true; ui.SetActive(false); yield return new WaitForEndOfFrame();
        var tex=ScreenCapture.CaptureScreenshotAsTexture(); string where;
        try{ var dir=System.IO.Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyPictures),"Long Way Home"); where="Pictures/Long Way Home";
            if(string.IsNullOrEmpty(System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyPictures))){ dir=System.IO.Path.Combine(Application.persistentDataPath,"Photos"); where="the game's Photos folder"; }
            System.IO.Directory.CreateDirectory(dir); var f=System.IO.Path.Combine(dir,$"LongWayHome_{System.DateTime.Now:yyyy-MM-dd_HH-mm-ss}.png"); System.IO.File.WriteAllBytes(f,tex.EncodeToPNG()); msgT.text=$"Saved to {where}"; PlayerPrefs.SetInt("photos",PlayerPrefs.GetInt("photos",0)+1); }
        catch(System.Exception ex){ msgT.text="Couldn't save the photo."; Debug.LogWarning(ex.Message); }
        Destroy(tex); Sfx.Ui("confirmation_001",.4f); msgUntil=Time.unscaledTime+2.5f; saving=false; Hint(); }
    void Apply(){ if(!vol) return; vol.enabled=On&&(look>0||blur);
        ca.active=vig.active=grain.active=wb.active=false; ca.saturation.Override(0); ca.contrast.Override(0); ca.postExposure.Override(0); ca.colorFilter.Override(Color.white);
        switch(look){
            case 1: wb.active=ca.active=vig.active=true; wb.temperature.Override(28); wb.tint.Override(6); ca.saturation.Override(12); ca.contrast.Override(8); vig.intensity.Override(.28f); break;
            case 2: ca.active=vig.active=grain.active=true; ca.saturation.Override(-100); ca.contrast.Override(22); vig.intensity.Override(.34f); grain.intensity.Override(.35f); break;
            case 3: ca.active=wb.active=vig.active=grain.active=true; ca.saturation.Override(-35); ca.contrast.Override(-18); ca.postExposure.Override(.15f); ca.colorFilter.Override(new Color(1,.95f,.86f)); wb.temperature.Override(14); vig.intensity.Override(.38f); grain.intensity.Override(.55f); break;
            case 4: wb.active=ca.active=vig.active=true; wb.temperature.Override(-32); wb.tint.Override(-4); ca.saturation.Override(-12); ca.postExposure.Override(-.2f); vig.intensity.Override(.3f); break; }
        dof.active=blur; }
    void Build(){ if(ui) return;
        ui=new GameObject("photo ui",typeof(RectTransform)); var cv=ui.AddComponent<Canvas>(); cv.renderMode=RenderMode.ScreenSpaceOverlay; cv.sortingOrder=50; var sc=ui.AddComponent<CanvasScaler>(); sc.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize; sc.referenceResolution=new(1920,1080); sc.matchWidthOrHeight=.5f;
        Text Tx(string n,Vector2 a0,Vector2 a1,Vector2 o0,Vector2 o1,int size,TextAnchor al){ var t=new GameObject(n,typeof(RectTransform)).AddComponent<Text>(); var r=(RectTransform)t.transform; r.SetParent(ui.transform,false); r.anchorMin=a0; r.anchorMax=a1; r.offsetMin=o0; r.offsetMax=o1; t.font=Catalog.I.uiFont; t.fontSize=size; t.alignment=al; t.color=new(1,.97f,.9f,.9f); t.raycastTarget=false; t.supportRichText=true; t.horizontalOverflow=HorizontalWrapMode.Overflow; t.verticalOverflow=VerticalWrapMode.Overflow; var sh=t.gameObject.AddComponent<Shadow>(); sh.effectColor=new(0,0,0,.6f); sh.effectDistance=new(1.5f,-1.5f); return t; }
        hintT=Tx("hint",Vector2.zero,Vector2.zero,new(40,30),new(1200,170),20,TextAnchor.LowerLeft); hintT.lineSpacing=1.15f;
        msgT=Tx("msg",new(.5f,1),new(.5f,1),new(-500,-110),new(500,-50),30,TextAnchor.MiddleCenter);
        var vg=new GameObject("photo look"); vg.transform.SetParent(transform,false); vol=vg.AddComponent<Volume>(); vol.isGlobal=true; vol.priority=100; var p=ScriptableObject.CreateInstance<VolumeProfile>(); vol.profile=p;
        ca=p.Add<ColorAdjustments>(true); vig=p.Add<Vignette>(true); grain=p.Add<FilmGrain>(true); wb=p.Add<WhiteBalance>(true); dof=p.Add<DepthOfField>(true);
        vig.smoothness.Override(.45f); grain.type.Override(FilmGrainLookup.Medium3); grain.response.Override(.8f);
        dof.mode.Override(DepthOfFieldMode.Bokeh); dof.focusDistance.Override(10); dof.aperture.Override(2.8f); dof.focalLength.Override(50); dof.bladeCount.Override(6); }
}
public partial class GameUI {
    /// True in plain walking or driving play, with nothing else open: the moments photo mode may start from.
    public bool CanPhoto=>playing&&hud&&hud.activeSelf&&!pause.activeSelf&&!map.activeSelf&&!phone.activeSelf&&!reader.activeSelf&&Player.I&&!Player.I.frozen;
    public void ShowHud(bool on){ cv.enabled=on; }
}
