using System.Collections.Generic; using System.Linq; using UnityEngine;
/// Everything that persists: money, job experience, home, belongings and vehicles.
public static class Save {
    [System.Serializable] public class Placed { public string item; public Vector3 pos; public float yaw; public bool off; }
    /// -1 keeps what the flat came with; wall2 and floor2 are upstairs.
    [System.Serializable] public class Decor { public int wall=-1,floor=-1,wall2=-1,floor2=-1,kitchen=-1,light; }
    [System.Serializable] public class FieldS { public int num,crop,hire=-1,hireCrop; public float hireAt; public string cells; }
    [System.Serializable] public class Farm { public string name; public float[] silo=new float[4]; public int day,stock; public List<FieldS> fields=new(); }
    [System.Serializable] public class Data { public List<Farm> farms=new(); public float farmClock; public int money=40, earned; public string home=""; public int[] done=new int[10]; public List<string> things=new(), cars=new(); public List<Placed> placed=new(); public bool rent,v2; public int owed,day,rest,felled; public Decor decor=new(); }
    static Data d; const string Key="save1";
    public static Data D { get { if(d==null){ try{ d=JsonUtility.FromJson<Data>(PlayerPrefs.GetString(Key,"")); }catch{} d??=new Data(); d.decor??=new Decor(); d.done??=new int[10]; if(d.done.Length<10) System.Array.Resize(ref d.done,10); d.farms??=new(); } return d; } }
    public static void Write(){ PlayerPrefs.SetString(Key,JsonUtility.ToJson(D)); PlayerPrefs.Save(); }
    public static void Reload()=>d=null;
    public static void Earn(int n){ if(n<=0) return; D.money+=n; D.earned+=n; Write(); Sfx.Ui("confirmation_001",.4f); if(GameUI.I) GameUI.I.Money(n); }
    /// Winnings: not counted as earned.
    public static void Win(int n){ if(n<=0) return; D.money+=n; Write(); if(GameUI.I) GameUI.I.Money(n); }
    public static bool Spend(int n){ if(D.money<n){ if(GameUI.I) GameUI.I.Toast($"You need ${n:N0} for that. You have ${D.money:N0}."); return false; } D.money-=n; Write(); if(GameUI.I) GameUI.I.Money(-n); return true; }
}
/// What each kind of shop sells. Items are catalog props you can place at home; "!" entries are used on the spot.
public static class Shop {
    public class Item { public string id,name; public int price; public bool Use=>id[0]=='!'; }
    static Item T(string id,string n,int p)=>new(){id=id,name=n,price=p};
    static readonly Item Coffee=T("!coffee","Coffee to go",4), Snack=T("!snack","Something to eat",6), Book=T("!read","A new novel",12);
    public static readonly Dictionary<string,Item[]> Stock=new(){
        ["Furniture"]=new[]{T("sofa_03","Leather sofa",280),T("sofa_02","Three-seat sofa",240),T("Sofa_01","Classic sofa",220),T("ArmChair_01","Armchair",140),T("mid_century_lounge_chair","Lounge chair",190),T("GreenChair_01","Green chair",110),T("dining_table","Dining table",180),T("hw_bed_blue","Double bed, blue",260),T("hw_bed_red","Double bed, rust",260),T("hw_bed_green","Double bed, green",260),T("vintage_day_bed","Day bed",230),T("hw_bookcase","Full bookcase",150),T("hw_desk","Desk",130),T("hw_floorlamp","Floor lamp",70),T("hw_tablelamp","Table lamp",45),T("hw_mirror","Wall mirror",80),T("hw_rug_red","Rug, brick red",90),T("hw_rug_blue","Rug, slate blue",90),T("hw_rug_sand","Rug, sand",90),T("hw_rug_green","Rug, moss green",90),T("hw_rug_night","Rug, midnight",90),T("painted_wooden_chair_01","Painted chair",45),T("modern_coffee_table_01","Coffee table",95),T("coffee_table_round_01","Round coffee table",85),T("ClassicNightstand_01","Nightstand",60),T("drawer_cabinet","Drawer cabinet",130),T("GothicCommode_01","Gothic commode",210),T("painted_wooden_cabinet","Painted cabinet",120),T("wooden_display_shelves_01","Display shelves",110),T("Ottoman_01","Ottoman",70),T("chinese_screen_panels","Folding screen",160),T("vintage_grandfather_clock_01","Grandfather clock",320)},
        ["Electronics"]=new[]{T("hw_tv","Flat TV and cabinet",420),T("a_arcade-machine","Arcade machine",900),T("a_pinball","Pinball machine",1100),T("Television_01","Television",190),T("television_02","Retro television",120),T("classic_laptop","Laptop",240),T("gamepad","Gamepad",40),T("boombox","Boombox",75),T("vintage_microwave","Microwave",60),T("alarm_clock_01","Alarm clock",18)},
        ["Records"]=new[]{T("hw_records","Record player",230),T("boombox","Boombox",75),T("Ukulele_01","Ukulele",65),T("postcard_set_01","Tour postcards",8)},
        ["Toys"]=new[]{T("rubber_duck_toy","Rubber duck",6),T("football","Football",15),T("chess_set","Chess set",48),T("gamepad","Gamepad",40)},
        ["Gallery"]=Prints().Concat(new[]{T("marble_bust_01","Marble bust",450),T("horse_statue_01","Horse statue",380),T("bronze_whale_statue","Bronze whale",340),T("brass_vase_03","Brass vase",120),T("brass_vase_04","Tall brass vase",140),T("ceramic_vase_01","Ceramic vase",90),T("ceramic_vase_03","Glazed vase",95),T("standing_picture_frame_01","Framed print",35)}).ToArray(),
        ["Florist"]=new[]{T("hw_plant","Large house plant",55),T("potted_plant_04","Potted plant",28),T("fern_02","Fern",24),T("anthurium_botany_01","Anthurium",32),T("shrub_03","Shrub",30),T("planter_box_01","Planter box",40),T("planter_pot_clay","Clay pot",14),T("ceramic_vase_02","Vase",45)},
        ["Hardware"]=new[]{T("ladder_sectioned_01","Ladder",55),T("steel_frame_shelves_01","Steel shelves",90),T("metal_stool_02","Metal stool",35),T("wooden_crate_02","Wooden crate",16),T("spray_paint_bottles","Spray paint",12),T("WoodenTable_03","Workbench",85),T("metal_trash_can","Trash can",20)},
        ["Pets"]=new[]{T("hw_aquarium","Aquarium with fish",280),T("concrete_cat_statue","Stone cat",48),T("wicker_basket_02","Pet basket",26),T("rubber_duck_toy","Squeaky duck",6)},
        ["Clothing"]=new[]{T("vintage_suitcase","Suitcase",70),T("wicker_basket_02","Wicker basket",26),T("throw_pillows_01","Throw pillows",38)},
        ["Bookstore"]=new[]{Book,T("office_notepads","Notepads",6),T("stationery_supplies","Stationery set",14),T("postcard_set_01","Postcards",5),T("chess_set","Chess set",48)},
        ["Cafe"]=new[]{Coffee,Snack,T("tea_set_01","Tea set",55)}, ["Bakery"]=new[]{Snack,Coffee,T("carrot_cake","Whole carrot cake",22),T("croissant","Croissant for later",4)}, ["Restaurant"]=new[]{T("!snack","Plate of the day",12),Coffee}, ["Bar"]=new[]{T("!coffee","Amber ale",6),Snack},
        ["Grocery"]=new[]{Snack,T("food_apple_01","Apple",1),T("lemon","Lemon",1),T("CheeseBox_01","Box of cheese",14),T("long_life_food","Canned goods",8),T("cardboard_box_01","Cardboard box",2)},
        ["Barber"]=new[]{T("!hair","A haircut",18)}, ["Hotel"]=new[]{T("!room","A room until morning",80)} };
    public static bool Has(string kind)=>Stock.ContainsKey(kind);
    public static int Cost(Interact.Spot s){ var p=Streamer.Current; if(!p||p.kind is "Apartment" or "Library" or "Office") return 0; return s.result switch{ "coffee"=>4,"snack"=>6,"arcade"=>1,"sleep"=>p.kind=="Hotel"?80:0,_=>0 }; }
    static IEnumerable<Item> Prints(){ var n=new[]{"Harbor, Remembered","Two Neighbours","The Ninth Hour","Study in Ochre","Untitled (Tuesday)","Small Weather","Night Tram","Orchard Wall","Blue Interval","Salt Road","The Quiet Engine","Paper Moon","Third Turning","Low Tide","A Larger Study","Crow Atlas"}; for(int i=0;i<16;i++) yield return T("hw_art"+i,$"Painting: {n[i]}",i%3==0?140:i%3==1?100:70); }
    static Dictionary<string,int> prices; public static int PriceOf(string id){ if(prices==null){ prices=new(); foreach(var l in Stock.Values) foreach(var i in l) prices[i.id]=i.price; } return prices.TryGetValue(id,out var n)?n:0; }
    static Dictionary<string,string> names; public static string Name(string id){ if(names==null){ names=new(){ ["hw_bed_plain"]="Plain bed" }; foreach(var l in Stock.Values) foreach(var i in l) names[i.id]=i.name; } return names.TryGetValue(id,out var n)?n:id; }
    public static void Buy(Item it){ if(!Save.Spend(it.price)) return; var ui=GameUI.I; if(!it.Use){ Save.D.things.Add(it.id); Save.Write(); ui.Toast(it.name+(Save.D.home==""?" bought. You will need a home to put it in.":" bought. Place it from your phone (J) at home.")); return; }
        switch(it.id){ case "!coffee": Player.I.Boost(45); Needs.Eat(4,22); Sfx.Ui("machine_01",.5f); ui.Toast("Excellent. You feel quicker for a while."); break; case "!snack": Player.I.Boost(20); Needs.Eat(32); ui.Toast("Worth every cent."); break; case "!hair": ui.Toast("\"A little off the top.\" It was not a little."); break; case "!room": Home.Sleep(); break; case "!read": ui.Close(); ui.Read(Interact.Passages[Random.Range(0,Interact.Passages.Length)]); break; } }
}
