"""Die Monster als echte 3D-Figuren: dieselben Formen wie auf den PNGs (creature.py, people.py), nur als Mesh mit Skelett.
    python art_source/monster.py        Ausgabe: Assets/models/er1..er5.monster und Assets/textures/monster/er1..er5.png
Das Mesh steckt als Text in der .monster-Datei (gelesen von Code/World/Monster.cs). Textur: links Vorderseite, rechts Rückseite."""
import os, sys, json, base64, inspect, struct, numpy as np
from PIL import Image
from multiprocessing import Pool
import people, creature
ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "Assets"); F = np.float32; G = -5.33
BONES = ["Becken", "Brust", "Hals", "Kopf", "SchulterL", "EllbogenL", "HandL", "SchulterR", "EllbogenR", "HandR", "HuefteL", "KnieL", "FussL", "HuefteR", "KnieR", "FussR"]
PARENT = [-1, 0, 1, 2, 1, 4, 5, 1, 7, 8, 0, 10, 11, 0, 13, 14]
TW, TH = 512, 1024; U = (-1.8, 1.8); V = (1.78, -5.42)      # Bildausschnitt je Seite

REST = dict(head=(0, .78, .22), chest=(0, -1.05, .05), pelvis=(0, -2.7, -.05), tilt=0., sh=((-.84, -.45, .05), (.84, -.45, .05)), el=((-1.16, -2.0, .0), (1.16, -2.0, .0)),
    ha=((-1.32, -3.42, .18), (1.32, -3.42, .18)), kn=((-.46, -3.95, .1), (.46, -3.95, .1)), fo=((-.46, -5.12, -.05), (.46, -5.12, -.05)))
creature.POSE["double1"] = creature.POSE["double2"] = REST
src = inspect.getsource(creature.scene).replace('down = name == "double2"', "down = True").replace("def scene(", "def scene_(")
src = src.replace("np.sin(t)*(.34 if not down else .3)", "np.sin(t)*.26").replace("np.sin(t)*(.68 if not down else .5)", "np.sin(t)*.4")
src = src.replace("d = d+.034*fold*np.clip(.62-(y-.2), 0, 1)-.02", "d = d+np.where(np.abs(x) < .62, .024, .009)*fold*np.clip(.62-(y-.2), 0, 1)-.012")      # Arme und Beine glatter als auf dem Bild
exec(src, creature.__dict__); creature.scene = creature.scene_

def human(n):
    c = people.PEOPLE[n]; b = c["build"]
    return dict(pelvis=(0, -3.1, -.15), chest=(0, -2.3, -.17), neck=(0, -1.2, -.15), head=(0, -.72, -.05), sh=((-1.26*b, -2.05, -.18), (1.26*b, -2.05, -.18)), el=((-1.37*b, -2.95, -.07), (1.37*b, -2.95, -.07)),
        ha=((-1.42*b, -3.85, .03), (1.42*b, -3.85, .03)), hip=((-.42*b, -3.3, -.15), (.42*b, -3.3, -.15)), kn=((-.44*b, -4.2, -.13), (.44*b, -4.2, -.13)), fo=((-.45*b, -5.0, -.1), (.45*b, -5.0, -.1)))
# 0 = der auf den Stufen: kein Gesicht, nur flache Mulden
src0 = src.replace("def scene_(", "def scene0(").replace(".125 if name == 'double1' else .09), .05)", ".05), .12)")
exec(src0, creature.__dict__); scene1 = creature.scene
def faceless(p, name): o, q = creature.scene0(p, name); return [a for a in o if a[1] != creature.EYE], q
def use(i): creature.scene = faceless if i == 0 else scene1; creature.__dict__["scene"] = creature.scene
def skeleton(i):
    if i > 2: P = human(f"double{i}")
    else: P = {**REST, "neck": (0, -.3, .03), "hip": ((-.27, -2.75, -.05), (.27, -2.75, -.05)), "head": (0, .22, .1)}
    return np.array([P["pelvis"], P["chest"], P["neck"], P["head"], P["sh"][0], P["el"][0], P["ha"][0], P["sh"][1], P["el"][1], P["ha"][1], P["hip"][0], P["kn"][0], P["fo"][0], P["hip"][1], P["kn"][1], P["fo"][1]], F)

def sd(name): import zlib; return (zlib.crc32(name.encode()) % 1000)/100
def dist(p, i):
    if i < 3: return creature.dist(p, f"double{max(1, i)}")
    n = f"double{i}"; return people.dist(p, people.PEOPLE[n], people.DOUBLE[n], sd(n))

def nets(i, h):
    """Naive Surface Nets: eine Ecke je Zelle mit Vorzeichenwechsel, Vierecke je durchstoßener Kante."""
    ax = [np.arange(-2.15, 2.15, h, F), np.arange(G-.12, 1.75, h, F), np.arange(-1.25, 1.35, h, F)]; s = [len(a) for a in ax]
    g = np.stack(np.meshgrid(*ax, indexing="ij"), -1).reshape(-1, 3); d = np.concatenate([dist([k[:, 0], k[:, 1], k[:, 2]], i) for k in np.array_split(g, 40)]).reshape(s).astype(F)
    ins = d < 0; n = [k-1 for k in s]; cnt = np.zeros(n, F); pos = np.zeros(n+[3], F); c = [(a, b, e) for a in (0, 1) for b in (0, 1) for e in (0, 1)]
    sl = lambda o: tuple(slice(o[k], s[k]-1+o[k]) for k in range(3))
    for a in c:
        for k in range(3):
            if a[k]: continue
            b = list(a); b[k] = 1; da, db = d[sl(a)], d[sl(b)]; m = (da < 0) != (db < 0); t = np.where(m, da/np.where(m, da-db, 1), 0)
            for q in range(3): pos[..., q] += m*(a[q]+(t if q == k else 0))
            cnt += m
    act = cnt > 0; idx = np.full(n, -1); idx[act] = np.arange(act.sum()); cell = np.argwhere(act); v = (cell+pos[act]/cnt[act][:, None])*h+np.array([a[0] for a in ax]); quads = []
    for k in range(3):
        u, w = (k+1) % 3, (k+2) % 3; lo = [slice(None)]*3; hi = [slice(None)]*3; lo[k] = slice(0, s[k]-1); hi[k] = slice(1, s[k]); m = ins[tuple(lo)] != ins[tuple(hi)]; e = np.argwhere(m); e = e[(e[:, u] > 0) & (e[:, w] > 0) & (e[:, u] < n[u]) & (e[:, w] < n[w])]
        f = ins[tuple(lo)][tuple(e.T)]; du, dw = np.zeros(3, int), np.zeros(3, int); du[u] = 1; dw[w] = 1
        q = np.stack([idx[tuple((e-x).T)] for x in (0*du, du, du+dw, dw)], 1); q[~f] = q[~f][:, ::-1]; quads.append(q)
    return v.astype(F), np.concatenate(quads)

def grad(v, i, e=.012):
    n = np.zeros_like(v)
    for k in range(3): a = v.copy(); a[:, k] += e; b = v.copy(); b[:, k] -= e; n[:, k] = dist(list(a.T), i)-dist(list(b.T), i)
    return n/(np.linalg.norm(n, axis=1, keepdims=True)+1e-6)

def paint(i):
    """Farbe von vorn und von hinten, ohne gerichtetes Licht: derselbe Zeichencode wie bei den PNGs, nur mit parallelen Strahlen."""
    mod = creature if i < 3 else people; t = inspect.getsource(mod.render); out = []
    for back in (0, 1):
        k = t.replace("def render(", "def flat(").replace("light = lam", "light = 0*lam")
        if i < 3:
            k = k[:k.index("    img = ")] if "    img = " in k else k; k = k.replace("np.linspace(-3.6, 3.6, W, dtype=F)", "np.linspace(-1.8, 1.8, W, dtype=F)")
            k = k.replace("dx, dy, dz = u/cam, (v+1.8)/cam, -np.ones_like(u); l = ln(dx, dy, dz); dx, dy, dz = dx/l, dy/l, dz/l", "dx, dy, dz = 0*u, 0*u, -np.ones_like(u)*SGN").replace("np.full_like(u, 10.8)", "np.full_like(u, 11.)")
            k = k.replace("dx[idx]*t[idx], -1.8+dy[idx]*t[idx], cam+dz[idx]*t[idx]", "u[idx], v[idx], cam*SGN+dz[idx]*t[idx]").replace("dx[hi]*t[hi], -1.8+dy[hi]*t[hi], cam+dz[hi]*t[hi]", "u[hi], v[hi], cam*SGN+dz[hi]*t[hi]")
        else:
            k = k[:k.index("    facing = ")]
            k = k.replace("dx, dy, dz = u/cam, (v+.4)/cam, -np.ones_like(u)", "dx, dy, dz = 0*u, 0*u, -np.ones_like(u)*SGN").replace("    l = ln(dx, dy, dz); dx, dy, dz = dx/l, dy/l, dz/l\n", "")
            k = k.replace("dx[idx]*t[idx], -.4+dy[idx]*t[idx], cam+dz[idx]*t[idx]", "u[idx], v[idx], cam*SGN+dz[idx]*t[idx]").replace("dx[hi]*t[hi], -.4+dy[hi]*t[hi], cam+dz[hi]*t[hi]", "u[hi], v[hi], cam*SGN+dz[hi]*t[hi]")
            k = k.replace("light = key", "light = 0*key").replace("under[:, None]*np.array([.1, .05, .04], F) + .07", "0*under[:, None] + .95").replace("(W, H) = (480, 360)", "")
            k = k.replace("W, H = (480, 360) if part else (300, 600)", f"W, H = {TW}, {TH}")
        k = k.replace("    rgb = col*light*ao[:, None]", "    return hi, np.clip(col, 0, 1)*(.55+.45*ao[:, None])\n    rgb = col*light*ao[:, None]")
        if i == 0:
            for a in ("put(m, (10, 6, 8)); put(tooth, (226, 216, 190)); ", "put(face & (name == 'double1') & (np.abs(fx) < .345) & (np.abs(curve) < up+.014) & ~m, (120, 60, 58))"): assert a in k; k = k.replace(a, "pass; " if a.startswith("put(m,") else "pass")
            k = k.replace("np.array([.3, .62, .6], F)", "np.array([.12, .16, .14], F)").replace("vein = np.abs(noise3(p, 3.1, 7)) < .035", "vein = (np.abs(noise3(p, 3.1, 7)) < .035) & (y < -.1)")
        ns = mod.__dict__.copy(); ns.update(SGN=-1. if back else 1., W=TW, H=TH); exec(k, ns); hi, rgb = ns["flat"](f"double{max(1, i)}" if i < 3 else (f"double{i}", "base"))
        im = np.zeros((TW*TH, 3), F); al = np.zeros(TW*TH, bool); im[hi] = rgb; al[hi] = True; im = im.reshape(TH, TW, 3); al = al.reshape(TH, TW)
        from scipy.ndimage import distance_transform_edt      # Farbe über den Rand ziehen, sonst schimmert Schwarz durch
        j = distance_transform_edt(~al, return_distances=False, return_indices=True); im = im[j[0], j[1]]; out.append(people.dither(im, 20, .7))
    return np.concatenate(out, 1)

def build(i):
    use(i)
    h = .052 if i < 3 else .062; v, q = nets(i, h)
    for _ in range(2): d = dist(list(v.T), i); v = v-(grad(v, i)*np.clip(d, -h, h)[:, None]*.8).astype(F)
    n = grad(v, i); tri = np.concatenate([q[:, [0, 1, 2]], q[:, [0, 2, 3]]]); fn = np.cross(v[tri[:, 1]]-v[tri[:, 0]], v[tri[:, 2]]-v[tri[:, 0]])
    flip = (fn*n[tri].sum(1)).sum(1) < 0; tri[flip] = tri[flip][:, ::-1]; fn[flip] *= -1; area = np.linalg.norm(fn, axis=1); tri, fn = tri[area > 1e-9], fn[area > 1e-9]
    J = skeleton(i); ch = {0: J[1], 1: J[2], 2: J[3], 3: J[3]+(0, 1.1, .05), 6: J[6]+(0, -.6, .05), 9: J[9]+(0, -.6, .05), 12: J[12]+(0, -.15, .4), 15: J[15]+(0, -.15, .4)}; rad = [.35, .5, .15, .6, .13, .1, .14, .13, .1, .14, .2, .14, .12, .2, .14, .12] if i < 3 else [.75, .95, .4, .85, .33, .33, .25, .33, .33, .25, .34, .3, .3, .34, .3, .3]
    D = np.zeros((len(v), 16), F)
    for b in range(16):
        a = J[b]; e = ch.get(b, J[b+1] if b in (4, 5, 7, 8, 10, 11, 13, 14) else None); ba = np.array(e)-a; t = np.clip(((v-a)@ba)/(ba@ba), 0, 1); D[:, b] = np.maximum(np.linalg.norm(v-a-t[:, None]*ba, axis=1)-rad[b], .0)+.05
        if b in (4, 5, 6, 10, 11, 12): D[v[:, 0] > .02, b] += 3      # links bleibt links
        if b in (7, 8, 9, 13, 14, 15): D[v[:, 0] < -.02, b] += 3
    w = D**-4; o = np.argsort(-w, 1)[:, :2]; w2 = np.take_along_axis(w, o, 1); w2 /= w2.sum(1, keepdims=True)
    side = fn[:, 2] < 0; V_ = []; remap = {}; T = np.zeros_like(tri)      # Dreiecke nach vorn oder hinten, Ecken an der Naht doppelt
    key = tri+np.where(side, len(v), 0)[:, None]; uq, inv = np.unique(key, return_inverse=True); T = inv.reshape(tri.shape); base = uq % len(v); bk = uq >= len(v)
    P, N = v[base], n[base]; uu = (P[:, 0]-U[0])/(U[1]-U[0]); uu = np.clip(uu, .002, .998)*.5+bk*.5; vv = np.clip((P[:, 1]-V[0])/(V[1]-V[0]), .001, .999)
    S = 11.25; to = lambda p: np.stack([p[:, 2], p[:, 0], p[:, 1]-(G if 1 else 0)], 1)*S      # Spiel: x vorn, y links, z oben
    gp, gn, gj = to(P), np.stack([N[:, 2], N[:, 0], N[:, 1]], 1), to(J); rec = np.zeros(len(base), dtype=[("p", "<i2", 3), ("n", "i1", 3), ("uv", "<u2", 2), ("b", "u1", 2), ("w", "u1")])
    rec["p"] = np.round(gp*200); rec["n"] = np.round(gn*127); rec["uv"] = np.round(np.stack([uu, vv], 1)*65535); rec["b"] = o[base]; rec["w"] = np.round(w2[base, 0]*255); assert len(base) < 65536
    os.makedirs(f"{ROOT}/models", exist_ok=True); os.makedirs(f"{ROOT}/textures/monster", exist_ok=True)
    json.dump(dict(Vertices=len(base), Joints=[f"{a:.3f},{b:.3f},{c:.3f}" for a, b, c in gj], Parents=PARENT, VertexData=base64.b64encode(rec.tobytes()).decode(), IndexData=base64.b64encode(T.astype("<u2").tobytes()).decode(), __version=0, __references=[]), open(f"{ROOT}/models/er{i}.monster", "w"))
    Image.fromarray((paint(i)*255).astype(np.uint8)).save(f"{ROOT}/textures/monster/er{i}.png"); np.savez(f"{os.environ.get('TEMP')}/er{i}.npz", p=gp, n=gn, t=T, uv=np.stack([uu, vv], 1), j=gj); return i, len(base), len(T)

def portrait():
    """Das 2D-Bild von dem ohne Gesicht, für das Gespräch."""
    use(0); t = inspect.getsource(creature.render).replace("def render(", "def shot(").replace("put(m, (10, 6, 8)); put(tooth, (226, 216, 190)); ", "pass; ").replace("put(face & (name == 'double1') & (np.abs(fx) < .345) & (np.abs(curve) < up+.014) & ~m, (120, 60, 58))", "pass").replace("rgb[tooth] = np.maximum(rgb[tooth], ", "_ = (").replace("np.array([.3, .62, .6], F)", "np.array([.12, .16, .14], F)").replace("vein = np.abs(noise3(p, 3.1, 7)) < .035", "vein = (np.abs(noise3(p, 3.1, 7)) < .035) & (y < -.1)").replace('f"{name}_base.png"', '"friend_base.png"')
    creature.__dict__["scene"] = faceless; exec(t, creature.__dict__); creature.shot("double1")

if __name__ == "__main__":
    if sys.argv[1:] == ["bild"]: portrait(); sys.exit()
    with Pool(3) as pool:
        for r in pool.imap_unordered(build, [int(a) for a in sys.argv[1:]] or [0, 1, 2, 3, 4, 5]): print("er%d: %d Ecken, %d Dreiecke" % r)
