"""Fundstücke der Skinwalker, Dinge für die Wohnung, der Film, Endbilder.  python art_source/story.py"""
import os, math, numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter, ImageOps
from props import finish, noise, save, rgbimg, font, S, base, shade, text, ROOT, imgs, PRODUCTS
from people import dither, OUT as PEOPLE
P = lambda *a: os.path.join(ROOT, *a)
def hand(s): return ImageFont.truetype("segoesc.ttf", s)
def mono(s): return ImageFont.truetype("cour.ttf", s)
def paper(w=360, h=420, col=(206,194,160), rot=-4, draw=None, seed=0):
    t = Image.new("RGBA", (w, h), col+(255,)); d = ImageDraw.Draw(t); r = np.random.default_rng(seed)
    a = np.asarray(t).astype(float); a[..., :3] *= (.78+.34*noise(h, w, (3, 9, 40), seed+1))[..., None]; t = Image.fromarray(np.clip(a, 0, 255).astype(np.uint8)); d = ImageDraw.Draw(t)
    if draw: draw(d, w, h)
    d.line((0, h//2, w, h//2), fill=(150,138,108), width=3)
    im, _ = base(); t = t.rotate(rot, expand=True, resample=Image.BICUBIC); im.alpha_composite(t, ((S-t.width)//2, (S-t.height)//2)); return im
def rows(d, x, y, n, w, dy=20, c=(70,62,50), seed=0):
    r = np.random.default_rng(seed)
    for i in range(n): d.line((x, y+i*dy, x+w*(.6+.4*r.random()), y+i*dy), fill=c, width=4)
INK, RED = (40,36,34), (150,30,26)
def dienstplan():
    def f(d, w, h):
        d.text((w//2, 34), "JANUAR 1961", font=mono(34), fill=INK, anchor="mm")
        for i in range(10): d.text((24, 62+i*33), f"Stuhl {i+1:02d}", font=mono(24), fill=INK); d.line((170, 78+i*33, 330, 78+i*33), fill=(120,110,90), width=2)
    return paper(draw=f)
def zeichnung():
    def f(d, w, h):
        r = np.random.default_rng(5)
        for i in range(260): a, b = r.random()*6.28, r.normal(0, .5, 2); rx, ry = 78+r.normal(0, 10), 104+r.normal(0, 12); d.arc((w/2-rx+b[0]*9, h*.42-ry+b[1]*9, w/2+rx+b[0]*9, h*.42+ry+b[1]*9), math.degrees(a), math.degrees(a)+190, fill=(24,22,24), width=3)
        for i in range(160): x, y = r.normal(w/2, 34), r.normal(h*.42, 46); d.line((x, y, x+r.normal(0, 26), y+r.normal(0, 26)), fill=(20,18,20), width=4)
        d.text((w//2, h-40), "Ich, glaube ich.", font=hand(32), fill=INK, anchor="mm")
    return paper(col=(222,214,196), rot=5, draw=f)
def ziegel():
    im, d = base(); d.polygon([(40,200),(360,170),(440,230),(440,400),(120,440),(40,380)], fill=(140,64,44)); d.polygon([(40,200),(360,170),(440,230),(120,264)], fill=(184,176,160)); d.polygon([(120,264),(440,230),(440,400),(120,440)], fill=(120,52,38))
    for i in range(6): x = 150+i*18; d.line((x, 290, x+10, 390), fill=(224,200,180), width=5)
    d.line((140, 370, 262, 306), fill=(224,200,180), width=6); d.text((348, 318), "RAUM\nLEER", font=mono(38), fill=(220,206,170), anchor="mm"); return im
def tonband():
    im, d = base(); d.rounded_rectangle((30, 90, 450, 420), 20, fill=(70,72,70)); d.rectangle((54, 350, 426, 402), fill=(214,202,166)); text(d, (240, 376), "ALBERS  1961-73", 34, INK)
    for cx in (145, 335):
        d.ellipse((cx-90, 130, cx+90, 310), fill=(40,26,20)); d.ellipse((cx-44, 176, cx+44, 264), fill=(176,172,160)); d.ellipse((cx-12, 208, cx+12, 232), fill=(30,30,30))
        for k in range(3): a = k*2.09+cx; d.ellipse((cx+28*math.cos(a)-9, 220+28*math.sin(a)-9, cx+28*math.cos(a)+9, 220+28*math.sin(a)+9), fill=(50,44,40))
    return shade(im, "flat")
def zahn():
    im, d = base(); d.pieslice((60, 110, 420, 560), 180, 360, fill=(196,120,128)); d.pieslice((150, 210, 330, 520), 180, 360, fill=(90,36,40))
    for i in range(13): a = math.pi+i*math.pi/12; x, y = 240+140*math.cos(a), 336+176*math.sin(a); d.rounded_rectangle((x-19, y-24, x+19, y+26), 9, fill=(226-(i%4)*18, 218-(i%3)*18, 190-(i%5)*12), outline=(100,70,60), width=3)
    d.rectangle((40, 340, 440, 420), fill=(214,204,176)); text(d, (240, 380), "NICHT FESTSTELLBAR", 32, RED); return im
def teddy():
    im, d = base(); c, e = (142,98,60), (112,74,44)
    for x in (120, 360): d.ellipse((x-52, 28, x+52, 132), fill=e); d.ellipse((x-26, 54, x+26, 106), fill=(176,132,100))
    d.ellipse((120, 230, 360, 474), fill=e); d.ellipse((94, 40, 386, 282), fill=c); d.ellipse((180, 164, 300, 254), fill=(182,142,104)); d.ellipse((214, 168, 266, 204), fill=(30,22,20))
    for x in (176, 304): d.line((x-20, 128, x+20, 164), fill=(26,20,18), width=7); d.line((x+20, 128, x-20, 164), fill=(26,20,18), width=7); d.line((x, 164, x+6, 214), fill=(60,40,30), width=3)
    d.line((240, 300, 240, 440), fill=(40,28,20), width=6)
    for i in range(6): d.line((224, 312+i*22, 256, 318+i*22), fill=(40,28,20), width=4)
    d.polygon([(244,330),(330,316),(338,376),(246,392)], fill=(230,222,200)); d.line((262,346,320,338), fill=(80,90,150), width=4); d.line((262,362,322,354), fill=(80,90,150), width=4); return shade(im, "flat")
def quittung():
    def f(d, w, h): d.text((w//2, 40), "TAXI", font=font(54), fill=INK, anchor="mm"); d.multiline_text((24, 90), "14.01.1961\n40 Personen\nzum Rathaus\n\nHin:      1\nRück:     1", font=mono(32), fill=INK, spacing=8); d.line((20, 322, 250, 306), fill=RED, width=7)
    return paper(280, 420, (216,206,170), 3, f)
def blut():
    im = paper(300, 420, (210,212,206), -5, lambda d, w, h: (d.text((w//2, 36), "BEFUND", font=mono(40), fill=INK, anchor="mm"), rows(d, 26, 90, 9, 230), d.text((w//2, 330), "Eigene Signatur:\nKEINE", font=mono(28), fill=RED, anchor="mm", align="center")))
    d = ImageDraw.Draw(im); d.rounded_rectangle((350, 120, 410, 430), 28, fill=(150,160,164)); d.rounded_rectangle((356, 240, 404, 424), 24, fill=(92,12,16)); d.rectangle((344, 100, 416, 146), fill=(120,40,60)); return im
def speiseplan():
    def f(d, w, h):
        d.text((w//2, 34), "KÜCHE", font=mono(38), fill=INK, anchor="mm")
        for i in range(8): d.text((22, 66+i*38), f"{['Mo','Di','Mi','Do','Fr','Sa','So','Mo'][i]}  40x Kartoffeln", font=mono(26), fill=INK if i < 7 else (150,140,120))
        d.ellipse((190, 250, 320, 370), outline=(140,110,60), width=8)
    return paper(draw=f, rot=2, col=(210,200,170))
def ring():
    im, d = base(); d.ellipse((90, 130, 390, 410), fill=(206,160,60)); d.ellipse((132, 176, 348, 372), fill=(0,0,0,0)); d.arc((96, 136, 384, 404), 190, 260, fill=(250,226,150), width=20); d.arc((124, 166, 356, 382), 20, 150, fill=(130,90,30), width=16)
    for i, c in enumerate("komm bald nach oben"): a = math.radians(162-i*7.6); t = Image.new("RGBA", (40, 40)); ImageDraw.Draw(t).text((20, 20), c, font=font(24), fill=(70,44,14), anchor="mm"); t = t.rotate(-(162-i*7.6)+90); im.alpha_composite(t, (int(240+129*math.cos(a)-20), int(272+118*math.sin(a)-20)))
    return im
def heft():
    def f(d, w, h):
        for i in range(9): d.line((20, 56+i*38, w-20, 56+i*38), fill=(130,150,190), width=2); d.text((22, 26+i*38), "Guten Tag, ich bin", font=hand(22), fill=(40,50,110))
        for i in range(9): d.ellipse((258, 28+i*38, 338, 56+i*38), fill=(170,160,136) if i % 3 else (24,20,18))
    return paper(draw=f, col=(224,220,204), rot=-3)
def etikett():
    im, d = base(); a = np.asarray(im).copy(); d.ellipse((20, 60, 460, 440), fill=(206,154,126)); im = Image.fromarray((np.asarray(im)*np.append(np.ones(3), 1)).astype(np.uint8)); d = ImageDraw.Draw(im)
    r = np.random.default_rng(2); [d.ellipse((x-3, y-3, x+3, y+3), fill=(180,122,98)) for x, y in zip(r.normal(240, 90, 90), r.normal(250, 70, 90))]
    d.rectangle((110, 180, 370, 310), fill=(232,226,208)); d.text((130, 200), "Gehört:", font=hand(44), fill=INK)
    for x in range(110, 371, 26):
        for y in (180, 310): d.line((x-8, y-12, x+8, y+12), fill=(30,24,24), width=5)
    return im
def schluessel():
    im, d = base(); d.ellipse((40, 60, 200, 220), fill=(196,176,96)); d.ellipse((84, 104, 156, 176), fill=(0,0,0,0)); d.line((180, 200, 420, 440), fill=(196,176,96), width=34); d.line((360, 380, 410, 330), fill=(196,176,96), width=26); d.line((404, 424, 446, 382), fill=(196,176,96), width=26); d.line((186, 190, 410, 414), fill=(244,232,170), width=7)
    d.line((90, 200, 130, 300), fill=(120,90,60), width=6); d.polygon([(60,300),(260,316),(250,430),(50,410)], fill=(214,204,176)); text(d, (156, 364), "TÜR 0\nvon außen", 34, INK); return im
def fragebogen():
    def f(d, w, h):
        d.text((w//2, 36), "FREIWILLIGE", font=mono(38), fill=INK, anchor="mm")
        for i, (q, a) in enumerate((("Familie?", 0), ("Vermisst Sie jemand?", 0), ("Können Sie zuhören?", 1))): y = 90+i*78; d.text((22, y), q, font=mono(25), fill=INK); [d.rectangle((28+k*120, y+34, 54+k*120, y+60), outline=INK, width=4) for k in (0, 1)]; d.text((62, y+34), "Ja", font=mono(22), fill=INK); d.text((182, y+34), "Nein", font=mono(22), fill=INK); x = 28 if a else 148; d.line((x-4, y+30, x+30, y+64), fill=(40,50,120), width=6); d.line((x+30, y+30, x-4, y+64), fill=(40,50,120), width=6)
        d.text((w//2, 368), "ANGENOMMEN", font=font(40), fill=RED, anchor="mm")
    return paper(draw=f)
def postkarte():
    def f(d, w, h): d.line((w//2+20, 20, w//2+20, h-20), fill=INK, width=3); d.rectangle((w-90, 20, w-20, 104), outline=(140,130,110), width=4); [d.line((w//2+50, 140+i*34, w-30, 140+i*34), fill=(120,110,90), width=3) for i in range(3)]; d.multiline_text((20, 24), "Liebe Mama,\nich habe\nArbeit.\nIst Deine\nKüche gelb?", font=hand(29), fill=(40,50,110), spacing=2)
    return paper(440, 280, (222,212,180), 6, f)
def lieferschein():
    def f(d, w, h): d.text((w//2, 38), "LIEFERSCHEIN", font=mono(36), fill=INK, anchor="mm"); d.multiline_text((30, 90), "40  Stühle\n40  Kopfhörer\n 0  Spiegel", font=mono(36), fill=INK, spacing=16); d.ellipse((34, 172, 104, 236), outline=RED, width=7); d.text((w//2, 340), "Sie fingen an,\nsich zu grüßen.", font=hand(28), fill=(40,50,110), anchor="mm", align="center")
    return paper(draw=f, rot=4, col=(216,204,176))
def steckbrief():
    def f(d, w, h):
        d.text((w//2, 40), "GESUCHT", font=font(58), fill=RED, anchor="mm"); d.rectangle((80, 84, w-80, 290), fill=(150,144,128)); r = np.random.default_rng(1)
        for i in range(24): o = r.normal(0, 13, 2); d.ellipse((w/2-54+o[0], 112+o[1], w/2+54+o[0], 262+o[1]), outline=(60+i*3,)*3, width=3)
        d.multiline_text((w//2, 350), "Haarfarbe: verschieden\nhört Ihnen zu", font=mono(24), fill=INK, anchor="mm", align="center")
    return paper(draw=f, rot=-2)
def kopfhoerer():
    im, d = base(); d.arc((80, 60, 400, 420), 180, 360, fill=(60,58,56), width=34); d.arc((92, 70, 388, 420), 190, 300, fill=(120,118,112), width=8)
    for x in (96, 384): d.rounded_rectangle((x-56, 220, x+56, 390), 40, fill=(44,40,40)); d.ellipse((x-40, 240, x+40, 370), fill=(92,66,50)); d.ellipse((x-20, 268, x+20, 340), fill=(20,16,16))
    d.line((96, 390, 130, 440, 220, 430, 250, 470), fill=(30,28,28), width=9); return shade(im, "flat")
def liebesbrief():
    def f(d, w, h):
        r = np.random.default_rng(9); fs = [hand, mono, font]; ws = "mein Herz ich vermisse komm heim dein Mund immer Sonntag bleib Liebste warte auf mich ohne dich".split()
        for i in range(22): x, y = 14+(i%4)*84+r.integers(0, 10), 20+(i//4)*46+r.integers(0, 10); c = (232-r.integers(0, 40), 226-r.integers(0, 50), 200-r.integers(0, 40)); g = fs[i%3](22); b = d.textbbox((x, y), ws[i%len(ws)], font=g); d.rectangle((b[0]-5, b[1]-4, b[2]+5, b[3]+4), fill=c); d.text((x, y), ws[i%len(ws)], font=g, fill=INK)
        d.multiline_text((w//2, 360), "Ich möchte auch\neinmal gemeint sein.", font=hand(28), fill=(120,20,30), anchor="mm", align="center")
    return paper(draw=f, rot=3, col=(200,184,160))
def schaltplan():
    def f(d, w, h):
        cx, cy = 180, 220
        for i in range(26): a = i*6.283/26; x, y = cx+math.cos(a)*200, cy+math.sin(a)*230; mx = cx+math.cos(a)*90; d.line((x, y, mx, y, cx, cy), fill=(190,210,240), width=3)
        d.ellipse((cx-22, cy-22, cx+22, cy+22), fill=(220,60,40)); d.text((196, 262), "Stuhl 41", font=hand(33), fill=(250,240,200))
    return paper(draw=f, col=(40,66,120), rot=-4)
RELICS = dict(krause=dienstplan, lena=zeichnung, timo=ziegel, albers=tonband, sandner=zahn, jonas=teddy, demir=quittung, nadja=blut, wanda=speiseplan, gustav=ring, eli=heft, rosa=etikett, vertreter=schluessel, studentin=fragebogen, tourist=postkarte, paketbotin=lieferschein, wanderer=steckbrief, musiker=kopfhoerer, braut=liebesbrief, monteur=schaltplan)

# ---------------------------------------------------------------- Dinge für die Wohnung
def pflanze(k):
    im, d = base(); d.polygon([(160,330),(320,330),(296,470),(184,470)], fill=(150,78,48)); d.rectangle((150,310,330,346), fill=(176,96,60)); r = np.random.default_rng(3); col = [(62,122,58),(124,120,52),(104,78,46)][k]
    for i in range(11): a = -math.pi/2+(i-5)*.23; l = 210-abs(i-5)*12; droop = [0, 60, 150][k]; x, y = 240+math.cos(a)*l*.9, 316+math.sin(a)*l+droop; d.line((240, 316, (240+x)/2, (316+y)/2-34, x, y), fill=tuple(int(c*.7) for c in col), width=8); d.ellipse((x-30, y-18, x+30, y+22), fill=tuple(int(c*(.8+.4*r.random())) for c in col)) if k < 2 or i % 3 == 0 else None
    return shade(im, "flat")
def radio():
    im, d = base(); d.line((360, 190, 430, 30), fill=(170,170,166), width=7); d.rounded_rectangle((40, 180, 440, 460), 26, fill=(132,60,42)); d.rounded_rectangle((62, 204, 270, 436), 16, fill=(60,46,38))
    for i in range(9): d.line((76, 224+i*24, 256, 224+i*24), fill=(110,90,70), width=8)
    d.rectangle((290, 210, 420, 270), fill=(222,190,110)); d.line((350, 212, 350, 268), fill=RED, width=5); d.ellipse((306, 316, 406, 416), fill=(200,180,140)); d.line((356, 366, 392, 332), fill=INK, width=9); return shade(im, "flat")
def tropfen(): 
    from props import bottle
    return bottle((96,54,26), (226,220,200), "RUHE", (30,30,32), w=150, h=330, sz=46, neck=60)
def puzzle(k):
    im, d = base(); d.rectangle((20, 90, 460, 400), fill=(92,66,42)); r = np.random.default_rng(4); n, m = 11, 8; x0, y0, w, h = 32, 102, 416/n, 286/m
    for i in range(n):
        for j in range(m):
            if r.random() > (k+1)/4+.04 or (i, j) == (6, 3): continue
            t = j/m; c = tuple(int(a*(1-t)+b*t) for a, b in zip((96,146,196), (206,216,220))); q = 1+.12*math.sin(i*1.3+j*2.1); c = tuple(int(min(255, v*q)) for v in c); x, y = x0+i*w, y0+j*h
            d.rectangle((x, y, x+w-2, y+h-2), fill=c); d.ellipse((x+w-9, y+h/2-6, x+w+5, y+h/2+6), fill=c)
    return im
def lampe():
    im, d = base(); d.ellipse((130, 420, 350, 476), fill=(70,72,76)); d.line((240, 440, 240, 230), fill=(120,122,126), width=16); d.rounded_rectangle((60, 40, 420, 240), 30, fill=(200,204,206)); d.rounded_rectangle((82, 60, 398, 220), 20, fill=(252,252,240)); return im
def schild():
    im, d = base(); d.polygon([(60, 470), (110, 180), (130, 180), (100, 470)], fill=(60,44,30)); d.polygon([(420, 470), (370, 180), (350, 180), (380, 470)], fill=(60,44,30)); d.rectangle((26, 130, 454, 400), fill=(224,216,190)); d.rectangle((38, 142, 442, 388), outline=(150,40,30), width=8); text(d, (240, 265), "BITTE\nHABEN SIE\nGEDULD", 62, (150,40,30)); return im
def riegel():
    im, d = base(); d.rectangle((10, 190, 470, 290), fill=(120,124,130)); d.rectangle((10, 190, 470, 212), fill=(176,180,186))
    for x in (40, 200, 380): d.rectangle((x, 150, x+60, 330), fill=(74,78,84)); d.ellipse((x+18, 164, x+42, 188), fill=(170,172,176)); d.ellipse((x+18, 292, x+42, 316), fill=(170,172,176))
    d.rounded_rectangle((280, 160, 350, 320), 12, fill=(196,160,60)); d.ellipse((300, 210, 330, 240), fill=(30,24,16)); return im
def kamera():
    im, d = base(); d.rectangle((40, 60, 90, 300), fill=(90,92,96)); d.line((80, 170, 200, 210), fill=(110,112,116), width=26); d.polygon([(150,170),(420,230),(400,350),(130,290)], fill=(206,208,204)); d.polygon([(150,170),(420,230),(436,200),(166,140)], fill=(150,152,150)); d.ellipse((370, 236, 440, 346), fill=(24,24,30)); d.ellipse((388, 262, 424, 318), fill=(70,20,26)); d.ellipse((180, 226, 200, 246), fill=(230,40,30)); return im
def koffer():
    im, d = base(); d.arc((170, 90, 310, 230), 180, 360, fill=(50,34,24), width=18); d.rounded_rectangle((20, 150, 460, 460), 20, fill=(104,64,38)); d.line((20, 270, 460, 270), fill=(60,36,22), width=7)
    for x in (110, 340): d.rectangle((x, 250, x+36, 296), fill=(206,170,80))
    d.rectangle((190, 330, 290, 390), fill=(200,190,160)); text(d, (240, 360), "HALLO!", 26, (40,70,120)); return shade(im, "flat")
def rahmen(id, mode):
    """Bilderrahmen für die Treppe: base = Porträt, weg = Gesicht ausgekratzt, sie = der Kassierer."""
    im = Image.new("RGBA", (120, 156), (54,36,24,255)); d = ImageDraw.Draw(im); d.rectangle((5, 5, 114, 150), outline=(110,80,46), width=3); d.rectangle((12, 12, 107, 143), fill=(96,98,82))
    p = Image.open(os.path.join(PEOPLE, f"{'player' if mode == 'sie' else id}_{'eyes' if mode == 'sie' else 'base'}.png")).convert("RGBA").crop((40, 0, 260, 290)).resize((95, 126), Image.LANCZOS); im.alpha_composite(p, (12, 18))
    if mode == "weg":
        r = np.random.default_rng(sum(map(ord, id)))
        for i in range(46): x, y = r.normal(60, 15), r.normal(62, 20); d.line((x-r.integers(6, 22), y-r.integers(4, 18), x+r.integers(6, 22), y+r.integers(4, 18)), fill=(14,8,8) if i % 3 else (150,120,96), width=2)
    a = np.asarray(im).astype(float)/255; g = a[..., :3].mean(-1, keepdims=True); a[..., :3] = (g*.75+a[..., :3]*.25)*np.array([1.05, .95, .78]); save(np.concatenate([dither(a[..., :3].astype(np.float32), 12), a[..., 3:]], -1), P("frames", f"{id}_{mode}.png"))

# ---------------------------------------------------------------- Film und Enden
def person(id, look="base", h=240, gray=True, crop=None):
    p = Image.open(os.path.join(PEOPLE, f"{id}_{look}.png")).convert("RGBA")
    if crop: p = p.crop(crop)
    p = p.resize((int(p.width*h/p.height), h), Image.LANCZOS)
    if gray: a = p.getchannel("A"); p = ImageOps.grayscale(p).convert("RGBA"); p.putalpha(a)
    return p
W, H = 320, 240
def bw(im, n, seed):
    a = np.asarray(im.convert("L")).astype(float)/255; r = np.random.default_rng(seed); a = a*.86+.05+r.normal(0, .035, a.shape); v = np.hypot(*np.meshgrid(np.linspace(-1, 1, W), np.linspace(-1, 1, H))); a *= np.clip(1.25-.5*v**2, .2, 1)
    for x in r.integers(0, W, 3): a[:, x] += .16
    save(dither(np.repeat(np.clip(a, 0, 1)[..., None], 3, 2).astype(np.float32)*np.array([1, .97, .88], np.float32), 12), P("film", f"{n}.png"))
def film():
    im = Image.new("RGBA", (W, H), (22,22,22,255)); d = ImageDraw.Draw(im); d.rectangle((16, 16, 303, 223), outline=(190,190,190), width=2); d.multiline_text((160, 104), "Der letzte Zug\nnach Norden", font=ImageFont.truetype("georgiab.ttf", 31), fill=(230,230,230), anchor="mm", align="center"); d.text((160, 180), "1961", font=ImageFont.truetype("georgia.ttf", 22), fill=(190,190,190), anchor="mm"); bw(im, 0, 1)
    def platform():
        im = Image.new("RGBA", (W, H), (120,122,124,255)); d = ImageDraw.Draw(im); d.rectangle((0, 0, W, 60), fill=(50,50,52)); [d.line((x, 60, x, 190), fill=(40,40,42), width=6) for x in (40, 150, 260)]; d.rectangle((0, 186, W, H), fill=(88,88,88)); d.line((0, 196, W, 196), fill=(200,200,200), width=3); return im, d
    im, d = platform(); im.alpha_composite(person("vertreter", "hat", 190), (150, 30)); k = koffer().resize((60, 60)); im.alpha_composite(ImageOps.grayscale(k).convert("RGBA").copy() if False else k, (128, 160)); d.ellipse((60, 70, 96, 106), fill=(220,220,220), outline=(20,20,20), width=3); d.line((78, 88, 78, 74), fill=(20,20,20), width=3); d.line((78, 88, 90, 94), fill=(20,20,20), width=3); bw(im, 1, 2)
    im, d = platform(); d.rectangle((0, 40, 150, 200), fill=(34,34,36)); d.rectangle((16, 66, 126, 132), fill=(206,206,200)); im.alpha_composite(person("lena", "base", 200), (190, 30)); [d.line((0, y, W, y+3), fill=(150,150,150,60)) for y in range(60, 200, 17)]; im = im.filter(ImageFilter.GaussianBlur(1.2)); bw(im, 2, 3)
    im = Image.new("RGBA", (W, H), (44,44,46,255)); d = ImageDraw.Draw(im); d.rectangle((150, 20, 310, 160), fill=(176,178,180)); [d.rectangle((158+i*30, 90-(i*23) % 40, 182+i*30, 160), fill=(110,110,112)) for i in range(5)]; d.rectangle((226, 20, 232, 160), fill=(30,30,32)); im.alpha_composite(person("vertreter", "hat", 330, crop=(0, 0, 300, 420)), (-10, 20)); bw(im, 3, 4)
    im = Image.new("RGBA", (W, H), (14,14,14,255)); d = ImageDraw.Draw(im); d.text((160, 116), "ENDE", font=ImageFont.truetype("georgiab.ttf", 62), fill=(236,236,236), anchor="mm"); bw(im, 4, 5)
def endings():
    w, h = 640, 360
    def out(im, n, tint=(1,1,1), dark=1.):
        a = np.asarray(im.convert("RGB")).astype(float)/255*np.array(tint)*dark; v = np.hypot(*np.meshgrid(np.linspace(-1, 1, w), np.linspace(-1, 1, h))); a *= np.clip(1.2-.55*v**2, .1, 1)[..., None]; a *= (.85+.3*noise(h, w, (5, 40), 7))[..., None]; save(dither(np.clip(a, 0, 1).astype(np.float32), 12), P("endings", f"{n}.png"))
    def col(id, look, hh): return person(id, look, hh, False)
    # Zug: leeres Abteil im Morgengrauen
    im = Image.new("RGBA", (w, h), (52,58,54,255)); d = ImageDraw.Draw(im); d.rectangle((170, 40, 470, 210), fill=(176,150,120)); [d.rectangle((180+i*42, 210-(40+(i*37) % 60), 214+i*42, 210), fill=(60,54,56)) for i in range(7)]; d.rectangle((160, 30, 480, 220), outline=(90,96,90), width=12); d.rectangle((316, 40, 324, 210), fill=(90,96,90)); d.rounded_rectangle((-60, 190, 210, 400), 20, fill=(92,40,36)); d.rounded_rectangle((430, 190, 700, 400), 20, fill=(92,40,36)); im.alpha_composite(koffer().resize((130, 130)), (468, 150)); out(im, "train")
    # Agentur: Er hinter Glas, davor zwei Männer und ein leerer Stuhl
    im = Image.new("RGBA", (w, h), (26,30,32,255)); d = ImageDraw.Draw(im); d.rectangle((120, 40, 520, 260), fill=(150,164,160)); d.polygon([(120,260),(520,260),(480,220),(160,220)], fill=(110,120,118)); im.alpha_composite(col("double5", "base", 330).crop((0, 0, 165, 178)), (238, 62)); d.rectangle((112, 32, 528, 268), outline=(70,74,76), width=12)
    for x in (30, 440): p = col("agent", "shades", 440); a = np.asarray(p).copy(); a[..., :3] = (a[..., :3]*.35).astype(np.uint8); im.alpha_composite(Image.fromarray(a), (x-20, 90))
    d.text((320, 318), "41", font=font(60), fill=(200,190,150), anchor="mm"); out(im, "agency")
    # Der nächste Kassierer
    im = Image.new("RGBA", (w, h), (92,104,84,255)); d = ImageDraw.Draw(im); [d.rectangle((0, y, w, y+8), fill=(60,40,28)) for y in (70, 160)]; r = np.random.default_rng(2)
    for y in (70, 160): [im.alpha_composite(Image.open(P("products", f"{list(PRODUCTS)[r.integers(len(PRODUCTS))]}.png")).convert("RGBA").resize((64, 64), Image.NEAREST), (int(x), y-62)) for x in range(4, 630, 52)]
    im.alpha_composite(col("double5", "base", 560), (180, 20)); d.rectangle((0, 290, w, h), fill=(96,66,42)); d.rectangle((0, 290, w, 298), fill=(150,110,70)); out(im, "killed", (.95,1,.9))
    # Alle winken
    im = Image.new("RGBA", (w, h), (18,24,34,255)); d = ImageDraw.Draw(im); [im.alpha_composite(Image.open(P("houses", f"{n}_cold.png")).convert("RGBA").resize((130, 208), Image.NEAREST), (i*128, 60)) for i, n in enumerate(("krause", "albers", "jonas", "lena", "timo"))]; d.rectangle((0, 262, w, h), fill=(34,36,42))
    for i, n in enumerate(("sandner", "demir", "nadja", "wanda", "eli", "rosa", "braut", "gustav")): im.alpha_composite(col(n, "eyes" if i % 2 else "teeth", 210), (i*78-10, 170+(i % 3)*12))
    out(im, "overrun", (.8,.9,1.1), .85)

if __name__ == "__main__":
    for i, (k, f) in enumerate(RELICS.items()): finish(f(), (240, 240), P("relics", f"{k}.png"), .25, i+3)
    HOME = dict(radio=radio, tropfen=tropfen, lampe=lampe, schild=schild, riegel=riegel, kamera=kamera, koffer=koffer, suppe=PRODUCTS["suppe"], futter=PRODUCTS["katzenfutter"], pflanze=lambda: pflanze(0), pflanze1=lambda: pflanze(1), pflanze2=lambda: pflanze(2), puzzle=lambda: puzzle(0), puzzle1=lambda: puzzle(1), puzzle2=lambda: puzzle(2), puzzle3=lambda: puzzle(3))
    for i, (k, f) in enumerate(HOME.items()): finish(f(), (160, 160), P("home", f"{k}.png"), .25, i+40)
    from people import PEOPLE as ALL
    for n in ("krause","albers","jonas","lena","timo","demir","nadja","rosa","sandner","wanda","gustav","braut"): [rahmen(n, m) for m in ("base", "weg", "sie")]
    Image.new("RGBA", (32, 96), (2, 2, 3, 255)).save(P("world", "black.png"))
    film(); endings(); print("fertig")
