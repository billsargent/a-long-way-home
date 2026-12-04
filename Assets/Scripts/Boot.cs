using System.Collections; using UnityEngine;
/// Entry point. Generates the city behind a loading screen, then hands over to the title.
public class Boot : MonoBehaviour {
    public Light sun; public Camera cam; bool started;
    IEnumerator Start(){
        Application.targetFrameRate=-1; AudioListener.volume=PlayerPrefs.GetFloat("vol",.8f); Ambience.MusicVol=PlayerPrefs.GetFloat("mus",.55f); GameUI.Indoors=false; Streamer.Current=null; Indoor.Reset();
        var pg=new GameObject("Player"); pg.transform.SetPositionAndRotation(new(6,.4f,-City.Half+9.5f),Quaternion.Euler(0,70,0)); var cc=pg.AddComponent<CharacterController>(); cc.height=1.75f; cc.radius=.3f; cc.center=new(0,.9f,0); cc.stepOffset=.35f; cc.slopeLimit=55; var pl=pg.AddComponent<Player>(); pl.cam=cam; cam.transform.SetParent(pg.transform,false); cam.transform.localPosition=new(0,1.64f,0); cam.transform.localRotation=Quaternion.identity;
        var dn=gameObject.AddComponent<DayNight>(); dn.minutesPerDay=PlayerPrefs.GetFloat("day",24); dn.Init(pg.transform,sun); dn.enabled=false;
        var ui=new GameObject("UI").AddComponent<GameUI>(); ui.gameObject.AddComponent<PhotoMode>(); ui.Build(()=>{ started=true; }); yield return null;
        var root=new GameObject("City").transform; var city=root.gameObject.AddComponent<City>(); var gen=city.Generate(root); while(gen.MoveNext()){ ui.Progress(city.progress,city.status); yield return null; }
        gameObject.AddComponent<Subway>().Init(pg.transform); gameObject.AddComponent<Weather>().Init(); dn.enabled=true; var st=gameObject.AddComponent<Streamer>(); st.Init(pg.transform); st.onEnter=ui.Enter; gameObject.AddComponent<Home>().Init(); new GameObject("Jobs").AddComponent<Jobs>().Init(); Tram.Init(); new GameObject("Peds").AddComponent<Peds>().Init(pg.transform); new GameObject("Traffic").AddComponent<Traffic>().Init(pg.transform); gameObject.AddComponent<Farming>().Init(); gameObject.AddComponent<Ambience>().Init(); gameObject.AddComponent<Indoor>(); gameObject.AddComponent<Quality>();
        var home=Home.I.place?Home.I.place:city.places[0]; bool own=Home.I.place; pl.Teleport(home.transform.TransformPoint(own?new(0,.2f,1.7f):new(-4.5f,.2f,-2.4f))); pl.Face(home.transform.eulerAngles.y+(own?0:52));
        if(Home.I.place) for(int i=0;i<Save.D.cars.Count;i++) Traffic.I.Bring(i); ui.Loaded();
        // gentle orbit behind the title
        var c=cam.transform; c.SetParent(null); float t=0; while(!started){ t+=Time.deltaTime; float a=t*.03f+.6f; c.position=new Vector3(Mathf.Sin(a)*70,26+Mathf.Sin(t*.1f)*4,Mathf.Cos(a)*70); c.LookAt(new Vector3(0,9,0)); yield return null; }
        c.SetParent(pg.transform,false); c.localPosition=new(0,1.64f,0); c.localRotation=Quaternion.identity; pl.frozen=false;
    }
}
