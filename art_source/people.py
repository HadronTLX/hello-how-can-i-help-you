"""Rendert alle Kunden-PNGs (kleiner SDF-Raymarcher in numpy).

    python art_source/people.py            alle
    python art_source/people.py krause     nur einer
Ausgabe: Assets/textures/people/<id>_<variante>.png
Eigene Zeichnungen: einfach die PNG mit gleichem Namen ersetzen.
"""
import sys, os, zlib
import numpy as np
from PIL import Image
from multiprocessing import Pool

W, H = 300, 600   # Ganzkörper; die oberen 380 Zeilen sind die Büste (Fernsehen)
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "Assets", "textures", "people")
F = np.float32

# ---------------------------------------------------------------- Besetzung
D = dict(skin=(196, 150, 122), hair=(60, 42, 32), cloth=(70, 78, 84), shirt=(150, 146, 130), style="short",
         w=1.0, h=1.0, jaw=1.0, nose=1.0, mouth=1.0, build=1.0, eye=1.0, lid=0.10, hat=None, hatcol=(48, 40, 36),
         beard=False, glasses=False, age=0.0, iris=(70, 90, 90))
def P(**k): return {**D, **k}

PEOPLE = {
 # Stammkunden
 "krause":  P(hair=(120,116,108), cloth=(58,50,44), shirt=(120,104,80), hat="wide", hatcol=(52,42,36), jaw=1.1, nose=1.25, build=1.08, age=.8, lid=.05, w=.96),
 "lena":    P(skin=(214,170,146), hair=(34,28,34), style="long", cloth=(92,44,58), shirt=(40,36,42), w=.9, jaw=.82, nose=.8, mouth=.85, build=.82, eye=1.12, lid=.13),
 "timo":    P(skin=(206,152,118), hair=(150,104,56), cloth=(196,104,32), shirt=(70,72,76), jaw=1.08, build=1.12, eye=1.0, w=.97),
 "albers":  P(skin=(208,172,152), hair=(190,188,182), style="bun", cloth=(96,84,110), shirt=(186,176,160), w=.94, h=.95, jaw=.86, nose=1.05, build=.84, age=1.0, glasses=True, lid=.07),
 "sandner": P(skin=(150,104,78), hair=(28,22,22), style="bob", cloth=(184,190,186), shirt=(70,110,112), w=.93, jaw=.86, nose=.92, build=.88, age=.3),
 "jonas":   P(skin=(200,156,130), hair=(84,54,36), style="short", cloth=(62,82,58), shirt=(150,142,120), beard=True, build=1.0, age=.3, lid=.04),
 "demir":   P(skin=(178,128,94), hair=(36,32,32), cloth=(44,50,66), shirt=(140,136,126), beard=False, jaw=1.12, nose=1.2, w=1.05, build=1.16, age=.5, mouth=1.1),
 "nadja":   P(skin=(212,166,140), hair=(130,56,34), style="bun", cloth=(72,128,132), shirt=(190,196,190), w=.92, jaw=.85, nose=.85, build=.86, age=.35, lid=.03),
 # Gelegentliche
 "wanda":   P(skin=(120,82,62), hair=(26,20,20), style="curly", cloth=(142,110,40), shirt=(60,42,36), w=.95, jaw=.9, build=.9, mouth=1.1),
 "gustav":  P(skin=(206,164,142), hair=(160,154,144), style="bald", cloth=(74,66,52), shirt=(140,60,48), beard=True, jaw=1.1, w=1.08, build=1.25, age=.8, nose=1.2),
 "eli":     P(skin=(210,176,156), hair=(200,176,110), style="bob", cloth=(38,38,46), shirt=(90,90,96), w=.88, h=1.05, jaw=.8, build=.76, eye=1.15),
 "rosa":    P(skin=(190,140,108), hair=(58,38,30), style="long", cloth=(122,50,40), shirt=(170,150,110), w=1.04, jaw=1.0, build=1.05, age=.5),
 # Einmalige
 "vertreter": P(hair=(48,40,36), cloth=(46,48,56), shirt=(196,194,186), w=.92, h=1.06, jaw=.92, nose=1.1, build=.96, lid=.13),
 "studentin": P(skin=(222,180,156), hair=(168,84,60), style="long", cloth=(82,98,72), shirt=(180,170,150), w=.9, jaw=.8, nose=.78, build=.76, glasses=True, eye=1.1),
 "tourist":   P(skin=(222,150,128), hair=(176,150,96), cloth=(180,160,90), shirt=(170,70,60), hat="wide", hatcol=(168,148,104), w=1.08, jaw=1.05, build=1.18),
 "paketbotin":P(skin=(140,96,72), hair=(30,24,24), style="bun", cloth=(156,120,40), shirt=(60,50,40), w=.92, jaw=.88, build=.92, hat="cap", hatcol=(120,84,30)),
 "wanderer":  P(skin=(186,138,110), hair=(110,90,70), style="long", cloth=(74,80,52), shirt=(110,96,70), beard=True, h=1.06, w=.95, build=1.0, age=.6),
 "musiker":   P(skin=(202,166,148), hair=(24,22,28), style="bob", cloth=(28,26,30), shirt=(110,30,34), w=.88, h=1.07, jaw=.85, build=.84, lid=.02),
 "braut":     P(skin=(226,192,176), hair=(92,64,44), style="bun", cloth=(206,202,192), shirt=(214,210,202), w=.9, jaw=.8, nose=.8, build=.8, eye=1.18, lid=.15, dress=True),
 "monteur":   P(skin=(192,142,112), hair=(70,58,48), style="bald", cloth=(56,76,104), shirt=(90,90,90), w=1.06, jaw=1.14, nose=1.1, build=1.2, age=.4),
 # Der Kassierer (Spieler) und sein Doppelgänger, der ihm Nacht für Nacht ähnlicher wird
 "player":  P(skin=(202,160,136), hair=(74,52,38), cloth=(46,86,62), shirt=(196,188,166), age=.25, lid=.07, w=.96),
 "double3": P(iris=(84,186,128), skin=(196,182,168), hair=(66,48,38), cloth=(42,70,54), shirt=(150,144,128), h=1.06, w=.91, eye=1.25, lid=.2),
 "double4": P(iris=(80,140,110), skin=(198,164,142), hair=(72,50,38), cloth=(45,80,60), shirt=(182,174,154), h=1.05, w=.94, eye=1.3, lid=.22, mouth=1.15),
 "double5": P(skin=(204,162,138), hair=(74,52,38), cloth=(46,86,62), shirt=(196,188,166), h=1.03, w=.96, eye=1.22, lid=.24, mouth=1.3, build=1.08),
 # Kollege
 "larry":   P(skin=(208,160,126), hair=(104,68,42), style="short", cloth=(46,86,62), shirt=(40,46,52), w=.86, h=1.1, jaw=.9, nose=1.05, build=.9, mouth=1.05, eye=1.12, lid=.1, iris=(58,34,28), comic=True),
 "pastor":  P(skin=(204,158,128), hair=(26,20,20), style="short", cloth=(24,22,24), shirt=(24,22,24), w=.92, h=1.02, jaw=.9, nose=.95, build=.92, mouth=1.25, eye=.95, lid=.13, iris=(104,34,26), priest=True),
 # Angehörige: kommen am Tag danach und fragen
 "kin_krause":  P(skin=(212,168,144), hair=(96,62,40), style="bob", cloth=(72,84,110), shirt=(190,180,160), w=.89, jaw=.8, nose=.85, build=.78, eye=1.15),
 "kin_lena":    P(skin=(214,172,148), hair=(40,32,38), style="bun", cloth=(60,70,82), shirt=(160,150,140), w=.92, jaw=.85, nose=.85, build=.86, age=.3, glasses=True),
 "kin_timo":    P(skin=(224,180,160), hair=(176,84,50), style="long", cloth=(72,60,96), shirt=(220,200,120), w=.88, jaw=.78, nose=.76, build=.74, eye=1.18),
 "kin_albers":  P(skin=(204,156,128), hair=(70,48,34), style="short", cloth=(150,70,50), shirt=(90,120,140), w=.86, jaw=.74, nose=.68, build=.64, eye=1.28, lid=.14),
 "kin_sandner": P(skin=(196,148,120), hair=(64,58,54), style="short", cloth=(70,74,80), shirt=(170,180,186), beard=True, glasses=True, age=.5, build=1.02),
 "kin_jonas":   P(skin=(214,170,146), hair=(98,64,42), style="long", cloth=(196,80,90), shirt=(236,214,120), w=.86, jaw=.7, nose=.62, mouth=.8, build=.58, eye=1.34, lid=.16),
 "kin_demir":   P(skin=(184,134,102), hair=(40,34,36), style="bun", cloth=(104,44,58), shirt=(170,150,120), w=.98, jaw=.94, nose=1.05, build=1.02, age=.6),
 "kin_nadja":   P(skin=(160,114,88), hair=(26,22,22), style="short", cloth=(92,150,148), shirt=(200,206,200), w=.95, jaw=1.0, build=1.0, beard=True),
 "kin_wanda":   P(skin=(206,168,148), hair=(206,202,196), style="bald", cloth=(92,82,70), shirt=(150,140,120), w=.9, h=1.02, jaw=.86, nose=1.3, build=.84, age=1.0, lid=.04),
 "kin_gustav":  P(skin=(204,162,140), hair=(150,146,138), style="short", cloth=(52,66,84), shirt=(190,186,170), beard=True, hat="cap", hatcol=(30,42,60), jaw=1.08, w=1.05, build=1.2, age=.8, nose=1.2),
 "kin_eli":     P(skin=(210,172,152), hair=(190,160,110), style="bob", cloth=(120,96,70), shirt=(210,200,180), w=.95, jaw=.88, build=.95, age=.5),
 "kin_rosa":    P(skin=(208,168,148), hair=(140,128,120), style="curly", cloth=(106,112,74), shirt=(180,160,140), w=.95, jaw=.88, build=.92, age=.7, lid=.14),
 "kin_vertreter":P(skin=(216,172,150), hair=(120,74,44), style="long", cloth=(50,60,74), shirt=(200,190,180), w=.92, jaw=.84, nose=.86, build=.88, age=.35),
 "kin_studentin":P(skin=(214,186,168), hair=(214,208,198), style="bun", cloth=(128,90,96), shirt=(216,206,190), w=.94, jaw=.82, mouth=1.35, build=.86, age=.9, eye=1.2, lid=.2),
 "kin_tourist": P(skin=(224,168,146), hair=(210,196,170), style="curly", cloth=(70,104,72), shirt=(214,200,180), w=1.02, jaw=.95, build=1.1, age=.8),
 "kin_paketbotin":P(skin=(146,102,78), hair=(28,22,22), style="short", cloth=(44,46,58), shirt=(150,60,50), w=.92, jaw=.96, build=.96, eye=1.08),
 "kin_wanderer":P(skin=(200,152,124), hair=(120,92,62), style="long", cloth=(86,70,50), shirt=(120,130,110), hat="beanie", hatcol=(150,70,50), w=.92, jaw=.86, build=.88, age=.25),
 "kin_musiker": P(skin=(218,178,162), hair=(52,30,70), style="bob", cloth=(26,26,30), shirt=(120,120,126), w=.88, jaw=.8, nose=.76, build=.76, eye=1.2, lid=.06),
 "kin_braut":   P(skin=(208,168,148), hair=(54,40,32), style="short", cloth=(26,26,30), shirt=(226,222,214), w=.94, jaw=1.0, build=1.0, mouth=1.2, lid=.2, tie=(210,206,196)),
 "kin_monteur": P(skin=(206,158,134), hair=(150,90,50), style="bun", cloth=(70,92,70), shirt=(200,180,150), w=.98, jaw=.9, build=1.04, age=.45),
 # Männer der Agentur, Behörde, Straße
 "agent":   P(skin=(206,176,160), hair=(22,20,22), style="short", cloth=(20,20,24), shirt=(206,204,198), w=.9, h=1.08, jaw=1.02, nose=1.0, mouth=.8, build=1.02, lid=.03, tie=(16,14,18)),
 "vogel":   P(skin=(204,164,140), hair=(120,104,84), style="bald", cloth=(94,88,70), shirt=(190,186,168), w=.9, h=1.04, jaw=.84, nose=1.3, mouth=.75, build=.86, glasses=True, age=.6, tie=(92,30,30)),
 "anton":   P(skin=(168,124,98), hair=(128,120,108), style="long", cloth=(66,56,44), shirt=(84,80,66), hat="beanie", hatcol=(70,52,48), beard=True, w=.94, jaw=1.0, nose=1.2, build=1.0, age=1.0, lid=.02),
 "wachmann":P(skin=(200,152,126), hair=(96,88,80), style="short", cloth=(34,42,62), shirt=(120,132,150), hat="cap", hatcol=(26,32,50), jaw=1.14, nose=1.25, w=1.04, build=1.26, age=.7, lid=.04, tie=(20,24,36)),
 # Fernsehen
 "sprecherin":P(skin=(214,178,160), hair=(196,170,116), style="bob", cloth=(110,36,44), shirt=(214,208,198), w=.93, jaw=.86, nose=.88, build=.88, eye=1.1, lid=.14),
}
DOUBLE = dict(double3="patchy+teeth+peel", double4="teeth+eyes+peel", double5="teeth")
VARIANTS = ["base", "hat", "shades", "patchy", "teeth", "peel", "eyes", "true", "angry", "cry"]
PARTS = dict(eyes=(-.6, .6, -.36, .54), teeth=(-.52, .52, -.98, -.2), hair=(-.92, .92, .3, 1.68), skin=(-.05, 1.0, -.72, .07))   # Bildausschnitte für die Untersuchung
BAD = dict(eyes="eyes", teeth="teeth", hair="patchy", skin="peel")
CLOSE = os.path.join(OUT, "..", "closeup")

# ---------------------------------------------------------------- SDF
def ln(x, y, z): return np.sqrt(x*x + y*y + z*z)
def ell(p, c, r):
    x, y, z = (p[0]-c[0])/r[0], (p[1]-c[1])/r[1], (p[2]-c[2])/r[2]
    k0 = ln(x, y, z); k1 = ln(x/r[0], y/r[1], z/r[2]) + 1e-6
    return k0*(k0-1)/k1
def sph(p, c, r): return ln(p[0]-c[0], p[1]-c[1], p[2]-c[2]) - r
def cap(p, a, b, r):
    ba = [b[i]-a[i] for i in range(3)]; pa = [p[i]-a[i] for i in range(3)]
    h = np.clip(sum(pa[i]*ba[i] for i in range(3))/sum(q*q for q in ba), 0, 1)
    return ln(*[pa[i]-ba[i]*h for i in range(3)]) - r
def smin(a, b, k):
    h = np.clip(.5+.5*(b-a)/k, 0, 1); return b*(1-h)+a*h - k*h*(1-h)
def smax(a, b, k): return -smin(-a, -b, k)

def noise3(p, f, s=0.):
    x, y, z = p[0]*f+s, p[1]*f+s*1.7, p[2]*f-s
    return (np.sin(x*1.7+np.sin(y*2.1+s))+np.sin(y*1.9+np.sin(z*2.3))+np.sin(z*1.5+np.sin(x*2.7+1))) / 3

SKIN, EYE, HAIR, CLOTH, HAT, GLASS, CAT = range(7)

def scene(p, c, var, sd):
    """liefert Liste (Distanz, Material)"""
    x, y, z = p
    # leichte Schiefe: niemand hier ist ganz symmetrisch
    x = x + .045*np.sin(y*1.6+sd) ; y = y + .03*x*np.sin(sd*3)
    p = (x, y, z)
    true = "true" in var
    long = .42 if true else 0.
    w, h, j = c["w"], c["h"], c["jaw"]
    ax = np.abs(x); q = (ax, y, z)
    d = ell(p, (0, .14, 0), (.78*w, .98*h, .86))
    d = smin(d, ell(p, (0, -.5-long*.6, .1), (.54*j, .56+long, .6)), .28)
    d = smin(d, sph(q, (.42*w, -.14, .5), .17), .22)
    d = smin(d, cap(q, (0, .27, .77), (.42*w, .27, .6), .075), .12)
    n = c["nose"]
    d = smin(d, cap(p, (0, .2, .8), (0, -.2, .8+.2*n), .075+.02*n), .12)
    d = smin(d, sph(q, (.095*n, -.225, .85), .075*n), .07)
    d = smax(d, -sph(q, (.3*w, .06, .93), .2), .12)
    if c["age"] > 0:      # Traenensaecke / Falten
        d = smin(d, ell(q, (.3*w, -.13, .69), (.15, .05, .06)), .05)
        d = d + .010*c["age"]*np.sin(y*34+4*ax)*np.clip(z, 0, 1)
    ear = 1.45 if c.get('comic') else 1
    d = np.minimum(d, ell(q, (.8*w+.05*(ear-1), .0, -.05), (.09*ear, .24*ear, .16)))
    # Lippen
    m = .24*c["mouth"]
    my = -.52
    if "teeth" in var: m *= 1.65
    lz = .67
    d = smin(d, ell(p, (0, my+.045, lz), (m, .05, .085)), .05)
    d = smin(d, ell(p, (0, my-.055, lz-.01), (m*.85, .06, .085)), .05)
    if true:
        d = smax(d, -ell(p, (0, -.86, .72), (.27, .46, .5)), .06)
        d = smax(d, -sph(q, (.3*w, .06, .78), .24), .05)
    d = smin(d, cap(p, (0, -.8, -.1), (0, -1.9, -.18), .39*(.55+.45*c["build"])), .2)
    if ("peel" in var or "true" in var):
        d = d + .022*np.clip(noise3(p, 5., sd)*3, -1, 1)
    # Lider
    e, ex, ez = c["eye"], .3*w, .64
    er = .158*e
    if not true:
        lid = c["lid"] + (.05 if "eyes" in var else 0)
        d = smin(d, smax(sph(q, (ex, .06, ez), er+.022), (.06+lid*.9) - y, .015), .02)
        d = smin(d, smax(sph(q, (ex, .06, ez), er+.018), y - (.06-.085), .015), .02)
    out = [(d, SKIN)]
    out.append((sph(q, (ex, .06, ez-(.12 if true else 0)), er), EYE))
    # Haare
    fringe = bool(c.get('priest'))
    st = c["style"]; hat = c["hat"]
    if "hat" in var: hat = "beanie"
    if "patchy" in var: hat = None
    hn = .03*noise3(p, 9, sd)
    def shell(g): return ell(p, (0, .19, -.07), (.8*w+g, 1.0*h+g*.8, .9+g))
    if st != "bald":
        line = .52 + .1*np.cos(x*4+sd) - np.clip(-z+.35, 0, 1.2)*1.25
        if fringe: line = .47 + .05*np.sin(x*17+1)+.03*np.sin(x*41) - np.clip(-z+.35, 0, 1.2)*1.25
        if c.get('comic'): hn = hn+.07*np.clip(np.sin(x*9+y*4)*np.sin(z*7+x*3), 0, 1)*np.clip(y*2-1, 0, 1)
        hd = smax(shell(.07 if st != "curly" else .2)+hn*(4 if st == "curly" else 1), line - y, .06)
        if st in ("long", "bob"):
            lo = -1.75 if st == "long" else -.62
            s = cap(q, (.74*w, .35, -.12), (.8*w, lo, -.02), .2) + hn*1.2 + .018*np.sin(x*46)
            hd = smin(hd, s, .16)
        if st == "bun" and "hat" not in var:
            hd = np.minimum(hd, sph(p, (.0, 1.23*h, -.25), .3)+hn)
        if st == "curly":
            hd = smin(hd, sph(q, (.78*w, .1, -.15), .34)+hn*4, .15)
        if ("patchy" in var or "true" in var):
            hd = np.maximum(hd, (-.15-y+.5*noise3(p, 6, sd))*.5)
            hd = np.maximum(hd, .13*(noise3(p, 3.6, sd+2)+.05 if "patchy" in var else noise3(p, 3.6, sd)+.55))
        out.append((hd, HAIR))
    if c["beard"]:
        b = np.maximum(ell(p, (0, -.55, .1), (.6*j, .66, .68))+hn*1.4, y+.3-.35*ax)
        b = np.maximum(b, -ell(p, (0, my, .75), (m*.9, .09, .4)))
        if "true" not in var: out.append((b, HAIR))
    # Kleidung
    bu = c["build"]
    P0 = p; p = (x, y-.36, z); q = (ax, y-.36, z)
    t = ell(p, (0, -2.95, -.2), (1.45*bu, 1.2, .72))
    t = smin(t, ell(q, (1.18*bu, -2.35, -.2), (.42, .42, .42)), .3)
    t = smin(t, cap(q, (1.32*bu, -2.4, -.15), (1.42*bu, -4., .05), .33), .1)
    t = smin(t, ell(p, (0, -1.72, -.15), (.52, .16, .48)), .12)
    t = t + .02*np.sin(x*7+y*5+sd)*np.sin(y*6)
    if c.get("dress"):
        t = smin(t, np.maximum(cap(p, (0, -2.6, -.15), (0, -5.2, -.15), .62)-.62*np.clip((-2.6-y)/2.4, 0, 1)-.04*np.sin(x*11), -5.3-y)*.7, .3)
    else:
        t = smin(t, ell(p, (0, -3.45, -.15), (.98*bu, .75, .56)), .25)
        if c.get("sit"): t = smin(smin(t, cap(q, (.42*bu, -3.62, -.1), (.52*bu, -3.62, 1.15), .33), .12), cap(q, (.52*bu, -3.7, 1.15), (.5*bu, -5.1, .95), .27), .12)
        else: t = smin(t, cap(q, (.42*bu, -3.7, -.15), (.45*bu, -5.15, -.12), .3)+.02*np.sin(y*9+sd), .1)
    out.append((t, CLOTH))
    out.append((ell(q, (.47*bu, -5.24, 1.15 if c.get("sit") else .1), (.27, .16, .46)), HAT))
    out.append((ell(q, (1.42*bu, -4.33, .06), (.17, .3, .2)), SKIN))
    p = P0; q = (ax, y, z)
    if c.get("priest") and "nocat" not in var:      # Gisela, Katze ohne Fell, auf dem Arm
        arm = smin(cap(p, (1.18, -2.75, .35), (.35, -3.05, 1.0), .21), cap(p, (.35, -3.05, 1.0), (-.5, -2.98, 1.02), .17), .1); out.append((arm, CLOTH))
        out.append((ell(p, (-.62, -2.9, 1.12), (.2, .13, .13)), SKIN))
        k = smin(ell(p, (.02, -2.68, 1.05), (.5, .27, .27)), cap(p, (-.2, -2.6, 1.08), (-.3, -2.28, 1.14), .13), .12); k = smin(k, ell(p, (-.32, -2.12, 1.2), (.21, .18, .19)), .06)
        hx = np.abs(p[0]+.32); k = smin(k, np.maximum(ell((hx, p[1], p[2]), (.17, -1.88, 1.14), (.11, .2, .05)), -(p[1]+2.06)), .03); k = smin(k, cap(p, (-.2, -2.72, 1.28), (-.26, -2.98, 1.36), .055), .05)
        out.append((k+.008*np.sin(p[1]*50+p[0]*12), CAT))
    # Hut
    if hat == "wide":
        r = np.sqrt(x*x+(z*1.05)**2); by = .66 + .06*np.cos(x*1.6)-.1*z
        br = np.maximum(np.abs(y-by)-.04, r-1.72)
        cr = np.maximum(ell(p, (0, .72, -.03), (.86*w, .95, .92)), .62-y)
        cr = smax(cr, y-1.52, .1)
        out.append((np.minimum(br*.8, cr), HAT))
    elif hat == "beanie":
        b = np.maximum(shell(.12)+.012*np.sin(x*40), .43-.12*z-y)
        out.append((smin(b, np.maximum(shell(.17), np.abs(y-.5+.12*z)-.11), .03), HAT))
    elif hat == "cap":
        b = np.maximum(shell(.1), .5-y)
        v = np.maximum(ell(p, (0, .5, .85), (.62, .07, .62)), -z+.3)
        out.append((np.minimum(b, v), HAT))
    if "shades" in var or c["glasses"]:
        dark = "shades" in var
        fz = .92
        disk = np.maximum(np.sqrt((ax-ex)**2+((y-.05)*1.15)**2)-.235, np.abs(z-fz)-.022)
        if not dark:
            disk = np.maximum(disk, .2-np.sqrt((ax-ex)**2+((y-.05)*1.15)**2))
        g = np.minimum(disk, cap(q, (0, .1, fz+.02), (.1, .1, fz), .022))
        g = np.minimum(g, cap(q, (ex+.2, .1, fz), (.84*w, .1, .1), .022))
        out.append((g, GLASS))
    return out

def dist(p, c, var, sd):
    s = scene(p, c, var, sd); d = s[0][0]
    for a, _ in s[1:]: d = np.minimum(d, a)
    return d

BAYER = np.array([[0,8,2,10],[12,4,14,6],[3,11,1,9],[15,7,13,5]], F)/16 - .47

def dither(rgb, levels=13, amt=1.0):
    h, w = rgb.shape[:2]
    b = np.tile(BAYER, (h//4+1, w//4+1))[:h, :w, None]
    return np.clip(np.round(rgb*(levels-1) + b*amt)/(levels-1), 0, 1)

def closeup(part, bad, col, mat, x, y, z, ax, p, c, sd, gr, my):
    """Feinheiten, die man nur aus der Nähe sieht."""
    sk, ey, ha = mat == SKIN, mat == EYE, mat == HAIR; w = c["w"]; f = lambda *a: np.array(a, F)/255
    pore = noise3(p, 70, sd)*noise3(p, 53, sd+3); col[sk] *= (1-.22*np.clip(pore[sk]*2-.35, 0, 1))[:, None]
    fine = noise3(p, 95, sd+9); col[sk] *= (1+.05*fine[sk])[:, None]
    xs = x+.045*np.sin(y*1.6+sd); ex = .3*w; sx, sy = np.abs(xs)-ex, y-.055; r = np.hypot(sx, sy)/c["eye"]; an = np.arctan2(sy, sx*np.sign(xs))
    if part == "eyes":
        vein = np.abs(np.sin(an*(9 if bad else 6)+3*noise3(p, 16, sd))) < (.12 if bad else .06); m = ey & vein & (r > (.112 if bad else .085)); col[m] = f(28, 6, 12) if bad else f(176, 84, 76)
        if bad:
            for k in range(5): a = k*1.256+sd; m = ey & (np.hypot(sx-.058*np.cos(a), sy-.058*np.sin(a)) < .013); col[m] = f(196, 60, 44)      # Pupillen in der Pupille
            col[ey & (np.hypot(sx, sy) < .017)] = f(230, 214, 160)
            tear = sk & (z > .2) & (np.abs(np.abs(xs)-ex-.05-.02*np.sin(y*22)) < .013) & (y < -.05); col[tear] = f(16, 8, 12)
        else:
            i = ey & (r < .066) & (r > .032); col[i] *= (1+.45*np.sin(an[i]*24+3*np.sin(an[i]*7)))[:, None]; col[ey & (np.hypot(sx+.025, sy-.03) < .014)] = f(250, 250, 244)
    if part == "teeth":
        m = .24*c["mouth"]*(1.65 if bad else 1.12); bend = .32*x*x if bad else .1*x*x; yy = y-my-bend; hh = .125 if bad else .07; mo = sk & (z > .2) & ((x/m)**2+(yy/hh)**2 < 1); col[mo] = f(38, 10, 12)
        if bad:
            for row, (yc, th, fr, shade) in enumerate(((.062, .046, 66, 1), (-.058, .046, 58, .92), (.012, .024, 84, .6), (-.016, .018, 92, .45))):      # vier Reihen
                jag = .02*np.sin(x*fr*.5+row*2)+.01*np.sin(x*31+row); t = mo & (np.abs(yy-yc-jag*.5) < th*.72) & (np.abs(np.sin(x*fr+row)) > .22); col[t] = f(206, 188, 140)*shade*(1-.3*np.clip(gr[t, None], 0, 1))
            gum = mo & (np.abs(np.abs(yy)-.105) < .022); col[gum] = f(150, 34, 40)
            bl = sk & (np.abs(x-.1-.015*np.sin(y*30)) < .014) & (y < my-.08) & (z > .1); col[bl] = f(110, 16, 18)
        else:
            t = mo & (yy > -.018) & (np.abs(np.sin(x*27)) > .11); col[t] = f(222, 214, 192)*(1+.08*gr[t, None]); col[mo & (yy < -.03)] = f(150, 74, 74)
    if part == "hair":
        col[ha] *= (1+.35*np.sin(x[ha]*210+9*np.sin(y[ha]*7+x[ha]*4)))[:, None]; sc = sk & (y > .5)
        if bad:
            col[sc] = col[sc]*f(226, 196, 186)+f(16, 4, 4); seam = np.abs(x-.16-.05*np.sin(y*9)); s_ = sk & (y > .42) & (seam < .014); col[s_] = f(70, 8, 12)
            st_ = sk & (y > .42) & (seam < .075) & (np.abs(np.sin(y*36)) > .93); col[st_] = f(120, 124, 128)      # Klammern
            wet = sk & (y > .45) & (noise3(p, 7, sd+5) > .5); col[wet] = f(136, 52, 46)
        else: d_ = sc & (np.abs(np.sin(x*90+5*noise3(p, 5, sd))) > .9); col[d_] = col[d_]*.6+np.array(c["hair"], F)/255*.4
    if part == "skin":
        if bad:
            k = noise3(p, 5.2, sd+1)+.4*noise3(p, 15, sd); e = np.hypot((x-.5)/.26, (y+.36+.12*np.sin(x*9))/.2)+.22*k; a = sk & (e < .82); b = sk & (e >= .82) & (e < 1.0)
            col[a] = f(112, 30, 32)*(1+.5*gr[a, None]); fib = a & (np.abs(np.sin(x*60+y*24+4*k)) > .8); col[fib] = f(190, 92, 80); deep = a & (e < .34); col[deep] = f(8, 4, 6)
            col[b] = f(236, 216, 188); an_ = np.arctan2(y+.36, x-.5); sti = sk & (e > .74) & (e < 1.2) & (np.abs(np.sin(an_*8)) > .95); col[sti] = f(24, 20, 22)      # Faden
            g_ = a & (np.hypot(x-.5, (y+.4)*1.2) < .035); col[g_] = f(214, 200, 120)      # etwas schaut zurück
        else:
            for k in range(7): rr = np.random.default_rng(int(sd*100)+k); q = rr.random(2); m = sk & (np.hypot(x-.2-.6*q[0], y+.62-.6*q[1]) < .010+.007*q[0]); col[m] *= .62      # Leberflecken

def render(args):
    name, var = args[:2]; label = var; part = args[2] if len(args) > 2 else None
    if name.startswith("double"): label, var = "base", DOUBLE[name]
    if name == "larrysit": c = {**PEOPLE["larry"], "sit": True}
    else: c = PEOPLE[name]
    if part: c = {**c, "hat": None, "glasses": False, "beard": c["beard"] and part != "skin"}      # Hut und Brille ab
    if "angry" in var: c = {**c, "lid": -.02, "mouth": c["mouth"]*.92}
    if var == "cry": c = {**c, "lid": c["lid"]*.35-.02, "mouth": c["mouth"]*1.12}
    W, H = (480, 360) if part else (300, 600)
    sd = (zlib.crc32(name.encode()) % 1000)/100
    u, v = np.meshgrid(*[np.linspace(*r, dtype=F) for r in (((PARTS[part][0], PARTS[part][1], W), (PARTS[part][3], PARTS[part][2], H)) if part else ((-1.8, 1.8, W), (1.78, -5.42, H)))])
    u, v = u.ravel(), v.ravel()
    cam = 9.
    dx, dy, dz = u/cam, (v+.4)/cam, -np.ones_like(u)
    l = ln(dx, dy, dz); dx, dy, dz = dx/l, dy/l, dz/l
    t = np.full_like(u, 6.6); hit = np.zeros(u.shape, bool); idx = np.arange(u.size)
    for _ in range(70):
        p = (dx[idx]*t[idx], -.4+dy[idx]*t[idx], cam+dz[idx]*t[idx])
        d = dist(p, c, var, sd)
        t[idx] += d*.78
        h_ = d < .004; hit[idx[h_]] = True
        idx = idx[(~h_) & (t[idx] < 11.5)]
        if not idx.size: break
    hi = np.where(hit)[0]
    p = [dx[hi]*t[hi], -.4+dy[hi]*t[hi], cam+dz[hi]*t[hi]]
    s = scene(p, c, var, sd)
    ds = np.stack([a for a, _ in s]); mat = np.array([m for _, m in s])[ds.argmin(0)]
    e = .012; n = []
    for i in range(3):
        a = list(p); a[i] = p[i]+e; b = list(p); b[i] = p[i]-e
        n.append(dist(a, c, var, sd)-dist(b, c, var, sd))
    nl = ln(*n)+1e-6; n = [k/nl for k in n]
    x, y, z = p; ax = np.abs(x)
    # Farben
    col = np.zeros((hi.size, 3), F)
    def put(mask, rgb): col[mask] = np.array(rgb, F)/255
    sk = mat == SKIN
    put(sk, c["skin"]); put(mat == HAIR, c["hair"]); put(mat == CLOTH, c["cloth"]); put(mat == HAT, c["hatcol"]); put(mat == GLASS, (16, 16, 20))
    if "hat" in var: put(mat == HAT, (66, 62, 74))
    gr = noise3(p, 14, sd)*.5 + noise3(p, 31, sd+4)*.5
    col[sk] *= (1 + .10*gr[sk] + .08*noise3(p, 3, sd)[sk])[:, None]
    my = -.52
    # Augenringe, Wangenroete
    ring = np.exp(-(((ax-.3*c["w"])/.22)**2+((y+.02)/.17)**2))
    col[sk] *= (1-ring[sk, None]*np.array([.36, .44, .36], F))
    rd = np.exp(-(((ax-.45)/.2)**2+((y+.25)/.18)**2))
    col[sk] *= (1-rd[sk, None]*np.array([0, .13, .13], F))
    m = .24*c["mouth"]*(1.65 if "teeth" in var else 1)
    bend = .32*x*x if "teeth" in var else -.55*x*x+.03 if "angry" in var else -1.15*x*x+.05 if var == "cry" else -.12*x*x
    yy = y-my-bend
    lips = sk & (z > .3) & ((x/(m*1.08))**2+(yy/.1)**2 < 1)
    col[lips] *= np.array([.82, .66, .66], F)
    slit = sk & (z > .3) & (np.abs(yy+.005) < .013) & (ax < m*1.02)
    if "teeth" in var:
        mo = sk & (z > .2) & ((x/(m*1.05))**2+(yy/.088)**2 < 1)
        tooth = np.abs(np.sin(x*62+np.sign(yy)*.8)) > .3
        put(mo, (40, 14, 14)); put(mo & tooth & (np.abs(yy) > .008), (214, 204, 168))
    elif "true" in var:
        put(sk & (((x/.27)**2+((y+.86)/.46)**2) < 1.05) & (z < .62), (14, 4, 6))
    else: put(slit, (44, 20, 20))
    br = sk & (z > .3) & (np.abs(y-(.33+.10*np.cos((ax-.3)*5)-.06 if "angry" not in var else .2+.34*(ax-.13))) < (.032 if "angry" not in var else .042)) & (ax > .13) & (ax < .52)
    if var == "cry":      # Brauen innen hoch, rote Augen, nasse Wangen, offener Mund
        col[br] = col[br]/.35 if False else col[br]; b2 = sk & (z > .3) & (np.abs(y-(.43-.26*(ax-.13))) < .034) & (ax > .1) & (ax < .5); wein = np.exp(-(((ax-.3*c["w"])/.24)**2+((y-.0)/.2)**2)); col[sk] *= 1-wein[sk, None]*np.array([.0, .36, .34], F); br = b2
        offen = sk & (z > .3) & ((x/(m*.8))**2+((yy+.02)/.062)**2 < 1); put(offen, (46, 16, 18)); col[sk & (z > .3) & ((x/(m*.66))**2+((yy-.022)/.014)**2 < 1)] = np.array([.8, .76, .68], F)
        for k, (o1, w1) in enumerate(((.02, .026), (-.07, .016))):
            tr = sk & (z > .15) & (np.abs(ax-.3*c["w"]-o1-.03*np.sin(y*7+k+np.sign(x))) < w1) & (y < -.07) & (y > -.98+.2*k); col[tr] = col[tr]*.45+np.array([.5, .6, .68], F)*.75
        kinn = sk & (z > .2) & (np.hypot(x-.06, y+.98) < .05); col[kinn] = col[kinn]*.4+np.array([.5, .6, .68], F)*.7
    if "angry" in var:
        col[sk] *= np.array([1.06, .8, .78], F); fz_ = sk & (z > .3) & (np.abs(ax-.045) < .012) & (y > .2) & (y < .42); col[fz_] *= .5
    if "true" not in var: col[br] = col[br]*.35+np.array(c["hair"], F)/255*.5
    if c["style"] == "bald" or True:
        st = sk & (y < -.3) & (y > -1.0) & (c["build"] > .95)
        col[st] *= (1-.12*(gr[st, None] > 0))
    if ("peel" in var or "true" in var):
        k = noise3(p, 4.6, sd+1)+.35*noise3(p, 12, sd)
        a = sk & (y > -2) & (k > .56); b = sk & (y > -2) & (k > .46) & ~a
        put(a, (132, 46, 40)); col[a] *= (1+.35*gr[a, None]); put(b, (226, 204, 176))
    if "true" in var: col[sk] = col[sk]*np.array([.72, .72, .7], F)
    ey = mat == EYE
    if ey.any():
        w_ = c["w"]; ex = .3*w_
        xs = x+.045*np.sin(y*1.6+sd); side = np.sign(xs)
        gx = (.045 if "eyes" in var else 0)*side
        r = np.sqrt((np.abs(xs)-ex+gx*side)**2+(y-.055)**2)/c["eye"]
        if "true" in var:
            put(ey, (6, 4, 6)); put(ey & (r < .02), (250, 240, 220))
        else:
            put(ey, (206, 200, 186));
            col[ey] *= (1-.25*np.clip(r[ey]/.16, 0, 1)**3)[:, None]
            if "eyes" in var:
                put(ey & (r < .112), (12, 8, 10)); put(ey & (r > .112) & (r < .124), (150, 40, 34))
            else:
                put(ey & (r < .074), c["iris"]); put(ey & (r > .062) & (r < .074), (30, 34, 36)); put(ey & (r < .03), (8, 8, 10))
    cl = mat == CLOTH
    if not c.get('dress'): col[cl & (y < -3.3)] *= np.array([.5, .52, .58], F)     # Hose
    put((mat == HAT) & (y < -4), (34, 28, 26))                                        # Schuhe
    vn = cl & (ax < .42*np.clip((y+2.59)/1.2, 0, 1)) & (z > 0)
    put(vn, c["shirt"])
    if c.get("comic"):      # offener Kittel, darunter Kapitän Krümel (erfundener Comicheld)
        vn = cl & (ax < .6) & (z > 0) & (y > -3.3); put(vn, c["shirt"]); px, py = x-.0, (y+2.3)*(-1 if "frown" in var or "eyes" in var else 1); rr = np.sqrt(px**2+py**2); org = (226, 104, 48)
        put(vn & (np.abs(rr-.43) < .028), org); put(vn & (np.abs(py-.1) < .1) & (rr < .42), org)                                    # Gesicht, Augenmaske
        put(vn & (((np.abs(px)-.17)/.09)**2+((py-.1)/.055)**2 < 1), (238, 226, 196)); put(vn & (np.abs(py+.33-1.1*px*px) < .026) & (np.abs(px) < .25), org)   # Lachen
        put(vn & (np.abs(px+.05*np.sign(py-.6)) < .05) & (np.abs(py-.56) < .1), (240, 196, 70))                                       # Blitz auf der Stirn
    edge = cl & ~vn & (ax < .42*np.clip((y+2.59)/1.2, 0, 1)+.06) & (z > 0)
    col[edge] *= .55
    col[cl] *= (1+.1*np.sin(x[cl]*70)*np.sin(y[cl]*70)+.1*gr[cl])[:, None]
    if c.get("priest"):
        col[cl & (np.abs(y+1.36) < .13) & (z > .1)] = np.array([.12, .11, .12], F); col[cl & (np.abs(y+1.36) < .12) & (z > .1) & (ax < .17)] = np.array([.86, .84, .78], F)
        for by in (-1.75, -2.1, -2.45): col[cl & ((x-.02)**2+(y-by)**2 < .0016) & (z > .1)] = .75
        w_ = np.clip((z-.3)/.25, 0, 1)*np.clip((.62-ax)/.12, 0, 1)*np.clip((y+.95)/.15, 0, 1); pale = sk & (w_ > 0) & (y < .75)      # blasses Gesicht wie eine Maske
        col[pale] = col[pale]*(1-.55*w_[pale, None])+np.array([.80, .77, .68], F)*(col[pale].mean(-1, keepdims=True)/.6)*.55*w_[pale, None]
        seam = sk & (z > .2) & (np.abs(y+.5-.42*(ax-.26)) < .012) & (ax > .26) & (ax < .52); col[seam] *= .35; stitch = sk & (z > .2) & (np.abs(y+.5-.42*(ax-.26)) < .045) & (ax > .28) & (ax < .5) & (np.abs(np.sin(ax*52)) > .93); col[stitch] *= .4
        ct = mat == CAT; put(ct, (206, 160, 142)); col[ct] *= (1+.12*gr[ct])[:, None]; hx, hy = x+.32, y+2.12
        put(ct & (np.abs(hx) > .11) & (np.abs(hx) < .22) & (hy > .1) & (hy < .33), (176, 104, 96)); wrong = "eyes" in var or "teeth" in var or "true" in var
        ce = ct & (((np.abs(hx)-.09)/.052)**2+((hy-.01)/.04)**2 < 1) & (z > 1.2); put(ce, (8, 6, 8) if wrong else (186, 196, 120)); put(ce & (np.abs(np.abs(hx)-.09) < .012), (10, 8, 8)); put(ct & (np.abs(hx) < .025) & (np.abs(hy+.07) < .02), (150, 70, 70))
    if c.get("comic"):
        rg = np.exp(-(((ax-.3*c["w"])/.25)**2+((y-.03)/.2)**2)); col[sk] *= 1-rg[sk, None]*np.array([.42, .5, .5], F)
        crk = sk & (z > .3) & (np.abs(noise3(p, 3.3, 5)) < .03) & (y > -.5); col[crk] *= .72
        if "eyes" in var and ey.any():      # Spiralen statt Pupillen
            xs = x+.045*np.sin(y*1.6+sd); sx = np.abs(xs)-.3*c["w"]; sy = y-.055; rs = np.sqrt(sx**2+sy**2); an = np.arctan2(sy, sx*np.sign(xs))
            put(ey, (70, 24, 20)); put(ey & (np.sin(an+rs*95) > .1), (14, 8, 10)); put(ey & (rs < .02), (230, 90, 60))
    ha = mat == HAIR
    col[ha] *= (1+.35*np.sin(x[ha]*38+3*np.sin(y[ha]*5)))[:, None]
    hb = (mat == HAT) & (c["hat"] == "wide") & ("hat" not in var) & (y > .68) & (y < .86) & (np.abs(x) < .95)
    col[hb] *= .35
    if c.get("tie"): col[cl & (z > 0) & (ax < .075+.03*np.clip(-y-1.5, 0, 1)) & (y < -1.42) & (y > -2.62)] = np.array(c["tie"], F)/255
    if part: closeup(part, var != "base", col, mat, x, y, z, ax, p, c, sd, gr, my)
    # Licht: Neonroehre oben, kaltes Streulicht, Kantenlicht vom Fernseher
    def lam(L): L = np.array(L, F); L = L/np.linalg.norm(L); return np.clip(n[0]*L[0]+n[1]*L[1]+n[2]*L[2], 0, 1)
    key = lam((.35, .75, .75)); fill = lam((-.7, -.25, .6)); rim = lam((.95, .1, -.15))**1.5
    under = lam((0, -1, .5))
    light = key[:, None]*np.array([1.12, 1.06, .9], F) + fill[:, None]*np.array([.12, .19, .2], F) \
        + rim[:, None]*np.array([.22, .38, .46], F) + under[:, None]*np.array([.1, .05, .04], F) + .07
    # Schatten der Hutkrempe
    if c["hat"] == "wide" and "hat" not in var and "patchy" not in var:
        sh = (mat != HAT) & (y > -.15) & (y < .75); light[sh] *= .5
    # AO
    ao = np.ones(hi.size, F)
    for k in (.08, .2):
        q = [p[i]+n[i]*k for i in range(3)]; ao *= np.clip(.35+.65*dist(q, c, var, sd)/k, .25, 1)
    rgb = col*light*ao[:, None]
    if "true" in var: rgb[ey & (col[:, 0] > .9)] = (1, .95, .8)
    elif ey.any(): rgb[ey] = np.maximum(rgb[ey], col[ey]*.5)
    if (mat == GLASS).any():
        g = (mat == GLASS); rgb[g] += (np.abs(x[g]*.6+y[g]-.1 - .25*np.sign(x[g])) < .03)[:, None]*np.array([.25, .34, .36], F)
    facing = np.clip(n[2], 0, 1); rgb *= (.35+.65*np.clip(facing*2.4, 0, 1))[:, None]
    img = np.zeros((W*H, 3), F); al = np.zeros(W*H, F)
    img[hi] = np.clip(rgb, 0, 1)**.82; al[hi] = 1
    img = img.reshape(H, W, 3); al = al.reshape(H, W)
    g = img.mean(-1, keepdims=True); img = dither(g+(img-g)*.8)
    if part:
        os.makedirs(CLOSE, exist_ok=True); v_ = np.hypot(*np.meshgrid(np.linspace(-1, 1, W), np.linspace(-1, 1, H)))[..., None]
        full = (img*al[..., None]+np.array([.05, .06, .055], F)*(1-al[..., None]))*np.clip(1.32-.62*v_**2, .15, 1)
        Image.fromarray((np.clip(full, 0, 1)*255).astype(np.uint8)).save(os.path.join(CLOSE, f"{name}_{part}_{'ok' if var == 'base' else 'bad'}.png")); return name, var
    # dunkler Rand um die Figur
    pad = np.zeros_like(al)
    for sx, sy in ((1,0),(-1,0),(0,1),(0,-1)): pad = np.maximum(pad, np.roll(np.roll(al, sx, 1), sy, 0))
    pad[0] = 0; pad[:, 0] = 0; pad[:, -1] = 0
    out = np.zeros((H, W, 4), F); out[..., :3] = img*al[..., None] + .03*(1-al[..., None]); out[..., 3] = np.maximum(al, pad)
    os.makedirs(OUT, exist_ok=True)
    Image.fromarray((out*255).astype(np.uint8), "RGBA").save(os.path.join(OUT, f"{name}_{label}.png"))
    return name, var

if __name__ == "__main__":
    names = [a for a in sys.argv[1:] if a in PEOPLE] or list(PEOPLE); KIN = [n for n in PEOPLE if n.startswith("kin_")]
    jobs = [(n, v) for n in names for v in VARIANTS if not (n == "sprecherin" and v not in ("base", "eyes", "teeth", "true"))
            and not (n.startswith("double") and v != "base") and n not in ("larry", "pastor", "agent", "vogel", "anton", "wachmann") and not (n == "player" and v not in ("base", "peel", "teeth", "eyes", "true", "patchy", "cry")) and not (n in KIN and v not in ("base", "cry"))]
    if "larry" in names: jobs += [("larry", "cry")]+[("larry", v) for v in ("base", "frown", "eyes", "teeth", "true")]+[("pastor", v) for v in ("base", "eyes", "teeth", "true")]
    TOWN = [n for n in PEOPLE if n not in ("player", "larry", "pastor", "sprecherin", "agent", "vogel", "anton", "wachmann") and not n.startswith("double") and n not in KIN]
    jobs = [j for j in jobs if j[1] != "angry" or j[0] in TOWN]; jobs = [j for j in jobs if j[1] != "cry" or j[0] in TOWN+KIN+["player", "larry"]]
    for n in ("agent", "vogel", "anton", "wachmann"): jobs += [(n, "base")] if n in names else []
    if "wachmann" in names: jobs += [("wachmann", "teeth")]
    if "agent" in names: jobs += [("agent", "shades")]
    if "larry" in names: jobs += [("larrysit", v) for v in ("base", "frown", "eyes", "teeth", "true")]
    jobs += [(n, v, q) for n in names if n in TOWN for q in PARTS for v in ("base", BAD[q])]
    if "--neu" in sys.argv: jobs = [j for j in jobs if len(j) > 2 or j[1] == "angry" or j[0] in ("agent", "vogel", "anton", "larrysit", "wachmann")]
    if "--probe" in sys.argv: jobs = [j for j in jobs if len(j) > 2 or j[1] == "angry"]
    if "--weinen" in sys.argv: jobs = [j for j in jobs if len(j) == 2 and (j[1] == "cry" or j[0] in KIN or j == ("player", "patchy"))]
    with Pool(min(6, max(1, (os.cpu_count() or 4)-2))) as pool:
        for i, r in enumerate(pool.imap_unordered(render, jobs)): pass
    if ("pastor", "base") in jobs:      # im Traum trägt er einen Heiligenschein
        from PIL import ImageDraw
        for i, v in enumerate(("base", "eyes", "teeth", "true")):
            src = os.path.join(OUT, f"pastor_{v}.png"); im = Image.open(src).copy(); bg = Image.new("RGBA", im.size, (0, 0, 0, 0)); d = ImageDraw.Draw(bg)
            if i: d.ellipse((28, 8, 272, 252), outline=(214, 150, 60, 255), width=2+i)
            bg.alpha_composite(im); bg.save(os.path.join(OUT, f"larry_dream{i}.png")); os.remove(src)
    print(len(jobs), "Bilder ->", os.path.abspath(OUT))
