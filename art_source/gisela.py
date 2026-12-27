"""Gisela, die Katze ohne Fell, in allen Lebenslagen.  python art_source/gisela.py"""
import os, math, numpy as np
from PIL import Image
from multiprocessing import Pool
from people import ln, ell, sph, cap, smin, smax, noise3, dither
F = np.float32; W = H = 320; OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "Assets", "textures", "world"); SKIN, EYE, CLOTH, BOX = range(4)
def ry(p, a): c, s = math.cos(a), math.sin(a); return p[0]*c+p[2]*s, p[1], -p[0]*s+p[2]*c
def rx(p, a): c, s = math.cos(a), math.sin(a); return p[0], p[1]*c+p[2]*s, -p[1]*s+p[2]*c
def rz(p, a): c, s = math.cos(a), math.sin(a); return p[0]*c+p[1]*s, -p[0]*s+p[1]*c, p[2]
def chain(p, pts, r0, r1, k=.05):
    d = None; n = len(pts)-1
    for i in range(n): c = cap(p, pts[i], pts[i+1], r0+(r1-r0)*(i+.5)/n); d = c if d is None else smin(d, c, k)
    return d
def head(p, at, pose, yaw=0., pitch=0., roll=0., s=1.):
    q = (p[0]-at[0], p[1]-at[1], p[2]-at[2]); q = rz(rx(ry(q, yaw), pitch), roll); q = tuple(a/s for a in q); a = (np.abs(q[0]), q[1], q[2])
    d = ell(q, (0, .02, 0), (.40, .34, .37)); d = smin(d, ell(a, (.23, -.08, .16), (.17, .14, .16)), .1); d = smin(d, ell(q, (0, -.13, .30), (.17, .12, .17)), .08); d = smin(d, sph(q, (0, -.055, .455), .045), .05)
    hiss = pose == "hiss"; d = d+.012*np.sin(q[1]*46+3*np.abs(q[0]))*np.clip((q[1]-.05)*4, 0, 1)*np.clip(q[2]*3, 0, 1)
    if hiss: d = smax(d, -ell(q, (0, -.24, .40), (.12, .12, .2)), .03); d = smin(d, ell(q, (0, -.37, .20), (.13, .06, .17)), .05)
    # Ohren: groß, dünn. Beim Fauchen flach nach hinten
    e = rz((a[0]-.24, a[1]-.20, a[2]), -.95 if hiss else -.30 if pose != "sleep" else -.55); e = rx(e, -.5 if hiss else -.05); w = .19*np.clip(1-e[1]/.62, 0, 1)
    ear = np.maximum(np.maximum(np.abs(e[0])-w, np.abs(e[2]+.10*(1-(e[0]/.2)**2)-.05)-.022), np.maximum(-e[1]-.08, e[1]-.60))*.7; d = smin(d, ear, .05)
    out = [(d*s, SKIN)]
    closed = pose in ("sleep", "sick", "purr"); eye = sph(a, (.165, .035, .275), .088)
    if closed: out = [(smin(d, eye-.008, .02)*s, SKIN)]
    else: out.append((eye*s, EYE))
    return out, q
def scene(p, pose):
    x, y, z = p; G = -1.0
    if pose in ("sit", "purr"):
        b = smin(ell(p, (0, -.42, -.12), (.42, .58, .40)), ell(p, (0, .06, .02), (.29, .42, .28)), .2); a = (np.abs(x), y, z); b = smin(b, ell(a, (.33, -.72, .06), (.21, .28, .36)), .1)
        b = smin(b, cap(a, (.15, -.1, .2), (.13, -.92, .34), .085), .07); b = smin(b, ell(a, (.13, -.95, .42), (.1, .055, .15)), .05); b = smin(b, ell(a, (.36, -.95, .36), (.1, .05, .17)), .05); b = smin(b, chain(p, [(.3, -.93, -.3), (.62, -.94, -.1), (.72, -.94, .25), (.5, -.94, .5), (.22, -.94, .58)], .07, .035), .05); b = smin(b, cap(p, (0, .25, .02), (0, .5, .08), .17), .12); hd = head(p, (0, .66, .14), pose, .10, .06 if pose == "sit" else .22, .05 if pose == "sit" else .16)
    elif pose == "hiss":
        a = (np.abs(x), y, z); q = rz(p, .12); b = chain(q, [(-.62, -.1, -.2), (-.2, .28, -.15), (.25, .16, .0), (.5, -.05, .15)], .30, .24, .2)
        for fx, fz in ((-.72, -.28), (-.5, .12), (.36, .0), (.62, .34)): b = smin(b, chain(p, [(fx*.86, -.12, fz*.7), (fx, -.55, fz), (fx+.03, -.95, fz+.06)], .12, .06), .09)
        b = smin(b, chain(p, [(-.72, .0, -.3), (-.98, .35, -.36), (-.9, .75, -.36), (-1.05, 1.0, -.36)], .07, .03), .06); b = smin(b, cap(p, (.42, .05, .15), (.6, .15, .34), .17), .1); hd = head(p, (.62, .22, .46), pose, .12, .02, -.1, .95)
    elif pose in ("sleep", "sick"):
        b = smin(ell(p, (.12, -.62, -.1), (.72, .36, .5)), ell(p, (-.35, -.66, .1), (.42, .3, .42)), .15); b = b+.016*np.sin(x*26+z*4)*np.clip(y+.75, 0, 1)*np.clip(x+.2, 0, 1); b = smin(b, chain(p, [(.78, -.86, -.1), (.72, -.9, .42), (.2, -.92, .62), (-.3, -.92, .62)], .075, .04), .05); b = smin(b, cap(p, (-.2, -.88, .5), (-.62, -.92, .56), .075), .06); hd = head(p, (-.52, -.60, .36), pose, -.25, .30, .5, .92)
    elif pose == "walk":
        b = chain(p, [(-.6, -.18, 0), (-.1, -.12, 0), (.42, -.14, 0)], .27, .23, .2); b = b+.014*np.sin(x*30)*np.clip(-y+.1, 0, 1)
        for fx, dx, fz in ((-.62, -.24, .12), (-.52, .22, -.12), (.40, -.18, -.12), (.44, .26, .12)): b = smin(b, chain(p, [(fx, -.25, fz), (fx+dx*.4, -.6, fz), (fx+dx, -.95, fz)], .11, .055), .08)
        b = smin(b, chain(p, [(-.8, -.1, 0), (-1.05, .2, 0), (-1.02, .62, 0), (-.82, .82, 0)], .06, .03), .06); b = smin(b, cap(p, (.45, -.05, 0), (.68, .2, .05), .15), .1); hd = head(p, (.76, .34, .08), pose, .85, .05, 0, .9)
    elif pose == "scratch":
        a = (np.abs(x), y, z); b = smin(ell(p, (0, -.5, -.05), (.33, .5, .33)), ell(p, (0, .1, 0), (.26, .42, .25)), .2); b = smin(b, ell(a, (.27, -.76, .02), (.17, .26, .28)), .1); b = smin(b, ell(a, (.28, -.95, .24), (.09, .05, .16)), .05); s = np.where(x > 0, .24, -.06); b = smin(b, chain(a, [(.2, .15, .15), (.36, .3, .46), (.34, .62, .62)], .09, .07), .06); b = smin(b, ell(a, (.34, .66, .66), (.09, .10, .05)), .04); b = smin(b, chain(p, [(.2, -.9, -.3), (.62, -.94, -.2), (.86, -.7, -.2)], .06, .03), .05); hd = head(p, (0, .62, .16), "sit", -.06, -.14, .05)
    else:      # Karton mit Kapitän Krümel
        b = np.maximum(np.maximum(np.abs(x)-.78, np.abs(y+.62)-.38), np.abs(z)-.5); b = smax(b, -np.maximum(np.maximum(np.abs(x)-.73, np.abs(y+.2)-.5), np.abs(z)-.45), .01); c = ell(p, (0, -.36, 0), (.68, .25, .42))+.03*np.sin(x*9+z*6)*np.sin(z*11); return [(b, BOX), (c, CLOTH)], None
    ho, q = hd; o = [(smin(b, ho[0][0], .07), SKIN)]+ho[1:]
    if pose == "sick": o.append((np.maximum(ell(p, (.25, -.62, -.08), (.72, .42, .58))+.02*np.sin(x*12+z*7), -.72-y+.0*x), CLOTH)); o[-1] = (np.maximum(o[-1][0], -(x+.18)+.05*np.sin(z*14)), CLOTH)
    return o, q
def dist(p, pose): s, _ = scene(p, pose); return np.min(np.stack([a for a, _ in s]), 0)
def render(pose):
    u, v = np.meshgrid(np.linspace(-1.3, 1.3, W, dtype=F), np.linspace(1.56, -1.04, H, dtype=F)); u, v = u.ravel(), v.ravel(); cam = 7.; D = np.stack([u/cam, (v-.62)/cam, -np.ones_like(u)], 1); D /= np.linalg.norm(D, axis=1, keepdims=True); t = np.full_like(u, 5.2); hit = np.zeros(u.shape, bool); idx = np.arange(u.size)
    P = lambda i, tt: (D[i, 0]*tt, .62+D[i, 1]*tt, cam+D[i, 2]*tt)
    for _ in range(100):
        d = dist(P(idx, t[idx]), pose); t[idx] += d*.7; k = d < .003; hit[idx[k]] = True; idx = idx[(~k) & (t[idx] < 9.5)]
        if not idx.size: break
    hi = np.where(hit)[0]; p = P(hi, t[hi]); s, q = scene(p, pose); mat = np.array([m for _, m in s])[np.stack([a for a, _ in s]).argmin(0)]; e = .008; n = []
    for i in range(3): a, b = list(p), list(p); a[i] = p[i]+e; b[i] = p[i]-e; n.append(dist(a, pose)-dist(b, pose))
    nl = ln(*n)+1e-6; n = [k/nl for k in n]; x, y, z = p; col = np.zeros((hi.size, 3), F); f = lambda *c: np.array(c, F)/255; sk = mat == SKIN
    col[sk] = f(206, 160, 142); col[sk] *= (1+.07*noise3(p, 9, 2)+.06*noise3(p, 24, 5))[sk, None]; spot = np.clip(noise3(p, 2.3, 8)-.25, 0, 1); col[sk] *= 1-spot[sk, None]*np.array([.28, .34, .30], F); low = np.clip((-.72-y)/.25, 0, 1); col[sk] *= 1-low[sk, None]*np.array([.12, .26, .24], F); fold = np.abs(noise3((x*2.2, y*7, z*2), 1.2, 3)) < .05; col[sk & fold] *= .84
    if q is not None:
        a0 = np.abs(q[0]); face = sk & (np.abs(q[0]) < .5) & (np.abs(q[1]) < .9) & (q[2] > -.3)
        ear = face & (q[1] > .24) & (n[2] > .15) & (a0 > .12) & (ell(q, (0, .02, 0), (.40, .34, .37)) > .05); col[ear] = col[ear]*f(236, 158, 146)
        nose = face & (a0 < .055) & (np.abs(q[1]+.05) < .035) & (q[2] > .40); col[nose] = f(176, 92, 88); mth = face & (q[2] > .30) & (np.abs(q[1]+.135+.35*(a0-.06)**1) < .010) & (a0 < .11) & (pose != "hiss"); col[mth] = f(96, 46, 44); ln_ = face & (a0 < .008) & (q[1] < -.08) & (q[1] > -.14) & (q[2] > .35); col[ln_] = f(96, 46, 44)
        if pose == "hiss": m = face & (((q[0]/.115)**2+((q[1]+.24)/.115)**2) < 1) & (q[2] > .05); col[m] = f(96, 20, 26); th = m & (np.abs(a0-.065) < .018+(.0)) & (q[1] > -.24+.0) ; col[th] = f(236, 228, 204); tg = m & (q[1] < -.29); col[tg] = f(190, 96, 98)
        lid = face & (np.hypot(a0-.165, q[1]-.035) < .125); col[lid] *= .72
        if pose in ("sleep", "sick", "purr"): sl = face & (np.abs(q[1]-.02+1.8*(a0-.165)**2) < .012) & (np.abs(a0-.165) < .085) & (q[2] > .2); col[sl] = f(60, 30, 30)
        wh = face & (np.abs(np.sin(q[1]*58)) > .985) & (a0 > .07) & (a0 < .14) & (np.abs(q[1]+.11) < .04) & (q[2] > .3); col[wh] *= .5
        ey = mat == EYE; ex, eyy = a0-.165, q[1]-.035; col[ey] = f(176, 200, 118)*(1-.35*np.clip(np.hypot(ex, eyy)/.085, 0, 1)[ey, None]**2); r_ = (ex/(.015 if pose == "hiss" else .030))**2+(eyy/.066)**2; col[ey & (r_ < 1)] = f(8, 10, 8); hl = ey & (np.hypot(ex*np.sign(q[0])+.022, eyy-.03) < .014); col[hl] = f(250, 250, 240)
    m = mat == CLOTH; col[m] = f(40, 46, 52)*(1+.2*noise3(p, 7, 1)[m, None]); cx, cz = (x-.28, z*0+y+.45) if pose == "sick" else (x, z*1.0+.02); rr = np.hypot(cx, cz*1.25); org = f(226, 104, 48); g = m & ((n[1] > .2) if pose == "box" else (n[2] > .1)); col[g & (np.abs(rr-.27) < .022)] = org; col[g & (np.abs(cz+(.05 if pose == "box" else -.06)) < .055) & (rr < .27)] = org; col[g & (np.abs(cz-(.10 if pose == "box" else -.12)+(.7 if pose != "box" else -.7)*0*cx) < .016) & (np.abs(cx) < .15)] = org
    m = mat == BOX; col[m] = f(150, 112, 70)*(1+.10*noise3((x, y*8, z), 3, 2)[m, None])
    L = lambda a: np.clip(sum(n[i]*a[i]/math.sqrt(sum(k*k for k in a)) for i in range(3)), 0, 1); light = L((.35, .85, .6))[:, None]*np.array([1.10, 1.05, .92], F)+L((-.8, -.05, .5))[:, None]*np.array([.18, .22, .28], F)+(L((.95, .15, -.2))**1.5)[:, None]*np.array([.24, .36, .42], F)+.09; ao = np.ones(hi.size, F)
    for k in (.05, .14): ao *= np.clip(.35+.65*dist([p[i]+n[i]*k for i in range(3)], pose)/k, .2, 1)
    rgb = col*light*ao[:, None]; thin = sk & (y > .7) if pose == "sit" else sk & False; rgb[thin] *= np.array([1.1, .98, .96], F); ey = mat == EYE; rgb[ey] = np.maximum(rgb[ey], col[ey]*.75); rgb *= (.35+.65*np.clip(np.clip(n[2], 0, 1)*2.6, 0, 1))[:, None]
    img = np.zeros((W*H, 3), F); al = np.zeros(W*H, F); img[hi] = np.clip(rgb, 0, 1)**.80; al[hi] = 1; img = dither(img.reshape(H, W, 3)); al = al.reshape(H, W); pad = np.zeros_like(al)
    for a, b in ((1,0),(-1,0),(0,1),(0,-1)): pad = np.maximum(pad, np.roll(np.roll(al, a, 1), b, 0))
    pad[0] = pad[-1] = 0; pad[:, 0] = pad[:, -1] = 0
    out = np.zeros((H, W, 4), F); out[..., :3] = img*al[..., None]+.03*(1-al[..., None]); out[..., 3] = np.maximum(al, pad); Image.fromarray((out*255).astype(np.uint8), "RGBA").save(os.path.join(OUT, f"gisela_{pose}.png")); return pose
if __name__ == "__main__":
    with Pool(7) as pool: print(pool.map(render, ["sit", "purr", "hiss", "sleep", "sick", "walk", "scratch", "box"], 1))
