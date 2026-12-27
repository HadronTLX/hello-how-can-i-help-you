"""Häuser der Bewohner, Fahrzeuge, Katze, Pistole, Zettel als PNG.  python art_source/houses.py
Ausgabe: Assets/textures/houses/<id>_{lit,cold,dark}.png  (bewohnt / etwas wohnt darin / abgeholt)
"""
import os, sys, zlib, math, numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter
from multiprocessing import Pool
ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "Assets", "textures")
W, H = 400, 640; F = np.float32
BAYER = np.array([[0,8,2,10],[12,4,14,6],[3,11,1,9],[15,7,13,5]], F)/16-.47
def font(s): return ImageFont.truetype("arialbd.ttf", s)
def dither(a, n=13): h, w = a.shape[:2]; return np.clip(np.round(a*(n-1)+np.tile(BAYER, (h//4+1, w//4+1))[:h, :w, None])/(n-1), 0, 1)
def mul(c, k): return tuple(int(max(0, min(255, v*k))) for v in c)

# Stockwerke, Achsen, Dach, Wand, Farbe, Türfarbe, Schild
HOUSES = {
 "krause":    (2, 3, "gable", "plaster", (126,112,92),  (58,40,30),  "4"),
 "albers":    (2, 3, "gable", "timber",  (170,156,130), (84,44,40),  "6"),
 "jonas":     (2, 3, "hip",   "brick",   (128,72,56),   (44,74,92),  "8"),
 "monteur":   (2, 2, "flat",  "slab",    (112,116,112), (96,88,40),  "10"),
 "sandner":   (3, 3, "mansard","plaster",(150,156,152), (36,82,84),  "12"),
 "lena":      (4, 2, "gable", "brick",   (112,58,56),   (110,40,56), "3"),
 "timo":      (3, 3, "none",  "slab",    (132,124,110), (150,84,30), "5"),
 "musiker":   (3, 2, "mansard","brick",  (74,60,70),    (26,24,30),  "7"),
 "gustav":    (1, 2, "gable", "board",   (72,92,104),   (120,60,34), "9"),
 "wanda":     (2, 3, "hip",   "plaster", (158,128,84),  (70,96,52),  "11"),
 "demir":     (3, 3, "flat",  "plaster", (138,96,78),   (160,130,30),"21"),
 "paketbotin":(3, 2, "flat",  "slab",    (124,112,90),  (120,86,30), "23"),
 "eli":       (5, 4, "flat",  "slab",    (104,108,112), (60,70,90),  "25"),
 "studentin": (3, 2, "gable", "plaster", (118,128,100), (130,70,50), "27"),
 "vertreter": (4, 4, "mansard","brick",  (120,78,62),   (100,30,34), "29"),
 "nadja":     (3, 3, "flat",  "plaster", (158,162,158), (150,40,40), "2"),
 "rosa":      (2, 2, "gable", "timber",  (160,132,120), (96,50,72),  "4"),
 "braut":     (2, 3, "mansard","plaster",(170,164,158), (190,186,176),"6"),
 "wanderer":  (1, 3, "gable", "board",   (92,70,48),    (54,64,40),  "8"),
 "tourist":   (2, 4, "hip",   "board",   (134,104,66),  (60,90,110), "10"),
 "ruth":      (2, 2, "gable", "plaster", (112,118,96),  (76,60,44),  "3"),
 "kino":      (3, 3, "flat",  "plaster", (92,62,74),    (60,30,34),  "5"),
 "schule":    (3, 4, "hip",   "brick",   (104,74,58),   (52,64,60),  "7"),
 "baecker":   (2, 3, "gable", "timber",  (142,122,96),  (74,50,34),  "9"),
 "larry":     (3, 2, "gable", "brick",   (106,82,62),   (46,86,62),  "1"),
}
EMPTY = ("ruth", "kino", "schule", "baecker")
NAME = dict(vertreter="HOTEL KRONE", wanda="OBST KRUSE", sandner="ZAHNARZT", eli="WOHNHEIM", tourist="PENSION", nadja="AMBULANZ", musiker="KELLER 7", monteur="ELEKTRO", kino="ASTORIA", schule="GRUNDSCHULE", baecker="BÄCKEREI")

def wall(kind, col, h, w, r):
    y, x = np.mgrid[:h, :w].astype(F); a = np.ones((h, w, 3), F)*np.array(col, F)/255
    n = np.asarray(Image.fromarray((r.random((14, 9))*255).astype(np.uint8)).resize((w, h), Image.BICUBIC), F)/255
    if kind == "brick":
        row = (y//11); off = (row % 2)*13; j = ((y % 11) < 1.6) | (((x+off) % 26) < 1.6); t = np.sin(row*12.9+((x+off)//26)*78.2)*.5; a *= (1+.16*t)[..., None]; a[j] *= .62
    elif kind == "board": a *= (1-.4*((y % 17) < 2)-.08*np.sin(x*.21+np.floor(y/17)*3))[..., None]
    elif kind == "slab": a *= (1-.35*(((y % 96) < 2) | ((x % 100) < 2)))[..., None]
    elif kind == "timber": pass
    return a*(.72+.5*n)[..., None]*(1-.28*(y/h)**3)[..., None]

def build(args):
    id, state = args; fl, ax, roof, kind, col, dcol, no = HOUSES[id]; r = np.random.default_rng(zlib.crc32(id.encode())); rs = np.random.default_rng(zlib.crc32((id+state).encode()))
    lit, cold, dark = state == "lit", state == "cold", state in ("dark", "empty")
    im = Image.new("RGBA", (W, H), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    m = 22; fh = {1: 170, 2: 150, 3: 128, 4: 108, 5: 92}[fl]; body = fh*fl+14; top = H-body; rh = {"gable": 120, "hip": 88, "mansard": 84, "flat": 14, "none": 0}[roof]
    a = wall(kind, col, body, W-2*m, r); im.paste(Image.fromarray((np.clip(a, 0, 1)*255).astype(np.uint8)), (m, top)); d = ImageDraw.Draw(im)
    rc = mul((74, 50, 46) if kind != "slab" else (60, 62, 66), 1)
    if roof == "gable":
        gw = Image.fromarray((np.clip(wall(kind, col, rh, W-2*m, r), 0, 1)*255).astype(np.uint8)); mk = Image.new("L", gw.size, 0); ImageDraw.Draw(mk).polygon([(0, rh), ((W-2*m)//2, 0), (W-2*m, rh)], fill=255); im.paste(gw, (m, top-rh), mk); d = ImageDraw.Draw(im)
        for s in (-1, 1): d.line([(W//2, top-rh-6), (W//2+s*(W//2-4), top+6)], fill=rc, width=15); d.line([(W//2, top-rh-12), (W//2+s*(W//2-4), top)], fill=mul(rc, 1.5), width=4)
    elif roof in ("hip", "mansard"):
        k = 70 if roof == "hip" else 26; d.polygon([(6, top+4), (6+k, top-rh), (W-6-k, top-rh), (W-6, top+4)], fill=rc)
        for q in range(top-rh+8, top, 11): d.line([(8, q), (W-8, q)], fill=mul(rc, .72), width=2)
        im.putalpha(Image.fromarray(np.where(np.asarray(im)[..., 3] > 0, 255, 0).astype(np.uint8))); mask = Image.new("L", (W, H), 0); md = ImageDraw.Draw(mask); md.polygon([(6, top+4), (6+k, top-rh), (W-6-k, top-rh), (W-6, top+4)], fill=255); md.rectangle((m, top, W-m, H), fill=255)
        im.putalpha(mask); d = ImageDraw.Draw(im); d.rectangle((0, top-2, W, top+7), fill=mul(rc, 1.4))
    elif roof == "flat": d.rectangle((m-8, top-14, W-m+8, top+2), fill=mul(col, .55)); d.rectangle((m-8, top-16, W-m+8, top-12), fill=mul(col, 1.1))
    if roof != "none" and id not in ("timo",): x = 70 if r.random() < .5 else W-100; ct = top-rh+(30 if roof == "gable" else -34); d.rectangle((x, ct, x+28, ct+(64 if roof == "gable" else 36)), fill=(70, 46, 42)); d.rectangle((x-3, ct-5, x+31, ct+3), fill=(92, 80, 74))
    if kind == "timber":
        for q in range(fl+1): d.rectangle((m, top+q*fh-4, W-m, top+q*fh+6), fill=(52, 36, 28))
        for x in np.linspace(m, W-m-10, ax*2+1): d.rectangle((x, top, x+9, H), fill=(52, 36, 28))
        for q in range(fl): d.line([(m, top+q*fh+fh), (m+58, top+q*fh)], fill=(52, 36, 28), width=9); d.line([(W-m, top+q*fh+fh), (W-m-58, top+q*fh)], fill=(52, 36, 28), width=9)
    glow = Image.new("RGB", (W, H), (0, 0, 0)); gd = ImageDraw.Draw(glow)
    warm, pale, night = (255, 190, 104), (176, 214, 190), (14, 17, 22)
    # ---- Fenster
    wins = []; ww = {2: 74, 3: 58, 4: 46}[ax]; wh = int(fh*.52); dx = W//2 if ax % 2 else int(m+(W-2*m)*(1.5/ax))
    for q in range(fl):
        for i in range(ax):
            cx = m+(W-2*m)*(i+.5)/ax; y0 = top+q*fh+int(fh*.24)
            if q == fl-1 and abs(cx-dx) < 30: continue
            wins.append((int(cx-ww/2), y0, q, i))
    if roof == "gable" and fl < 5: wins.append((W//2-20, top-rh+52, -1, 0))
    n_lit = max(2, int(len(wins)*.62)); order = r.permutation(len(wins))
    for k, wi in enumerate(order):
        x, y, q, i = wins[wi]; w2, h2 = (40, 40) if q < 0 else (ww, wh); on = (lit and k < n_lit) or cold; c = warm if lit else pale; c = c if on else night
        d.rectangle((x-6, y-6, x+w2+6, y+h2+6), fill=mul(col, 1.35) if kind != "slab" else (150, 152, 150)); d.rectangle((x, y, x+w2, y+h2), fill=c)
        if on:
            gd.rectangle((x-2, y-2, x+w2+2, y+h2+2), fill=mul(c, .8)); d.rectangle((x, y+int(h2*.62), x+w2, y+h2), fill=mul(c, .84))
            if lit:
                for s in (0, 1): p0 = x if s == 0 else x+w2; d.polygon([(p0, y), (p0+(w2*.34 if s == 0 else -w2*.34), y), (p0+(w2*.12 if s == 0 else -w2*.12), y+h2), (p0, y+h2)], fill=mul([(172, 72, 56), (120, 128, 84), (196, 160, 110)][int(r.random()*3)], .9))
                if k == 0: silhouette(d, x+w2//2+4, y+h2, h2*.74, (58, 34, 24))
                if k == 1: d.ellipse((x+w2*.5-9, y+6, x+w2*.5+9, y+20), fill=(255, 236, 190)); d.line([(x+w2*.5, y), (x+w2*.5, y+6)], fill=(60, 40, 30), width=2)
            elif q >= 0: silhouette(d, x+w2//2, y+h2, h2*.92, (16, 24, 20), True)        # in jedem Fenster steht jemand, ganz nah
        elif dark and q >= 0:
            t = rs.random()
            if t < .55:
                for b in range(3): a_ = rs.uniform(-.16, .16)*w2; yy = y+h2*(.16+.33*b); d.line([(x-8, yy-a_), (x+w2+8, yy+a_)], fill=mul((112, 86, 58), rs.uniform(.7, 1.05)), width=12)
            elif t < .8:
                c0 = (x+w2*rs.uniform(.3, .7), y+h2*rs.uniform(.3, .7))
                for b in range(9): a_ = b*.7+rs.random()*.4; d.line([c0, (c0[0]+math.cos(a_)*w2*.6, c0[1]+math.sin(a_)*h2*.55)], fill=(104, 118, 126), width=1)
                d.ellipse((c0[0]-7, c0[1]-7, c0[0]+7, c0[1]+7), fill=(2, 2, 4))
            else: d.polygon([(x+4, y+h2), (x+w2*.3, y+h2*.2), (x+w2*.4, y+h2)], fill=(40, 42, 46))      # abgerissener Vorhang
        fr = (206, 198, 178) if kind in ("brick", "board") else (62, 50, 42)
        if dark: fr = mul(fr, .55)
        d.rectangle((x, y, x+w2, y+h2), outline=fr, width=3); d.line([(x+w2//2, y), (x+w2//2, y+h2)], fill=fr, width=3); d.line([(x, y+int(h2*.4)), (x+w2, y+int(h2*.4))], fill=fr, width=3)
        if q >= 0: d.rectangle((x-9, y+h2+4, x+w2+9, y+h2+10), fill=mul(col, 1.5))
        if id in ("albers", "rosa", "braut") and q >= 0:
            for b in range(8): fx = x+b*w2/7; d.ellipse((fx-5, y+h2-6, fx+5, y+h2+5), fill=(56, 74, 40) if not dark else (58, 48, 34)); (d.ellipse((fx-3, y+h2-9, fx+3, y+h2-3), fill=(226, 222, 214) if id == "braut" else (190, 50, 56)) if not dark else None)
    # ---- Tür
    dh = min(98, int(fh*.72)); d.rectangle((dx-29, H-dh-8, dx+29, H), fill=mul(col, 1.45)); d.rectangle((dx-22, H-dh, dx+22, H-6), fill=mul(dcol, .55 if dark else 1)); d.rectangle((dx-15, H-dh+9, dx+15, H-dh+38), fill=(warm if lit else pale if cold else night)); d.ellipse((dx+12, H-dh//2, dx+18, H-dh//2+6), fill=(214, 180, 90)); d.rectangle((dx-34, H-7, dx+34, H), fill=(110, 108, 102))
    if not dark: gd.rectangle((dx-15, H-dh+9, dx+15, H-dh+38), fill=mul(warm if lit else pale, .7))
    d.rectangle((dx+34, H-dh+6, dx+62, H-dh+28), fill=(232, 226, 204)); d.text((dx+48, H-dh+17), no, font=font(17), fill=(24, 28, 60), anchor="mm")
    if id in NAME:
        s = NAME[id]; w2 = int(len(s)*15+26); y = H-dh-40; x = min(max(m+4, dx-w2//2), W-m-w2-4); neon = id in ("vertreter", "nadja", "musiker"); d.rectangle((x, y, x+w2, y+27), fill=(24, 24, 28) if neon else (222, 212, 180)); f_ = (232, 74, 60) if neon and not dark else (70, 44, 40)
        d.text((x+w2//2, y+14), s if not dark else s[:len(s)//2]+" "+s[len(s)//2+1:], font=font(21), fill=f_, anchor="mm"); (gd.text((x+w2//2, y+14), s, font=font(21), fill=(240, 60, 50), anchor="mm") if neon and not dark else None)
    extras(id, d, gd, state, wins, ww, wh, dx, dh, top, rh, fh, m)
    if state == "dark":      # Siegel der Agentur, Schuhe vor der Tür
        for s in (-1, 1): d.line([(dx-34, H-dh+(8 if s < 0 else dh-20)), (dx+34, H-dh+(dh-20 if s < 0 else 8))], fill=(216, 186, 40), width=9)
        d.ellipse((dx-15, H-dh//2-15, dx+15, H-dh//2+15), fill=(172, 28, 26)); d.text((dx, H-dh//2), "A", font=font(20), fill=(240, 230, 210), anchor="mm")
        for q in (46, 62): d.ellipse((dx-q-6, H-12, dx-q+8, H-3), fill=(26, 20, 18)); d.ellipse((dx-q-6, H-18, dx-q+1, H-6), fill=(26, 20, 18))
    g = glow.filter(ImageFilter.GaussianBlur(15)); a = np.asarray(im, F)/255; al = a[..., 3:] > .5; rgb = a[..., :3]
    amb = np.array([.42, .46, .56], F) if not dark else np.array([.25, .28, .35], F); emis = np.asarray(glow, F).max(-1, keepdims=True) > 40
    y = np.mgrid[:H, :W][0][..., None]/H; grime = np.asarray(Image.fromarray((r.random((22, 16))*255).astype(np.uint8)).resize((W, H), Image.BICUBIC), F)[..., None]/255
    out = np.where(emis, rgb, rgb*amb*(.8+.35*y)*(.78+.36*grime))+np.asarray(g, F)/255*(.55 if not cold else .42)*~emis
    gr = out.mean(-1, keepdims=True); out = gr+(out-gr)*.86; out = dither(np.clip(out, 0, 1))
    os.makedirs(f"{ROOT}/houses", exist_ok=True); Image.fromarray((np.concatenate([out*al, al], -1)*255).astype(np.uint8), "RGBA").save(f"{ROOT}/houses/{id}_{state}.png"); return id

def silhouette(d, x, y, h, c, stiff=False):
    r = h*.17; d.ellipse((x-r*.85, y-h, x+r*.85, y-h+r*2.2), fill=c); d.rectangle((x-r*.35, y-h+r*2, x+r*.35, y-h+r*2.7), fill=c); d.polygon([(x-r*2, y), (x-r*1.8, y-h+r*3.2), (x-r*.6, y-h+r*2.5), (x+r*.6, y-h+r*2.5), (x+r*1.8, y-h+r*3.2), (x+r*2, y)], fill=c)
    if stiff: d.point([(x-r*.35, y-h+r*1), (x+r*.35, y-h+r*1)], fill=(240, 240, 220)); d.ellipse((x-r*.35-1, y-h+r-1, x-r*.35+1, y-h+r+1), fill=(236, 240, 214)); d.ellipse((x+r*.35-1, y-h+r-1, x+r*.35+1, y-h+r+1), fill=(236, 240, 214))

def extras(id, d, gd, st, wins, ww, wh, dx, dh, top, rh, fh, m):
    dark = st == "dark"; x, y = wins[0][:2]; lx, ly = wins[-1][:2]
    if id == "krause": d.line([(300, H-6), (300, H-70)], fill=(60, 44, 34), width=5); (d.ellipse((276, H-84, 324, H-72), fill=(52, 42, 36)), d.ellipse((287, H-98, 313, H-74), fill=(52, 42, 36)))
    if id in ("albers", "larry") and not dark: cx = x+ww-16; c = (30, 26, 28) if id == "albers" else (206, 160, 142); d.ellipse((cx-10, y+wh-22, cx+10, y+wh), fill=c); d.ellipse((cx-8, y+wh-35, cx+8, y+wh-19), fill=c); d.polygon([(cx-8, y+wh-28), (cx-7, y+wh-43), (cx-1, y+wh-34)], fill=c); d.polygon([(cx+8, y+wh-28), (cx+7, y+wh-43), (cx+1, y+wh-34)], fill=c); d.ellipse((cx-5, y+wh-30, cx-2, y+wh-26), fill=(220, 220, 90)); d.ellipse((cx+2, y+wh-30, cx+5, y+wh-26), fill=(220, 220, 90))
    if id == "jonas":
        if not dark:
            for q, h in ((-14, 34), (12, 26)): silhouette(d, x+ww//2+q, y+wh, h, (58, 34, 24))
        d.line([(40, H-4), (62, H-74), (110, H-74), (128, H-4)], fill=(130, 60, 50), width=5); a = 14 if dark else 0
        for q in (76, 96): d.line([(q, H-74), (q+a, H-26)], fill=(170, 170, 160), width=2)
        d.rectangle((72+a, H-28, 100+a, H-23), fill=(70, 50, 36))
    if id == "monteur":
        for q in range(3): d.line([(0, top+20+q*9), (W, top-10+q*13)], fill=(20, 20, 24), width=3)
        d.rectangle((60, top-60, 66, top-14), fill=(70, 72, 76)); d.line([(40, top-56), (88, top-56)], fill=(70, 72, 76), width=4)
    if id == "lena":
        for i, (a, b, *_) in enumerate(wins[:6]):
            for k in range(3): px = a+6+k*(ww-26)//2; d.rectangle((px, b+wh-24-(k*7+i*5) % 16, px+15, b+wh-6-(k*7+i*5) % 16), fill=(236, 232, 214)); d.polygon([(px+3, b+wh-10-(k*7+i*5) % 16), (px+7, b+wh-21-(k*7+i*5) % 16), (px+12, b+wh-10-(k*7+i*5) % 16)], fill=(206, 96, 40))
    if id == "timo":
        for q in range(4): d.rectangle((4, top-20+q*fh, W-4, top-12+q*fh), fill=(146, 112, 70))
        for q in (8, 136, 262, W-14): d.rectangle((q, top-70, q+6, H), fill=(150, 154, 156))
        for q in range(3): d.line([(14, top+q*fh+100), (136, top+q*fh-12)], fill=(130, 134, 138), width=3)
        d.rectangle((150, top-62, 250, top-24), fill=(204, 120, 34)); d.text((200, top-43), "BRANDT", font=font(20), fill=(30, 26, 22), anchor="mm")
    if id == "gustav": d.polygon([(224, H-10), (388, H-10), (366, H-48), (244, H-48)], fill=(84, 56, 40)); d.line([(300, H-48), (380, H-190)], fill=(150, 130, 90), width=3); d.line([(380, H-190), (386, H-70)], fill=(170, 170, 170), width=1)
    if id == "wanda":
        for q in range(9): d.polygon([(m+q*40, H-dh-14), (m+q*40+40, H-dh-14), (m+q*40+44, H-dh+18), (m+q*40+2, H-dh+18)], fill=((172, 58, 46) if q % 2 else (222, 212, 186)) if not dark else ((92, 40, 36) if q % 2 else (112, 106, 94)))
        for q in range(3):
            d.rectangle((34+q*40, H-34, 70+q*40, H-6), fill=(116, 84, 52))
            for k in range(5): d.ellipse((36+q*40+k*6, H-44, 46+q*40+k*6, H-32), fill=[(170, 40, 36), (196, 150, 50), (90, 130, 50)][q] if not dark else (54, 44, 34))
    if id == "paketbotin":
        for q, h in ((40, 40), (78, 28), (56, 64)): d.rectangle((q, H-h-4 if q != 56 else H-70, q+36, H-4 if q != 56 else H-44), fill=(158, 118, 72), outline=(98, 70, 42)); d.line([(q+18, H-h if q != 56 else H-70), (q+18, H-6 if q != 56 else H-46)], fill=(206, 184, 140), width=3)
    if id == "musiker":
        for q in range(4): px = 44+q*34 if q < 2 else 270+(q-2)*40; d.rectangle((px, H-78, px+28, H-38), fill=[(196, 60, 50), (210, 196, 150), (80, 120, 150), (206, 160, 60)][q]); d.line([(px+5, H-66), (px+23, H-66)], fill=(20, 20, 20), width=4); d.line([(px+5, H-54), (px+18, H-54)], fill=(20, 20, 20), width=3)
    if id == "studentin":
        for q in range(90): a = q*2.4; r_ = np.random.default_rng(q); px, py = 26+r_.random()*110, H-r_.random()**1.5*330; d.ellipse((px-9, py-7, px+9, py+7), fill=(44, 62, 36) if q % 3 else (62, 84, 46))
    if id == "rosa" and not dark: a, b = wins[0][:2]; silhouette(d, a+ww//2, b+wh, wh*.8, (150, 60, 80))
    if id == "braut": d.line([(dx-60, H-dh-22), (dx, H-dh-4), (dx+60, H-dh-22)], fill=(232, 228, 220) if not dark else (110, 104, 100), width=7); d.ellipse((dx-12, H-dh-16, dx+12, H-dh+6), fill=(236, 230, 222) if not dark else (100, 94, 90))
    if id == "wanderer":
        for s in (-1, 1):
            d.line([(W//2, top-18), (W//2+s*34, top-48)], fill=(214, 200, 164), width=5); d.line([(W//2+s*18, top-34), (W//2+s*14, top-56)], fill=(214, 200, 164), width=4); d.line([(W//2+s*28, top-43), (W//2+s*46, top-42)], fill=(214, 200, 164), width=4)
        for q in range(5):
            for k in range(6-q): d.ellipse((28+k*15+q*7, H-18-q*13, 42+k*15+q*7, H-4-q*13), fill=(136, 100, 62), outline=(70, 50, 32))
    if id == "nadja": d.rectangle((W-74, top+14, W-38, top+50), fill=(236, 234, 228)); d.rectangle((W-60, top+19, W-52, top+45), fill=(200, 36, 34)); d.rectangle((W-69, top+28, W-43, top+36), fill=(200, 36, 34))
    if id == "tourist":
        for q in range(ax_n := 7): d.polygon([(m+q*52, top+6), (m+q*52+30, top+6), (m+q*52+15, top+30)], fill=[(190, 60, 50), (216, 190, 90), (70, 120, 150)][q % 3] if not dark else (70, 66, 60))

def misc():
    os.makedirs(f"{ROOT}/world", exist_ok=True)
    def done(im, n, amb=1.):
        a = np.asarray(im, F)/255; al = a[..., 3:] > .5; Image.fromarray((np.concatenate([dither(np.clip(a[..., :3]*amb, 0, 1))*al, al], -1)*255).astype(np.uint8), "RGBA").save(f"{ROOT}/world/{n}.png")
    def new(w, h): im = Image.new("RGBA", (w, h), (0, 0, 0, 0)); return im, ImageDraw.Draw(im)
    for n, c, s in (("taxi", (196, 160, 44), "TAXI"), ("van", (150, 98, 40), "PAKET"), ("truck", (26, 26, 30), "A")):
        im, d = new(420, 220); big = n != "taxi"; ro = 40 if big else 72
        d.rounded_rectangle((14, 108, 406, 184), 18, fill=c); d.polygon([(70, 112), (110, ro), (300 if not big else 392, ro), (356 if not big else 398, 112)] if not big else [(24, 112), (70, ro), (400, ro), (404, 112)], fill=c); g = (96, 112, 124)
        d.polygon([(88, 108), (120, 82), (196, 82), (196, 108)] if not big else [(38, 108), (76, 54), (128, 54), (128, 108)], fill=g); (d.polygon([(206, 108), (206, 82), (292, 82), (330, 108)], fill=g) if not big else d.text((268, 104), s, font=font(52 if n == "van" else 80), fill=(236, 226, 200) if n == "van" else (172, 28, 26), anchor="mm"))
        if not big: d.rectangle((176, 54, 236, 73), fill=(240, 226, 150)); d.text((206, 64), s, font=font(16), fill=(20, 20, 20), anchor="mm"); [d.rectangle((60+k*14, 138, 67+k*14, 146), fill=(24, 24, 24)) for k in range(20)]
        d.rectangle((14, 128, 30, 142), fill=(255, 238, 170)); d.rectangle((392, 128, 406, 142), fill=(206, 40, 34)); d.rectangle((14, 168, 406, 184), fill=(28, 28, 30))
        for x in (92, 326): d.ellipse((x-34, 150, x+34, 218), fill=(18, 18, 20)); d.ellipse((x-16, 168, x+16, 200), fill=(110, 112, 116))
        done(im, n, .62)
    im, d = new(300, 300); c = (206, 160, 142)      # Gisela sitzt
    d.ellipse((84, 130, 216, 290), fill=c); d.ellipse((102, 110, 198, 220), fill=c); d.ellipse((98, 46, 202, 136), fill=c); d.polygon([(100, 90), (70, 4), (142, 56)], fill=c); d.polygon([(200, 90), (230, 4), (158, 56)], fill=c); d.polygon([(100, 74), (82, 24), (126, 58)], fill=(168, 100, 92)); d.polygon([(200, 74), (218, 24), (174, 58)], fill=(168, 100, 92))
    for s in (-1, 1): d.ellipse((150+s*24-15, 80, 150+s*24+15, 104), fill=(188, 200, 110)); d.ellipse((150+s*24-4, 80, 150+s*24+4, 104), fill=(10, 8, 8)); d.rounded_rectangle((150+s*24-13, 196, 150+s*24+13, 290), 12, fill=mul(c, .92))
    d.polygon([(142, 108), (158, 108), (150, 116)], fill=(150, 70, 70)); d.line([(150, 116), (150, 124)], fill=(110, 60, 56), width=3)
    for q in range(5): d.arc((108+q*2, 58+q*7, 192-q*2, 100+q*9), 200, 340, fill=mul(c, .74), width=2); d.arc((104, 140+q*18, 196, 190+q*18), 20, 160, fill=mul(c, .8), width=2)
    d.arc((190, 210, 290, 296), 300, 170, fill=c, width=13); a = np.asarray(im).astype(F); a[..., :3] *= (1.12-.6*np.abs(np.linspace(-.8, 1, 300))[None, :, None]); done(Image.fromarray(np.clip(a, 0, 255).astype(np.uint8), "RGBA"), "gisela", .95)
    im, d = new(300, 300); d.ellipse((90, 110, 210, 290), fill=(70, 44, 34)); d.rectangle((92, 140, 208, 270), fill=(74, 46, 36))      # Feuertonne
    for y in (150, 200, 250): d.line([(92, y), (208, y)], fill=(40, 26, 22), width=5)
    for q in range(9): x = 98+q*13; h = 40+(q*37 % 60); d.polygon([(x-14, 140), (x+(q % 3-1)*8, 140-h), (x+14, 140)], fill=[(238, 120, 34), (250, 190, 70), (206, 70, 26)][q % 3])
    done(im, "barrel")
    im, d = new(256, 512)      # Rauchsäule
    for q in range(70): r_ = np.random.default_rng(q); y = 510-q*7.2; x = 90+q*1.5+r_.random()*34; s = 14+q*.75; g = 34+int(r_.random()*22); d.ellipse((x-s, y-s, x+s, y+s), fill=(g, g, g+5, 255))
    done(im, "smoke")
    im, d = new(480, 480)      # der Zettel und die Pistole
    d.polygon([(40, 90), (330, 40), (372, 330), (80, 384)], fill=(222, 212, 182)); [d.line([(84+k*4, 130+k*30), (300+k*4, 94+k*30)], fill=(60, 54, 60), width=5) for k in range(6)]; d.ellipse((250, 250, 330, 330), outline=(172, 28, 26), width=8); d.text((290, 290), "A", font=font(44), fill=(172, 28, 26), anchor="mm")
    d.polygon([(180, 350), (440, 316), (446, 352), (300, 376), (292, 392), (270, 380), (246, 388), (270, 462), (214, 470), (184, 392)], fill=(50, 52, 58)); d.ellipse((276, 334, 326, 382), fill=(82, 84, 92)); d.polygon([(200, 392), (240, 388), (262, 458), (220, 464)], fill=(92, 58, 38)); done(im, "note_gun")
    im, d = new(480, 480)      # Falschgeld: Scheine und nasse Blätter
    for q in range(6):
        t = Image.new("RGBA", (480, 480), (0, 0, 0, 0)); e = ImageDraw.Draw(t)
        if q % 2 == 0: e.rectangle((110, 180, 370, 300), fill=(120+q*9, 140, 104), outline=(60, 76, 54), width=5); e.ellipse((200, 196, 280, 284), fill=(168, 176, 140)); e.text((144, 240), "10", font=font(36), fill=(50, 66, 46), anchor="mm")
        else: e.polygon([(120, 240), (190, 170), (290, 176), (360, 246), (280, 300), (180, 296)], fill=(118, 74+q*8, 34)); e.line([(120, 240), (360, 246)], fill=(70, 40, 20), width=6); [e.line([(150+k*42, 241), (176+k*42, 190+k*4)], fill=(70, 40, 20), width=4) for k in range(5)]
        im.alpha_composite(t.rotate(q*37-60, center=(240, 240)), (0, 0)) if q < 1 else im.alpha_composite(t.rotate(q*37-60, center=(240, 240), translate=((q % 3-1)*55, (q-3)*34)))
    done(im, "money")
if __name__ == "__main__":
    ids = [a for a in sys.argv[1:] if a in HOUSES] or list(HOUSES)
    with Pool(max(1, (os.cpu_count() or 4)//2)) as p: print(len(p.map(build, [(i, s) for i in ids for s in (("lit", "cold", "dark") if i not in EMPTY else ("cold",) if i == "ruth" else ("empty",))])))
    misc()
