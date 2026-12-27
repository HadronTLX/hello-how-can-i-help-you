"""Produkte + Ladeneinrichtung als PNG.  python art_source/props.py"""
import os, sys, numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter
from people import dither, OUT as PEOPLE_OUT
ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "Assets", "textures")
rng = np.random.default_rng(7)
def font(s, b=True): return ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", s)

def noise(h, w, cells, seed=0):
    r = np.random.default_rng(seed); out = np.zeros((h, w))
    for i, c in enumerate(cells):
        n = Image.fromarray((r.random((max(2, h*c//max(h, w)+2), max(2, w*c//max(h, w)+2)))*255).astype(np.uint8)).resize((w, h), Image.BICUBIC)
        out += np.asarray(n)/255/(1.7**i)
    return (out-out.min())/(out.max()-out.min())

def save(arr, path):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    Image.fromarray((np.clip(arr, 0, 1)*255).astype(np.uint8)).save(path)

def finish(im, size, path, grime=.22, seed=1, levels=13, sat=.8):
    im = im.resize(size, Image.LANCZOS); a = np.asarray(im).astype(float)/255
    rgb, al = a[..., :3], (a[..., 3:] > .5).astype(float)
    rgb = rgb*(1-grime*noise(size[1], size[0], (5, 11, 40), seed)[..., None])
    g = rgb.mean(-1, keepdims=True); rgb = g+(rgb-g)*sat
    save(np.concatenate([dither(rgb.astype(np.float32), levels)*al, al], -1), path)

# ---------------------------------------------------------------- Produkte
S = 480
def base(): 
    im = Image.new("RGBA", (S, S), (0, 0, 0, 0)); return im, ImageDraw.Draw(im)
def shade(im, kind="cyl"):
    a = np.asarray(im).astype(float); xs = np.where(a[..., 3].max(0) > 0)[0]; l, r = xs[0], xs[-1]
    t = np.clip((np.arange(S)-l)/max(1, r-l), 0, 1)
    k = (.34+.95*np.exp(-((t-.34)/.3)**2)-.22*t) if kind == "cyl" else (1.08-.42*t)
    a[..., :3] = np.clip(a[..., :3]*k[None, :, None], 0, 255); return Image.fromarray(a.astype(np.uint8))
def text(d, xy, s, size, fill): d.multiline_text(xy, s, font=font(size), fill=fill, anchor="mm", align="center", spacing=2)

def can(col, lab, s, fg=(240,232,210), w=190, h=290, sz=44):
    im, d = base(); x = (S-w)//2; y = S-h-10
    d.rounded_rectangle((x, y, x+w, S-10), 22, fill=(150,150,146)); d.rectangle((x, y+34, x+w, S-42), fill=col)
    d.rectangle((x, y+h*.32, x+w, y+h*.70), fill=lab); text(d, (S//2, y+h*.51), s, sz, fg)
    im = shade(im); ImageDraw.Draw(im).ellipse((x+4, y-16, x+w-4, y+26), fill=(176,176,170), outline=(60,60,60), width=5); return im
def bottle(col, lab, s, capc=(180,40,40), fg=(30,26,24), w=160, h=420, sz=36, neck=52):
    im, d = base(); x = (S-w)//2; y = S-h-10; c = S//2
    d.rounded_rectangle((x, y+h*.34, x+w, S-10), 26, fill=col)
    d.polygon([(c-neck/2, y+h*.12), (c+neck/2, y+h*.12), (x+w-2, y+h*.42), (x+2, y+h*.42)], fill=col)
    d.rectangle((c-neck/2, y+20, c+neck/2, y+h*.2), fill=col); d.rectangle((c-neck/2-5, y, c+neck/2+5, y+42), fill=capc)
    d.rectangle((x, y+h*.52, x+w, y+h*.82), fill=lab); text(d, (c, y+h*.67), s, sz, fg); return shade(im)
def box(col, s, fg=(240,232,210), w=250, h=330, sz=44, stripe=None, art=None):
    im, d = base(); x = (S-w)//2-20; y = S-h-10
    d.polygon([(x+w, y), (x+w+46, y-28), (x+w+46, S-44), (x+w, S-10)], fill=tuple(int(c*.45) for c in col))
    d.polygon([(x, y), (x+46, y-28), (x+w+46, y-28), (x+w, y)], fill=tuple(min(255, int(c*1.2)) for c in col))
    d.rectangle((x, y, x+w, S-10), fill=col)
    if stripe: d.rectangle((x, y+h*.62, x+w, y+h*.74), fill=stripe)
    text(d, (x+w//2, y+h*(.36 if art else .42)), s, sz, fg)
    if art: art(d, x+w//2, y+h*.7)
    return shade(im, "flat")
def tray(content, w=390, h=170, col=(34,34,36)):
    im, d = base(); x = (S-w)//2; y = S-h-10
    d.polygon([(x+30, y), (x+w-30, y), (x+w, S-34), (x+w-16, S-10), (x+16, S-10), (x, S-34)], fill=col); content(d, x, y, w, h); return im
def tube(col, s, fg, capc):
    im, d = base(); d.polygon([(130, 40), (350, 40), (310, 380), (170, 380)], fill=col); d.rectangle((126, 30, 354, 62), fill=tuple(int(c*.75) for c in col))
    d.rounded_rectangle((180, 378, 300, 470), 10, fill=capc); 
    t = Image.new("RGBA", (330, 110), (0,0,0,0)); ImageDraw.Draw(t).text((165, 55), s, font=font(48), fill=fg, anchor="mm"); t = t.rotate(90, expand=True); im.alpha_composite(t, (186, 50)); return shade(im)

def d_sushi(d, x, y, w, h):
    for i in range(4):
        cx = x+78+i*78; d.ellipse((cx-36, y+34, cx+36, y+104), fill=(24,34,28)); d.ellipse((cx-28, y+40, cx+28, y+96), fill=(230,226,212)); d.ellipse((cx-12, y+54, cx+14, y+82), fill=(214,96,64))
def d_mett(d, x, y, w, h):
    r = np.random.default_rng(3)
    for _ in range(330):
        px, py = x+50+r.random()*(w-100), y+18+r.random()*(h-70); c = r.random()
        d.ellipse((px-12, py-8, px+12, py+8), fill=(150+int(60*c), 44+int(50*c), 46+int(44*c)))
    d.rectangle((x+110, y+86, x+280, y+136), fill=(236,226,190)); text(d, (x+195, y+111), "METT", 40, (120,20,20))
def d_leber(d, x, y, w, h):
    d.ellipse((x+40, y+6, x+w-60, y+h-34), fill=(84,20,24)); d.ellipse((x+150, y+20, x+w-34, y+h-20), fill=(108,28,30)); d.arc((x+70, y+20, x+260, y+110), 200, 320, fill=(170,80,80), width=8)
    d.line((x+20, y+h-26, x+w-20, y+h-26), fill=(120,14,16), width=12)
def d_broetchen(d, x, y, w, h): pass
def breads():
    im, d = base()
    for cx, cy in ((150, 370), (330, 372), (240, 300)):
        d.ellipse((cx-110, cy-76, cx+110, cy+92), fill=(150,92,42)); d.ellipse((cx-96, cy-72, cx+90, cy+60), fill=(196,134,66)); d.arc((cx-70, cy-50, cx+70, cy+60), 200, 335, fill=(236,196,126), width=16)
    return im
def loaf():
    im, d = base(); d.rounded_rectangle((40, 230, 440, 470), 90, fill=(120,70,34)); d.rounded_rectangle((52, 222, 428, 420), 80, fill=(166,104,50))
    for i in range(4): d.line((110+i*80, 250, 150+i*80, 350), fill=(224,180,110), width=16)
    return im
def eggs():
    im, d = base(); 
    for r_ in range(2):
        for i in range(4): cx = 96+i*96; cy = 330+r_*44; d.ellipse((cx-44, cy-70, cx+44, cy+50), fill=(216-10*r_, 184-10*r_, 150))
    d.rectangle((36, 380, 444, 470), fill=(110,112,104)); 
    for i in range(5): d.line((36+i*102, 380, 36+i*102, 470), fill=(74,76,70), width=8)
    return im
def apples():
    im, d = base()
    for cx, cy, c in ((140, 372, (150,40,34)), (338, 374, (132,120,44)), (240, 290, (170,52,40))):
        d.ellipse((cx-96, cy-90, cx+96, cy+96), fill=c); d.ellipse((cx-60, cy-64, cx-16, cy-22), fill=tuple(min(255, v+70) for v in c)); d.line((cx, cy-80, cx+12, cy-124), fill=(50,34,20), width=11)
    return im
def newspaper():
    im, d = base(); d.polygon([(40, 170), (400, 130), (446, 430), (80, 470)], fill=(196,190,170)); d.polygon([(40, 170), (80, 470), (62, 462), (26, 180)], fill=(120,116,100))
    t = Image.new("RGBA", (330, 250), (0,0,0,0)); q = ImageDraw.Draw(t); q.text((165, 30), "TAGBLATT", font=font(56), fill=(24,22,20), anchor="mm"); q.rectangle((6, 72, 150, 180), fill=(60,58,54))
    for i in range(9): q.line((166, 80+i*18, 322, 80+i*18), fill=(90,86,78), width=5)
    for i in range(3): q.line((6, 196+i*18, 322, 196+i*18), fill=(90,86,78), width=5)
    im.alpha_composite(t.rotate(6.5, expand=True), (66, 156)); return im
def candle():
    im, d = base()
    for cx, h in ((130, 260), (240, 330), (350, 220)):
        d.rectangle((cx-40, S-10-h, cx+40, S-10), fill=(206,196,164)); d.rectangle((cx+14, S-10-h, cx+40, S-10), fill=(146,136,110)); d.line((cx, S-10-h, cx, S-40-h), fill=(30,24,20), width=8)
    d.rectangle((84, 350, 396, 420), fill=(120,28,28)); text(d, (240, 385), "KERZEN", 50, (236,220,180)); return im
def batteries():
    im, d = base(); d.rectangle((90, 90, 390, 470), fill=(40,60,54)); text(d, (240, 140), "DAUER+", 56, (230,200,70))
    for i in range(4): x = 112+i*66; d.rectangle((x+14, 190, x+40, 206), fill=(180,180,176)); d.rectangle((x, 204, x+54, 440), fill=(28,28,30)); d.rectangle((x, 204, x+54, 274), fill=(196,140,40)); d.line((x+12, 210, x+12, 436), fill=(150,150,140), width=6)
    return im
def beanie():
    im, d = base(); d.pieslice((70, 120, 410, 560), 180, 360, fill=(74,68,84))
    for i in range(12): d.line((84+i*28, 340, 150+i*16, 150), fill=(54,50,62), width=8)
    d.rounded_rectangle((54, 326, 426, 440), 26, fill=(96,90,108)); 
    for i in range(18): d.line((66+i*21, 332, 66+i*21, 434), fill=(70,64,80), width=6)
    d.rectangle((300, 420, 370, 470), fill=(220,210,170)); text(d, (335, 446), "9,-", 34, (150,20,20)); return im
def shades():
    im, d = base(); d.line((40, 270, 440, 270), fill=(20,20,22), width=22); d.ellipse((44, 250, 226, 420), fill=(18,18,22)); d.ellipse((254, 250, 436, 420), fill=(18,18,22))
    for x in (90, 300): d.line((x, 380, x+70, 290), fill=(110,140,146), width=16)
    d.rectangle((330, 200, 400, 256), fill=(220,210,170)); return im
def glue():
    im, d = base(); d.rectangle((110, 60, 370, 470), fill=(196,170,40)); d.polygon([(110, 60), (370, 60), (370, 150), (110, 190)], fill=(160,30,26)); text(d, (240, 112), "SEKUNDEN", 44, (250,240,220))
    d.rounded_rectangle((180, 260, 300, 440), 18, fill=(230,226,214)); d.polygon([(210, 260), (270, 260), (246, 200), (234, 200)], fill=(170,30,26)); text(d, (240, 350), "FIX", 52, (20,20,20)); return shade(im, "flat")
def plaster():
    def art(d, x, y): d.rounded_rectangle((x-90, y-26, x+90, y+26), 26, fill=(206,160,120)); d.rectangle((x-30, y-26, x+30, y+26), fill=(226,190,154))
    return box((206,204,194), "PFLASTER", (150,30,30), 300, 230, 46, art=art)
def cat():
    def art(d, x, y): d.ellipse((x-40, y-34, x+40, y+36), fill=(24,22,24)); d.polygon([(x-40, y-6), (x-34, y-60), (x-6, y-28)], fill=(24,22,24)); d.polygon([(x+40, y-6), (x+34, y-60), (x+6, y-28)], fill=(24,22,24)); d.ellipse((x-24, y-12, x-8, y+6), fill=(220,200,60)); d.ellipse((x+8, y-12, x+24, y+6), fill=(220,200,60))
    return box((130,70,90), "MIEZ", art=art, sz=64)
def hairdye():
    def art(d, x, y): d.ellipse((x-60, y-66, x+60, y+66), fill=(70,42,24)); d.ellipse((x-34, y-38, x+34, y+52), fill=(212,172,146))
    return box((168,132,110), "GLORIA\nBraun", (50,26,18), 220, 380, 48, art=art)
def tape():
    im, d = base(); d.ellipse((60, 130, 420, 470), fill=(120,122,120)); d.ellipse((90, 150, 390, 440), fill=(150,152,150)); d.ellipse((160, 214, 320, 372), fill=(120,86,52)); d.ellipse((182, 232, 300, 354), fill=(0,0,0,0)); return im
def cheese():
    im, d = base(); d.polygon([(40, 330), (420, 210), (440, 300), (440, 440), (40, 440)], fill=(206,158,52)); d.polygon([(40, 330), (420, 210), (440, 300)], fill=(234,196,96))
    for x, y, r in ((130, 390, 24), (230, 360, 32), (330, 400, 26), (390, 340, 18)): d.ellipse((x-r, y-r, x+r, y+r), fill=(160,112,30))
    return im
def choco(): return box((86,36,28), "ZART\nBITTER", (214,176,90), 190, 380, 44, stripe=(196,150,60))

PRODUCTS = {
 "sushi": lambda: tray(d_sushi), "dietcola": lambda: can((178,180,178), (150,30,34), "DIET\nCOLA"), "broetchen": breads, "mett": lambda: tray(d_mett, col=(200,196,184)),
 "osaft": lambda: bottle((214,120,30), (240,214,120), "ORANGE", (40,110,60)), "zahnpasta": lambda: tube((196,206,210), "Weissblitz", (30,70,120), (40,90,140)),
 "kaffee": lambda: can((70,44,30), (190,160,110), "KAFFEE\nschwarz", (40,22,14), sz=36), "tabak": lambda: box((60,74,52), "TABAK", (220,190,110), 230, 250, 56, stripe=(20,20,20)),
 "bier": lambda: bottle((74,48,22), (204,180,110), "BIER", (190,160,60), sz=52), "katzenfutter": cat, "milch": lambda: box((200,204,206), "MILCH", (40,70,130), 200, 390, 58, stripe=(60,90,150)),
 "brot": loaf, "kaese": cheese, "eier": eggs, "aepfel": apples, "nudeln": lambda: box((52,70,120), "NUDELN", (236,206,100), 210, 390, 46, stripe=(222,180,80)),
 "tomatensosse": lambda: bottle((150,34,24), (230,214,170), "SUGO", (190,190,180), w=210, h=330, sz=50, neck=130), "schokolade": choco, "zeitung": newspaper,
 "wasser": lambda: bottle((118,150,164), (206,220,224), "QUELL", (60,100,160), sz=42), "haarfarbe": hairdye, "muetze": beanie, "kleber": glue,
 "lotion": lambda: bottle((206,180,186), (244,232,226), "HAUT\nMILCH", (150,110,120), w=200, h=370, sz=42, neck=70), "pflaster": plaster, "sonnenbrille": shades,
 "augentropfen": lambda: bottle((190,206,210), (90,140,170), "AUGEN\nTROPFEN", (230,230,226), (240,240,236), 180, 280, 32, 40), "deo": lambda: can((44,54,66), (70,120,130), "ARKTIS\nDEO", w=130, h=380, sz=32),
 "salz": lambda: box((60,90,130), "SALZ", (236,236,230), 210, 330, 64, stripe=(230,230,226)), "kerzen": candle, "batterien": batteries, "leber": lambda: tray(d_leber, col=(206,202,192)),
 "volta": lambda: can((26,26,30), (196,214,40), "VOLTA", (18,18,20), w=150, h=340, sz=44), "koingstrong": lambda: can((22,22,26), (40,46,40), "KOING\nSTRONG", (150,240,60), w=156, h=350, sz=33), "bepsi": lambda: can((30,62,150), (214,216,220), "BEPSI", (170,30,40), w=180, h=290, sz=50), "suppe": lambda: can((170,60,40), (232,214,170), "SUPPE", (120,30,20), w=220, h=270, sz=52),
 "tee": lambda: box((82,108,70), "KRÄUTER\nTEE", (230,220,180), 270, 240, 46, stripe=(180,160,90)), "klebeband": tape,
}
imgs = {}
def products():
    for i, (k, f) in enumerate(PRODUCTS.items()):
        im = f(); imgs[k] = im
        finish(im, (112, 112), f"{ROOT}/products/{k}.png", seed=i+3, grime=.3)

# ---------------------------------------------------------------- Laden
def rgbimg(a): return Image.fromarray((np.clip(a, 0, 1)*255).astype(np.uint8)).convert("RGBA")
def room():
    # Rueckwand: Fliesen unten, vergilbte Tapete oben, Wasserflecken
    h, w = 420, 800
    y = np.arange(h)[:, None]; x = np.arange(w)[None, :]
    n = noise(h, w, (4, 9, 30, 120), 5)
    a = np.ones((h, w, 3))*np.array([.44, .46, .34]); a *= (1+.08*((x//22) % 2))[..., None]
    low = (y > 250); tile = np.ones((h, w, 3))*np.array([.40, .47, .44])
    tile *= np.where((x % 34 < 2) | ((y-250) % 34 < 2), .45, 1.)[..., None]
    a = np.where(low[..., None], tile, a); a[250:256] = .12
    st = noise(h, w, (6, 14), 9); a *= np.where(st > .66, .72, 1)[..., None]
    dr = np.asarray(Image.fromarray((rng.random((3, 120))*255).astype(np.uint8)).resize((w, h), Image.BICUBIC))/255
    a *= (1-.35*np.clip(dr-.55, 0, 1)*2)[..., None]; a *= (.5+.7*n)[..., None]
    finish(rgbimg(a), (w, h), f"{ROOT}/shop/wall.png", 0)
    # Boden
    h, w = 400, 400; y = np.arange(h)[:, None]; x = np.arange(w)[None, :]
    a = np.where(((x//50+y//50) % 2)[..., None] == 0, np.array([.36, .35, .3]), np.array([.16, .18, .17]))*(.5+.7*noise(h, w, (5, 20, 90), 2))[..., None]
    a[(x % 50 < 2).repeat(h, 0) | (y % 50 < 2).repeat(w, 1)] *= .4
    finish(rgbimg(a), (w, h), f"{ROOT}/shop/floor.png", 0)
    a = np.ones((300, 400, 3))*np.array([.3, .31, .27])*(.4+.7*noise(300, 400, (6, 30), 8))[..., None]; a[::50] *= .3; a[:, ::50] *= .3
    finish(rgbimg(a), (400, 300), f"{ROOT}/shop/ceiling.png", 0)
    # Theke
    h, w = 260, 800; y = np.arange(h)[:, None]; x = np.arange(w)[None, :]
    g = np.sin((y+22*noise(h, w, (3, 7), 4))*.8)*.5+.5
    a = np.array([.40, .25, .15])*(.55+.35*g+.4*noise(h, w, (8, 40, 160), 6))[..., None]
    for _ in range(60):
        px, py, l = rng.integers(0, w-60), rng.integers(0, h), rng.integers(10, 60); a[py, px:px+l] *= .5
    a[:10] *= .35; a[10:14] *= 1.7
    im = rgbimg(a); d = ImageDraw.Draw(im, "RGBA"); d.ellipse((500, 120, 560, 180), outline=(20,10,6,120), width=5)
    finish(im, (w, h), f"{ROOT}/shop/counter.png", 0)

def shelf(name, w, rows, keys, seed):
    r = np.random.default_rng(seed); rh = 104; h = rows*rh+16
    im = Image.new("RGBA", (w, h), (30, 27, 24, 255)); d = ImageDraw.Draw(im)
    for row in range(rows):
        y0 = 8+row*rh; d.rectangle((8, y0, w-8, y0+rh-12), fill=(18, 17, 16)); x = 14; 
        while x < w-76:
            k = keys[r.integers(len(keys))]; q = imgs[k].resize((74, 74), Image.LANCZOS)
            for _ in range(int(r.integers(1, 4))):
                if x > w-84: break
                if r.random() > .13: im.alpha_composite(q, (int(x), y0+rh-12-73))
                x += 50+r.integers(0, 8)
            x += r.integers(0, 14)
        d.rectangle((0, y0+rh-12, w, y0+rh), fill=(96, 62, 36)); d.rectangle((0, y0+rh-12, w, y0+rh-9), fill=(140, 94, 56))
        for i in range(5): px = 30+i*(w-60)//5+int(r.integers(0, 20)); d.rectangle((px, y0+rh-10, px+30, y0+rh-1), fill=(208, 198, 160))
    for px in (0, w-10): d.rectangle((px, 0, px+10, h), fill=(110, 58, 34))
    finish(im, (w, h), f"{ROOT}/shop/{name}.png", .32, seed, sat=.75)

def door():
    im = Image.new("RGBA", (240, 420), (44, 48, 46, 255)); d = ImageDraw.Draw(im); d.rectangle((12, 12, 228, 420), fill=(74, 40, 32)); d.rectangle((34, 36, 206, 300), fill=(8, 12, 18))
    for i in range(5): d.line((34, 90+i*46, 206, 60+i*46), fill=(18, 26, 34), width=6)
    d.ellipse((150, 60, 176, 86), fill=(150, 150, 120)); d.rectangle((60, 190, 180, 236), fill=(196, 186, 150)); d.text((120, 213), "OFFEN", font=font(30), fill=(120, 24, 20), anchor="mm")
    d.rectangle((196, 310, 216, 350), fill=(150, 130, 70)); finish(im, (240, 420), f"{ROOT}/shop/door.png", .5, 12)

def register():
    im = Image.new("RGBA", (900, 1000), (0,0,0,0)); d = ImageDraw.Draw(im)
    d.rectangle((250, 250, 300, 420), fill=(60,58,54)); d.rectangle((560, 250, 610, 420), fill=(48,46,44))
    d.polygon([(150, 60), (760, 96), (740, 290), (140, 262)], fill=(74,72,66)); d.polygon([(180, 90), (730, 120), (714, 262), (172, 236)], fill=(8,22,14))
    d.polygon([(90, 400), (820, 470), (870, 1000), (30, 1000)], fill=(122,112,92)); d.polygon([(90, 400), (820, 470), (826, 520), (84, 452)], fill=(166,154,128))
    for r_ in range(5):
        for c in range(6):
            x = 170+c*102-r_*7; y = 540+r_*84+c*9; col = (190,182,160) if c < 4 else ((150,44,36) if c == 5 else (60,96,84))
            d.ellipse((x-34, y-22, x+38, y+36), fill=(48,42,34)); d.ellipse((x-34, y-30, x+34, y+24), fill=col); d.text((x, y-3), "789+C%456-E*123=SA0,.#OK<>"[(r_*6+c) % 26], font=font(30), fill=(20,18,16), anchor="mm")
    finish(im, (360, 400), f"{ROOT}/shop/register.png", .4, 14)

def tv():
    im = Image.new("RGBA", (800, 640), (0,0,0,0)); d = ImageDraw.Draw(im)
    d.line((400, 60, 250, 0), fill=(90,90,86), width=8); d.line((400, 60, 560, 4), fill=(90,90,86), width=8)
    d.rounded_rectangle((10, 50, 790, 620), 46, fill=(62,54,46)); d.rounded_rectangle((26, 64, 774, 600), 40, fill=(84,72,58)); d.rounded_rectangle((52, 88, 640, 576), 50, fill=(16,15,15))
    for y in (150, 250): d.ellipse((668, y, 748, y+80), fill=(30,28,26)); d.line((708, y+40, 734, y+18), fill=(180,170,150), width=8)
    for i in range(9): d.line((668, 380+i*20, 750, 380+i*20), fill=(34,30,26), width=9)
    finish(im, (400, 320), f"{ROOT}/shop/tv.png", .35, 15)
def lamp():
    im = Image.new("RGBA", (400, 60), (0,0,0,0)); d = ImageDraw.Draw(im); d.rectangle((0, 0, 400, 26), fill=(70,70,66)); d.rounded_rectangle((14, 18, 386, 50), 14, fill=(236,240,214)); finish(im, (400, 60), f"{ROOT}/shop/lamp.png", .1, 3)

# ---------------------------------------------------------------- Fernsehbilder
def screens():
    w, h = 320, 240
    def bg(c1, c2, seed):
        y = np.linspace(0, 1, h)[:, None, None]; a = np.array(c1)*(1-y)+np.array(c2)*y; a = np.broadcast_to(a, (h, w, 3))*(.7+.5*noise(h, w, (4, 12), seed))[..., None]; return rgbimg(a)
    def out(im, n):
        a = np.asarray(im.convert("RGB")).astype(float)/255; a *= np.where(np.arange(h) % 3 == 0, .78, 1.05)[:, None, None]
        save(dither(a.astype(np.float32), 11), f"{ROOT}/tv/{n}.png")
    for n, var, c in (("news", "base", (.10,.2,.32)), ("news_wrong", "eyes", (.10,.2,.32)), ("news_true", "true", (.3,.04,.04))):
        im = bg(c, tuple(k*.4 for k in c), 21); p = Image.open(f"{PEOPLE_OUT}/sprecherin_{var}.png").convert("RGBA").crop((0, 0, 300, 380)).resize((190, 240), Image.NEAREST); im.alpha_composite(p, (30, 8)); 
        d = ImageDraw.Draw(im); d.rectangle((206, 26, 304, 96), fill=(170,30,30)); d.text((255, 61), "NEWS", font=font(32), fill=(240,236,220), anchor="mm"); out(im, n)
    for i, (k, t, c) in enumerate((("volta","WACH.\nIMMER.",(.5,.55,.08)), ("koingstrong","KOING!\nSTRONG!",(.16,.42,.10)), ("mett","SO FRISCH!",(.55,.16,.12)), ("haarfarbe","SEI WIEDER\nDU.",(.45,.28,.2)), ("zahnpasta","LÄCHELN!",(.2,.42,.6)), ("lotion","WIE NEUE\nHAUT",(.6,.36,.42)), ("sonnenbrille","SEHEN IST\nALLES",(.6,.45,.1)), ("deo","RIECH NACH\nMENSCH",(.12,.4,.44)))):
        im = bg(c, tuple(v*.35 for v in c), 30+i); d = ImageDraw.Draw(im); cx, cy = 100, 124
        d.polygon([(cx+np.cos(a)*(96 if j % 2 else 70), cy+np.sin(a)*(96 if j % 2 else 70)) for j, a in enumerate(np.linspace(0, 2*np.pi, 32, endpoint=False))], fill=(230,206,90))
        im.alpha_composite(imgs[k].resize((130, 130), Image.LANCZOS), (35, 54)); d.multiline_text((250, 110), t, font=font(19), fill=(250,244,220), anchor="mm", align="center"); out(im, "ad_"+k)
    r = np.random.default_rng(1)
    for i in range(3): out(rgbimg(np.repeat(np.repeat(r.random((h//2, w//2, 1)), 2, 0), 2, 1).repeat(3, 2)*.7), f"static{i}")
    im = bg((.14,.15,.2), (.03,.03,.05), 50); d = ImageDraw.Draw(im); 
    for i in range(7): x = i*48; hh = 60+(i*37) % 70; d.rectangle((x, h-hh, x+42, h), fill=(12,12,16)); d.rectangle((x+10, h-hh+14, x+18, h-hh+24), fill=(190,150,60) if i % 3 == 0 else (24,24,28))
    out(im, "city")
    im = bg((.2,.03,.03), (.02,.0,.0), 51); d = ImageDraw.Draw(im); d.text((160, 120), "!", font=font(190), fill=(230,200,60), anchor="mm"); out(im, "alarm")

if __name__ == "__main__":
    products(); screens()   # Laden selbst besteht aus s&box- und Half-Life-2-Modellen
