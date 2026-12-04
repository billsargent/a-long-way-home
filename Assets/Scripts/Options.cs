using System.Collections.Generic; using UnityEngine; using UnityEngine.UI; using UnityEngine.InputSystem; using UnityEngine.InputSystem.LowLevel;
/// The Controls (rebinding, field of view, invert look) and Help screens reached from the pause menu.
public partial class GameUI {
    GameObject controlsPanel,helpPanel; Text helpText,listenNote; readonly List<(Act a,Text key,Text pad)> bindRows=new();
    Act listenAct; int listenKind; // 0 none, 1 keyboard, 2 gamepad
    float listenAt;
    public static string HelpLine()=>$"{Controls.KeyName(Controls.KeyOf(Act.Forward))}{Controls.KeyName(Controls.KeyOf(Act.Left))}{Controls.KeyName(Controls.KeyOf(Act.Back))}{Controls.KeyName(Controls.KeyOf(Act.Right))} walk    {Controls.KeyName(Controls.KeyOf(Act.Run))} jog    {Controls.KeyName(Controls.KeyOf(Act.Use))} use    {Controls.KeyName(Controls.KeyOf(Act.Drive))} drive    {Controls.KeyName(Controls.KeyOf(Act.Phone))} phone    {Controls.KeyName(Controls.KeyOf(Act.Map))} map    {Controls.KeyName(Controls.KeyOf(Act.Photo))} photo    Esc menu and help";
    Text hudHelp;
    void BuildOptions(){ Vector2 O=Vector2.zero,I1=Vector2.one,C=new(.5f,.5f);
        { var r=R("Controls",root,O,I1,O,O); Img(r,new(.04f,.05f,.06f,.9f),true); controlsPanel=r.gameObject; T(R("t",r,C,C,new(-400,330),new(400,430)),"Controls",64,Paper,TextAnchor.MiddleCenter,Catalog.I.titleFont);
            T(R("h",r,C,C,new(-900,282),new(900,316)),"Click a key or button, then press the new one. Esc cancels. Arrow keys always move, and the sticks and triggers steer, look and drive.",20,Dim);
            for(int i=0;i<Controls.Defaults.Length;i++){ var d=Controls.Defaults[i]; int col=i<10?0:1,row=i<10?i:i-10; float cx=col==0?-470:470,y=240-row*44; var a=d.a;
                T(R("n",r,C,C,new(cx-420,y-18),new(cx+10,y+18)),d.name,20,Paper,TextAnchor.MiddleLeft);
                var kb=Btn(r,C,new(cx+105,y),new(180,38),"",()=>Listen(a,1)); var kt=kb.GetComponentInChildren<Text>(); kt.fontSize=20;
                var pb=Btn(r,C,new(cx+305,y),new(200,38),"",()=>Listen(a,2)); var pt=pb.GetComponentInChildren<Text>(); pt.fontSize=18;
                if(a<=Act.Right){ pb.interactable=false; } bindRows.Add((a,kt,pt)); }
            Slider(r,-235,"Field of view",Controls.Fov,55,95,v=>{ Controls.Fov=v; },v=>$"{v:0}°");
            T(R("iy",r,C,C,new(-340,-310),new(-60,-270)),"Invert look up/down",24,Paper,TextAnchor.MiddleLeft); Button inv=null; inv=Btn(r,C,new(60,-290),new(240,44),Controls.InvertY?"Inverted":"Normal",()=>{ Controls.InvertY=!Controls.InvertY; inv.GetComponentInChildren<Text>().text=Controls.InvertY?"Inverted":"Normal"; });
            listenNote=T(R("ln",r,C,C,new(-600,-350),new(600,-318)),"",22,Accent);
            Btn(r,C,new(-180,-395),new(300,54),"Reset to defaults",()=>{ Controls.Reset(); RefreshBinds(); }); Btn(r,C,new(180,-395),new(300,54),"Back",CloseOptions,true);
            controlsPanel.SetActive(false); }
        { var r=R("Help",root,O,I1,O,O); Img(r,new(.04f,.05f,.06f,.92f),true); helpPanel=r.gameObject; T(R("t",r,C,C,new(-400,390),new(400,480)),"How to play",64,Paper,TextAnchor.MiddleCenter,Catalog.I.titleFont);
            helpText=T(R("b",r,C,C,new(-900,-420),new(900,370)),"",20,Paper,TextAnchor.UpperLeft); helpText.supportRichText=true; helpText.horizontalOverflow=HorizontalWrapMode.Wrap; helpText.verticalOverflow=VerticalWrapMode.Truncate; helpText.lineSpacing=1.08f; helpText.resizeTextForBestFit=true; helpText.resizeTextMinSize=14; helpText.resizeTextMaxSize=20; // shrinks to fit as the help grows
            Btn(r,C,new(700,420),new(240,50),"Back",CloseOptions,true); helpPanel.SetActive(false); } }
    void RefreshBinds(){ foreach(var (a,k,p) in bindRows){ k.text=listenKind==1&&listenAct==a?"press a key…":Controls.KeyName(Controls.KeyOf(a)); p.text=a<=Act.Right?"left stick":listenKind==2&&listenAct==a?"press a button…":Controls.PadName(Controls.PadOf(a)); } if(hudHelp) hudHelp.text=HelpLine(); }
    void Listen(Act a,int kind){ listenAct=a; listenKind=kind; listenAt=Time.unscaledTime; listenNote.text=kind==1?"Press the new key, Backspace to clear, Esc to cancel":"Press the new gamepad button, B to cancel"; RefreshBinds(); }
    void OpenControls(){ pause.SetActive(false); controlsPanel.SetActive(true); listenKind=0; listenNote.text=""; RefreshBinds(); }
    void OpenHelp(){ pause.SetActive(false); helpPanel.SetActive(true); helpText.text=HelpBody(); }
    void CloseOptions(){ controlsPanel.SetActive(false); helpPanel.SetActive(false); listenKind=0; pause.SetActive(true); }
    /// Runs before the rest of the menu input. Returns true while one of these screens is open so nothing else reacts.
    bool OptionsTick(bool esc){ if(!controlsPanel||(!controlsPanel.activeSelf&&!helpPanel.activeSelf)) return false;
        if(listenKind!=0){ if(Time.unscaledTime<listenAt+.12f) return true;
            if(listenKind==1){ var k=Controls.PressedKey(); if(k==Key.Escape){ listenKind=0; } else if(k==Key.Backspace){ Controls.SetKey(listenAct,Key.None); listenKind=0; } else if(k!=Key.None){ foreach(var d in Controls.Defaults) if(d.a!=listenAct&&Controls.KeyOf(d.a)==k&&Clash(d.a,listenAct)) Controls.SetKey(d.a,Controls.KeyOf(listenAct)); Controls.SetKey(listenAct,k); listenKind=0; } }
            else { var g=Gamepad.current; if(g==null){ listenNote.text="No gamepad connected."; listenKind=0; } else if(g.buttonEast.wasPressedThisFrame&&Controls.PadOf(listenAct)!=(int)GamepadButton.East&&listenAct!=Act.Remove){ listenKind=0; } else { int b=Controls.PressedPad(); if(b>=0){ foreach(var d in Controls.Defaults) if(d.a!=listenAct&&Controls.PadOf(d.a)==b&&Clash(d.a,listenAct)) Controls.SetPad(d.a,Controls.PadOf(listenAct)); Controls.SetPad(listenAct,b); listenKind=0; } } if(Keyboard.current!=null&&Keyboard.current.escapeKey.wasPressedThisFrame) listenKind=0; }
            if(listenKind==0){ listenNote.text=""; RefreshBinds(); } return true; }
        if(esc) CloseOptions(); return true; }
    /// Jump/brake and horn/jog share a key on purpose: one is on foot, the other in a vehicle. Anything else that collides gets swapped.
    static bool Clash(Act a,Act b){ bool Foot(Act x)=>x is Act.Run or Act.Jump or Act.Use; bool Car(Act x)=>x is Act.Brake or Act.Horn or Act.Camera or Act.Siren; return !(Foot(a)&&Car(b)||Car(a)&&Foot(b)); }
    string HelpBody(){ string K(Act a)=>$"<color=#F2B84B>{Controls.Label(a)}</color>"; string mv=$"{K(Act.Forward)} {K(Act.Left)} {K(Act.Back)} {K(Act.Right)}";
        return $"<size=26><b>Getting around</b></size>\n"+
        $"Walk with {mv} or the left stick and look with the mouse or right stick. Hold {K(Act.Run)} to jog and press {K(Act.Jump)} to jump. Every door in both cities opens: walk up to one and press {K(Act.Use)}. The same key sits you down, talks to people, buys things and rings the shop bell.\n"+
        $"Open the map with {K(Act.Map)}. Scroll or use the triggers to zoom, drag to pan, and click a place, landmark, subway stop or tram stop to travel there. Subways and trams run on their own too: wait on the platform and step on.\n\n"+
        $"<size=26><b>Vehicles</b></size>\n"+
        $"Walk up to a car, truck, tractor, tram or plane and press {K(Act.Drive)} to get in or out. Steer with {mv} or the left stick; the right trigger drives and the left brakes and reverses. {K(Act.Brake)} is the handbrake, {K(Act.Horn)} the horn, {K(Act.Camera)} swaps between the cockpit and chase camera, and {K(Act.Siren)} works the siren on emergency vehicles. Any vehicle you get into can be bought from your phone.\n"+
        $"Planes: {mv} pitch and roll, E and Q yaw, Shift and Ctrl set the throttle (bumpers and triggers on a gamepad).\n\n"+
        $"<size=26><b>Work and money</b></size>\n"+
        $"Press {K(Act.Phone)} for your phone. Pick up work there: taxi, bus and tram driving, freight, food courier, fire and ambulance calls, log hauling and farm work. The next stop is marked on your map and minimap. Money buys a home, furniture, groceries, vehicles and farms, and the casino and the big wheel on Saltmere Pier take it off you again.\n\n"+
        $"<size=26><b>Home and farms</b></size>\n"+
        $"Once you own a home, furniture you buy goes into My things on the phone. While placing it, {K(Act.Rotate)} or the mouse wheel turns it; aim at something you've placed and press {K(Act.Remove)} to pick it up again. On a farm machine, {K(Act.Rotate)} raises or lowers the implement and {K(Act.Use)} runs it.\n\n"+
        $"<size=26><b>Time and weather</b></size>\n"+
        $"{K(Act.SkipTime)} skips ahead three hours and {K(Act.Weather)} changes the weather (keyboard only). The pause menu sets the time, the length of a day, the weather and the season for good. Seasons turn every six days on their own.\n\n"+
        $"<size=26><b>Out and about</b></size>\n"+
        $"Fish from the end of Saltmere Pier or the Stillwater jetty with {K(Act.Use)}, then press it again when the float dips. The pier carousel is $3 a ride. {K(Act.Photo)} opens photo mode: fly the camera, change the look and save pictures. Food and rest drain slowly and only slow you down when low; the pause menu can switch them off.\n\n"+
        $"<size=20><color=#FFFFFFB8>Every key and button can be changed under Controls in this menu. Progress saves on its own.</color></size>"; }
}
