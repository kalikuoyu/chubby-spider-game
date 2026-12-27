from pathlib import Path
from PIL import Image, ImageDraw, ImageFilter
import random, math, sys

project = Path(sys.argv[1])
out = project / "assets" / "generated"
out.mkdir(parents=True, exist_ok=True)
random.seed(20261227)

# Create a transparent face plate directly from the supplied hero reference.
src = Image.open(project / "assets/reference/chen_bingheng_reference.png").convert("RGB")
w, h = src.size
face = src.crop((int(w*.235), int(h*.055), int(w*.855), int(h*.665))).resize((768,896), Image.Resampling.LANCZOS).convert("RGBA")
mask = Image.new("L", face.size, 0)
d = ImageDraw.Draw(mask); W,H = face.size
poly = [(W*.50,H*.005),(W*.68,H*.025),(W*.83,H*.10),(W*.94,H*.25),(W*.985,H*.45),(W*.97,H*.66),(W*.88,H*.82),(W*.73,H*.94),(W*.57,H*.995),(W*.43,H*.995),(W*.27,H*.94),(W*.12,H*.82),(W*.025,H*.66),(W*.015,H*.45),(W*.06,H*.25),(W*.17,H*.10),(W*.32,H*.025)]
d.polygon(poly, fill=255)
face.putalpha(mask.filter(ImageFilter.GaussianBlur(2)))
face.save(out/"chen_bingheng_face.png")

def suit(path, base, line):
    S=512; im=Image.new("RGB",(S,S),base); px=im.load()
    for y in range(S):
        for x in range(S):
            n=random.randint(-5,5); px[x,y]=tuple(max(0,min(255,c+n)) for c in base)
    dr=ImageDraw.Draw(im,"RGBA"); cx=cy=S/2
    for r in range(34,360,42): dr.ellipse((cx-r,cy-r,cx+r,cy+r),outline=(*line,145),width=2)
    for a in range(0,360,24):
        rad=math.radians(a); dr.line((cx,cy,cx+math.cos(rad)*380,cy+math.sin(rad)*380),fill=(*line,145),width=2)
    im.save(path)
suit(out/"spider_red.png",(166,18,29),(27,20,28))
suit(out/"spider_blue.png",(18,45,108),(8,13,39))

# Windowed facade texture.
S=512; im=Image.new("RGB",(S,S),(76,91,108)); px=im.load()
for y in range(S):
    for x in range(S):
        n=random.randint(-7,7); px[x,y]=tuple(max(0,min(255,c+n)) for c in (76,91,108))
dr=ImageDraw.Draw(im,"RGBA")
for row in range(6):
    y0=row*84+9
    for col in range(4):
        x0=col*128+12; glass=random.choice([(15,39,58,255),(22,57,78,255),(32,67,88,255),(49,65,78,255)])
        if random.random()<.18: glass=(185,150,86,255)
        dr.rounded_rectangle((x0,y0,x0+94,y0+61),radius=3,fill=glass,outline=(160,182,194,210),width=4)
        dr.line((x0+47,y0+4,x0+47,y0+57),fill=(170,190,203,170),width=3)
    dr.rectangle((0,row*84+77,S,row*84+83),fill=(30,39,49,180))
for x in range(0,S,128): dr.rectangle((x,0,x+8,S),fill=(139,151,164,210))
im.save(out/"city_facade.png")

for name,base,spread in [("asphalt.png",(42,48,55),18),("sidewalk.png",(108,113,116),12),("rooftop.png",(83,91,97),13)]:
    im=Image.new("RGB",(512,512),base); px=im.load()
    for y in range(512):
        for x in range(512):
            n=random.randint(-spread,spread); px[x,y]=tuple(max(0,min(255,c+n)) for c in base)
    dr=ImageDraw.Draw(im,"RGBA")
    if name=="asphalt.png":
        for _ in range(850):
            x=random.randrange(512); y=random.randrange(512); r=random.choice([1,1,2,3])
            dr.ellipse((x-r,y-r,x+r,y+r),fill=random.choice([(180,185,190,35),(0,0,0,50),(220,220,220,20)]))
    elif name=="sidewalk.png":
        for x in range(0,512,128): dr.line((x,0,x,512),fill=(40,45,48,85),width=3)
        for y in range(0,512,128): dr.line((0,y,512,y),fill=(40,45,48,85),width=3)
    im.save(out/name)
print("Generated portrait face, suit and city textures:", out)
