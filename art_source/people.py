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
 "double1": P(skin=(128,126,120), hair=(40,36,34), style="bald", cloth=(34,34,38), shirt=(60,58,56), h=1.1, w=.86, jaw=.9, build=.9),
 "double2": P(skin=(150,138,126), hair=(56,44,36), cloth=(38,52,46), shirt=(110,104,94), h=1.08, w=.88, jaw=.9, build=.94, eye=1.25),
 "double3": P(skin=(172,146,128), hair=(66,48,38), cloth=(42,70,54), shirt=(150,144,128), h=1.06, w=.91, eye=1.25, lid=.2),
 "double4": P(skin=(192,154,132), hair=(72,50,38), cloth=(45,80,60), shirt=(182,174,154), h=1.05, w=.94, eye=1.3, lid=.22, mouth=1.15),
 "double5": P(skin=(204,162,138), hair=(74,52,38), cloth=(46,86,62), shirt=(196,188,166), h=1.03, w=.96, eye=1.22, lid=.24, mouth=1.3, build=1.08),
 # Fernsehen
 "sprecherin":P(skin=(214,178,160), hair=(196,170,116), style="bob", cloth=(110,36,44), shirt=(214,208,198), w=.93, jaw=.86, nose=.88, build=.88, eye=1.1, lid=.14),
}
DOUBLE = dict(double1="true", double2="patchy+peel+eyes", double3="patchy+teeth+eyes", double4="teeth+eyes+peel", double5="teeth")
VARIANTS = ["base", "hat", "shades", "patchy", "teeth", "peel", "eyes", "true"]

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

SKIN, EYE, HAIR, CLOTH, HAT, GLASS = range(6)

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
    d = np.minimum(d, ell(q, (.8*w, .0, -.05), (.09, .24, .16)))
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
    st = c["style"]; hat = c["hat"]
    if "hat" in var: hat = "beanie"
    if "patchy" in var: hat = None
    hn = .03*noise3(p, 9, sd)
    def shell(g): return ell(p, (0, .19, -.07), (.8*w+g, 1.0*h+g*.8, .9+g))
    if st != "bald":
        line = .52 + .1*np.cos(x*4+sd) - np.clip(-z+.35, 0, 1.2)*1.25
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
        t = smin(t, cap(q, (.42*bu, -3.7, -.15), (.45*bu, -5.15, -.12), .3)+.02*np.sin(y*9+sd), .1)
    out.append((t, CLOTH))
    out.append((ell(q, (.47*bu, -5.24, .1), (.27, .16, .46)), HAT))
    out.append((ell(q, (1.42*bu, -4.33, .06), (.17, .3, .2)), SKIN))
    p = P0; q = (ax, y, z)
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

def render(args):
    name, var = args; label = var
    if name.startswith("double"): label, var = "base", DOUBLE[name]
    c = PEOPLE[name]; sd = (zlib.crc32(name.encode()) % 1000)/100
    u, v = np.meshgrid(np.linspace(-1.8, 1.8, W, dtype=F), np.linspace(1.78, -5.42, H, dtype=F))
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
    bend = .32*x*x if "teeth" in var else -.12*x*x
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
    br = sk & (z > .3) & (np.abs(y-.33-.10*np.cos((ax-.3)*5)+.06) < .032) & (ax > .13) & (ax < .52)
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
    edge = cl & ~vn & (ax < .42*np.clip((y+2.59)/1.2, 0, 1)+.06) & (z > 0)
    col[edge] *= .55
    col[cl] *= (1+.1*np.sin(x[cl]*70)*np.sin(y[cl]*70)+.1*gr[cl])[:, None]
    ha = mat == HAIR
    col[ha] *= (1+.35*np.sin(x[ha]*38+3*np.sin(y[ha]*5)))[:, None]
    hb = (mat == HAT) & (c["hat"] == "wide") & ("hat" not in var) & (y > .68) & (y < .86) & (np.abs(x) < .95)
    col[hb] *= .35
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
    # dunkler Rand um die Figur
    pad = np.zeros_like(al)
    for sx, sy in ((1,0),(-1,0),(0,1),(0,-1)): pad = np.maximum(pad, np.roll(np.roll(al, sx, 1), sy, 0))
    pad[0] = 0; pad[:, 0] = 0; pad[:, -1] = 0
    out = np.zeros((H, W, 4), F); out[..., :3] = img*al[..., None] + .03*(1-al[..., None]); out[..., 3] = np.maximum(al, pad)
    os.makedirs(OUT, exist_ok=True)
    Image.fromarray((out*255).astype(np.uint8), "RGBA").save(os.path.join(OUT, f"{name}_{label}.png"))
    return name, var

if __name__ == "__main__":
    names = [a for a in sys.argv[1:] if a in PEOPLE] or list(PEOPLE)
    jobs = [(n, v) for n in names for v in VARIANTS if not (n == "sprecherin" and v not in ("base", "eyes", "teeth", "true"))
            and not (n.startswith("double") and v != "base") and not (n == "player" and v not in ("base", "peel", "teeth", "eyes", "true"))]
    with Pool(max(1, (os.cpu_count() or 4)-2)) as pool:
        for i, r in enumerate(pool.imap_unordered(render, jobs)): pass
    print(len(jobs), "Bilder ->", os.path.abspath(OUT))
