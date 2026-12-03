using System; using UnityEditor; using UnityEngine;
public static class MatLib {
    public static void Build(Catalog c,Func<Material,string,Material> save){
        Shader lit=Shader.Find("City/Lit");
        Texture2D T(string n)=>AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Tex/"+n+".jpg");
        Texture2D G(string n)=>AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Gen/"+n+".png");
        void Add(string n,Material m){ m.name=n; c.mats.Add(new Catalog.Mat{name=n,mat=save(m,"lib_"+n)}); }
        // meters = how much world one texture tile covers (builder UVs are in meters)
        void L(string n,string tex,float meters,Color col,bool indoor,float smooth=.25f,float spec=.15f,float refl=0,bool nrm=false,float emis=0,float night=0,Texture2D over=null,bool cull=true,bool clip=false){
            var m=new Material(lit); var t=over?over:(tex!=null?T(tex+"_d"):null);
            if(t){ m.SetTexture("_BaseMap",t); m.SetTextureScale("_BaseMap",Vector2.one/meters); }
            if(nrm&&tex!=null&&T(tex+"_n")){ m.SetTexture("_BumpMap",T(tex+"_n")); m.EnableKeyword("_NORMALMAP"); m.SetFloat("_UseNormal",1); }
            m.SetColor("_BaseColor",col); m.SetFloat("_Smoothness",smooth); m.SetFloat("_Spec",spec); m.SetFloat("_Refl",refl); m.SetFloat("_Indoor",indoor?1:0); m.SetFloat("_Emission",emis); m.SetFloat("_NightEmission",night); if(!cull)m.SetFloat("_Cull",0);
            if(clip){ m.EnableKeyword("_ALPHATEST_ON"); m.SetFloat("_AlphaTest",1); m.renderQueue=2450; }
            m.enableInstancing=true; Add(n,m); }
        Color W=Color.white; Color H(string h){ ColorUtility.TryParseHtmlString("#"+h,out var x); return x; }
        // exteriors
        L("x_brick1","red_brick_03",2.2f,new Color(1.25f,1.2f,1.15f),false,.2f,.1f,0,true); L("x_brick2","brick_wall_006",2.4f,W,false,.2f,.1f,0,true); L("x_brick3","painted_brick",2.4f,W,false,.2f,.1f,0,true);
        L("x_brick4","dark_brick_wall",2.2f,new Color(1.9f,1.75f,1.7f),false,.2f,.1f,0,true); L("x_plaster1","beige_wall_001",3f,W,false); L("x_plaster2","painted_plaster_wall",3f,W,false);
        L("x_stone","large_sandstone_blocks_01",3f,W,false,.2f,.1f,0,true); L("x_conc","concrete_wall_008",3.5f,W,false); L("x_tile","concrete_tile_facade",3f,new Color(1.8f,1.75f,1.65f),false,.35f,.2f,0,true); L("x_facade","rectangular_facade_tiles",3f,W,false,.35f,.2f,0,true);
        L("asphalt","asphalt_02",5f,new Color(1.25f,1.27f,1.32f),false,.2f,.08f,0,true); L("sidewalk","concrete_pavement",3f,new Color(1.25f,1.25f,1.28f),false,.2f,.1f,0,true); L("plaza","pavement_02",3f,W,false,.3f,.15f,0,true); L("curb","concrete_wall_008",2f,new Color(1.1f,1.1f,1.1f),false);
        L("grass","leafy_grass",3f,H("B9D08A"),false,.1f,.02f); L("roof","bitumen",4f,H("A8A6A2"),false); L("paint",null,1,H("E6E3D8"),false,.2f,.1f); L("paintY",null,1,H("E2B53E"),false,.2f,.1f);
        L("xwhite",null,1,W,false,.35f,.2f); L("xmetal",null,1,W,false,.7f,.4f,.35f); L("xwood","fine_grained_wood",1.5f,new Color(.72f,.55f,.42f),false,.35f,.2f); L("xemis",null,1,W,false,.2f,.1f,0,false,.15f,2.2f);L("xtrunk","dark_wood",1.5f,H("8A7660"),false);
        L("water",null,1,H("3E6E80"),false,.95f,.8f,1f);
        L("sign",null,1,W,false,.4f,.1f,0,false,.25f,1.25f,G("signs"));
        L("sign2",null,1,W,false,.4f,.1f,0,false,.25f,1.25f,G("signs2"));
        L("sign3",null,1,W,false,.4f,.1f,0,false,.25f,1.25f,G("signs3"));
        L("x_siding","white_planks_clean",2.4f,new Color(1.15f,1.15f,1.15f),false,.25f,.1f,0,true); L("x_barn","weathered_plank_siding",2.6f,new Color(1.2f,1.15f,1.1f),false,.15f,.06f,0,true); L("x_slate","grey_roof_tiles_02",2.6f,new Color(1.1f,1.1f,1.15f),false,.3f,.12f,0,true); L("x_tiles","red_slate_roof_tiles_01",2.6f,new Color(1.15f,1.05f,1f),false,.25f,.1f,0,true); L("x_shingle","wood_planks_grey",2f,new Color(.75f,.68f,.6f),false,.2f,.06f,0,true); L("x_corr","box_profile_metal_sheet",2.4f,new Color(.62f,.64f,.66f),false,.5f,.25f,.1f,true,0,0,T("concrete_wall_008_d")); L("x_wplank","wood_planks_grey",2f,new Color(1.1f,1.02f,.92f),false,.15f,.06f,0,true); L("x_rock","rock_face",4f,new Color(1.1f,1.08f,1.05f),false,.15f,.06f,0,true); L("x_gravel","gravel_road",3.5f,new Color(1.5f,1.42f,1.26f),false,.1f,.05f,0,true,0,0,T("asphalt_02_d")); L("x_mud","brown_mud_dry",3.5f,W,false,.15f,.05f,0,true); L("i_plank","wood_planks_grey",2f,new Color(1.0f,.86f,.7f),true,.25f,.1f,0,true);
        L("sky_tower","concrete_tile_facade",6f,W,false);
        // interiors
        L("i_wood","wood_floor",2.5f,W,true,.55f,.3f,.12f); L("i_lam","laminate_floor_02",2.5f,W,true,.55f,.3f,.12f); L("i_herr","herringbone_parquet",2f,W,true,.55f,.3f,.12f); L("i_diag","diagonal_parquet",2f,W,true,.55f,.3f,.12f);
        L("i_marble","marble_01",2.5f,W,true,.8f,.5f,.3f); L("i_tile","large_floor_tiles_02",2.4f,new Color(2.1f,2.1f,2.1f),true,.7f,.4f,.2f); L("i_white","long_white_tiles",1.5f,W,true,.7f,.4f,.15f); L("i_granite","granite_tile",2.5f,W,true,.7f,.4f,.2f); L("i_carpet","dirty_carpet",2f,H("C9C4BE"),true,.05f,.02f); L("i_conc","concrete_wall_008",3f,new Color(.78f,.77f,.75f),true,.5f,.25f,.1f); L("i_check","floor_tiles_06",2f,W,true,.7f,.4f,.15f);
        L("i_plaster","plastered_wall",3f,W,true,.1f,.05f); L("i_paint",null,1,W,true,.15f,.05f); L("i_brick","red_brick_03",2.2f,W,true,.15f,.08f,0,true); L("i_wbrick","painted_brick",2.4f,W,true,.15f,.08f,0,true); L("i_ctile","long_white_tiles",1.6f,new Color(1.1f,1.1f,1.1f),true,.8f,.5f,.15f);
        L("i_oak","oak_veneer_01",1.6f,W,true,.4f,.2f); L("i_walnut","black_walnut_veneer_01",1.6f,W,true,.45f,.25f); L("i_dark","black_walnut_veneer_01",1.6f,new Color(.62f,.58f,.55f),true,.4f,.2f); L("i_grain","fine_grained_wood",1.4f,W,true,.4f,.2f);
        L("i_gloss",null,1,W,true,.8f,.5f,.2f); L("i_metal",null,1,W,true,.75f,.5f,.35f); L("i_leather","brown_leather",1f,W,true,.5f,.3f); L("i_fabric","cotton_jersey",.6f,W,true,.05f,.03f); L("i_rug","curly_teddy_natural",.8f,W,true,.05f,.02f);
        L("i_emis",null,1,W,true,.2f,0,0,false,1.6f); L("i_screen",null,1,W,true,.8f,.3f,0,false,1.0f,0,G("screens"));
        L("i_books",null,1,W,true,.3f,.12f,0,false,0,0,G("books")); L("i_goods",null,1,W,true,.5f,.25f,0,false,.08f,0,G("goods")); L("i_art",null,1,W,true,.3f,.1f,0,false,.15f,0,G("art")); L("i_menu",null,1,W,true,.2f,.05f,0,false,.35f,0,G("menus")); L("i_signs",null,1,W,true,.4f,.1f,0,false,.5f,0,G("signs"));
        void Sh(string n,string sh,Action<Material> f=null){ var m=new Material(Shader.Find(sh)); f?.Invoke(m); m.enableInstancing=true; Add(n,m); }
        Sh("treecard","City/Billboard"); Sh("grassblade","City/Grass"); Sh("terrain","City/Terrain",m=>{ m.SetTexture("_Grass",T("aerial_grass_rock_d")); m.SetTexture("_Soil",T("brown_mud_dry_d")); m.SetTexture("_Rock",T("rock_face_d")); m.SetTexture("_Wood",T("forrest_ground_01_d")); }); Sh("window","City/Window"); Sh("shopwin","City/Window",m=>{m.SetFloat("_Shop",1);m.SetFloat("_RoomDepth",1.6f);}); Sh("tower","City/Window",m=>m.SetFloat("_Tower",1)); L("xtyre",null,1,W,false,.2f,.06f); L("xpaint",null,1,W,false,.85f,.4f,.8f); L("xglass",null,1,W,false,.95f,.7f,1f); Sh("beam","City/Beam"); Sh("glass","City/Glass"); Sh("blob","City/Blob"); Sh("sky","City/Sky");
    }
}
