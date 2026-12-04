using UnityEngine; using UnityEngine.UI; using UnityEngine.InputSystem;
/// Round, heading-up minimap in the corner of the HUD. It reuses the big map's land texture with the city blocks painted in,
/// shows north on the rim and pins the current goal to the edge when it is out of range. N hides it.
public partial class GameUI {
    RectTransform mini,miniLand,miniNorth,miniGoal; RawImage miniImg; Texture mapLand; public static bool MiniOn=true;
    const float MiniSize=230, MiniSpan=380, MapW=5600, MapH=3200; // MiniSpan: metres across the circle
    static Sprite circle;
    static Sprite Circle(){ if(circle) return circle; const int N=128; var t=new Texture2D(N,N,TextureFormat.RGBA32,false){ wrapMode=TextureWrapMode.Clamp }; var px=new Color32[N*N];
        for(int j=0;j<N;j++) for(int i=0;i<N;i++){ float d=Vector2.Distance(new(i+.5f,j+.5f),new(N/2f,N/2f)); px[j*N+i]=new Color32(255,255,255,(byte)(Mathf.Clamp01(N/2f-d)*255)); }
        t.SetPixels32(px); t.Apply(false,true); return circle=Sprite.Create(t,new Rect(0,0,N,N),new(.5f,.5f),100); }
    Texture2D MiniTexture(){ var src=(Texture2D)mapLand; var px=src.GetPixels32(); int W=src.width,H=src.height; float u=MapW/W;
        void Fill(Vector3 a,Vector3 b,Color32 c){ int i0=Mathf.Max(0,(int)((a.x+Country.Size)/u)),i1=Mathf.Min(W-1,(int)((b.x+Country.Size)/u)),j0=Mathf.Max(0,(int)((a.z+Country.Size)/u)),j1=Mathf.Min(H-1,(int)((b.z+Country.Size)/u)); for(int j=j0;j<=j1;j++) for(int i=i0;i<=i1;i++) px[j*W+i]=c; }
        Color32 built=City.Hex("B9B2A4"),park=City.Hex("6E9A5C"); float h=(City.Pitch-14)/2;
        for(int ct=0;ct<2;ct++) for(int x=0;x<City.N;x++) for(int z=0;z<City.N;z++){ var c=new Vector3(City.Street(x)+City.Pitch/2+ct*City.BX,0,City.Street(z)+City.Pitch/2); bool b=City.I.places.Exists(p=>Mathf.Abs(p.worldBounds.center.x-c.x)<38&&Mathf.Abs(p.worldBounds.center.z-c.z)<38); Fill(c-new Vector3(h,0,h),c+new Vector3(h,0,h),b?built:park); }
        foreach(var p in City.I.places){ var c=(Color32)Color.Lerp(KindCol(p.kind),Color.black,.12f); Fill(p.worldBounds.min,p.worldBounds.max,c); }
        var t=new Texture2D(W,H,TextureFormat.RGBA32,true){ wrapMode=TextureWrapMode.Clamp, filterMode=FilterMode.Trilinear, anisoLevel=2, name="minimap" }; t.SetPixels32(px); t.Apply(true,true); src.Apply(false,true); return t; } // the big map no longer needs its CPU copy
    void BuildMini(){ var C=new Vector2(.5f,.5f); var rim=R("minimap",hud.transform,new(0,1),new(0,1),new(28,-28-MiniSize-8),new(28+MiniSize+8,-28)); Img(rim,new(.05f,.06f,.07f,.75f)).sprite=Circle(); mini=rim;
        var m=R("mask",rim,C,C,-Vector2.one*MiniSize/2,Vector2.one*MiniSize/2); var mi=Img(m,Color.white); mi.sprite=Circle(); m.gameObject.AddComponent<Mask>().showMaskGraphic=false;
        miniLand=R("land",m,C,C,-Vector2.one*MiniSize*.75f,Vector2.one*MiniSize*.75f); miniImg=miniLand.gameObject.AddComponent<RawImage>(); miniImg.texture=MiniTexture(); miniImg.raycastTarget=false;
        var you=R("you",m,C,C,new(-7,-9),new(7,9)); Img(you,City.Hex("E5352B")); Img(R("nose",you,C,C,new(-3,6),new(3,17)),City.Hex("E5352B"));
        miniGoal=R("goal",rim,C,C,new(-9,-9),new(9,9)); Img(miniGoal,Accent); miniGoal.localEulerAngles=new(0,0,45);
        miniNorth=R("north",rim,C,C,new(-14,-14),new(14,14)); Img(miniNorth,new(.05f,.06f,.07f,.9f)).sprite=Circle(); Shade(T(R("n",miniNorth,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero),"N",17,Paper)); }
    void MiniTick(){ if(!mini) return; var k=Keyboard.current; if(k!=null&&k.nKey.wasPressedThisFrame&&!map.activeSelf&&!pause.activeSelf) MiniOn=!MiniOn;
        bool show=MiniOn&&!map.activeSelf&&!pause.activeSelf&&!phone.activeSelf&&!reader.activeSelf; if(mini.gameObject.activeSelf!=show) mini.gameObject.SetActive(show); if(!show) return;
        var p=Player.I.transform.position; float yaw=Player.I.cam?Player.I.cam.transform.eulerAngles.y:Player.I.transform.eulerAngles.y; float su=MiniSpan*1.5f/MapW,sv=MiniSpan*1.5f/MapH;
        miniImg.uvRect=new Rect((p.x+Country.Size)/MapW-su/2,(p.z+Country.Size)/MapH-sv/2,su,sv); miniLand.localEulerAngles=new(0,0,yaw);
        var q=Quaternion.Euler(0,0,yaw); float r=MiniSize/2+4; miniNorth.anchoredPosition=q*new Vector3(0,r,0);
        miniGoal.gameObject.SetActive(shownTarget.HasValue); if(shownTarget.HasValue){ var d=shownTarget.Value-p; Vector2 v=q*new Vector3(d.x,d.z,0)*(MiniSize/MiniSpan); if(v.magnitude>MiniSize/2-10) v=v.normalized*(MiniSize/2-10); miniGoal.anchoredPosition=v; } }
}
