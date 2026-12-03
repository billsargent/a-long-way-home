# Signs for the outer districts and the countryside. Needs Pillow and the OFL fonts listed in CREDITS.md in ./fonts
from PIL import Image,ImageDraw,ImageFont
import colorsys,random
R=random.Random(11);F='fonts/'
FN=['BebasNeue-Regular','Pacifico-Regular','Lobster-Regular','AbrilFatface-Regular','Righteous-Regular','AlfaSlabOne-Regular','Poppins-Medium']
N='''Marginalia|The Reading Nook|Dog-Ear Books|Green Basket|Uptown Foods|Sunrise Market|Copper Cup|Slow Drip|Cloud Nine Coffee|Harborview Flats|Ashgrove Terrace|The Wexford|Rise & Shine Bakery|Butter & Rye|Common Thread|Sole & Stitch|Marlowe's|Volt & Wire|Signal Shop|Taqueria Luna|Saffron House|The Blue Plate|Golden Wok|Needle Drop|B-Side Records|Token Town|Grain & Frame|Fernhill Interiors|Bluebell Flowers|Stem Theory|Kings & Combs|Razor Row|Kite & Marble|Toybox Corner|North Light Gallery|Plainsight Gallery|Tallgrass Capital|Meridian Tower|Northwind Group|Parallel Labs|Keystone Law|Eastside Library|Bolt & Bracket|Tinker's Supply|Bubble & Fold|The Alder Hotel|Skyline Suites|Civic Trust|Granite Savings|The Low Door|Night Heron|Fin & Feather|Millgate Depot|Ironside Storage|Union Warehouse|Hollow General Store|Rosie's Diner|The Plough Inn|Miller's Bakery|Feed & Seed|Village Books|Last Stop Fuel|Maple Hollow Post|Maple Hollow Chapel'''.split('|')
assert len(N)==64,len(N)
im=Image.new('RGB',(2048,2048));d=ImageDraw.Draw(im)
def rgb(h,s,v):return tuple(int(c*255) for c in colorsys.hsv_to_rgb(h%1,s,v))
for i,t in enumerate(N):
    x,y=i%4*512,i//4*128;h=R.random();dark=R.random()<.7
    bg=rgb(h,R.uniform(.35,.7),R.uniform(.18,.38)) if dark else rgb(h,R.uniform(.05,.22),R.uniform(.86,.96));fg=rgb(h+R.choice([.0,.45,.1]),R.uniform(.15,.5),.95) if dark else rgb(h,.6,.28)
    d.rectangle((x,y,x+511,y+127),fill=bg);d.rectangle((x+7,y+7,x+504,y+120),outline=fg,width=3)
    fn=R.choice(FN);s=88
    while s>8:
        f=ImageFont.truetype(F+fn+'.ttf',s);b=d.textbbox((0,0),t,font=f)
        if b[2]-b[0]<=460 and b[3]-b[1]<=86: break
        s-=2
    d.text((x+256-(b[0]+b[2])/2,y+64-(b[1]+b[3])/2),t,font=f,fill=fg)
im.save('Assets/Art/Gen/signs2.png');open('Assets/Resources/signs2.txt','w',newline='\n').write('\n'.join(N))
