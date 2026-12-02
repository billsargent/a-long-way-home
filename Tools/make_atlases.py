# Regenerates the sign, book, goods, art, menu and screen atlases. Needs Pillow and the OFL fonts listed in CREDITS.md in ./fonts
from PIL import Image,ImageDraw,ImageFont,ImageFilter
import random,math,colorsys
O='Assets/Art/Gen/';F='fonts/'
R=random.Random(7)
def font(n,s):return ImageFont.truetype(F+n+'.ttf',s)
BEB,PAC,LOB,ABR,RIG,MON,PER,POP,POB,ALF='BebasNeue-Regular','Pacifico-Regular','Lobster-Regular','AbrilFatface-Regular','Righteous-Regular','Monoton-Regular','PermanentMarker-Regular','Poppins-Medium','Poppins-Bold','AlfaSlabOne-Regular'
def fit(d,t,fn,w,h):
    s=h
    while s>6:
        f=font(fn,s);b=d.textbbox((0,0),t,font=f)
        if b[2]-b[0]<=w and b[3]-b[1]<=h:return f,b
        s-=2
    return f,b
def ctext(d,box,t,fn,fill,k=1):
    x0,y0,x1,y1=box;f,b=fit(d,t,fn,(x1-x0)*k,(y1-y0)*k)
    d.text(((x0+x1)/2-(b[0]+b[2])/2,(y0+y1)/2-(b[1]+b[3])/2),t,font=f,fill=fill)
def hsv(h,s,v):return tuple(int(c*255) for c in colorsys.hsv_to_rgb(h%1,s,v))
# ---- signs: 4 cols x 16 rows, index = row*4+col
S=[l.split('|') for l in '''The Paper Lantern|ABR|1E3A34|F2D9A0
Foxglove Books|LOB|4A1F2B|F3E3C3
Second Story Books|ABR|22324A|E9C46A
Quill & Page|LOB|2E2A25|E8D8B0
Corner Market|BEB|1F6B3B|FFFFFF
FreshWay Grocers|POB|F4F1E6|2B7A3E
Harvest Pantry|ALF|7A3B1D|FBE7C0
Daily Goods|RIG|154C79|FFD166
Blue Kettle Cafe|LOB|1F3F5B|F4E6CF
Morning Ritual|PAC|F1E3D0|5A3A29
Bean There|RIG|3B2A20|E9B872
Little Crumb Bakery|PAC|F8DDE0|8C3B4A
Golden Loaf|ABR|5B3A16|FFDFA3
Mario's Pizzeria|LOB|9B1C1C|FFF3D6
Noodle Alley|ALF|B23A1E|FFE9C9
Olive & Thyme|ABR|3E4A2E|EDE6C8
Burger Yard|BEB|F2B705|3A1A10
Thread & Needle|ABR|23232B|E6D5C0
Northside Outfitters|BEB|2F3E34|E9E3D0
Velvet Row|LOB|5A1846|F6C9DB
Circuit House|RIG|0F1C2E|4FD8FF
Pixel & Plug|BEB|1B1B2F|9CFF6B
Wax Museum Records|MON|151515|FF8A3D
Groove Garden|RIG|3A1B5B|FFD86B
Neon Palace Arcade|MON|120A24|FF4FD8
Hearth & Home|ABR|EFE6D8|4B3B2B
Oakline Furniture|POB|31424A|F0DCC0
Petal & Stem|PAC|E9F0E2|3F7A54
Wild Bloom|LOB|27463A|F4B6C2
Sharp's Barber Shop|ALF|FFFFFF|B01E2E
The Clean Cut|BEB|14213D|FCA311
Wonder Toys|RIG|E63946|FFF2B2
Tin Robot Toys|ALF|1D7F8C|FFE08A
Gallery Nine|POP|F5F5F2|1A1A1A
Atelier Lune|ABR|1C1C24|E5D9FF
City Library|ABR|D9CDB8|3A2C1F
Hammer & Nail|ALF|C1440E|FFF1DC
Spin Cycle Laundry|RIG|DFF3FA|1570A6
Grand Meridian Hotel|ABR|1B1B1B|D9B65C
First Harbor Bank|ABR|0F2D4A|E8E2CF
The Copper Tap|LOB|2A1A12|D98E4A
Pawsome Pets|RIG|6FB98F|FFFFFF
Linden Apartments|ABR|3B3A36|E8DCC4
Maple Court|ABR|4A2C2A|F0E0C8
Elm Street Lofts|BEB|2B2B2B|F2C14E
Rosewood House|LOB|3D1F2D|F3D9C9
Studio Offices|POP|E8ECEF|2A3A4A
Brightline Media|RIG|1A2340|7FD1FF
OPEN|RIG|101018|FF5A5A
CAFE|RIG|101018|FFC35A
BOOKS|BEB|3B1F1F|F3E3C3
PIZZA|MON|101018|FF6A3D
BAR|MON|101018|FFB03D
24 HRS|RIG|101018|6BFFB0
SALE 50%|ALF|C81E1E|FFFFFF
FICTION|BEB|2E2A25|E8D8B0
HISTORY|BEB|2E2A25|E8D8B0
CHILDREN|BEB|2E2A25|E8D8B0
PRODUCE|BEB|1F6B3B|FFFFFF
DAIRY|BEB|154C79|FFFFFF
BAKERY|BEB|7A3B1D|FBE7C0
CHECKOUT|BEB|222222|FFFFFF
HOTEL|MON|101018|FFD36B
EXIT|POB|0B5B2B|E8FFE8'''.split('\n')]
assert len(S)==64,len(S)
im=Image.new('RGB',(2048,2048));d=ImageDraw.Draw(im)
for i,(t,fn,bg,fg) in enumerate(S):
    x,y=i%4*512,i//4*128;d.rectangle((x,y,x+511,y+127),fill='#'+bg)
    if i<48: d.rectangle((x+7,y+7,x+504,y+120),outline='#'+fg,width=3)
    ctext(d,(x+26,y+20,x+486,y+108),t,globals()[fn],'#'+fg)
im.save(O+'signs.png');open('Assets/Resources/signs.txt','w').write('\n'.join(s[0] for s in S))
# ---- books
W1='The A My Lost Last Silent Golden Winter Summer Hidden Broken Distant Paper Iron Glass Midnight Crimson Secret Quiet Burning Salt Hollow Wild Second'.split()
W2='River Garden House Kingdom Letters Clock Sea Forest Road Shadow City Daughter Stars Harbor Bridge Orchard Mirror Storm Library Moon Atlas Crow Lantern Island'.split()
AU='Hale Marsh Okafor Lindqvist Tan Moreau Vance Ortega Kessler Reed Bianchi Wolfe Sato Adeyemi Quinn Novak Ferro Ashby'.split()
def title():return f'{R.choice(W1)} {R.choice(W2)}'
im=Image.new('RGB',(2048,2048));d=ImageDraw.Draw(im)
PAL=[(h,s,v) for h,s,v in[(0.0,.65,.5),(.02,.5,.35),(.58,.6,.38),(.6,.45,.25),(.38,.45,.3),(.1,.5,.65),(.12,.25,.88),(.08,.6,.4),(.75,.35,.35),(.5,.5,.4),(.95,.5,.6),(.0,0,.15),(.13,.7,.8),(.55,.3,.7)]]
def bc():
    h,s,v=R.choice(PAL);return hsv(h+R.uniform(-.03,.03),min(1,s+R.uniform(-.1,.1)),min(1,v+R.uniform(-.08,.12)))
def fgof(c):return (245,230,190) if sum(c)<330 else (40,30,25)
for r in range(8):
    for c in range(32):
        x,y=c*64,r*128;col=bc();fg=fgof(col);d.rectangle((x,y,x+63,y+127),fill=col)
        for e in range(8):
            k=.6+.4*e/8;cc=tuple(int(v*k) for v in col);d.line((x+e,y,x+e,y+127),fill=cc);d.line((x+63-e,y,x+63-e,y+127),fill=cc)
        st=R.randint(0,3)
        if st==0:
            for yy in(10,16,108,114):d.line((x+6,y+yy,x+57,y+yy),fill=fg,width=2)
        if st==1:
            c2=bc();d.rectangle((x,y+24,x+63,y+60),fill=c2)
        if st==2:d.rectangle((x+8,y+12,x+55,y+115),outline=fg,width=2)
        t=Image.new('RGBA',(100,40));td=ImageDraw.Draw(t);ctext(td,(2,4,98,36),title(),R.choice([BEB,ABR,POB]),fg+(255,))
        t=t.rotate(-90,expand=True);im.paste(t,(x+12,y+14),t)
for r in range(5):
    for c in range(16):
        x,y=c*128,1024+r*204;col=bc();fg=fgof(col);d.rectangle((x,y,x+127,y+203),fill=col)
        c2=bc();st=R.randint(0,4)
        if st==0:d.ellipse((x+24,y+70,x+104,y+150),fill=c2)
        elif st==1:
            for k in range(6):d.polygon([(x+k*24-10,y+190),(x+k*24+12,y+90+R.randint(0,50)),(x+k*24+40,y+190)],fill=tuple(min(255,int(v*(.7+.1*k))) for v in c2))
        elif st==2:
            for k in range(9):d.line((x,y+70+k*13,x+127,y+90+k*13-R.randint(0,30)),fill=c2,width=5)
        elif st==3:d.rectangle((x+20,y+76,x+107,y+156),fill=c2);d.ellipse((x+44,y+96,x+84,y+136),fill=col)
        else:
            for k in range(26):
                px,py=x+R.randint(6,118),y+R.randint(70,170);q=R.randint(2,9);d.ellipse((px,py,px+q,py+q),fill=c2)
        w=title().split();ctext(d,(x+8,y+12,x+120,y+38),w[0],R.choice([ABR,BEB,LOB]),fg);ctext(d,(x+8,y+38,x+120,y+66),w[1],R.choice([ABR,BEB]),fg)
        ctext(d,(x+20,y+178,x+108,y+198),R.choice(AU),POP,fg)
im.save(O+'books.png')
# ---- goods 8x8 @256
im=Image.new('RGB',(2048,2048));d=ImageDraw.Draw(im)
BR='Crunchies|Oat Stars|Honey Puffs|Choco Pops|Rice Bites|Corn Curls|Pasta Bella|Golden Oats|Sparkle Soap|Fresh Suds|Soft Roll|Tea Time|Cocoa Mix|Biscuits|Crackers|Muesli'.split('|')
CN='Tomato Soup|Peach Halves|Sweet Corn|Baked Beans|Tuna|Cola|Lemon Fizz|Orange Pop|Coconut|Chickpeas|Cherry Soda|Iced Tea|Ginger Ale|Olives|Pickles|Salsa'.split('|')
GA='Star Drift|Dungeon Kid|Turbo GP|Sky Pirates|Farm Days|Neon Racer|Puzzle Box|Goblin Golf|Hover Cup|Mecha War|Cat Cafe|Deep Dive|Kart Mania|Moon Miner|Ninja Run|Pinball X'.split('|')
TO='Robo Pal|Blocks|Train Set|Puzzle 500|Dino Egg|Space Kit|Paint Box|Magic Set|Yo-Yo|Marbles|Race Car|Teddy|Kite|Doll House|Drum|Rocket'.split('|')
HW='Screws|Nails|Paint|Glue|Drill Bits|Tape|Bulbs|Hinges|Wire|Sealant|Brushes|Bolts|Hooks|Fuse|Sandpaper|Varnish'.split('|')
for i in range(64):
    x,y=i%8*256,i//8*256;row=i//8;h=R.random();bg=hsv(h,R.uniform(.5,.9),R.uniform(.6,.95));c2=hsv(h+R.choice([.5,.33,.12]),.7,.95)
    d.rectangle((x,y,x+255,y+255),fill=bg)
    if row<2:
        d.polygon([(x,y+150),(x+255,y+90),(x+255,y+255),(x,y+255)],fill=c2);d.ellipse((x+70,y+130,x+190,y+235),fill=(250,240,215))
        for k in range(14):
            px,py=x+R.randint(85,165),y+R.randint(150,210);d.ellipse((px,py,px+16,py+16),fill=hsv(.09+R.uniform(-.03,.03),.7,.8))
        ctext(d,(x+14,y+20,x+242,y+92),BR[i],R.choice([ALF,RIG,LOB]),(255,255,255))
    elif row<4:
        d.rectangle((x,y+70,x+255,y+190),fill=(246,240,226));ctext(d,(x+20,y+86,x+236,y+140),CN[i-16],R.choice([ALF,LOB]),bg);d.ellipse((x+104,y+144,x+152,y+188),fill=c2);d.rectangle((x,y,x+255,y+14),fill=(190,190,190));d.rectangle((x,y+242,x+255,y+255),fill=(190,190,190))
    elif row==4:
        for k in range(9):d.ellipse((x+20+k*12,y+20+k*12,x+235-k*12,y+235-k*12),fill=hsv(h+k*.06,.7,.95-.07*(k%3)))
        ctext(d,(x+10,y+196,x+246,y+250),title().upper(),BEB,(255,255,255))
    elif row==5:
        for k in range(40):
            yy=y+k*6;d.line((x,yy,x+255,yy),fill=hsv(h+.2*k/40,.75,.25+.6*k/40),width=6)
        for k in range(5):
            px,py=x+R.randint(0,200),y+R.randint(90,200);d.polygon([(px,py),(px+60,py-50),(px+90,py+30)],fill=hsv(R.random(),.8,.95))
        ctext(d,(x+10,y+12,x+246,y+80),R.choice(GA),R.choice([RIG,BEB]),(255,255,255))
    elif row==6:
        d.ellipse((x+60,y+90,x+196,y+226),fill=c2);d.ellipse((x+95,y+125,x+115,y+145),fill=(20,20,20));d.ellipse((x+140,y+125,x+160,y+145),fill=(20,20,20));d.arc((x+95,y+130,x+160,y+195),20,160,fill=(20,20,20),width=6)
        ctext(d,(x+10,y+14,x+246,y+80),TO[i-48],RIG,(255,255,255))
    else:
        d.rectangle((x,y+90,x+255,y+255),fill=(45,48,52));ctext(d,(x+10,y+12,x+246,y+80),HW[i-56],BEB,(255,255,255));d.polygon([(x+80,y+230),(x+128,y+110),(x+176,y+230)],fill=bg)
im.save(O+'goods.png')
# ---- art 4x4
im=Image.new('RGB',(2048,2048))
for i in range(16):
    a=Image.new('RGB',(512,512));ad=ImageDraw.Draw(a);h=R.random();st=i%5
    if st==0: # sunset landscape
        for y in range(512):ad.line((0,y,511,y),fill=hsv(.6-.55*min(1,y/300),.55,.55+.4*min(1,y/300)))
        ad.ellipse((200,210,300,310),fill=(255,236,190))
        for l in range(5):
            pts=[(0,512)];b=270+l*48
            for x in range(0,513,8):pts.append((x,b+30*math.sin(x/(60+l*14)+l*2+h*9)+12*math.sin(x/19+l)))
            pts.append((512,512));ad.polygon(pts,fill=hsv(.62+.04*l,.45,.5-.08*l))
    elif st==1:
        ad.rectangle((0,0,512,512),fill=(238,230,214))
        for k in range(14):
            x,y=R.randint(-50,450),R.randint(-50,450);w=R.randint(60,220);ad.ellipse((x,y,x+w,y+w),fill=hsv(h+R.choice([0,.08,.5,.58]),R.uniform(.4,.8),R.uniform(.4,.95)))
    elif st==2:
        ad.rectangle((0,0,512,512),fill=(240,236,226));x=0
        while x<512:
            w=R.randint(50,150);y=0
            while y<512:
                q=R.randint(50,170);c=R.choice([(240,236,226),(240,236,226),(200,40,36),(30,70,150),(236,190,40)]);ad.rectangle((x,y,x+w,y+q),fill=c,outline=(20,20,20),width=10);y+=q
            x+=w
    elif st==3:
        ad.rectangle((0,0,512,512),fill=hsv(h,.35,.25))
        for k in range(160):
            x,y=R.randint(0,512),R.randint(0,512);l=R.randint(30,130);an=h*6+math.sin(x/90)*1.2+math.cos(y/120);ad.line((x,y,x+l*math.cos(an),y+l*math.sin(an)),fill=hsv(h+R.uniform(-.12,.2),R.uniform(.3,.8),R.uniform(.4,1)),width=R.randint(4,16))
    else:
        ad.rectangle((0,0,512,512),fill=hsv(h,.2,.85));ad.rectangle((0,360,512,512),fill=hsv(h+.1,.3,.5));ad.polygon([(190,400),(322,400),(300,260),(212,260)],fill=hsv(h+.5,.5,.6))
        for k in range(16):
            an=R.uniform(3.4,6.0);l=R.randint(80,180);x,y=256+l*math.cos(an),265+l*math.sin(an);ad.line((256,262,x,y),fill=(60,90,50),width=4);q=R.randint(14,34);ad.ellipse((x-q,y-q,x+q,y+q),fill=hsv(h+R.uniform(.4,.6),.6,.95));ad.ellipse((x-q/3,y-q/3,x+q/3,y+q/3),fill=(250,220,120))
    if st!=2:a=a.filter(ImageFilter.ModeFilter(7))
    im.paste(a,(i%4*512,i//4*512))
im.save(O+'art.png')
# ---- menus 4x2 @ 256x512
im=Image.new('RGB',(1024,1024));d=ImageDraw.Draw(im)
M=[('COFFEE',['Espresso 2.5','Latte 4.0','Mocha 4.5','Cold Brew 4.0','Chai 3.5','Scone 3.0']),('PIZZA',['Margherita 9','Pepperoni 11','Funghi 10','Quattro 12','Calzone 11','Tiramisu 6']),('NOODLES',['Ramen 12','Udon 11','Pad Thai 12','Gyoza 6','Pho 12','Boba 5']),('ON TAP',['Amber Ale 6','Stout 7','Pilsner 6','Cider 6','IPA 7','Root Beer 4'])]
for i,(t,l) in enumerate(M):
    x=i*256;d.rectangle((x,0,x+255,511),fill=(34,38,36));d.rectangle((x+8,8,x+247,503),outline=(120,84,50),width=8);ctext(d,(x+30,30,x+226,100),t,PER,(255,220,150))
    for k,s in enumerate(l):ctext(d,(x+34,120+k*60,x+222,160+k*60),s,PER,(235,235,225))
P=[('CITY JAZZ','Friday 8pm'),('OPEN MIC','Every Tuesday'),('FILM FEST','Nov 12 - 20'),('LOST CAT','Answers to Pickle')]
for i,(t,s) in enumerate(P):
    x,y=i*256,512;h=.1+.23*i;d.rectangle((x,y,x+255,y+511),fill=hsv(h,.6,.75));
    for k in range(7):d.ellipse((x+20+k*16,y+120+k*18,x+236-k*16,y+380-k*18),fill=hsv(h+.5+k*.03,.6,.5+.07*k))
    ctext(d,(x+12,y+20,x+244,y+100),t,ALF,(255,250,235));ctext(d,(x+20,y+410,x+236,y+470),s,POB,(255,250,235))
im.save(O+'menus.png')
# ---- screens 4x4 @256
im=Image.new('RGB',(1024,1024));d=ImageDraw.Draw(im)
for i in range(16):
    x,y=i%4*256,i//4*256;h=R.random()
    for k in range(256):d.line((x,y+k,x+255,y+k),fill=hsv(h+.15*k/256,.7,.15+.5*k/256))
    st=i%4
    if st==0:
        for k in range(30):
            px,py=x+R.randint(0,240),y+R.randint(0,240);d.rectangle((px,py,px+10,py+10),fill=hsv(R.random(),.8,1))
        ctext(d,(x+20,y+90,x+236,y+160),R.choice(GA).upper(),MON if R.random()<.5 else RIG,(255,255,255))
    elif st==1:
        for k in range(12):d.rectangle((x+14,y+20+k*19,x+14+R.randint(40,220),y+28+k*19),fill=hsv(h+.5,.3,.9))
    elif st==2:
        d.polygon([(x,y+255),(x+90,y+90),(x+170,y+200),(x+220,y+130),(x+255,y+255)],fill=hsv(h+.4,.5,.5));d.ellipse((x+170,y+30,x+220,y+80),fill=(255,240,200))
    else:
        for k in range(6):d.rectangle((x+20+k*37,y+230-R.randint(30,180),x+46+k*37,y+230),fill=hsv(h+.1*k,.7,1))
im.save(O+'screens.png')
