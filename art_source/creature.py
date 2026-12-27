"""Er, bevor er menschlich aussieht: double1 (kauernd) und double2 (steht, trägt Fetzen des Kittels).
    python art_source/creature.py     Ausgabe 600 x 600, doppelt so breit wie die Kundenkarten."""
import os, sys, numpy as np
from PIL import Image
from multiprocessing import Pool
from people import ln, ell, sph, cap, smin, smax, noise3, dither, OUT
F = np.float32; W = H = 600; G = -5.33
SKIN, EYE, HAIR, RAG = range(4)

def cone(p, a, b, r1, r2):
    ba = [b[i]-a[i] for i in range(3)]; pa = [p[i]-a[i] for i in range(3)]
    h = np.clip(sum(pa[i]*ba[i] for i in range(3))/sum(q*q for q in ba), 0, 1)
    return ln(*[pa[i]-ba[i]*h for i in range(3)])-(r1+(r2-r1)*h)

POSE = {
 # Kopf, Brust, Becken, dann je Seite (links, rechts): Schulter, Ellbogen, Hand, Knie, Fuss
 "double1": dict(head=(-.22, -.62, .75), chest=(.05, -2.45, .15), pelvis=(.35, -3.95, -.55), tilt=.16,
    sh=((-.72, -1.98, .3), (.72, -1.72, .2)), el=((-1.05, -3.35, .75), (.62, -3.45, .95)), ha=((-2.05, -4.95, 1.25), (.55, -5.0, 1.65)),
    kn=((-1.95, -3.55, .1), (2.05, -2.75, -.1)), fo=((-.75, -5.1, -.3), (1.75, -5.12, .25))),
 "double2": dict(head=(-.42, .72, .3), chest=(-.05, -1.05, .05), pelvis=(-.12, -2.6, -.1), tilt=.24,
    sh=((-1.0, -.5, .1), (.82, -.42, .05)), el=((-1.12, -1.95, .1), (1.75, -1.05, .15)), ha=((-1.5, -2.95, .4), (1.5, -2.15, .5)),
    kn=((-.62, -3.95, .1), (.95, -3.5, .3)), fo=((-1.45, -5.1, -.35), (.92, -5.14, .2))),
}

def scene(p, name):
    P = POSE[name]; x, y, z = p; hd, ch, pe = P["head"], P["chest"], P["pelvis"]
    # Brustkorb mit Rippen, Bauch eingefallen
    d = ell(p, ch, (.6, .82, .42)); rx = x-ch[0]; ry = y-ch[1]
    d = d+.026*np.sin((ry+.42*np.abs(rx))*17)*np.clip(1.1-np.abs(ry)*.9, 0, 1)*(np.abs(rx) > .09)
    d = smin(d, cone(p, (ch[0], ch[1]-.5, ch[2]-.05), pe, .3, .27), .22); d = smin(d, ell(p, pe, (.44, .3, .32)), .16)
    nk = (hd[0], hd[1]-.5, hd[2]-.16); d = smin(d, cone(p, (ch[0], ch[1]+.6, ch[2]), nk, .2, .125), .2)
    for s in (0, 1):
        sh, e, h, k, f = P["sh"][s], P["el"][s], P["ha"][s], P["kn"][s], P["fo"][s]; o = -1 if s == 0 else 1
        d = smin(d, cone(p, (ch[0]+.2*o, ch[1]+.58, ch[2]+.12), sh, .1, .13), .14)
        a = smin(sph(p, sh, .19), cone(p, sh, e, .125, .085), .1); a = smin(a, sph(p, e, .115), .07); a = smin(a, cone(p, e, h, .095, .07), .05)
        a = smin(a, ell(p, h, (.15, .11, .16)), .07)
        for i in range(5):    # Finger mit Gelenk und Kralle
            t = (i-2)*.42; down = name == "double2"; kink = .12*np.sin(i*2.1+s)
            kx = h[0]+np.sin(t)*(.34 if not down else .3)+(kink if down else 0); kz = h[2]+(np.cos(t)*.34 if not down else .1); ky = h[1]+(.06 if not down else -.34)
            tx = h[0]+np.sin(t)*(.68 if not down else .5)-(kink if down else 0); tz = h[2]+(np.cos(t)*.66 if not down else .16); ty = (G+.05) if not down else h[1]-.72
            a = smin(a, cone(p, h, (kx, ky, kz), .05, .042), .03); a = smin(a, cone(p, (kx, ky, kz), (tx, ty, tz), .04, .012), .02)
        hip = (pe[0]+.27*o, pe[1]-.02, pe[2]); l = smin(cone(p, hip, k, .23, .13), sph(p, k, .165), .08); l = smin(l, cone(p, k, f, .125, .075), .06)
        for i in range(4):
            t = (i-1.5)*.4+.25*o; l = smin(l, cone(p, f, (f[0]+np.sin(t)*.5, G+.05, f[2]+np.cos(t)*.52), .085, .015), .04)
        d = smin(d, np.minimum(a, l), .06)
    if name == 'double2':
        w = noise3(p, 2.2, 4); fold = np.sin(y*15+w*4.5+x*5)+.6*np.sin(y*27-x*9+w*6)
        d = d+.034*fold*np.clip(.62-(y-.2), 0, 1)-.02
    # Kopf: glatter Schädel, spitz nach unten
    c, s_ = np.cos(P["tilt"]), np.sin(P["tilt"]); hx, hy = x-hd[0], y-hd[1]; q = (hx*c+hy*s_, -hx*s_+hy*c, z-hd[2]); aq = (np.abs(q[0]), q[1], q[2])
    if name == 'double2':
        k = smin(ell(q, (0, .1, 0), (.36, .44, .4)), ell(q, (0, -.26, .06), (.25, .3, .29)), .16); k = smin(k, cap(q, (0, .06, .36), (0, -.1, .46), .045), .06)
        k = np.minimum(k, ell(aq, (.37, .02, 0), (.05, .12, .08)))
    else: k = smin(ell(q, (0, .12, 0), (.45, .52, .48)), ell(q, (0, -.32, .08), (.27, .42, .34)), .22)
    ez = .47 if name == 'double1' else .4
    k = smax(k, -sph(aq, (.185 if name == 'double1' else .15, .1, ez), .125 if name == 'double1' else .09), .05); k = smin(k, cap(aq, (.05, .27, ez-.05), (.3, .24, ez-.15), .035), .06)
    d = smin(d, k, .05)
    out = [(d, SKIN), (sph(aq, (.185, .1, .335), .115) if name == 'double1' else sph(aq, (.15, .1, .285), .088), EYE)]
    if name == "double2":
        hr = np.maximum(ell(q, (0, .14, -.04), (.42, .48, .45)), .27-q[1]-.5*np.clip(-q[2]+.1, 0, 1)+.02*np.sin(q[0]*40)); out.append((hr, HAIR))
        # Fetzen des Kittels um die Hüfte und eine Schulter
        ap = np.maximum(smin(ell(p, (pe[0], pe[1]+.1, pe[2]), (.6, .5, .5)), cone(p, pe, (pe[0]+.1, -3.7, .05), .5, .66), .2), np.maximum(y-(pe[1]+.32), (-3.55+.25*np.sin(x*8)+.16*np.sin(x*21))-y))
        out.append((np.maximum(ap, .16*(noise3(p, 3.4, 5)-.45))+.012*np.sin(x*9+y*4), RAG))
    return out, q

def dist(p, name):
    s, _ = scene(p, name); d = s[0][0]
    for a, _m in s[1:]: d = np.minimum(d, a)
    return d

def render(name):
    u, v = np.meshgrid(np.linspace(-3.6, 3.6, W, dtype=F), np.linspace(1.78, -5.42, H, dtype=F)); u, v = u.ravel(), v.ravel(); cam = 14.
    dx, dy, dz = u/cam, (v+1.8)/cam, -np.ones_like(u); l = ln(dx, dy, dz); dx, dy, dz = dx/l, dy/l, dz/l
    t = np.full_like(u, 10.8); hit = np.zeros(u.shape, bool); idx = np.arange(u.size)
    for _ in range(90):
        p = (dx[idx]*t[idx], -1.8+dy[idx]*t[idx], cam+dz[idx]*t[idx]); d = dist(p, name); t[idx] += d*.75
        k = d < .004; hit[idx[k]] = True; idx = idx[(~k) & (t[idx] < 17)]
        if not idx.size: break
    hi = np.where(hit)[0]; p = [dx[hi]*t[hi], -1.8+dy[hi]*t[hi], cam+dz[hi]*t[hi]]; s, q = scene(p, name)
    mat = np.array([m for _, m in s])[np.stack([a for a, _ in s]).argmin(0)]; e = .012; n = []
    for i in range(3):
        a = list(p); a[i] = p[i]+e; b = list(p); b[i] = p[i]-e; n.append(dist(a, name)-dist(b, name))
    nl = ln(*n)+1e-6; n = [k/nl for k in n]; x, y, z = p; col = np.zeros((hi.size, 3), F); sk = mat == SKIN
    def put(m, rgb): col[m] = np.array(rgb, F)/255
    put(sk, (222, 214, 206) if name == "double1" else (200, 156, 128)); put(mat == HAIR, (58, 40, 30)); put(mat == RAG, (44, 82, 60))
    P = POSE[name]
    for grp, r_ in ((P["el"], .3), (P["ha"], .34), (P["kn"], .36), (P["fo"], .4), (P["sh"], .3)):   # Gelenke rosig, wund
        for j in grp: w = np.exp(-((x-j[0])**2+(y-j[1])**2+(z-j[2])**2)/r_**2); col[sk] *= 1-w[sk, None]*np.array([.0, .16, .17], F)
    col[sk] *= (1+.05*noise3(p, 9, 1)+.05*noise3(p, 26, 3))[sk, None]
    vein = np.abs(noise3(p, 3.1, 7)) < .035; col[sk & vein] *= np.array([.84, .86, .96], F)
    if name == 'double2':
        for s2 in (0, 1):
            hx_, hy_, hz_ = P['ha'][s2]; w = np.clip(1.5-ln(x-hx_, y-hy_+.25, z-hz_)/.62, 0, 1); col[sk] *= 1-w[sk, None]*np.array([.06, .5, .5], F)
        rash = np.clip(noise3(p, 1.7, 9)-.2, 0, 1); col[sk] *= 1-rash[sk, None]*np.array([.05, .45, .45], F)
    claw = sk & ((y < G+.2) if name == "double1" else ((y < P["ha"][0][1]-.5) & (y > -4.95) & (np.abs(x) > .75))); col[claw & (name == 'double1')] *= np.array([.62, .4, .36], F)
    face = sk & (np.abs(q[0]) < .5) & (np.abs(q[1]) < .85) & (q[2] > .05); fx, fy = q[0], q[1]
    ring = np.exp(-(((np.abs(fx)-.185)/.15)**2+((fy-.1)/.15)**2)); col[face] *= 1-ring[face, None]*np.array([.3, .62, .6], F)
    if name == 'double2':
        br = face & (np.abs(fy-.25+.22*np.abs(fx)) < .022) & (np.abs(fx) > .06) & (np.abs(fx) < .27); col[br] *= .35
        mo = face & ((fx-.02)**2/.012+(fy+.27+.5*fx*fx)**2/.0016 < 1); put(mo, (70, 20, 20)); put(mo & (fy > -.262), (206, 190, 160))
    curve = fy+.27-1.15*fx*fx; saw = np.abs(((fx*15) % 1)-.5)*2; up = .105*(1-(fx/.33)**2)         # gezacktes Grinsen
    m = face & (name == 'double1') & (np.abs(fx) < .32) & (np.abs(curve) < up); tooth = m & ((curve > up-.085*saw) | (curve < -up+.085*(1-saw)))
    put(m, (10, 6, 8)); put(tooth, (226, 216, 190)); put(face & (name == 'double1') & (np.abs(fx) < .345) & (np.abs(curve) < up+.014) & ~m, (120, 60, 58))
    ey = mat == EYE; human = name == 'double2'; r = np.sqrt((np.abs(fx)-(.15 if human else .185))**2+(fy-.1)**2); put(ey, (30, 40, 34)); put(ey & (r < .085), (64, 168, 112)); put(ey & (r < .055), (150, 232, 178)); put(ey & (r < .022), (6, 10, 8))
    if human: put(ey, (212, 204, 186)); put(ey & (r < .034), (70, 110, 92)); put(ey & (r < .014), (6, 8, 8))
    def lam(L): L = np.array(L, F); L /= np.linalg.norm(L); return np.clip(n[0]*L[0]+n[1]*L[1]+n[2]*L[2], 0, 1)
    light = lam((.35, .8, .65))[:, None]*np.array([1.02, .99, .92], F)+lam((-.8, -.1, .5))[:, None]*np.array([.16, .2, .3], F)+(lam((.9, .1, -.3))**1.5)[:, None]*np.array([.2, .32, .4], F)+.08
    ao = np.ones(hi.size, F)
    for k in (.07, .2): ao *= np.clip(.3+.7*dist([p[i]+n[i]*k for i in range(3)], name)/k, .2, 1)
    rgb = col*light*ao[:, None]; rgb[ey] = np.maximum(rgb[ey], col[ey]*.95); rgb[tooth] = np.maximum(rgb[tooth], col[tooth]*.45); rgb *= (.3+.7*np.clip(np.clip(n[2], 0, 1)*2.4, 0, 1))[:, None]
    img = np.zeros((W*H, 3), F); al = np.zeros(W*H, F); img[hi] = np.clip(rgb, 0, 1)**.82; al[hi] = 1; img = dither(img.reshape(H, W, 3)); al = al.reshape(H, W); pad = np.zeros_like(al)
    img[0] = 0; al[0] = 0; al[-1] = al[-1]
    for a, b in ((1,0),(-1,0),(0,1),(0,-1)): pad = np.maximum(pad, np.roll(np.roll(al, a, 1), b, 0))
    pad[0] = 0
    out = np.zeros((H, W, 4), F); out[..., :3] = img*al[..., None]+.03*(1-al[..., None]); out[..., 3] = np.maximum(al, pad)
    Image.fromarray((out*255).astype(np.uint8), "RGBA").save(os.path.join(OUT, f"{name}_base.png")); return name

if __name__ == "__main__":
    with Pool(2) as pool: print(pool.map(render, list(POSE)))
