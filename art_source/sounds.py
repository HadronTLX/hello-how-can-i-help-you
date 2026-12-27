"""Alle Sounds werden synthetisiert.  python art_source/sounds.py"""
import os, wave, numpy as np
R = 44100; O = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "Assets", "sounds"); os.makedirs(O, exist_ok=True)
r = np.random.default_rng(4); T = lambda s: np.arange(int(R*s))/R
def lp(x, a):   # Tiefpass per FFT, zyklisch -> Loops ohne Knacken
    f = np.fft.rfft(x); k = np.fft.rfftfreq(len(x), 1/R); return np.fft.irfft(f/(1+(k/a)**2), len(x))
def save(n, x, g=.8):
    x = x/np.abs(x).max()*g
    with wave.open(f"{O}/{n}.wav", "wb") as w: w.setnchannels(1); w.setsampwidth(2); w.setframerate(R); w.writeframes((x*32767).astype("<i2").tobytes())
t = T(.12); save("beep", np.sin(2*np.pi*1950*t)*np.minimum(1, (.12-t)*60), .35)
t = T(1.6); save("doorbell", sum(np.sin(2*np.pi*f*np.maximum(t-o, 0))*np.exp(-np.maximum(t-o, 0)*3.4)*(t > o) for f, o in ((988, 0), (1976, 0), (783, .32), (1571, .32))), .4)
t = T(.9); save("register", r.normal(size=t.size)*np.exp(-t*60)*.6 + sum(np.sin(2*np.pi*f*t)*np.exp(-t*6) for f in (2093, 2637, 3520))*.4 + lp(r.normal(size=t.size), 900)*((t > .3) & (t < .5))*2, .5)
t = T(2.6); s = np.sign(np.sin(2*np.pi*np.cumsum(np.where((t*2.4) % 1 < .5, 520, 390))/R)); save("alarm", lp(s, 1800)*np.minimum(1, (2.6-t)*2), .4)
t = T(8.); hum = sum(np.sin(2*np.pi*f*t)*a for f, a in ((50, 1), (100, .7), (150, .3), (300, .12), (41, .6))); save("hum", hum*(1+.15*np.sin(2*np.pi*t/4))+lp(r.normal(size=t.size), 160)*6, .35)
t = T(12.); save("night", sum(np.sin(2*np.pi*f*t+2*np.sin(2*np.pi*t/12*k))*.5 for f, k in ((36, 1), (54, 2), (57, 1), (81.5, 1)))+lp(r.normal(size=t.size), 90)*14*(1+.6*np.sin(2*np.pi*t/6)), .5)
t = T(.5); save("static", lp(r.normal(size=t.size), 7000)*np.exp(-t*4), .3)
t = T(.05); save("blip", np.sin(2*np.pi*170*t)*np.sin(np.pi*t/.05), .3)
t = T(.05); save("blip_wrong", lp(np.sign(np.sin(2*np.pi*(96+400*t)*t)), 1500)*np.sin(np.pi*t/.05), .3)
t = T(2.2); x = np.zeros_like(t)
for o in (.1, .55, 1.0): u = np.maximum(t-o, 0); x += (t > o)*(np.sin(2*np.pi*70*u)*np.exp(-u*18)+lp(r.normal(size=t.size), 500)*np.exp(-u*30)*2)
save("knock", x, .8)
t = T(2.4); e = np.minimum(1, t*30)*np.exp(-t*1.3); save("stinger", e*(sum(np.sign(np.sin(2*np.pi*f*t*(1+.02*np.sin(31*t)))) for f in (311, 330, 349, 466, 494))*.2+lp(r.normal(size=t.size), 3000)*.8+np.sin(2*np.pi*44*t)*1.5), .85)
t = T(.25); save("paper", lp(r.normal(size=t.size), 5000)*np.sin(np.pi*t/.25)**2*(1+np.sin(90*t)), .25)
t = T(1.1); creak = np.sign(np.sin(2*np.pi*np.cumsum(150+110*np.sin(5*t))/R))*np.sin(np.pi*np.clip(t/.9, 0, 1))**2*.05
save("door", lp(r.normal(size=t.size), 2600)*np.exp(-t*55)*3+lp(creak, 1500)*1.2+lp(r.normal(size=t.size), 420)*np.sin(np.pi*np.clip(t, 0, 1))**2*1.6, .5)
t = T(1.2); save("can", lp(r.normal(size=t.size), 6000)*(np.exp(-t*70)*3+(t > .06)*np.exp(-np.maximum(t-.06, 0)*5)*.7)+np.sin(2*np.pi*(260+90*np.sin(38*t))*t)*(t > .6)*np.sin(np.pi*np.clip((t-.6)/.5, 0, 1))*.15, .5)
for i in range(3):
    t = T(.16); save(f"step{i}", lp(r.normal(size=t.size), 700+150*i)*np.exp(-t*34)+np.sin(2*np.pi*(78+9*i)*t)*np.exp(-t*40)*.5, .35)
t = T(.9); x = np.zeros_like(t)
for o in (.02, .22, .42): u = np.maximum(t-o, 0); x += (t > o)*(np.sin(2*np.pi*920*u)*np.exp(-u*42)+np.sin(2*np.pi*1730*u)*np.exp(-u*60)*.6)
save("glassknock", x, .45)
t = T(.5); save("lock", lp(r.normal(size=t.size), 4000)*(np.exp(-t*90)+(t > .17)*np.exp(-np.maximum(t-.17, 0)*70)), .5)
t = T(2.2); x = np.zeros_like(t)
for o in (.05, .2, .33, .8, .92, 1.05, 1.5, 1.6): u = np.maximum(t-o, 0); x += (t > o)*(lp(r.normal(size=t.size), 2200)*np.exp(-u*45)*2+np.sin(2*np.pi*(310+40*o)*u)*np.exp(-u*30)*.5)
save("rattle", x, .6)
t = T(6.); save("breath", lp(r.normal(size=t.size), 900)*(np.clip(np.sin(2*np.pi*t/3), 0, 1)**1.5+.45*np.clip(-np.sin(2*np.pi*t/3+.4), 0, 1)**2), .35)
t = T(3.); save("siren", lp(np.sign(np.sin(2*np.pi*np.cumsum(620+240*np.sin(2*np.pi*t*1.1))/R)), 1100)*np.minimum(1, (3-t)), .3)
t = T(.05); save("blip_him", lp(np.sign(np.sin(2*np.pi*62*t)), 700)*np.sin(np.pi*t/.05), .4)
t = T(1.6); save("shot", np.clip(lp(r.normal(size=t.size), 5000)*np.exp(-t*26)*6+np.sin(2*np.pi*(120*np.exp(-t*9)+34)*t)*np.exp(-t*7)*2, -1.4, 1.4)+lp(r.normal(size=t.size), 700)*np.exp(-t*4)*.8, .9)
t = T(1.1); save("heart", np.sin(2*np.pi*(52-14*t)*t)*(np.exp(-t*14)+(t > .28)*np.exp(-np.maximum(t-.28, 0)*17)*.75)+lp(r.normal(size=t.size), 120)*np.exp(-t*9)*3, .8)
t = T(1.8); x = np.zeros_like(t)
for o in (.0, .16, .33, .9, 1.05, 1.22): u = np.maximum(t-o, 0); x += (t > o)*(lp(r.normal(size=t.size), 5200)-lp(r.normal(size=t.size), 1500)*.4)*np.sin(np.pi*np.clip(u/.14, 0, 1))
save("scratch", x*(1+.6*np.sin(2*np.pi*46*t)), .4)
t = T(5.4); x = np.zeros_like(t)
for k in range(22): o = .4+k*.21+.03*(k % 3); u = np.maximum(t-o, 0); x += (t > o)*(lp(r.normal(size=t.size), 420)*np.exp(-u*26)*2.4+np.sin(2*np.pi*64*u)*np.exp(-u*24)*.6)
save("boots", x+lp(r.normal(size=t.size), 1500)*((t > 3) & (t < 5.2))*.22, .7)
t = T(7.); save("lament", sum(np.sin(2*np.pi*f*t+1.6*np.sin(2*np.pi*.31*t+f))*a for f, a in ((110, 1), (130.8, .7), (164.8, .5), (103.8, .6)))*np.sin(np.pi*np.clip(t/7, 0, 1))**1.5+lp(r.normal(size=t.size), 300)*2*np.sin(np.pi*t/7), .4)

# Treppe: Lampe quietscht, hinter der Wand spricht jemand, eine Tür fällt zu
t = T(1.4); save("creak", lp(np.sign(np.sin(2*np.pi*np.cumsum(420+170*np.sin(4.5*t)+60*np.sin(23*t))/R))*np.sin(np.pi*np.clip(t/1.3, 0, 1))**3, 2400), .22)
t = T(10.); syl = np.clip(np.sin(2*np.pi*3.1*t+1.4*np.sin(2*np.pi*.4*t)), 0, 1)*np.clip(np.sin(2*np.pi*t/5)+.45, 0, 1); voice = np.sign(np.sin(2*np.pi*np.cumsum(104+16*np.sin(2*np.pi*.7*t)+7*np.sin(2*np.pi*2.3*t))/R))
save("murmur", lp((voice*.5+r.normal(size=t.size)*.4)*syl, 520)+lp(r.normal(size=t.size), 200)*.5, .45)
t = T(1.8); save("slam", (np.sin(2*np.pi*(74*np.exp(-t*3)+30)*t)*np.exp(-t*6)*2+lp(r.normal(size=t.size), 900)*np.exp(-t*20)*4), .8)
t = T(8.); clack = np.zeros_like(t)
for k in range(8):
    for o in (0, .17): u = np.maximum(t-k-o, 0); clack += (t > k+o)*(lp(r.normal(size=t.size), 1300)*np.exp(-u*38)*2+np.sin(2*np.pi*88*u)*np.exp(-u*30))
save("train", clack+lp(r.normal(size=t.size), 260)*3.4, .5)

# Nacht: Radio mit Zahlen, Summen aus dem Bad, defekte Röhre
t = T(12.); band = lp(r.normal(size=t.size), 3200)-lp(r.normal(size=t.size), 700); num = np.zeros_like(t)
for k in range(9): o = .8+k*1.2; u = t-o; f = (392, 330, 294, 392, 330, 294, 262, 247, 196)[k]; num += ((u > 0) & (u < .7))*np.sign(np.sin(2*np.pi*f*.42*u+1.8*np.sin(2*np.pi*5*u)))*np.sin(np.pi*np.clip(u/.7, 0, 1))
save("radio", lp(num, 1100)*.9+band*.35*(1+.5*np.sin(2*np.pi*.4*t)), .4)
t = T(12.); mel = np.zeros_like(t)
for k, f in enumerate((262, 330, 294, 262, 247, 262, 220, 196, 220, 262, 247, 196)): u = t-k; mel += ((u > 0) & (u < 1))*(np.sin(2*np.pi*f*u*(1+.004*np.sin(2*np.pi*5*u)))+.35*np.sin(4*np.pi*f*u))*np.sin(np.pi*np.clip(u, 0, 1))**.7
save("humsong", lp(mel+r.normal(size=t.size)*.05, 900), .4)
t = T(6.); save("buzz", lp(np.sign(np.sin(2*np.pi*100*t))*(1+.6*np.sign(np.sin(2*np.pi*1.7*t+np.sin(9*t)))), 2600)*.6+np.sin(2*np.pi*50*t)*.5, .25)

# Gisela
t = T(3.2); save("purr", lp(r.normal(size=t.size), 420)*(.5+.5*np.sign(np.sin(2*np.pi*25*t)))*(.55+.45*np.sin(2*np.pi*.62*t))*np.minimum(1, np.minimum(t*3, (3.2-t)*3)), .4)
t = T(1.5); save("hiss", (lp(r.normal(size=t.size), 9000)-lp(r.normal(size=t.size), 1800))*np.minimum(1, t*18)*np.exp(-np.maximum(t-.7, 0)*4.5), .45)
t = T(.8); f = 520+260*np.sin(np.pi*np.clip(t/.62, 0, 1))-120*t; save("meow", lp(np.sign(np.sin(2*np.pi*np.cumsum(f)/R))*.5+np.sin(4*np.pi*np.cumsum(f)/R)*.4, 2100)*np.sin(np.pi*np.clip(t/.75, 0, 1))**.8, .3)
