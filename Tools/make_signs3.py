# Signs for the second city. Needs Pillow and the OFL fonts listed in CREDITS.md in ./fonts
from PIL import Image,ImageDraw,ImageFont
import colorsys,random
R=random.Random(29);F='fonts/'
FN=['BebasNeue-Regular','Pacifico-Regular','Lobster-Regular','AbrilFatface-Regular','Righteous-Regular','AlfaSlabOne-Regular','Poppins-Medium']
N='''Tideline Books|Lamplight Books|The Salt Page|Fishwharf Market|Pelican Grocers|Bay & Basil|Larder on Fifth|Driftwood Coffee|Second Wave|Cafe Marisol|Foghorn Espresso|Anchorage House|The Breakwater|Seaglass Lofts|Cannery Court|Coast Services|The Oyster Shed|Bayou Kitchen|Little Lisbon|Harbor Ramen|Nonna Pia|Saltcrust Bakery|The Proving Room|Sailcloth & Co|Dapper Gull|Lisbeth Grey|Beacon Electronics|Static & Spark|Undertow Records|Boardwalk Arcade|High Score|Teak & Tide|Homeward Goods|Marigold Lane|Seathrift Florist|The Fresh Fade|Spinning Top Toys|Gallery Saltmere|The White Cube|Compass Maritime|Saltmere Mutual|Lantern Studios|Orion Freight|Blue Horizon|Tern & Co|Vantage Point|Harbor Exchange|Saltmere Library|Rope & Rivet|Suds Up Laundry|Hotel Marengo|The Promenade Hotel|Coastal Credit|Bank of Saltmere|The Salty Dog|Crow's Nest|Moonraker|Paws Ashore|Dockside Storage|Pier Nine Depot|Vinyl Cove|Summit Pass Cafe|Tram Depot|Saltmere'''.split('|')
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
im.save('Assets/Art/Gen/signs3.png');open('Assets/Resources/signs3.txt','w',newline='\n').write('\n'.join(N))
