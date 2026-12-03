using UnityEngine;
/// Fills the open country: hedged pastures, deeper woods, thickets and lone oaks.
public partial class Country {
    static float Frac(float v)=>v-Mathf.Floor(v);
    static float Hash(float x,float y){ x=Frac(x*123.34f); y=Frac(y*456.21f); float d=x*(x+45.32f)+y*(y+45.32f); x+=d; y+=d; return Frac(x*y); }
    const float Cell=132; static bool Pasture(int i,int j)=>Hash(i+17,j+17)>=.42f;
    bool GreenOk(float x,float z,float pad){ if(Outside(x,z)<20||x>2900||!Clear(x,z,pad)||InField(x,z,pad,out _)||Slope(x,z)>.6f) return false; if(Near(x,z,out _,out _,out float d)&&d<9.5f) return false; float h=Land(x,z); return h<150&&!(h<Water+.6f&&Vector2.Distance(new(x,z),Lake)<330); }
    void Green(){ var keep=rng; rng=new System.Random(7711);
        // hedges round the pastures, the same cells the ground shader tints
        for(int i=-16;i<26;i++) for(int j=-24;j<16;j++) for(int side=0;side<2;side++){ if(!Pasture(i,j)&&!Pasture(side==0?i:i-1,side==0?j-1:j)) continue; float gap=F(.2f,.8f); for(float k=0;k<1;k+=.034f){ if(Mathf.Abs(k-gap)<.035f) continue; float u=i+(side==0?k:0),v=j+(side==0?0:k); float x=Cell*(.934f*u-.358f*v)+F(-.9f,.9f),z=Cell*(.358f*u+.934f*v)+F(-.9f,.9f); if(x*x+z*z>1130*1130&&x<1500||!GreenOk(x,z,3)||Wood(x,z)>.3f||Slope(x,z)>.27f||Land(x,z)>50) continue; float r=F(0,1); if(r<.11f){ int t=Rn(0,6); PlantTree(new(x,Land(x,z)-.1f,z),SizeOf(t)*F(.8f,1.1f),t); } else if(r<.9f) Bush(x,z); } }
        // second storey of the woods
        for(float z=-1500;z<1500;z+=10) for(float x=-1500;x<2900;x+=10){ float px=x+F(-5,5),pz=z+F(-5,5); if(Outside(px,pz)<20) continue; float w=Wood(px,pz); if(F(0,1)>w*.62f||!GreenOk(px,pz,4)) continue; int k=Kind(px,pz); if(F(0,1)<.42f) Bush(px,pz); else PlantTree(new(px,Land(px,pz)-.1f,pz),SizeOf(k)*F(.55f,1),k); }
        // thickets and lone trees in what is still open
        for(int n=0;n<2600;n++){ float x=F(-1200,2850),z=F(-1150,1150); if(Wood(x,z)>.1f||!GreenOk(x,z,6)||Land(x,z)>110) continue; float r=F(0,1); if(r<.45f){ int k=Rn(0,6); PlantTree(new(x,Land(x,z)-.1f,z),SizeOf(k)*F(1,1.35f),k); } else { int c=Rn(3,9),k=Rn(0,6); for(int q=0;q<c;q++){ float px=x+F(-7,7),pz=z+F(-7,7); if(!GreenOk(px,pz,4)) continue; if(F(0,1)<.6f) Bush(px,pz); else PlantTree(new(px,Land(px,pz)-.1f,pz),SizeOf(k)*F(.6f,1),k); } } }
        rng=keep; }
}
