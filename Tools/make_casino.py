# Signs for the timber works and the casino, and the cards, cloths, reels and wheels. Needs Pillow.
from PIL import Image,ImageDraw,ImageFont
import colorsys,math,random
R=random.Random(41)
# opaque in the world, cut out on screen
def cut(im,m,size,name):
    im=im.resize(size,Image.LANCZOS).convert('RGBA');im.putalpha(m.resize(size,Image.LANCZOS));im.save(OUT+name+'.png')
A='Assets/Art/';POP=A+'Poppins-Medium.ttf';PAC=A+'Pacifico-Regular.ttf';OUT=A+'Gen/'
def rgb(h,s,v):return tuple(int(c*255) for c in colorsys.hsv_to_rgb(h%1,s,v))
def fit(d,t,w,h,fn,top=200):
    s=top
    while s>6:
        f=ImageFont.truetype(fn,s);b=d.textbbox((0,0),t,font=f)
        if b[2]-b[0]<=w and b[3]-b[1]<=h: return f,b
        s-=2
    return f,b
def text(d,t,cx,cy,w,h,fn,fill,top=200):
    f,b=fit(d,t,w,h,fn,top);d.text((cx-(b[0]+b[2])/2,cy-(b[1]+b[3])/2),t,font=f,fill=fill)
# ---- signs
N='Blackpine Camp|Larch Ridge Camp|Blackpine Sawmill|Alder Paper Mill|Hollowell Furniture|The Golden Gull|CASINO|JACKPOT|BLACKJACK|ROULETTE|VIDEO POKER|CASHIER|The Gilded Perch|SLOTS|Wheel of Tides|OPEN ALL NIGHT|VALET|Over 18s only|Blackjack pays 3 to 2|Play for fun, not for rent|Lucky Lobster|Pearl Diver|Captain\'s Loot|Tide Rush|Moonlight Bay|Seven Seas|Golden Anchor|Gull & Plenty|Tonight: The Low Tides|WINNER|Change|Members'.split('|')
im=Image.new('RGB',(2048,2048));d=ImageDraw.Draw(im)
for i in range(64):
    t=N[i] if i<len(N) else '';x,y=i%4*512,i//4*128
    if i<5: bg,fg=((34,54,38),(240,228,196)) if i!=3 and i!=4 else ((238,230,212),(46,60,76))
    elif i in(6,7,15,29): bg,fg=(54,8,18),(255,214,110)
    elif i in(5,12): bg,fg=(20,14,34),(255,205,96)
    else: h=R.random();bg,fg=rgb(h,.7,.2),rgb(h+R.choice([.1,.45,.0]),.45,1)
    d.rectangle((x,y,x+511,y+127),fill=bg);d.rectangle((x+7,y+7,x+504,y+120),outline=fg,width=3)
    if i in(6,7,9,13,15,29):
        for k in range(26):
            for yy in(16,111): d.ellipse((x+14+k*19,y+yy-4,x+22+k*19,y+yy+4),fill=(255,244,200))
    if t: text(d,t,x+256,y+64,440,72 if i not in(5,12) else 92,PAC if i in(5,12,14,20,21,22,23,24,25,26,27,28) else POP,fg)
im.save(OUT+'signs4.png')
# ---- suits
def suit(d,s,cx,cy,r,c):
    def el(x,y,q):d.ellipse((cx+(x-q)*r,cy+(y-q)*r,cx+(x+q)*r,cy+(y+q)*r),fill=c)
    def po(*p):d.polygon([(cx+a*r,cy+b*r) for a,b in p],fill=c)
    if s==1: el(-.42,-.32,.47);el(.42,-.32,.47);po((-.84,-.12),(.84,-.12),(0,.95))
    elif s==2: po((0,-1),(.72,0),(0,1),(-.72,0))
    elif s==0: el(-.42,.2,.45);el(.42,.2,.45);po((-.82,.03),(0,-.98),(.82,.03));po((0,.1),(.32,.95),(-.32,.95))
    else: el(0,-.45,.44);el(-.46,.2,.44);el(.46,.2,.44);po((0,-.1),(.3,.95),(-.3,.95))
RK=['A','2','3','4','5','6','7','8','9','10','J','Q','K'];K=2
W,H=2048*K,1024*K;im=Image.new('RGB',(W,H),(24,20,26));d=ImageDraw.Draw(im);cw,ch=W/13,H/5
PIP={1:[(0,0)],2:[(0,-2),(0,2)],3:[(0,-2),(0,0),(0,2)]}
def pips(n):
    L=[]
    if n in(1,3,5,9): L.append((0,0))
    if n in(2,3): L+=[(0,-2),(0,2)]
    if n>=4: L+=[(-1,-2),(1,-2),(-1,2),(1,2)]
    if n in(6,7,8): L+=[(-1,0),(1,0)]
    if n==7: L.append((0,-1))
    if n==8: L+=[(0,-1),(0,1)]
    if n in(9,10): L+=[(-1,-.67),(1,-.67),(-1,.67),(1,.67)]
    if n==10: L+=[(0,-1.33),(0,1.33)]
    return L
for s in range(4):
    for r in range(13):
        x0,y0=r*cw,s*ch;c=(196,28,40) if s in(1,2) else (22,24,30)
        d.rounded_rectangle((x0+3,y0+3,x0+cw-4,y0+ch-4),radius=22,fill=(252,250,244),outline=(170,166,158),width=3)
        for k in(0,1):
            px=x0+36 if k==0 else x0+cw-36;py=y0+38 if k==0 else y0+ch-38
            tile=Image.new('RGB',(60,104),(252,250,244));td=ImageDraw.Draw(tile);text(td,RK[r],30,32,56,50,POP,c,60);suit(td,s,30,80,19,c)
            if k: tile=tile.rotate(180)
            im.paste(tile,(int(px-30),int(py-30) if k==0 else int(py-74)))
        cx,cy=x0+cw/2,y0+ch/2
        if r>=10:
            d.rectangle((x0+72,y0+46,x0+cw-72,y0+ch-46),fill=((250,226,150),(206,220,244),(244,208,206))[r-10],outline=c,width=4);text(d,RK[r],cx,cy-38,110,130,PAC,c,150);suit(d,s,cx,cy+92,46,c)
        elif r==0: suit(d,s,cx,cy,82,c)
        else:
            for a,b in pips(r+1): suit(d,s,cx+a*54,cy+b*62,27,c)
for r in range(13):
    x0,y0=r*cw,4*ch;c=((120,24,36),(24,44,110),(20,84,60))[r%3]
    d.rounded_rectangle((x0+3,y0+3,x0+cw-4,y0+ch-4),radius=22,fill=(252,250,244),outline=(170,166,158),width=3);d.rounded_rectangle((x0+18,y0+18,x0+cw-19,y0+ch-19),radius=14,fill=c)
    g=tuple(min(255,v+46) for v in c)
    for a in range(9):
        for b in range(12):
            X,Y=x0+42+a*29,y0+40+b*30;d.polygon([(X,Y-11),(X+11,Y),(X,Y+11),(X-11,Y)],outline=g,width=3)
    text(d,'G',x0+cw/2,y0+ch/2,110,120,PAC,(255,220,140),130)
m=Image.new('L',(W,H),0);md=ImageDraw.Draw(m)
for s in range(5):
    for r in range(13): md.rounded_rectangle((r*cw+3,s*ch+3,(r+1)*cw-4,(s+1)*ch-4),radius=22,fill=255)
cut(im,m,(2048,1024),'cards')
# ---- slots: 4x4 cells. rows 0,1 the eight symbols, row 2 machine screens, row 3 chips
S=512;im=Image.new('RGB',(S*4,S*4),(20,16,30));d=ImageDraw.Draw(im)
def cell(i):return (i%4*S,i//4*S)
def sym(d,i,x,y,S):
    u=S/100
    def e(a,b,c,f,q,**k):d.ellipse((x+a*u,y+b*u,x+c*u,y+f*u),fill=q,**k)
    def p(L,q):d.polygon([(x+a*u,y+b*u) for a,b in L],fill=q)
    if i==0:
        d.line([(x+34*u,y+62*u),(x+50*u,y+24*u),(x+66*u,y+60*u)],fill=(60,120,50),width=int(4*u));p([(50,24),(66,14),(84,22),(68,32)],(80,150,60));e(16,52,50,86,(206,26,44));e(50,50,84,84,(206,26,44));e(23,58,33,68,(255,150,150));e(57,56,67,66,(255,150,150))
    elif i==1: e(14,26,86,78,(250,214,50));p([(80,46),(96,52),(80,60)],(250,214,50));p([(20,46),(5,52),(20,60)],(250,214,50));e(26,34,48,46,(255,240,150))
    elif i==2:
        p([(50,14),(74,66),(26,66)],(246,190,50));e(30,18,70,58,(246,190,50));d.rectangle((x+18*u,y+62*u,x+82*u,y+72*u),fill=(226,160,30));e(42,70,58,86,(150,90,20))
    elif i==3:
        d.rounded_rectangle((x+8*u,y+30*u,x+92*u,y+70*u),radius=int(8*u),fill=(30,30,36));text(d,'BAR',x+50*u,y+50*u,72*u,28*u,POP,(255,224,140))
    elif i==4: text(d,'7',x+53*u,y+53*u,70*u,74*u,PAC,(90,10,20),500);text(d,'7',x+50*u,y+50*u,70*u,74*u,PAC,(222,30,40),500)
    elif i==5: e(22,20,80,78,(236,232,244));e(32,28,54,48,(255,255,255));d.arc((x+10*u,y+50*u,x+90*u,y+92*u),0,180,fill=(120,170,200),width=int(6*u))
    elif i==6:
        w=int(6*u);c=(30,70,120);d.line([(x+50*u,y+22*u),(x+50*u,y+84*u)],fill=c,width=w);d.line([(x+32*u,y+38*u),(x+68*u,y+38*u)],fill=c,width=w);e(41,8,59,26,None,outline=c,width=w);d.arc((x+18*u,y+36*u,x+82*u,y+90*u),10,170,fill=c,width=w);p([(12,58),(26,54),(24,72)],c);p([(88,58),(74,54),(76,72)],c)
    else:
        c=(255,196,60);e(22,48,72,78,c);e(58,30,82,54,c);p([(80,40),(98,44),(80,48)],(240,120,30));p([(40,54),(6,30),(26,66)],(226,160,30));p([(52,54),(40,16),(62,56)],(226,160,30));e(70,37,75,42,(20,20,20));d.line([(x+44*u,y+78*u),(x+44*u,y+92*u)],fill=(240,120,30),width=int(3*u));d.line([(x+54*u,y+78*u),(x+54*u,y+92*u)],fill=(240,120,30),width=int(3*u))
for i in range(8):
    x,y=cell(i);d.rectangle((x,y,x+S,y+S),fill=(250,244,226));sym(d,i,x,y,S)
for q in range(4):
    x,y=0,0;h=q*.25+.02;tile=Image.new('RGB',(S,S));D=d;d=ImageDraw.Draw(tile);d.rectangle((x,y,x+S,y+S),fill=rgb(h,.8,.22))
    for k in range(40):
        a=k*math.pi/20;d.polygon([(x+256,y+250),(x+256+500*math.cos(a),y+250+500*math.sin(a)),(x+256+500*math.cos(a+.08),y+250+500*math.sin(a+.08))],fill=rgb(h,.75,.34))
    text(d,N[20+q],x+256,y+70,460,90,PAC,(255,224,130))
    d.rounded_rectangle((x+24,y+140,x+488,y+360),radius=18,fill=(240,190,70));order=[(7,4,6),(5,5,0),(4,4,4),(6,2,7)][q]
    for r in range(3):
        xx=x+36+r*150;d.rectangle((xx,y+152,xx+140,y+348),fill=(250,244,226));sym(d,order[r],xx,y+180,140)
    for a in range(5): d.ellipse((x+40+a*92,y+400,x+104+a*92,y+464),fill=rgb(h+.15*a,.6,.95))
    d=D;im.paste(tile,cell(8+q))
d.rectangle((0,S*3,S*4,S*4),fill=(20,16,30))
for q,(v,c) in enumerate([('5',(190,40,44)),('25',(40,120,70)),('100',(30,32,40)),('',(60,60,200))]):
    x,y=cell(12+q);d.ellipse((x+20,y+20,x+492,y+492),fill=c,outline=(250,246,236),width=12)
    for k in range(8):
        a=k*math.pi/4;d.polygon([(x+256+math.cos(a+t)*r,y+256+math.sin(a+t)*r) for t,r in((-.14,232),(.14,232),(.14,180),(-.14,180))],fill=(250,246,236))
    d.ellipse((x+110,y+110,x+402,y+402),fill=(250,246,236));text(d,v,x+256,y+256,210,150,POP,c)
m=Image.new('L',(S*4,S*4),255);md=ImageDraw.Draw(m);md.rectangle((0,S*3,S*4,S*4),fill=0)
for q in range(4): md.ellipse((q*S+20,S*3+20,q*S+492,S*3+492),fill=255)
cut(im,m,(1024,1024),'slots')
# ---- cloths: left half blackjack, right half roulette
im=Image.new('RGB',(2048,1024),(18,92,62));d=ImageDraw.Draw(im);px=im.load();gold=(236,200,110);cream=(240,236,220)
for k in range(90000):
    x,y=R.randrange(2048),R.randrange(1024);c=px[x,y];v=R.randrange(-7,8);px[x,y]=tuple(max(0,min(255,a+v)) for a in c)
for rr,ww in((610,5),(560,3)): d.arc((512-rr,40-rr,512+rr,40+rr),25,155,fill=gold,width=ww)
def arc(t,rad,size,fill):
    f=ImageFont.truetype(POP,size);tot=sum(d.textlength(c,font=f)+2 for c in t)/rad;a=math.pi/2+tot/2
    for c in t:
        w=d.textlength(c,font=f)+2;a-=w/rad/2;g=Image.new('RGBA',(size*2,size*2),(0,0,0,0));ImageDraw.Draw(g).text((size,size),c,font=f,fill=fill,anchor='mm');g=g.rotate(math.degrees(a)-90,resample=Image.BICUBIC);im.paste(g,(int(512+math.cos(a)*rad-size),int(40+math.sin(a)*rad-size)),g);a-=w/rad/2
arc('BLACKJACK PAYS 3 TO 2',500,54,gold+(255,));arc('Dealer stands on 17',430,32,cream+(255,))
for k in range(5):
    a=math.radians(38+k*26);x,y=512+math.cos(a)*720,40+math.sin(a)*720;d.ellipse((x-58,y-58,x+58,y+58),outline=cream,width=4)
RED={1,3,5,7,9,12,14,16,18,19,21,23,25,27,30,32,34,36}
d.rectangle((1012,0,2048,1024),fill=(18,92,62))
X0,Y0,CW,CH=1100,220,62,150
d.rectangle((X0-62,Y0,X0,Y0+CH*3),fill=(20,120,60),outline=cream,width=4);text(d,'0',X0-31,Y0+CH*1.5,50,60,POP,cream)
for n in range(1,37):
    c=(n-1)//3;r=2-(n-1)%3;x,y=X0+c*CW,Y0+r*CH;d.rectangle((x,y,x+CW,y+CH),fill=(176,28,38) if n in RED else (22,24,28),outline=cream,width=4);text(d,str(n),x+CW/2,y+CH/2,46,60,POP,cream)
for k,t in enumerate(['1st 12','2nd 12','3rd 12']): d.rectangle((X0+k*CW*4,Y0+CH*3,X0+(k+1)*CW*4,Y0+CH*3+90),outline=cream,width=4);text(d,t,X0+(k+.5)*CW*4,Y0+CH*3+45,180,50,POP,cream)
for k,t in enumerate(['1-18','EVEN','RED','BLACK','ODD','19-36']):
    x=X0+k*CW*2;d.rectangle((x,Y0+CH*3+90,x+CW*2,Y0+CH*3+180),fill={2:(176,28,38),3:(22,24,28)}.get(k),outline=cream,width=4);text(d,t,x+CW,Y0+CH*3+135,104,44,POP,cream)
d.rectangle((1012,0,1030,1024),fill=(18,92,62));im.save(OUT+'felt.png')
# ---- wheels: left roulette, right the money wheel
S=2048;im=Image.new('RGB',(S*2,S),(40,24,16));d=ImageDraw.Draw(im)
def wheel(cx,labels,cols,r0,r1,txt,hub):
    n=len(labels);c=S//2
    d.ellipse((cx-1010,c-1010,cx+1010,c+1010),fill=(70,40,22),outline=gold,width=16)
    for i,t in enumerate(labels):
        a0=360*i/n-90-180/n;d.pieslice((cx-r1,c-r1,cx+r1,c+r1),a0,a0+360/n,fill=cols[i],outline=gold,width=5)
        a=math.radians(a0+180/n);z=txt;g=Image.new('RGBA',(z*4,z*4),(0,0,0,0));ImageDraw.Draw(g).text((z*2,z*2),t,font=ImageFont.truetype(POP,z),fill=cream,anchor='mm');g=g.rotate(-math.degrees(a)-90,resample=Image.BICUBIC);rr=r1-z*.95;im.paste(g,(int(cx+math.cos(a)*rr-z*2),int(c+math.sin(a)*rr-z*2)),g)
    d.ellipse((cx-r0,c-r0,cx+r0,c+r0),fill=hub,outline=gold,width=14);d.ellipse((cx-r0*.35,c-r0*.35,cx+r0*.35,c+r0*.35),fill=gold)
    for k in range(8):
        a=k*math.pi/4;d.line([(cx,c),(cx+math.cos(a)*r0*.8,c+math.sin(a)*r0*.8)],fill=gold,width=14)
RO=[0,32,15,19,4,21,2,25,17,34,6,27,13,36,11,30,8,23,10,5,24,16,33,1,20,14,31,9,22,18,29,7,28,12,35,3,26]
wheel(S//2,[str(v) for v in RO],[(20,120,60) if v==0 else (176,28,38) if v in RED else (22,24,28) for v in RO],560,900,74,(92,52,28))
MW=[1,2,1,5,1,2,1,10,1,2,1,5,2,1,20,1,2,1,5,1,2,10,1,22];MC={1:(230,178,60),2:(40,110,170),5:(40,130,80),10:(130,60,150),20:(206,90,40),22:(190,30,50)}
wheel(S+S//2,['x'+str(v) for v in MW],[MC[v] for v in MW],300,960,104,(60,20,30))
m=Image.new('L',(S*2,S),0);md=ImageDraw.Draw(m)
for c in (S//2,S+S//2): md.ellipse((c-1010,S//2-1010,c+1010,S//2+1010),fill=255)
cut(im,m,(2048,1024),'wheels')
