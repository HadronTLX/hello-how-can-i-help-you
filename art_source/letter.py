"""Brief der Agentur mit Pistole auf der Theke, ganz nah.  python art_source/letter.py [breite]
Eigener Raymarcher: Tisch, gewelltes Papier, Foto, Revolver, Patronen, und Finger, die den Brief noch festhalten."""
import os, sys, math, numpy as np
from multiprocessing import Pool
from PIL import Image, ImageDraw, ImageFont, ImageFilter
from props import noise
from people import ell, cap, smin, smax, ln, noise3, OUT as PEOPLE
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "Assets", "textures", "world"); F = np.float32
W = int(sys.argv[1]) if len(sys.argv) > 1 and sys.argv[1].isdigit() else 1280; H = W*9//16
WOOD, PAPER, STEEL, GRIP, BRASS, LEAD, FLESH, PHOTO, CARD, NAIL = range(10)
def ft(n, s): return ImageFont.truetype(n, s)

# ---------------------------------------------------------------- bedrucktes Papier
def letter():
    w, h = 1000, 1240; im = Image.new("RGB", (w, h), (216, 206, 176)); d = ImageDraw.Draw(im); ink = (34, 30, 30); T = lambda s: ft("courbd.ttf", s)
    d.text((70, 60), "AGENTUR", font=T(66), fill=ink); d.text((70, 132), "Abt. 0", font=T(34), fill=ink); d.text((930, 74), "Nr. 41", font=T(50), fill=(140, 24, 20), anchor="ra"); d.line((70, 188, 930, 188), fill=ink, width=4)
    d.text((70, 212), "An: den Kassierer", font=T(38), fill=ink)
    y = 296; r = np.random.default_rng(3)
    for t in ("1. Augen, Zähne, Haare, Haut.", "   Mindestens eines stimmt nicht.", "2. Sie kennen das Gesicht,", "   nicht die Adresse.", "3. Wen Sie satt machen,", "   der holt den Nachbarn.", "4. Wen Sie melden, der kommt", "   nicht zurück. Auch nicht,", "   wenn Sie sich irren."):
        x = 70
        for c in t: d.text((x+r.normal(0, .8), y+r.normal(0, 1.6)), c, font=T(43), fill=tuple(int(v+r.integers(0, 34)) for v in ink)); x += 27
        y += 62 if t.startswith(" ") else 52
    b = Image.new("RGBA", (w, h), (0,0,0,0)); q = ImageDraw.Draw(b); q.multiline_text((90, 868), "Er sieht aus wie Sie.\nZwei Patronen.\nIhr Vorgänger hat keine\ngebraucht.", font=ft("segoescb.ttf", 48), fill=(26, 34, 96, 235), spacing=2); b = b.rotate(2.2, resample=Image.BICUBIC, center=(90, 900)); im.paste(b, (0, 0), b)
    s = Image.new("RGBA", (300, 300), (0,0,0,0)); q = ImageDraw.Draw(s); q.ellipse((14, 14, 286, 286), outline=(150, 20, 20, 210), width=14); q.ellipse((40, 40, 260, 260), outline=(150, 20, 20, 190), width=5); q.text((150, 150), "A", font=ft("arialbd.ttf", 150), fill=(150, 20, 20, 210), anchor="mm"); s = s.rotate(14, resample=Image.BICUBIC); a = np.asarray(s).copy(); a[..., 3] = (a[..., 3]*(.45+.55*(noise(300, 300, (20, 90), 4) > .42))).astype(np.uint8); s = Image.fromarray(a); im.paste(s, (672, 930), s)
    a = np.asarray(im).astype(F)/255; a *= (.8+.28*noise(h, w, (3, 10, 60, 300), 2))[..., None]
    ys, xs = np.mgrid[0:h, 0:w]; rr = np.hypot(xs-770, ys-300); ring = np.exp(-((rr-118)/7)**2)*.35*(noise(h, w, (6, 20), 9) > .3); a *= (1-ring[..., None]*np.array([.5, .75, 1.]))      # Kaffeerand
    for k, (px, py) in enumerate(((880, 1130), (905, 1080))):      # Fingerabdruck, die Rillen laufen gerade, nicht im Kreis
        m = np.hypot((xs-px)/34, (ys-py)/48) < 1; a[m & (np.sin(xs*.62) > .1)] *= .72
    return a.astype(F)
def photo(late=False):
    w, h = 460, 540; im = Image.new("RGB", (w, h), (222, 218, 204)); room = Image.new("RGB", (396, 390), (24, 30, 28)); d = ImageDraw.Draw(room)
    d.rectangle((0, 250, 396, 390), fill=(40, 34, 28)); d.rectangle((60, 206, 380, 330), fill=(92, 96, 98)); d.polygon([(60, 240), (380, 226), (396, 390), (30, 390)], fill=(66, 74, 92)); d.ellipse((84, 176, 236, 264), fill=(150, 150, 146))      # Bett
    p = Image.open(os.path.join(PEOPLE, "player_eyes.png" if late else "player_base.png")).convert("RGBA").crop((30, 0, 270, 250)).resize((172, 180), Image.LANCZOS).rotate(82, expand=True, resample=Image.BICUBIC); room.paste(p, (86, 128), p)
    q = Image.open(os.path.join(PEOPLE, "double3_base.png")).convert("RGBA").resize((340, 680) if late else (210, 420), Image.LANCZOS); b = np.asarray(q).copy(); b[..., :3] = (b[..., :3]*(.6 if late else .4)).astype(np.uint8); q = Image.fromarray(b); room.paste(q, (96, -96) if late else (230, 18), q)      # jemand steht am Bett
    a = np.asarray(room).astype(F); ys, xs = np.mgrid[0:390, 0:396]; a = a*(1.5*np.exp(-(((xs-170)/190)**2+((ys-190)/170)**2))+.12)[..., None]; im.paste(Image.fromarray(np.clip(a, 0, 255).astype(np.uint8)), (32, 32)); ImageDraw.Draw(im).text((230, 480), "heute, 3:17" if late else "gestern, 3:17", font=ft("segoescb.ttf", 40), fill=(30, 34, 80), anchor="mm")
    return (np.asarray(im).astype(F)/255*(.86+.2*noise(h, w, (4, 40), 6))[..., None]).astype(F)
def card():
    w, h = 900, 520; im = Image.new("RGB", (w, h), (26, 26, 30)); d = ImageDraw.Draw(im); d.rectangle((22, 22, w-22, h-22), outline=(150, 142, 116), width=4); d.multiline_text((w//2, 210), "AB DER\nNEUNTEN NACHT", font=ft("courbd.ttf", 82), fill=(206, 196, 164), anchor="mm", align="center", spacing=14); d.text((w//2, 420), "Hören Sie ihm zu.", font=ft("segoesc.ttf", 48), fill=(150, 40, 34), anchor="mm")
    return (np.asarray(im).astype(F)/255*(.8+.35*noise(h, w, (4, 30, 200), 8))[..., None]).astype(F)

# ---------------------------------------------------------------- Formen (y = oben, Kamera schaut schräg herunter)
def rot(x, z, a): c, s = math.cos(a), math.sin(a); return x*c+z*s, -x*s+z*c
def slab(x, y, z, hx, hz, t): dx, dy, dz = np.abs(x)-hx, np.abs(y)-t, np.abs(z)-hz; return np.maximum(np.maximum(dx, dz), dy)
def poly(px, py, v):
    d = (px-v[0][0])**2+(py-v[0][1])**2; s = np.ones_like(px); j = len(v)-1
    for i in range(len(v)):
        ex, ey = v[j][0]-v[i][0], v[j][1]-v[i][1]; wx, wy = px-v[i][0], py-v[i][1]; h = np.clip((wx*ex+wy*ey)/(ex*ex+ey*ey), 0, 1); d = np.minimum(d, (wx-ex*h)**2+(wy-ey*h)**2)
        c1, c2, c3 = py >= v[i][1], py < v[j][1], ex*wy > ey*wx; s = np.where((c1 & c2 & c3) | (~c1 & ~c2 & ~c3), -s, s); j = i
    return s*np.sqrt(d)
def ext(d2, y, h, r): a, b = d2+r, np.abs(y)-h+r; return np.minimum(np.maximum(a, b), 0)+np.sqrt(np.maximum(a, 0)**2+np.maximum(b, 0)**2)-r
def rod(x, y, z, x0, x1, r): return np.maximum(np.sqrt(y*y+z*z)-r, np.maximum(x0-x, x-x1))
def gun(x, y, z):
    """Lauf zeigt nach +x, liegt auf der Seite. u = nach oben im Profil = -z"""
    u = -z; o = []
    b = smin(rod(x, y, u-.44, .55, 3.0, .175), ext(poly(x, u, [(.5, .2), (2.86, .2), (2.86, .4), (.5, .4)]), y, .1, .04), .05); b = np.maximum(b, -rod(x, y, u-.44, 2.6, 3.2, .085)); b = np.minimum(b, ext(poly(x, u, [(2.62, .58), (2.92, .58), (2.84, .76), (2.76, .76)]), y, .035, .01))
    fr = ext(poly(x, u, [(-.75, .66), (.62, .66), (.62, -.2), (.1, -.24), (-.35, -.3), (-.86, -.36), (-1.0, .1), (-.94, .46)]), y, .16, .05); fr = np.maximum(fr, -ext(poly(x, u, [(-.46, .52), (.46, .52), (.46, -.1), (-.46, -.1)]), y, .4, .01)); fr = np.minimum(fr, ext(poly(x, u, [(-.5, .6), (.6, .6), (.6, .7), (-.5, .7)]), y, .1, .02))
    cy = rod(x, y, u-.2, -.42, .42, .36); cy = smax(cy, -(.43-np.abs(x))*0-9, .01)
    for k in range(6): a = k*math.pi/3+.52; cy = smax(cy, -rod(x, y-.44*math.sin(a), u-.2-.44*math.cos(a), -.12, .6, .135), .03)
    for k in range(6): a = k*math.pi/3; cy = np.maximum(cy, -rod(x, y-.22*math.sin(a), u-.2-.22*math.cos(a), .3, .6, .075))
    gd = np.abs(np.sqrt(((x+.02)/1.12)**2+(u+.42)**2)-.33)-.045; gd = np.maximum(np.maximum(gd, np.abs(y)-.07), u+.2); tr = ext(np.abs(np.hypot(x+.28, u+.36)-.2)-.035, y, .05, .01); tr = np.maximum(tr, np.maximum(-x-.2, u+.2))
    hm = smin(cap((x, y, u), (-.86, 0, .5), (-1.02, 0, .82), .075), cap((x, y, u), (-1.02, 0, .82), (-1.2, 0, .84), .055), .05)
    o.append((np.minimum(np.minimum(np.minimum(b, fr), np.minimum(gd, tr)), np.minimum(hm, cy)), STEEL))
    g = ext(poly(x, u, [(-.8, .3), (-.5, -.3), (-.86, -.72), (-1.12, -1.62), (-1.72, -1.46), (-1.5, -.7), (-1.12, .1), (-1.02, .32)]), y, .27, .16); o.append((g, GRIP)); o.append((ell((x, y, u), (-1.12, .27, -.72), (.07, .03, .07)), BRASS))
    return o
def bullet(x, y, z): return [(np.minimum(rod(x, y, z, -.34, .1, .105), rod(x, y, z, -.38, -.33, .125)), BRASS), (np.maximum(ell((x, y, z), (.1, 0, 0), (.27, .1, .1)), .08-x), LEAD)]
def finger(p, base, tip, r, bend):
    a = np.array(base); b = np.array(tip); d = b-a; j = [a+d*t+np.array([0, h, 0]) for t, h in ((0, 0), (.3, bend), (.56, bend*1.12), (.8, bend*.62), (1, 0))]; out = None      # ein Gelenk zu viel
    for i in range(4): c = cap(p, j[i], j[i+1], r*(1-.07*i)); out = c if out is None else smin(out, c, .09); out = smin(out, ln(p[0]-j[i][0], p[1]-j[i][1], p[2]-j[i][2])-r*(1.05-.07*i), .10)
    n = d/np.linalg.norm(d); c = j[4]-n*.02+np.array([0, r*.52, 0]); return out, ell(p, c, (r*.56, r*.42, r*.72))
def paper_h(x, z): return .035+.05*np.clip(x*.4+z*.25-.35, 0, 2)**2+.028*np.sin(x*1.3+.6)*np.cos(z*1.1)+.03*np.exp(-(z/.05)**2)
KIND = "brief"
def scene(p):
    x, y, z = p; o = [(y, WOOD)]
    if KIND != "karte":
        px, pz = rot(x+.95, z+.12, .12); h = paper_h(px, pz); o.append((slab(px, (y-h)*.7, pz, 1.75, 2.17, .012), PAPER))
        fx, fz = rot(x-1.72, z+1.28, -.2); o.append((slab(fx, (y-.075-.05*np.clip(-fz, 0, 1)**2)*.8, fz, .80, .94, .012), PHOTO)); o.append((np.abs(np.hypot(np.maximum(np.abs(fx+.55)-.05, 0), np.maximum(np.abs(fz+.92)-.2, 0))-.07)*.8+np.abs(y-.15)*.5-.012, STEEL))
        gx, gz = rot(x-1.95, z-1.02, -.30); o += gun(gx, y-.30, gz)
        bx, bz = rot(x-2.95, z+1.05, 1.0); o += bullet(bx, y-.115, bz); bx, bz = rot(x-3.2, z+.45, .35); o += bullet(bx, y-.115, bz)
        if KIND == "brief2": return o
        for i, (b, t, r) in enumerate((((-3.05, .62, -3.3), (-2.02, .16, -1.72), .155), ((-2.45, .7, -3.5), (-1.42, .16, -1.6), .165), ((-1.82, .68, -3.5), (-.84, .16, -1.72), .16), ((-1.2, .58, -3.4), (-.32, .16, -2.0), .135))): f, n = finger(p, b, t, r, .3); o.append((f, FLESH)); o.append((n, NAIL))
    else:
        cx, cz = rot(x+.2, z+.35, .09); o.append((slab(cx, y-.045, cz, 1.62, .94, .02), CARD)); bx, bz = rot(x-1.0, z-1.28, .25); o += bullet(bx, y-.115, bz); bx, bz = rot(x-.35, z-1.5, -.15); o += bullet(bx, y-.115, bz)
        for b, t, r in (((-.98, .6, -3.1), (-.76, .15, -1.02), .16), ((-.42, .64, -3.2), (-.26, .15, -.9), .17), ((.16, .58, -3.2), (.24, .15, -1.0), .155)): f, n = finger(p, b, t, r, .3); o.append((f, FLESH)); o.append((n, NAIL))
    return o
def dist(p): return np.min(np.stack([a for a, _ in scene(p)]), 0)
def tex(a, u, v): h, w = a.shape[:2]; X, Y = np.clip(u*(w-1), 0, w-1.001), np.clip(v*(h-1), 0, h-1.001); i, j = X.astype(int), Y.astype(int); f, g = (X-i)[:, None], (Y-j)[:, None]; return (a[j, i]*(1-f)+a[j, np.minimum(i+1, w-1)]*f)*(1-g)+(a[np.minimum(j+1, h-1), i]*(1-f)+a[np.minimum(j+1, h-1), np.minimum(i+1, w-1)]*f)*g
def rows(args):
    global KIND
    KIND, y0, y1, tx = args; u, v = np.meshgrid((np.arange(W, dtype=F)+.5)/W*2-1, 1-(np.arange(y0, y1, dtype=F)+.5)/H*2); u, v = u.ravel()*16/9, v.ravel()
    ro = np.array((.15, 6.6, 3.9) if KIND != "karte" else (0, 5.0, 3.3), F); ta = np.array((.15, 0, .02) if KIND != "karte" else (0, 0, .1), F); fw = (ta-ro)/np.linalg.norm(ta-ro); rt = np.cross(fw, (0, 1, 0)); rt /= np.linalg.norm(rt); up = np.cross(rt, fw)
    D = fw[None]*2.75+rt[None]*u[:, None]+up[None]*v[:, None]; D = (D/np.linalg.norm(D, axis=1, keepdims=True)).astype(F); t = np.full(u.size, 3.5, F); idx = np.arange(u.size)
    for _ in range(110):
        q = [ro[k]+D[idx, k]*t[idx] for k in range(3)]; d = dist(q); t[idx] += d*.8; idx = idx[(d > .0025) & (t[idx] < 16)]
        if not idx.size: break
    p = [ro[k]+D[:, k]*t for k in range(3)]; s = scene(p); mat = np.array([m for _, m in s])[np.stack([a for a, _ in s]).argmin(0)]; e = .006; n = []
    for k in range(3): a, b = list(p), list(p); a[k] = p[k]+e; b[k] = p[k]-e; n.append(dist(a)-dist(b))
    N = np.stack(n, 1); N /= np.linalg.norm(N, axis=1, keepdims=True)+1e-6; x, y, z = p; col = np.zeros((u.size, 3), F); spec = np.zeros(u.size, F); gl = np.full(u.size, 30., F)
    m = mat == WOOD; g = np.sin((z*3.2+.55*noise3((x*.35, z*1.3, z*0), 1.6, 1)+.1*noise3((x, z*4, z*0), 5, 2))*5.); fine = noise3((x*2, z*46, z*0), 1.3, 3); c = np.array([.235, .15, .095], F)*(1+.26*g+.16*fine)[:, None]; pl = np.abs(((z+20) % 1.55)-.775) > .765; c[pl] *= .25; scr = np.abs(np.sin(x*3.1+z*9.7)*np.sin(x*1.3-z*4.1)) > .996; c[scr] *= 1.7; col[m] = c[m]; spec[m] = .22
    if KIND != "karte":
        px, pz = rot(x+.95, z+.12, .12); m = mat == PAPER; col[m] = tex(tx["letter"], (px[m]/1.75+1)/2, (pz[m]/2.17+1)/2); fx, fz = rot(x-1.72, z+1.28, -.2); m = mat == PHOTO; col[m] = tex(tx["photo2" if KIND == "brief2" else "photo"], (fx[m]/.80+1)/2, (fz[m]/.94+1)/2); spec[m] = .35
    else: cx, cz = rot(x+.2, z+.35, .09); m = mat == CARD; col[m] = tex(tx["card"], (cx[m]/1.62+1)/2, (cz[m]/.94+1)/2); spec[m] = .1
    wear = noise3(p, 7, 4)*.5+noise3(p, 19, 2)*.5; m = mat == STEEL; col[m] = np.array([.115, .125, .15], F)*(1+.35*wear[m, None]); spec[m] = 1.5; gl[m] = 46; rust = m & (wear > .55); col[rust] = [.26, .13, .07]; spec[rust] = .3
    m = mat == GRIP; col[m] = np.array([.30, .13, .07], F)*(1+.4*np.sin(z[m]*24+5*np.sin(x[m]*5))[:, None]*.5); spec[m] = .5; m = mat == BRASS; col[m] = [.62, .44, .17]; spec[m] = 1.3; m = mat == LEAD; col[m] = [.30, .29, .29]; spec[m] = .7
    m = mat == FLESH; col[m] = np.array([.60, .45, .37], F)*(1+.10*noise3(p, 9, 3)[m, None]); vein = m & (np.abs(noise3(p, 3.4, 6)) < .03); col[vein] *= [.72, .8, .95]; spec[m] = .28; m = mat == NAIL; col[m] = [.50, .38, .33]; spec[m] = .9
    # Licht: eine Neonröhre schräg von links oben, kaltes Restlicht von rechts
    L = np.array([-3.6, 5.2, -1.6], F); l = np.stack([L[k]-p[k] for k in range(3)], 1); ld = np.linalg.norm(l, axis=1); l /= ld[:, None]; dif = np.clip((N*l).sum(1), 0, 1); sh = np.ones(u.size, F); st = np.full(u.size, .04, F)
    for _ in range(34): d = dist([p[k]+N[:, k]*.012+l[:, k]*st for k in range(3)]); sh = np.minimum(sh, np.clip(9*d/st, 0, 1)); st += np.clip(d, .025, .35)
    ao = np.ones(u.size, F)
    for k in (.06, .16, .4): ao *= np.clip(.42+.58*dist([p[i]+N[:, i]*k for i in range(3)])/k, .2, 1)
    V = -D; hv = l+V; hv /= np.linalg.norm(hv, axis=1, keepdims=True); sp = np.clip((N*hv).sum(1), 0, 1)**gl*spec*(sh*.9+.1); R = 2*(N*V).sum(1, keepdims=True)*N-V; sky = np.clip(R[:, 1], 0, 1)**3*np.clip(1-np.abs(R[:, 0]+.25)*2.2, 0, 1)*spec*.42
    fall = np.clip(1.5-ld*.09, .2, 1.4)*np.exp(-((x+.2)**2+(z-.1)**2)/17); rl = np.clip(N[:, 0]*.8+N[:, 1]*.2-N[:, 2]*.3, 0, 1)
    rgb = col*((dif*sh*1.75*fall)[:, None]*np.array([1.06, 1.05, .86], F)+(rl*.17)[:, None]*np.array([.5, .75, 1.1], F)+(.10*ao)[:, None]*np.array([.85, 1, 1], F))*ao[:, None]**.6+((sp+sky)*fall)[:, None]*np.array([1, 1, .9], F); return np.clip(rgb, 0, 1).reshape(y1-y0, W, 3).astype(F)
def main():
    tx = dict(letter=letter(), photo=photo(), photo2=photo(True), card=card())
    with Pool(max(1, (os.cpu_count() or 4)-2)) as pool:
        for kind, name in (("brief", "letter_close"), ("brief2", "letter_close2"), ("karte", "card_close")):
            n = 24; ed = [H*i//n for i in range(n+1)]; a = np.concatenate(pool.map(rows, [(kind, ed[i], ed[i+1], tx) for i in range(n)]), 0)**.80
            yy, xx = np.mgrid[-1:1:H*1j, -1:1:W*1j]; a *= np.clip(1.16-.46*(xx**2+yy**2), .15, 1)[..., None]; g = a.mean(-1, keepdims=True); a = g+(a-g)*.9; a += np.random.default_rng(1).normal(0, .017, a.shape[:2])[..., None]
            b = np.tile(np.array([[0,8,2,10],[12,4,14,6],[3,11,1,9],[15,7,13,5]])/16-.47, (H//4+1, W//4+1))[:H, :W, None]; a = np.floor(np.clip(a, 0, 1)*26+b+.5)/26; Image.fromarray((np.clip(a, 0, 1)*255).astype(np.uint8)).save(os.path.join(OUT, f"{name}.png"))
if __name__ == "__main__": main(); print("ok")
