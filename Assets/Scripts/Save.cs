using System.Collections.Generic; using UnityEngine;
/// Everything that persists: money, job experience, home, belongings and vehicles.
public static class Save {
    [System.Serializable] public class Placed { public string item; public Vector3 pos; public float yaw; }
    [System.Serializable] public class Data { public int money=40, earned; public string home=""; public int[] done=new int[6]; public List<string> things=new(), cars=new(); public List<Placed> placed=new(); }
    static Data d; const string Key="save1";
    public static Data D { get { if(d==null){ try{ d=JsonUtility.FromJson<Data>(PlayerPrefs.GetString(Key,"")); }catch{} d??=new Data(); if(d.done==null||d.done.Length<6) d.done=new int[6]; } return d; } }
    public static void Write(){ PlayerPrefs.SetString(Key,JsonUtility.ToJson(D)); PlayerPrefs.Save(); }
    public static void Reload()=>d=null;
    public static void Earn(int n){ if(n<=0) return; D.money+=n; D.earned+=n; Write(); Sfx.Ui("confirmation_001",.4f); if(GameUI.I) GameUI.I.Money(n); }
    public static bool Spend(int n){ if(D.money<n){ if(GameUI.I) GameUI.I.Toast($"You need ${n:N0} for that. You have ${D.money:N0}."); return false; } D.money-=n; Write(); if(GameUI.I) GameUI.I.Money(-n); return true; }
}
/// What each kind of shop sells. Items are catalog props you can place at home; "!" entries are used on the spot.
public static class Shop {
    public class Item { public string id,name; public int price; public bool Use=>id[0]=='!'; }
    static Item T(string id,string n,int p)=>new(){id=id,name=n,price=p};
    static readonly Item Coffee=T("!coffee","Coffee to go",4), Snack=T("!snack","Something to eat",6), Book=T("!read","A new novel",12);
    public static readonly Dictionary<string,Item[]> Stock=new(){
        ["Furniture"]=new[]{T("sofa_03","Leather sofa",280),T("sofa_02","Three-seat sofa",240),T("Sofa_01","Classic sofa",220),T("ArmChair_01","Armchair",140),T("mid_century_lounge_chair","Lounge chair",190),T("GreenChair_01","Green chair",110),T("dining_table","Dining table",180),T("painted_wooden_chair_01","Painted chair",45),T("modern_coffee_table_01","Coffee table",95),T("coffee_table_round_01","Round coffee table",85),T("ClassicNightstand_01","Nightstand",60),T("drawer_cabinet","Drawer cabinet",130),T("GothicCommode_01","Gothic commode",210),T("painted_wooden_cabinet","Painted cabinet",120),T("wooden_display_shelves_01","Display shelves",110),T("Ottoman_01","Ottoman",70),T("chinese_screen_panels","Folding screen",160),T("vintage_grandfather_clock_01","Grandfather clock",320)},
        ["Electronics"]=new[]{T("Television_01","Television",190),T("television_02","Retro television",120),T("classic_laptop","Laptop",240),T("gamepad","Gamepad",40),T("boombox","Boombox",75),T("vintage_microwave","Microwave",60),T("alarm_clock_01","Alarm clock",18)},
        ["Records"]=new[]{T("boombox","Boombox",75),T("Ukulele_01","Ukulele",65),T("postcard_set_01","Tour postcards",8)},
        ["Toys"]=new[]{T("rubber_duck_toy","Rubber duck",6),T("football","Football",15),T("chess_set","Chess set",48),T("gamepad","Gamepad",40)},
        ["Gallery"]=new[]{T("marble_bust_01","Marble bust",450),T("horse_statue_01","Horse statue",380),T("bronze_whale_statue","Bronze whale",340),T("brass_vase_03","Brass vase",120),T("brass_vase_04","Tall brass vase",140),T("ceramic_vase_01","Ceramic vase",90),T("ceramic_vase_03","Glazed vase",95),T("standing_picture_frame_01","Framed print",35)},
        ["Florist"]=new[]{T("potted_plant_04","Potted plant",28),T("fern_02","Fern",24),T("anthurium_botany_01","Anthurium",32),T("shrub_03","Shrub",30),T("planter_box_01","Planter box",40),T("planter_pot_clay","Clay pot",14),T("ceramic_vase_02","Vase",45)},
        ["Hardware"]=new[]{T("ladder_sectioned_01","Ladder",55),T("steel_frame_shelves_01","Steel shelves",90),T("metal_stool_02","Metal stool",35),T("wooden_crate_02","Wooden crate",16),T("spray_paint_bottles","Spray paint",12),T("WoodenTable_02","Workbench",85),T("metal_trash_can","Trash can",20)},
        ["Pets"]=new[]{T("concrete_cat_statue","Stone cat",48),T("wicker_basket_02","Pet basket",26),T("rubber_duck_toy","Squeaky duck",6)},
        ["Clothing"]=new[]{T("vintage_suitcase","Suitcase",70),T("wicker_basket_02","Wicker basket",26),T("throw_pillows_01","Throw pillows",38)},
        ["Bookstore"]=new[]{Book,T("office_notepads","Notepads",6),T("stationery_supplies","Stationery set",14),T("postcard_set_01","Postcards",5),T("chess_set","Chess set",48)},
        ["Cafe"]=new[]{Coffee,Snack,T("tea_set_01","Tea set",55)}, ["Bakery"]=new[]{Snack,Coffee,T("carrot_cake","Whole carrot cake",22),T("croissant","Croissant for later",4)}, ["Restaurant"]=new[]{T("!snack","Plate of the day",12),Coffee}, ["Bar"]=new[]{T("!coffee","Amber ale",6),Snack},
        ["Grocery"]=new[]{Snack,T("food_apple_01","Apple",1),T("lemon","Lemon",1),T("CheeseBox_01","Box of cheese",14),T("long_life_food","Canned goods",8),T("cardboard_box_01","Cardboard box",2)},
        ["Barber"]=new[]{T("!hair","A haircut",18)}, ["Hotel"]=new[]{T("!room","A room until morning",80)} };
    public static bool Has(string kind)=>Stock.ContainsKey(kind);
    public static int Cost(Interact.Spot s){ var p=Streamer.Current; if(!p||p.kind is "Apartment" or "Library" or "Office") return 0; return s.result switch{ "coffee"=>4,"snack"=>6,"arcade"=>1,"sleep"=>p.kind=="Hotel"?80:0,_=>0 }; }
    static Dictionary<string,string> names; public static string Name(string id){ if(names==null){ names=new(); foreach(var l in Stock.Values) foreach(var i in l) names[i.id]=i.name; } return names.TryGetValue(id,out var n)?n:id; }
    public static void Buy(Item it){ if(!Save.Spend(it.price)) return; var ui=GameUI.I; if(!it.Use){ Save.D.things.Add(it.id); Save.Write(); ui.Toast(it.name+(Save.D.home==""?" bought. You will need a home to put it in.":" bought. Place it from your phone (J) at home.")); return; }
        switch(it.id){ case "!coffee": Player.I.Boost(45); Sfx.Ui("machine_01",.5f); ui.Toast("Excellent. You feel quicker for a while."); break; case "!snack": Player.I.Boost(20); ui.Toast("Worth every cent."); break; case "!hair": ui.Toast("\"A little off the top.\" It was not a little."); break; case "!room": Home.Sleep(); break; case "!read": ui.Close(); ui.Read(Interact.Passages[Random.Range(0,Interact.Passages.Length)]); break; } }
}
