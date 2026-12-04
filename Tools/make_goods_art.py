# Second pass over Assets/Art/Gen/goods.png (made by make_atlases.py): keeps each cell's printed name
# and redraws the picture under it so every product looks like itself instead of sharing one motif.
# Needs Pillow only. Run from the project root:  python Tools/make_goods_art.py
from PIL import Image,ImageDraw
import math,random
P='Assets/Art/Gen/goods.png'
R=random.Random(11)
im=Image.open(P).convert('RGB')
K=4  # supersample
CREAM=(246,240,226)

def cell(i):return i%8*256,i//8*256
def px(i,x,y):cx,cy=cell(i);return im.getpixel((cx+x,cy+y))
def shade(c,f):return tuple(max(0,min(255,int(v*f))) for v in c)
def mix(a,b,t):return tuple(int(a[j]+(b[j]-a[j])*t) for j in range(3))

class C:
    """One cell drawn at 4x in 256-unit coordinates."""
    def __init__(s,i,y0,y1,fill):
        s.i,s.y0,s.y1=i,y0,y1;s.im=Image.new('RGB',(256*K,(y1-y0)*K),fill);s.d=ImageDraw.Draw(s.im)
    def P(s,pts):return [(x*K,(y-s.y0)*K) for x,y in pts]
    def B(s,b):x0,y0,x1,y1=b;return (x0*K,(y0-s.y0)*K,x1*K,(y1-s.y0)*K)
    def el(s,b,f,o=None,w=0):s.d.ellipse(s.B(b),fill=f,outline=o,width=w*K)
    def rc(s,b,f,r=0,o=None,w=0):s.d.rounded_rectangle(s.B(b),r*K,fill=f,outline=o,width=w*K)
    def pg(s,pts,f):s.d.polygon(s.P(pts),fill=f)
    def ln(s,pts,f,w):s.d.line(s.P(pts),fill=f,width=int(w*K),joint='curve')
    def arc(s,b,a0,a1,f,w):s.d.arc(s.B(b),a0,a1,fill=f,width=int(w*K))
    def pie(s,b,a0,a1,f):s.d.pieslice(s.B(b),a0,a1,fill=f)
    def done(s):
        x,y=cell(s.i);sm=s.im.resize((256,s.y1-s.y0),Image.LANCZOS);im.paste(sm,(x,y+s.y0))

def star(c,x,y,r,f,n=5,inner=.45,rot=-90):
    pts=[]
    for k in range(n*2):
        a=math.radians(rot+k*180/n);rr=r if k%2==0 else r*inner;pts.append((x+rr*math.cos(a),y+rr*math.sin(a)))
    c.pg(pts,f)
def bowl(c,fill,rim=(250,248,240)):
    c.pie((58,128,198,240),0,180,rim);c.el((58,166,198,194),shade(rim,.92));c.el((64,170,192,190),fill)
def scatter(c,n,box,fn):
    x0,y0,x1,y1=box
    for _ in range(n):fn(R.uniform(x0,x1),R.uniform(y0,y1))

# ---- boxes: cereal, pantry and household (cells 0-15): repaint below the name band
for i in range(16):
    bg=px(i,4,100);acc=px(i,250,250);c=C(i,96,256,bg)
    c.pg([(0,150),(256,96),(256,256),(0,256)],acc);c.pg([(0,226),(256,206),(256,256),(0,256)],shade(acc,.82))
    if i==0:  # Crunchies: flakes
        bowl(c,(236,226,200));scatter(c,14,(74,150,182,178),lambda x,y:c.pg([(x-9,y),(x-2,y-7),(x+9,y-2),(x+4,y+6)],(214,150,60)))
    elif i==1:  # Oat Stars
        bowl(c,(236,226,200));scatter(c,9,(78,148,178,176),lambda x,y:star(c,x,y,9,(240,196,80)))
        star(c,206,122,16,(255,240,140))
    elif i==2:  # Honey Puffs: honey pot and comb
        for hx,hy in [(40,130),(62,118),(62,142),(40,154)]:
            c.pg([(hx+11*math.cos(math.radians(a)),hy+11*math.sin(math.radians(a))) for a in range(0,360,60)],(245,190,60))
        c.el((96,132,196,232),(226,150,40));c.rc((104,118,188,140),(150,90,40),6);c.ln([(150,118),(170,96)],(150,90,40),5);c.el((166,90,178,102),(150,90,40))
        c.ln([(110,170),(120,186),(132,170),(144,186),(156,170),(168,186),(182,170)],(255,215,110),5)
    elif i==3:  # Choco Pops
        bowl(c,(236,226,200));scatter(c,16,(76,148,180,178),lambda x,y:c.el((x-7,y-7,x+7,y+7),(96,58,36)))
    elif i==4:  # Rice Bites
        bowl(c,(245,245,240));scatter(c,24,(76,150,180,178),lambda x,y:c.el((x-5,y-3,x+5,y+3),(238,226,196)))
        for k in range(3):c.el((40+k*14,118-k*8,52+k*14,130-k*8),(255,255,255))
    elif i==5:  # Corn Curls: corn cob
        c.pg([(128,232),(92,200),(80,140),(110,170)],(110,170,70));c.pg([(128,232),(164,200),(176,140),(146,170)],(90,150,60))
        c.el((104,110,152,226),(244,200,60))
        for yy in range(118,222,10):
            for xx in range(110,150,10):c.el((xx,yy,xx+8,yy+8),(250,214,90))
    elif i==6:  # Pasta Bella: penne and bows
        for k,(x,y,a) in enumerate([(84,150,30),(128,138,-20),(168,160,40),(100,196,-35),(150,200,15)]):
            if k%2==0:
                ca,sa=math.cos(math.radians(a)),math.sin(math.radians(a));pts=[(x+dx*ca-dy*sa,y+dx*sa+dy*ca) for dx,dy in [(-26,-8),(22,-12),(26,8),(-22,12)]]
                c.pg(pts,(240,200,110));c.ln([pts[0],pts[3]],(200,150,70),2)
            else:
                c.pg([(x-24,y-14),(x,y),(x-24,y+14)],(240,200,110));c.pg([(x+24,y-14),(x,y),(x+24,y+14)],(240,200,110));c.el((x-5,y-5,x+5,y+5),(210,160,80))
    elif i==7:  # Golden Oats: wheat sheaf
        for a in (-24,-12,0,12,24):
            ca,sa=math.cos(math.radians(a-90)),math.sin(math.radians(a-90));bx,by=128,236
            tip=(bx+120*ca,by+120*sa);c.ln([(bx,by),tip],(200,160,70),4)
            for t in range(6):
                q=(bx+(70+t*9)*ca,by+(70+t*9)*sa);c.el((q[0]-6,q[1]-9,q[0]+6,q[1]+9),(236,190,80))
        c.rc((112,196,144,208),(160,90,50),3)
    elif i==8:  # Sparkle Soap: bubbles and a bar
        c.rc((70,170,186,226),(250,250,255),18);c.rc((80,178,176,218),(220,238,250),14)
        for x,y,r in [(90,140,20),(140,124,14),(176,146,24),(60,122,10),(206,116,12)]:c.el((x-r,y-r,x+r,y+r),None,(255,255,255),3);c.el((x-r*.5,y-r*.6,x-r*.1,y-r*.2),(255,255,255))
        star(c,200,196,13,(255,255,255),4,.3,0)
    elif i==9:  # Fresh Suds: bottle and drop
        c.rc((90,120,162,236),(250,250,252),14);c.rc((112,104,140,124),(80,170,220),4);c.rc((96,160,156,206),(120,200,240),6)
        c.pg([(196,130),(184,156),(208,156)],(120,200,240));c.el((184,148,208,172),(120,200,240))
    elif i==10:  # Soft Roll: toilet roll
        c.rc((70,140,186,232),(250,250,250),4);c.el((70,124,186,156),(255,255,255));c.el((112,132,144,148),(200,190,175))
        c.pg([(186,206),(226,214),(226,238),(186,230)],(250,250,250))
        for k in range(3):c.el((94+k*24,186,102+k*24,194),(220,220,235))
    elif i==11:  # Tea Time: cup, saucer, steam
        c.el((58,208,198,234),(250,250,245));c.pie((76,140,180,226),0,180,(250,250,245));c.el((76,174,180,196),(160,90,50))
        c.arc((168,168,206,206),-90,90,(250,250,245),7)
        for x in (108,128,148):c.ln([(x,160),(x-6,146),(x+4,132),(x-2,118)],(255,255,255),3)
    elif i==12:  # Cocoa Mix: mug with marshmallows
        c.rc((82,140,170,232),(170,80,60),12);c.arc((154,160,200,210),-90,90,(170,80,60),9);c.el((86,134,166,156),(120,70,40))
        for x,y in [(100,138),(122,134),(144,140),(112,146)]:c.rc((x,y,x+16,y+12),(255,240,240),4)
    elif i==13:  # Biscuits: stack
        for k,y in enumerate((214,192,170,148)):
            c.el((72,y-14,184,y+14),(206,150,80));c.el((76,y-16,180,y+8),(230,180,110))
        for x,y in [(110,140),(128,136),(146,140),(128,146)]:c.el((x-3,y-3,x+3,y+3),(190,130,70))
    elif i==14:  # Crackers: squares with docking holes
        for x,y,a in [(78,150,0),(130,140,10),(104,184,-8),(156,186,6)]:
            c.rc((x-26,y-26,x+26,y+26),(232,196,120),5)
            for dx in (-12,0,12):
                for dy in (-12,0,12):c.el((x+dx-2,y+dy-2,x+dx+2,y+dy+2),(190,150,80))
    else:  # Muesli: mixed bowl
        bowl(c,(236,226,200))
        def bit(x,y):
            t=R.random();col=(120,60,60) if t<.3 else (196,150,90) if t<.7 else (240,220,170)
            c.el((x-5,y-4,x+5,y+4),col)
        scatter(c,26,(76,148,180,178),bit)
        c.el((176,118,196,136),(200,40,60));c.el((188,108,206,126),(200,40,60))
    c.done()

# ---- cans (cells 16-31): small picture in the label under the name
def tomato(c):c.el((106,146,150,188),(220,50,40));c.pg([(128,146),(118,138),(128,142),(138,136)],(70,150,60))
def peach(c):c.el((104,144,152,190),(250,160,90));c.arc((104,144,152,190),250,300,(220,110,70),3);c.el((134,138,148,148),(90,150,70))
def corn(c):
    for x in range(100,156,10):
        for y in (150,162,174):c.el((x,y,x+9,y+10),(245,200,60))
def beans(c):scatter(c,10,(100,150,156,182),lambda x,y:c.el((x-6,y-4,x+6,y+4),(210,100,50)))
def fish(c):c.el((98,152,146,180),(110,150,190));c.pg([(146,166),(162,152),(162,180)],(110,150,190));c.el((106,160,112,166),(30,30,40))
def cola(c):
    c.rc((116,140,140,190),(90,40,30),6)
    for x,y in [(126,150),(132,164),(124,174)]:c.el((x-3,y-3,x+3,y+3),(230,200,180))
def lemon(c):c.el((102,150,154,182),(250,220,60));c.el((98,162,106,170),(250,220,60));c.el((150,162,158,170),(250,220,60))
def orange(c):
    c.el((106,144,150,188),(250,150,40));c.el((112,150,144,182),(255,190,90))
    for a in range(0,360,60):c.ln([(128,166),(128+16*math.cos(math.radians(a)),166+16*math.sin(math.radians(a)))],(250,150,40),2)
def coconut(c):c.pie((104,146,152,190),0,360,(120,80,50));c.el((110,152,146,184),(250,248,240));c.el((118,160,138,176),(230,230,225))
def chickpeas(c):scatter(c,9,(104,152,152,182),lambda x,y:c.el((x-6,y-6,x+6,y+6),(226,190,120)))
def cherries(c):
    c.ln([(114,176),(130,146),(144,176)],(90,120,50),3);c.el((104,170,124,190),(190,20,50));c.el((134,170,154,190),(190,20,50))
def icedtea(c):
    c.rc((112,142,144,190),(200,120,50),5)
    for x,y in [(118,148),(130,156),(120,166)]:c.rc((x,y,x+10,y+10),(235,245,250),2)
def ginger(c):
    for x,y in [(110,166),(126,158),(140,170),(124,176)]:c.el((x-10,y-8,x+10,y+8),(214,170,100))
def olives(c):
    for x,y in [(112,160),(134,170),(146,154)]:c.el((x-9,y-7,x+9,y+7),(110,140,50));c.el((x-3,y-3,x+3,y+3),(200,50,40))
def pickles(c):
    for y in (156,174):c.rc((96,y-8,160,y+8),(110,150,60),8)
    for x in (110,124,138,150):c.el((x-2,153,x+2,157),(150,190,90))
def salsa(c):c.pie((98,150,158,196),0,180,(220,60,40));c.pg([(150,150),(168,140),(160,160)],(80,160,60));c.ln([(150,150),(170,142)],(200,40,30),5)
CANS=[tomato,peach,corn,beans,fish,cola,lemon,orange,coconut,chickpeas,cherries,icedtea,ginger,olives,pickles,salsa]
for i in range(16,32):
    c=C(i,141,190,CREAM);CANS[i-16](c);c.done()

# ---- records (cells 32-39): a different cover design each, name kept along the bottom
def cover_sun(c,a,b):
    c.rc((0,0,256,194),mix(a,(255,210,150),.3))
    for k in range(6):c.rc((0,40+k*16,256,48+k*16),mix(a,(255,240,200),.1*k))
    c.el((78,40,178,140),(255,200,90));c.pg([(0,194),(70,110),(130,170),(190,90),(256,160),(256,194)],shade(b,.6))
def cover_stripes(c,a,b):
    for k in range(-10,20):c.pg([(k*24,0),(k*24+12,0),(k*24+12-194,194),(k*24-194,194)],a if k%2 else b)
    c.el((88,57,168,137),(250,245,235))
def cover_dots(c,a,b):
    c.rc((0,0,256,194),b)
    for y in range(8,194,16):
        for x in range(8,256,16):
            r=6*(1-math.hypot(x-128,y-97)/170)
            if r>0:c.el((x-r,y-r,x+r,y+r),a)
def cover_waves(c,a,b):
    c.rc((0,0,256,194),shade(a,.5))
    for k in range(12):
        y=20+k*15;c.ln([(x,y+8*math.sin(x/20+k*.6)) for x in range(0,260,8)],mix(a,b,k/11),5)
def cover_tri(c,a,b):
    for y in range(0,194,32):
        for x in range(0,256,32):
            t=R.random();c.pg([(x,y),(x+32,y),(x,y+32)],mix(a,b,t));c.pg([(x+32,y),(x+32,y+32),(x,y+32)],mix(b,a,R.random()))
def cover_night(c,a,b):
    c.rc((0,0,256,194),(20,24,52))
    for _ in range(40):x,y=R.uniform(0,256),R.uniform(0,150);r=R.uniform(1,2.5);c.el((x-r,y-r,x+r,y+r),(255,255,230))
    c.el((150,30,210,90),(250,240,200));c.el((168,26,222,82),(20,24,52));c.pg([(0,194),(0,150),(256,170),(256,194)],shade(a,.5))
def cover_bauhaus(c,a,b):
    c.rc((0,0,256,194),(236,228,210));c.rc((20,20,120,120),a);c.el((110,60,230,180),b);c.pg([(30,180),(90,120),(150,180)],(30,30,30));c.ln([(0,150),(256,150)],(30,30,30),4)
def cover_city(c,a,b):
    for k in range(10):c.rc((0,k*20,256,k*20+20),mix(b,a,k/9))
    x=0
    while x<256:
        w=R.randint(18,36);h=R.randint(40,120);c.rc((x,194-h,x+w,194),(28,26,40))
        for wy in range(194-h+8,190,12):
            for wx in range(x+4,x+w-4,8):
                if R.random()<.4:c.rc((wx,wy,wx+4,wy+6),(255,220,120))
        x+=w+2
COVERS=[cover_sun,cover_stripes,cover_dots,cover_waves,cover_tri,cover_night,cover_bauhaus,cover_city]
for i in range(32,40):
    a=px(i,4,4);b=px(i,128,128);c=C(i,0,194,a);COVERS[i-32](c,a,b);c.done()

# ---- toys (cells 48-55): a window in the box showing the toy
def robot(c):
    c.rc((98,120,158,166),(190,200,210),6);c.el((108,132,120,144),(60,200,240));c.el((136,132,148,144),(60,200,240));c.ln([(128,120),(128,106)],(150,160,170),3);c.el((122,100,134,112),(240,80,60))
    c.rc((94,170,162,222),(160,170,185),6);c.rc((112,182,144,206),(240,200,60),4);c.rc((76,176,92,210),(150,160,170),4);c.rc((164,176,180,210),(150,160,170),4)
def blocks(c):
    for (x,y,col,ch) in [(78,180,(230,70,60),'A'),(130,180,(60,140,230),'B'),(104,128,(250,200,50),'C')]:
        c.rc((x,y,x+48,y+48),col,5);c.rc((x+10,y+10,x+38,y+38),shade(col,1.2),3)
def train(c):
    c.rc((70,160,150,206),(220,50,50),6);c.rc((140,130,186,206),(220,50,50),6);c.rc((148,140,178,166),(200,230,250),3);c.rc((86,136,104,160),(40,40,40),3)
    for x in (88,122,166):c.el((x-14,198,x+14,226),(40,40,40));c.el((x-5,207,x+5,217),(200,200,200))
def puzzle(c):
    c.rc((80,136,168,224),(80,160,230),6);c.el((108,118,140,150),(80,160,230));c.el((156,164,188,196),(80,160,230));c.el((108,206,140,238),(236,230,220))
def dinoegg(c):
    c.el((84,116,172,226),(236,232,210))
    for x,y in [(110,150),(146,140),(132,190),(104,196),(156,186)]:c.el((x-8,y-8,x+8,y+8),(120,180,90))
    c.ln([(86,168),(102,160),(114,172),(128,158),(142,172),(156,160),(170,168)],(90,80,70),3)
def rocket(c):
    c.el((108,104,148,214),(240,240,245));c.pg([(128,96),(110,130),(146,130)],(230,60,50));c.el((118,140,138,160),(80,170,230))
    c.pg([(108,180),(88,214),(110,206)],(230,60,50));c.pg([(148,180),(168,214),(146,206)],(230,60,50));c.pg([(116,212),(128,236),(140,212)],(255,170,40))
def palette(c):
    c.el((74,124,186,224),(230,200,150));c.el((150,190,172,212),px(54,4,250))
    for x,y,col in [(100,150,(230,60,50)),(128,140,(250,200,50)),(156,150,(60,140,230)),(96,184,(80,190,90)),(124,198,(170,80,200))]:c.el((x-10,y-10,x+10,y+10),col)
    c.ln([(170,120),(206,90)],(120,80,50),6);c.ln([(168,122),(160,130)],(40,40,40),7)
def magic(c):
    c.rc((90,186,170,214),(30,30,36),3);c.rc((100,130,160,192),(30,30,36),4);c.rc((100,174,160,184),(200,40,60))
    c.ln([(160,128),(206,104)],(30,30,36),6);c.ln([(200,107),(208,103)],(255,255,255),6);star(c,190,140,10,(255,230,90));star(c,74,140,7,(255,230,90))
TOYS=[robot,blocks,train,puzzle,dinoegg,rocket,palette,magic]
for i in range(48,56):
    bg=px(i,4,250);c=C(i,84,252,bg);c.rc((54,92,202,244),shade(bg,1.25),12);c.rc((60,98,196,238),(232,240,246),9);TOYS[i-48](c);c.done()

# ---- hardware (cells 56-63): line drawing of the item on the dark card
def screw(c,f):
    c.el((106,110,150,132),f)
    c.ln([(128,112),(128,130)],(45,48,52),3)
    c.pg([(116,128),(140,128),(128,232)],f)
    for k in range(5):c.ln([(117+k*2,140+k*16),(139-k*2,150+k*16)],(45,48,52),2)
def nail(c,f):
    for dx in (-30,0,30):c.rc((116+dx,110,140+dx,118),f,2);c.pg([(124+dx,118),(132+dx,118),(128+dx,234)],f)
def paint(c,f):
    c.rc((80,130,176,226),(210,212,216),6);c.el((80,120,176,142),(170,172,176));c.rc((80,160,176,200),f);c.arc((84,96,172,180),200,340,(170,172,176),4);c.pg([(170,140),(186,140),(182,170)],f)
def glue(c,f):c.rc((90,140,170,190),(230,230,235),10);c.pg([(170,150),(196,158),(196,172),(170,180)],(230,230,235));c.rc((196,160,214,170),f,2);c.rc((100,152,150,178),f,4)
def bit(c,f):
    c.rc((122,200,134,236),(170,172,176),2)
    for k in range(9):y=110+k*10;c.pg([(118,y),(138,y+5),(138,y+10),(118,y+5)],f)
def tape(c,f):c.el((80,120,176,216),f);c.el((106,146,150,190),(45,48,52));c.pg([(176,168),(214,180),(206,196),(170,184)],shade(f,.85))
def bulb(c,f):
    c.el((92,104,164,176),(255,240,170));c.rc((112,170,144,206),(190,192,196),3)
    for y in (178,188,198):c.ln([(112,y),(144,y)],(150,152,156),2)
    c.ln([(118,150),(124,130),(132,150),(138,130)],f,3)
def hinge(c,f):
    c.rc((78,120,124,226),(200,202,206),4);c.rc((132,120,178,226),(200,202,206),4);c.rc((120,116,136,230),f,4)
    for x in (101,155):
        for y in (140,172,204):c.el((x-6,y-6,x+6,y+6),(45,48,52))
HW=[screw,nail,paint,glue,bit,tape,bulb,hinge]
for i in range(56,64):
    acc=px(i,4,4);c=C(i,90,256,(45,48,52));HW[i-56](c,acc);c.done()

im.save(P)
print('goods.png updated')
