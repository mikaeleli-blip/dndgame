"""Traces drawing.png (Eli's map) into world-aligned layers: land.png, region.png, forest.png (4096x2048, 2 km per pixel).
Run it in this folder. Mountains, rivers, hills and landmarks were read by eye: features.json. Needs opencv and scikit-image."""
import cv2,numpy as np,json
im=cv2.imread('drawing.png');b=cv2.GaussianBlur(im,(0,0),1.0)
lab=cv2.cvtColor(b.astype(np.float32)/255,cv2.COLOR_BGR2Lab);L,a,bb=cv2.split(lab)
hsv=cv2.cvtColor(b,cv2.COLOR_BGR2HSV)
C=np.hypot(a,bb)
# redness relative to local surroundings marks the ink line of the coast
bg=cv2.GaussianBlur(a,(0,0),14)
line=((a-bg>5)&(L<48))|((hsv[...,1]>200)&(hsv[...,0]<17)&(L<40))
line=line.astype(np.uint8)
line=cv2.morphologyEx(line,cv2.MORPH_CLOSE,cv2.getStructuringElement(cv2.MORPH_ELLIPSE,(5,5)))
line=line>0
H,W=line.shape
dist=cv2.distanceTransform((~line).astype(np.uint8),cv2.DIST_L2,5)
mk=np.zeros((H,W),np.int32)
SEA=[(480,250),(450,650),(830,760),(1540,350),(60,300),(700,1040),(1850,700),(300,380),(1040,720),(580,520),(800,30),(750,215),(1433,240),(1130,762),(1725,640),(870,430),(960,450),(786,552),(480,805),(738,840),(612,713),(627,728),(332,871),(513,906),(1118,853),(545,440),(775,835),(1500,1000),(1900,900),(190,895),(1400,870)]
LAND=[(1650,380),(1640,360),(1760,390),(1650,400),(1790,410),(945,650),(930,690),(948,672),(940,680),(1112,752),(1120,775),(310,130),(370,140),(375,170),(330,190),(345,105),(315,180),(338,163),(1735,672),(335,370),(775,828),(1660,340),(1750,380),(1690,345),(238,360),(478,797),(1100,230),(1300,650),(350,700),(600,880),(280,480),(560,150),(600,270),(340,290),(360,120),(310,190),(338,158),(345,85),(270,232),(1650,150),(1700,420),(1750,560),(640,640),(520,460),(925,710),(900,457),(340,362),(1200,780),(1370,920),(1000,900),(300,935),(162,915),(1500,800),(1800,960),(1770,930),(1812,895),(1700,1025),(1880,1040),(1690,975),(1850,915),(154,353),(1815,355),(1770,693),(1690,620),(505,300),(1720,300),(495,365),(320,64),(303,91),(1752,732),(1672,945),(770,830),(1100,755),(730,660),(490,500)]
for x,y in SEA: cv2.circle(mk,(x,y),2,1,-1)
for x,y in LAND: mk[y,x]=2
# thick dark red blobs are land outright
hsv=cv2.cvtColor(cv2.GaussianBlur(im,(0,0),2),cv2.COLOR_BGR2HSV)
core=cv2.erode(line.astype(np.uint8),np.ones((7,7)))>0
mk[core&(mk==0)]=0
# flood on: high ridge at the line
from skimage.segmentation import watershed
g=np.where(line,1000,200-np.minimum(dist*8,200)).astype(np.int32)
ws=watershed(g,mk.astype(np.int32))
wl=ws==2
land=ws==2
# blobs of ink: line pixels with thickness belong to land
op=cv2.morphologyEx(line.astype(np.uint8),cv2.MORPH_OPEN,cv2.getStructuringElement(cv2.MORPH_ELLIPSE,(7,7)))>0
n,lb,st,_=cv2.connectedComponentsWithStats((line).astype(np.uint8))
op=cv2.morphologyEx(line.astype(np.uint8),cv2.MORPH_OPEN,cv2.getStructuringElement(cv2.MORPH_ELLIPSE,(5,5)))>0
land|=op
for i in range(1,n):   # islands that are all ink
    m=lb==i
    if st[i,4]>25 and (land[m].mean()<0.5) :
        x,y,w,h=st[i,:4]
        if st[i,4]/(w*h)>0.35 : land[m]=True
# crater isle: a ring of water round a small middle, open to the west by a channel
cv2.circle(LM:=np.zeros((H,W),np.uint8),(338,158),14,1,6);cv2.line(LM,(292,150),(324,155),1,4);land[LM>0]=False
land=cv2.medianBlur(land.astype(np.uint8)*255,3)>0
land=cv2.dilate(land.astype(np.uint8),np.ones((1,1)))>0
l8=land.astype(np.uint8)
def shape(v,*pts): cv2.fillPoly(l8,[np.array(pts,np.int32)],v)
def dot(v,x,y,r): cv2.circle(l8,(x,y),r,v,-1)
# --- places where the paint fooled the tracing, by hand from the drawing (1 = land, 0 = water)
# lake at the mouth of the great steppe river, with land north of it
shape(1,(1088,742),(1120,739),(1121,727),(1165,727),(1170,785),(1107,785),(1098,770),(1092,752))
shape(0,(1114,756),(1120,750),(1130,750),(1140,753),(1148,750),(1155,753),(1153,757),(1158,765),(1160,774),(1163,780),(1150,780),(1140,775),(1130,770),(1126,766),(1127,758),(1121,755))
# strait between the pale isle and the ash land, with a small isle in it
shape(0,(312,372),(318,361),(323,354),(332,355),(342,352),(347,345),(360,350),(375,350),(366,372),(357,368),(352,375),(347,380),(337,386),(328,382),(326,379),(322,383),(312,384))
shape(1,(324,361),(330,358),(337,361),(345,358),(349,363),(347,371),(340,374),(335,372),(337,369),(332,372),(326,373),(325,366))
# lagoon on the desert shore
shape(0,(745,822),(760,815),(790,828),(790,842),(783,843),(776,841),(775,848),(772,850),(765,849),(756,844),(753,840),(755,833),(750,829))
shape(1,(759,820),(766,821),(776,824),(784,831),(783,835),(778,835),(774,831),(774,837),(770,838),(764,830));shape(1,(776,842),(785,843),(781,847),(778,849));dot(1,763,838,2)
# neck and north shore of the forest isle
l8[640:688,905:976]=0
shape(1,(938,638),(939,650),(940,655),(936,662),(928,665),(917,666),(920,672),(918,680),(912,688),(946,688),(948,683),(956,672),(965,665),(961,655),(960,642),(966,636))
shape(1,(955,755),(966,757),(969,766),(962,770),(955,766))
# straight shore beside the river mouth
shape(1,(1515,507),(1524,507),(1540,504),(1550,497),(1560,522),(1530,524),(1520,512))
# crater isle: a wide ring round a small cone; the isle beside it hangs on by a neck
dot(1,338,159,19);dot(0,338,159,15);dot(1,338,160,6);cv2.line(l8,(295,150),(326,155),0,4);cv2.line(l8,(304,204),(301,217),1,3)
# islets
for x,y,r in [(341,48,2),(583,630,2),(591,629,2),(550,721,2),(488,803,2),(1765,726,3),(1713,993,3),(1738,989,2),(464,364,2)]: dot(1,x,y,r)
# no ponds in the dark land
q=l8[860:,1640:];n,lb,st,_=cv2.connectedComponentsWithStats(1-q)
for i in range(1,n):
  if st[i,4]<400: q[lb==i]=1
land=l8>0
F=json.load(open('features.json'))
S=4096/1080;OX=(8192-1920*S)/2;OW,OH=4096,2048
A=np.array([[S/2,0,OX/2],[0,S/2,0]],np.float32)
# --- regions from the smoothed paint colour, trees and ink left out
hsv0=cv2.cvtColor(im,cv2.COLOR_BGR2HSV)
bl=im.astype(np.float32);V=hsv0[...,2].astype(np.float32)
loc=cv2.GaussianBlur(V,(0,0),12);ok=((V>loc-6)&land).astype(np.float32)
er=cv2.erode(land.astype(np.uint8),np.ones((15,15)));w=ok*np.where(er>0,1,0.03)
d=cv2.GaussianBlur(w,(0,0),9)+1e-4
avg=np.dstack([cv2.GaussianBlur(bl[...,k]*w,(0,0),9)/d for k in range(3)]).astype(np.uint8)
hs=cv2.cvtColor(avg,cv2.COLOR_BGR2HSV);h,s,v=[hs[...,k].astype(int) for k in range(3)]
yy,xx=np.mgrid[:H,:W]
R=np.full((H,W),4,np.uint8)                          # temperate
R[(h<=30)]=5                                          # steppe
R[(h<=27)&(v>128)]=6                                  # desert
R[(s<95)&(v>125)&(xx<800)&(yy<420)]=1                 # snow
R[(xx<450)&(yy>335)&(yy<620)&((s<150)&(v<105))]=3       # ash
R[(xx>800)&(yy<330)|((xx>1380)&(yy<640))]=4
R[(xx>430)&(xx<800)&(yy<270)&(R!=1)]=1
R[(xx<430)&(yy<360)]=2                                # tundra isles
R[(xx<400)&(yy<215)]=8                                # crater isle
R[(xx>1640)&(yy>860)]=7                               # dark land and its islets
R[(yy>880)&(xx<1640)&(R!=5)]=6
R[(xx>850)&(xx<975)&(yy>640)&(yy<780)]=4
R[(xx<200)&(yy>335)&(yy<540)]=3
m=R.copy()
for _ in range(3):
  best=np.zeros((H,W),np.float32);out=m.copy()
  for r in range(1,9):
    q=cv2.GaussianBlur(((m==r)&land).astype(np.float32),(0,0),7);u=q>best;best[u]=q[u];out[u]=r
  m=out
R=m
R[(xx>1475)&(yy<845)&(R==5)]=4                        # brown coast ink is not steppe
R[(xx>430)&(xx<900)&(yy<560)&(R==5)]=4
R[(xx>880)&(xx<920)&(yy>440)&(yy<470)]=4
R[(xx>770)&(yy<300)&(R==1)]=4
R[(xx<440)&(yy>338)&(yy<420)]=3
R[(xx<460)&(yy>780)]=6;R[(xx>640)&(xx<900)&(yy>950)]=6;R[(xx>480)&(xx<520)&(yy>735)]=6;R[(xx>430)&(xx<530)&(yy>735)&(yy<830)]=6;R[(xx>725)&(xx<800)&(yy>815)]=6
R[(xx>430)&(xx<560)&(yy<80)]=1
R[(xx<400)&(yy>215)&(yy<250)]=8
R[(xx>722)&(xx<800)&(yy>222)&(yy<300)&(R==1)]=4
R[(xx>485)&(xx<522)&(yy>285)&(yy<322)]=1
R[(xx>585)&(xx<705)&(yy>612)&(yy<700)&(R==4)&(cv2.distanceTransform(land.astype(np.uint8),cv2.DIST_L2,5)>15)]=5
_,parts=cv2.connectedComponents(land.astype(np.uint8));sep=land.astype(np.uint8).copy();cv2.line(sep,(318,356),(372,360),0,7)
_,parts=cv2.connectedComponents(sep);R[parts==parts[290,340]]=2
m=R.copy();best=np.zeros((H,W),np.float32)            # soften the corners of the rules above
for r in range(1,9):
  q=cv2.GaussianBlur(((m==r)&land).astype(np.float32),(0,0),11);u=q>best;best[u]=q[u];R[u]=r
R[parts==parts[290,340]]=2
R[(xx<400)&(yy<215)]=8
# --- forests: dark tree glyphs away from the ranges
rk=np.zeros((H,W),np.uint8)
for r in F['ranges']: cv2.polylines(rk,[np.array(r['pts'],np.int32)],False,1,int(46*r.get('width',1)))
lum=cv2.cvtColor(im,cv2.COLOR_BGR2GRAY).astype(np.float32)
dark=((cv2.GaussianBlur(lum,(0,0),16)-lum>14)&(cv2.erode(land.astype(np.uint8),np.ones((13,13)))>0)&(line|(lum<60)|(R<=3)|True)).astype(np.float32)
dd=cv2.GaussianBlur(dark,(0,0),5);fo=np.clip((dd-0.2)/0.22,0,1)
for x,y in F['hills']: cv2.circle(fo,(x,y),24 if y>690 else 11,0,-1)
fo[(R==6)]=0;fo[(xx>1165)&(xx<1310)&(yy>770)&(yy<870)]=0
rm=cv2.dilate(rk,np.ones((3,3)));fo2=fo*(rm==0)
fo2[R==7]=1
n,lb,st,_=cv2.connectedComponentsWithStats((fo2>0.35).astype(np.uint8))
for i in range(1,n):
  if st[i,4]<130: fo2[lb==i]=0
# drawn coast shading that is no forest, and trees lost beside ranges and hills: middle and half axes
def oval(v,x,y,a,b,t=0): cv2.ellipse(fo2,(x,y),(a,b),t,0,360,v,-1)
for o in [(505,432,20,20),(592,604,20,20),(586,662,20,34),(702,695,18,30),(895,407,14,12),(1820,351,16,20),(1675,791,18,18)]: oval(0,*o)
for o in [(612,118,20,14),(640,124,17,16),(690,120,16,22),(705,152,12,14),(152,655,12,18),(178,650,14,12),(190,672,11,14),(245,613,10,9),(130,625,8,8),(278,300,12,7),(352,272,20,10),(378,285,9,8)]: oval(0.85,*o)
fo2=cv2.GaussianBlur(fo2.astype(np.float32),(0,0),2.2)
# --- to the world grid
def warp(a,f): return cv2.warpAffine(a,A,(OW,OH),flags=f,borderMode=cv2.BORDER_CONSTANT)
sd=cv2.distanceTransform(land.astype(np.uint8),cv2.DIST_L2,5)-cv2.distanceTransform((~land).astype(np.uint8),cv2.DIST_L2,5)
sd=cv2.GaussianBlur(sd,(0,0),0.8)
LW=cv2.warpAffine(sd,A,(OW,OH),flags=cv2.INTER_CUBIC,borderMode=cv2.BORDER_REPLICATE)>0
full=R.copy();RW=np.where(True,warp(full,cv2.INTER_NEAREST),0)
# the dark land goes on past the edge of the drawing
def w2(x,y): return [int((x*S+OX)/2),int(y*S/2)]
ex=np.array([w2(1915,968),[3900,1790],[3935,1735],[3990,1715],[4030,1650],[4096,1610],[4096,2048],w2(1760,1080),w2(1880,1040)])
t=np.zeros((OH,OW),np.uint8);cv2.fillPoly(t,[ex],1)
LW|=t>0;x0=int((1640*S+OX)/2);RW[int(860*S/2):,x0:]=7
LW[:, :int(OX/2)]=False
LW[:, int((1920*S+OX)/2)-1:]&=(t[:, int((1920*S+OX)/2)-1:]>0)
FW=warp((fo2*255).astype(np.uint8),cv2.INTER_LINEAR);FW[t>0]=230;FW[~LW]=0
cv2.imwrite('land.png',LW.astype(np.uint8)*255);cv2.imwrite('region.png',RW);cv2.imwrite('forest.png',FW)
C=np.array([[150,110,60],[245,245,245],[190,195,205],[70,65,75],[70,150,90],[60,170,170],[110,210,240],[30,30,60],[160,170,200]],np.uint8)
o=C[RW];o[~LW]=C[0]
f=FW[...,None]/255.;o=(o*(1-0.6*f)+np.array([30,70,20])*0.6*f).astype(np.uint8)
P=lambda p:(np.array(p)*S/2+np.array([OX/2,0])).astype(np.int32)
for r in F['ranges']: cv2.polylines(o,[P(r['pts'])],False,(40,60,110),int(14*r['height']))
for r in F['rivers']: cv2.polylines(o,[P(r['pts'])],False,(255,120,0),6)
for p in F['hills']: cv2.circle(o,tuple(int(q) for q in P(p)),8,(90,120,160),-1)
for p in F['landmarks']: cv2.circle(o,tuple(int(q) for q in P(p['at'])),10,(0,0,255),4)
cv2.imwrite('/tmp/layers.png',cv2.resize(o,(2048,1024),interpolation=cv2.INTER_AREA))
