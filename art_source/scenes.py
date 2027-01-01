"""Bilder für die Szenen im Spiegel, das Fernglas, Suchmeldungen und die Sachen des Vorgängers.   python art_source/scenes.py"""
import os, math, numpy as np
from PIL import Image, ImageDraw, ImageFilter
from story import person, font, hand, mono, paper, base, dither, noise, save, P, text
W, H = 640, 360
def out(im, n, tint=(1, 1, 1), dark=1., spot=None):
    a = np.asarray(im.convert("RGB")).astype(float)/255*np.array(tint)*dark; x, y = np.meshgrid(np.linspace(-1, 1, W), np.linspace(-1, 1, H)); cx, cy, r = spot or (0, 0, 1.25)
    a *= np.clip(1.25-.75*(np.hypot(x-cx, (y-cy)*.9)/r)**2, .05, 1)[..., None]; a *= (.85+.3*noise(H, W, (5, 40), 7))[..., None]; save(dither(np.clip(a, 0, 1).astype(np.float32), 13), P("scenes", f"{n}.png"))
def new(c): im = Image.new("RGBA", (W, H), c+(255,)); return im, ImageDraw.Draw(im)
def dim(p, k, c=(1, 1, 1)): a = np.asarray(p).astype(float).copy(); a[..., :3] *= k*np.array(c); return Image.fromarray(np.clip(a, 0, 255).astype(np.uint8))
def who(id, look, h, k=1., c=(1, 1, 1)): return dim(person(id, look, h, False), k, c)
def put(im, p, x, y): im.alpha_composite(p, (max(0, int(x)), max(0, int(y))), (max(0, -int(x)), max(0, -int(y)))) if x < W and y < H else None
def headset(d, cx, cy, r): d.arc((cx-r, cy-r, cx+r, cy+r), 180, 360, fill=(26, 26, 30), width=max(3, r//7)); [d.ellipse((cx+s*r-r//4, cy-r//4, cx+s*r+r//4, cy+r//3), fill=(20, 20, 24)) for s in (-1, 1)]; d.line((cx-r, cy+r//4, cx-r//3, cy+r*.72), fill=(26, 26, 30), width=3)

def call():      # Callcenter, eine Reihe nach der anderen
    im, d = new((86, 92, 84)); [d.rectangle((40+i*200, 14, 170+i*200, 24), fill=(226, 236, 210)) for i in range(3)]
    for row, (y, h, k) in enumerate(((66, 150, .5), (106, 220, .68))):
        for i in range(7 if row == 0 else 5): x = i*(96 if row == 0 else 138)-20; put(im, who(("eli", "vertreter", "lena", "rosa", "demir", "nadja", "sandner")[(i+row*3) % 7], "base", h, k), x, y); headset(d, x+h*.25, y+h*.25, int(h*.095)); d.rectangle((x-10, y+h*.52, x+h*.5+24, y+h*.58), fill=(70, 66, 58))
    put(im, who("player", "base", 560, .95), 180, 70); headset(d, 320, 215, 66); d.rectangle((0, 322, W, H), fill=(58, 52, 44)); out(im, "call", (.95, 1.02, .92))
def wait():      # der Hörer liegt daneben
    im, d = new((16, 20, 24)); d.rectangle((0, 236, W, H), fill=(52, 44, 36)); d.rounded_rectangle((210, 176, 420, 290), 22, fill=(70, 72, 66)); d.ellipse((262, 196, 368, 282), fill=(38, 40, 38))
    for i in range(10): a = .5+i*.52; d.ellipse((315+math.cos(a)*36-7, 239+math.sin(a)*30-7, 315+math.cos(a)*36+7, 239+math.sin(a)*30+7), fill=(150, 146, 128))
    d.line([(420, 250), (470, 262), (500, 300), (540, 306)], fill=(30, 30, 30), width=6); d.rounded_rectangle((500, 268, 622, 292), 12, fill=(60, 62, 58)); d.ellipse((492, 262, 530, 306), fill=(60, 62, 58)); d.ellipse((598, 262, 636, 306), fill=(60, 62, 58))
    d.rectangle((60, 40, 190, 96), fill=(10, 12, 10)); text(d, (125, 68), "11:04", 42, (224, 70, 50)); text(d, (125, 116), "LEITUNG 2", 17, (150, 140, 120)); out(im, "wait", (1, .98, .95), 1., (.15, .25, 1.0))
def mother():    # sie sieht den Film, man sieht sie nur von hinten
    im, d = new((18, 20, 24)); d.rectangle((210, 50, 430, 214), fill=(30, 28, 26)); f = Image.open(P("film", "2.png")).convert("RGBA").resize((196, 140)); im.alpha_composite(f, (222, 60)); d.rectangle((0, 214, W, H), fill=(40, 30, 26)); [d.line((i*80, 0, i*80, 214), fill=(26, 28, 32), width=22) for i in range(9)]; im.alpha_composite(f, (222, 60))
    p = who("kin_rosa", "base", 430, .16, (.8, .9, 1.1)); put(im, p, 214, 96); d.rounded_rectangle((110, 246, 530, 380), 34, fill=(58, 34, 34)); q = who("kin_albers", "base", 250, .2, (.8, .9, 1.2)); put(im, q, 420, 176); d.rounded_rectangle((110, 262, 530, 380), 34, fill=(52, 30, 30)); out(im, "mother", (.86, .95, 1.1), 1.15, (0, -.2, .95))
def platform():  # Ankunft
    im, d = new((92, 100, 108)); d.rectangle((0, 0, W, 76), fill=(38, 40, 44)); [d.rectangle((x, 76, x+14, 262), fill=(40, 42, 44)) for x in (70, 300, 540)]; d.rectangle((0, 256, W, H), fill=(74, 74, 72)); d.rectangle((0, 262, W, 268), fill=(196, 186, 120)); d.rectangle((360, 100, 500, 146), fill=(30, 50, 84)); text(d, (430, 123), "ENDSTATION", 20, (230, 230, 220))
    d.rectangle((96, 120, 190, 230), fill=(214, 206, 180)); d.multiline_text((104, 128), "Kassierer\ngesucht.\n\nWohnung\nvorhanden.\n\nGut zuhören\nkönnen.", font=mono(12), fill=(40, 30, 26)); put(im, who("player", "base", 300, .9), 214, 52); k = Image.open(P("home", "koffer.png")).convert("RGBA").resize((70, 70)); im.alpha_composite(k, (300, 272)); out(im, "platform", (.92, .97, 1.06))
def chairs():    # vierzig Stühle, auf dem letzten hängt der grüne Kittel
    im, d = new((20, 22, 22)); d.ellipse((30, 190, 610, 390), fill=(46, 48, 44))
    def chair(x, y, s, c): d.rectangle((x-s*.3, y-s, x+s*.3, y-s*.45), fill=c); d.rectangle((x-s*.36, y-s*.45, x+s*.36, y-s*.3), fill=tuple(int(v*1.25) for v in c)); [d.line((x+q*s*.3, y-s*.3, x+q*s*.34, y+s*.15), fill=c, width=max(2, int(s*.07))) for q in (-1, 1)]
    for i in range(19): a = math.pi+math.pi*i/18; x, y = 320+math.cos(a)*270, 280+math.sin(a)*96; s = 34+18*(1+math.sin(a)); chair(x, y, s, (78, 66, 50)); d.arc((x-s*.22, y-s*1.02, x+s*.22, y-s*.6), 180, 360, fill=(14, 14, 14), width=3)
    chair(320, 318, 120, (110, 88, 60)); d.polygon([(284, 204), (356, 204), (372, 300), (268, 300)], fill=(46, 92, 64)); d.polygon([(306, 204), (334, 204), (320, 250)], fill=(190, 182, 160)); d.rectangle((300, 258, 340, 274), fill=(220, 214, 196)); text(d, (320, 266), "41", 14, (30, 26, 24)); out(im, "chairs", (1, 1, .92), 1.05, (0, .35, .9))
def hair():      # Waschbecken voller Haare
    im, d = new((150, 166, 164)); [d.line((0, y, W, y), fill=(112, 126, 126), width=3) for y in range(0, 200, 44)]; [d.line((x, 0, x, 176), fill=(112, 126, 126), width=3) for x in range(0, W, 62)]; d.ellipse((90, 130, 550, 420), fill=(222, 226, 220)); d.ellipse((134, 158, 506, 380), fill=(184, 192, 188)); d.ellipse((296, 250, 344, 286), fill=(36, 40, 40)); r = np.random.default_rng(4)
    for i in range(420): x, y = r.normal(318, 62), r.normal(258, 30); a = r.random()*6.28; l = r.integers(12, 46); d.arc((x-l, y-l*.6, x+l, y+l*.6), int(a*57), int(a*57)+int(r.integers(40, 150)), fill=[(58, 40, 30), (78, 54, 38), (40, 28, 22)][i % 3], width=2)
    d.rounded_rectangle((420, 196, 560, 222), 8, fill=(40, 70, 90)); [d.line((430+i*8, 222, 430+i*8, 252), fill=(40, 70, 90), width=3) for i in range(16)]; out(im, "hair", (.9, 1, 1), .9, (0, .3, 1.1))
def glass(look, n, tint, other=None):      # das eigene Gesicht, sehr nah
    im, d = new((64, 76, 76)); [d.line((0, y, W, y), fill=(50, 60, 60), width=3) for y in range(0, H, 52)]; [d.line((x, 0, x, H), fill=(50, 60, 60), width=3) for x in range(0, W, 70)]
    if other: put(im, who(other, "base", 760, .5, (.9, 1, 1)), 172, -128)
    put(im, who("player", look, 980, .95), 75, -40); out(im, n, tint, 1., (0, -.05, 1.05))
def taken():     # leerer Laden, offene Tür, ein Hut auf dem Boden
    im, d = new((70, 78, 66)); d.rectangle((0, 268, W, H), fill=(104, 104, 92)); [d.line((i*90-60, H, 200+i*36, 268), fill=(80, 82, 74), width=3) for i in range(9)]; d.rectangle((232, 46, 408, 282), fill=(12, 16, 24)); d.polygon([(232, 46), (190, 20), (190, 320), (232, 282)], fill=(140, 150, 146)); d.rectangle((224, 38, 416, 48), fill=(150, 154, 150)); d.rectangle((408, 38, 418, 284), fill=(150, 154, 150))
    for x, k in ((250, .2), (330, .17)): put(im, who("agent", "shades", 190, k), x, 86)
    put(im, who("nadja", "base", 168, .05), 292, 112); b = tuete().resize((120, 120)).rotate(74, expand=True); im.alpha_composite(b, (250, 232)); [d.ellipse((x, y, x+22, y+22), fill=(176, 44, 36)) for x, y in ((392, 318), (430, 336), (226, 330))]; out(im, "taken", (.95, 1, .9), .95)
def button():    # der Finger auf dem Knopf
    im, d = new((46, 36, 30)); [d.line((0, y, W, y+6), fill=(38, 29, 24), width=5) for y in range(10, H, 38)]; d.ellipse((220, 130, 440, 320), fill=(30, 30, 32)); d.ellipse((244, 142, 416, 284), fill=(120, 20, 18)); d.ellipse((254, 136, 406, 262), fill=(206, 40, 34)); d.ellipse((280, 150, 340, 184), fill=(240, 120, 110)); sk = (202, 160, 136)
    d.line((330, 196, 520, 60), fill=(20, 14, 12), width=62); d.line((330, 196, 520, 60), fill=sk, width=54); d.ellipse((302, 168, 360, 224), fill=sk); d.ellipse((306, 176, 340, 208), fill=(226, 196, 176)); d.line((520, 60, 660, -40), fill=sk, width=120); d.polygon([(560, -10), (640, 90), (660, 90), (660, -10)], fill=(46, 86, 62)); out(im, "button", (1, .94, .9), 1, (0, .1, 1.05))
def sleep():     # jemand sitzt auf der Bettkante
    im, d = new((26, 30, 40)); d.rectangle((420, 40, 560, 190), fill=(70, 84, 110)); d.rectangle((486, 40, 494, 190), fill=(26, 30, 40)); d.rounded_rectangle((60, 232, 600, 360), 24, fill=(74, 76, 84)); d.ellipse((84, 196, 240, 284), fill=(150, 150, 150)); p = who("player", "base", 330, .55, (.8, .9, 1.2)).crop((0, 0, 165, 112)).rotate(90, expand=True); put(im, p, 96, 150); d.rounded_rectangle((200, 236, 600, 360), 24, fill=(66, 68, 78)); put(im, who("double1", "base", 300, .5, (.9, 1, 1.15)), 300, 44); d.rounded_rectangle((250, 300, 600, 380), 24, fill=(60, 62, 72)); out(im, "sleep", (.9, .95, 1.1), 1.1)

# ---- Sachen des Vorgängers
def kittel(): im, d = base(); d.polygon([(120, 60), (360, 60), (430, 170), (370, 210), (360, 450), (120, 450), (110, 210), (50, 170)], fill=(52, 84, 64)); d.polygon([(200, 60), (280, 60), (240, 190)], fill=(18, 20, 18)); d.line((240, 190, 240, 450), fill=(34, 58, 44), width=6); d.rectangle((270, 150, 350, 190), fill=(226, 220, 200)); text(d, (310, 170), "PAUL", 26, (40, 30, 26)); return im
def striche():
    im, d = base(); r = np.random.default_rng(2)
    for g in range(11): x, y = 40+(g % 4)*108, 70+(g//4)*130; [d.line((x+i*17, y+r.integers(-6, 6), x+i*17+r.integers(-4, 4), y+84), fill=(196, 180, 150), width=7) for i in range(4)]; d.line((x-12, y+70, x+66, y+14), fill=(196, 180, 150), width=7) if g < 10 else None
    return im
def foto(): im = paper(360, 400, (226, 222, 210), 5); d = ImageDraw.Draw(im); d.rectangle((90, 70, 386, 330), fill=(70, 80, 72)); q = who("kin_sandner", "base", 480, .9).crop((20, 0, 220, 230)); im.alpha_composite(q, (70, 96)); q = who("double4", "base", 480, .55).crop((20, 0, 220, 230)); im.alpha_composite(q, (200, 96)); d.text((130, 352), "Wir beide", font=hand(36), fill=(40, 40, 70)); return im
def kassette(): im, d = base(); d.rounded_rectangle((40, 110, 440, 370), 18, fill=(60, 58, 60)); d.rectangle((70, 134, 410, 226), fill=(220, 212, 190)); d.text((86, 150), "für den nach mir", font=hand(38), fill=(40, 40, 80)); d.rounded_rectangle((130, 246, 350, 330), 12, fill=(28, 28, 30)); [d.ellipse((x-28, 260, x+28, 316), fill=(210, 206, 196)) for x in (186, 294)]; return im
def zettel(): return paper(draw=lambda d, w, h: d.multiline_text((24, 30), "Er hat heute\ngelacht.\n\nIch habe das\nso vermisst,\ndass jemand\nlacht.\n\nNur noch\nheute Nacht.", font=hand(34), fill=(40, 44, 90), spacing=6))
def schuessel(): im, d = base(); d.ellipse((60, 190, 420, 330), fill=(150, 156, 158)); d.ellipse((90, 204, 390, 290), fill=(60, 62, 66)); d.pieslice((60, 170, 420, 440), 0, 180, fill=(132, 138, 142)); text(d, (240, 372), "GISELA", 52, (60, 40, 36)); return im
THINGS = dict(kittel=kittel, striche=striche, foto=foto, kassette=kassette, zettel=zettel, napf=schuessel)

def tuete(): im, d = base(); d.polygon([(110, 120), (370, 120), (392, 450), (88, 450)], fill=(196, 160, 110)); d.polygon([(110, 120), (150, 150), (330, 150), (370, 120)], fill=(120, 92, 60)); d.line((240, 150, 240, 450), fill=(170, 136, 92), width=5); d.ellipse((150, 84, 230, 150), fill=(150, 40, 34)); d.rectangle((250, 60, 300, 150), fill=(224, 220, 206)); text(d, (240, 320), "DANKE\nBIS BALD", 40, (110, 40, 30)); return im
THINGS["tuete"] = tuete

def binoculars():
    w, h = 960, 540; x, y = np.meshgrid(np.arange(w), np.arange(h)); d = np.minimum(np.hypot(x-w*.37, y-h*.5), np.hypot(x-w*.63, y-h*.5))/(h*.485); a = np.clip((d-.9)*9, 0, 1); im = np.zeros((h, w, 4), np.float32); im[..., 3] = np.clip(a+.22*np.clip(d-.6, 0, 1), 0, 1); save(im, P("world", "fernglas.png"))
def missing(id):
    im = Image.open(P("tv", "news.png")).convert("RGBA"); w, h = im.size; d = ImageDraw.Draw(im); d.rectangle((0, 0, w, h), fill=(150, 142, 118)); d.rectangle((w*.04, h*.05, w*.96, h*.95), fill=(214, 206, 180)); d.text((w/2, h*.13), "WER HAT GESEHEN?", font=font(int(h*.1)), fill=(150, 26, 22), anchor="mm"); d.rectangle((w*.3, h*.22, w*.7, h*.9), fill=(112, 120, 116)); p = person(id, "base", int(h*1.25), False); p = p.crop((int(p.width*.12), 0, int(p.width*.88), int(h*.68))); im.alpha_composite(p, (int(w/2-p.width/2), int(h*.22)))
    a = np.asarray(im.convert("RGB")).astype(np.float32)/255; a[::3] *= .86; save(dither(a, 12), P("tv", f"missing_{id}.png"))

if __name__ == "__main__":
    os.makedirs(P("scenes", "x").rsplit("x", 1)[0], exist_ok=True); [f() for f in (call, wait, mother, platform, chairs, hair, taken, button, sleep, binoculars)]
    glass("cry", "me_cry", (1, 1, 1)); glass("patchy", "me_hair", (.95, 1, 1)); glass("base", "me_him", (.9, 1, .96), "double1"); glass("eyes", "me_gone", (1, .86, .84))
    for k, f in THINGS.items(): im = f().resize((160, 160), Image.LANCZOS); a = np.asarray(im).astype(np.float32)/255; a[..., 3] = a[..., 3] > .5; a[..., :3] = dither(a[..., :3], 13); save(a, P("home", f"vor_{k}.png"))
    from houses import HOUSES; import people
    for n in people.PEOPLE:
        if os.path.exists(P("people", f"kin_{n}_base.png")): missing(n)
    print("fertig")
