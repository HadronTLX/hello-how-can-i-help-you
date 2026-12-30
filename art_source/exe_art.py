"""Symbol und Startbild für die exportierte exe. Aufruf im Projektordner: python art_source/exe_art.py"""
from PIL import Image, ImageDraw, ImageFont, ImageFilter
import numpy as np
P = "Assets/textures/people/"
face = Image.open(P + "double5_base.png").convert("RGBA"); box = face.getbbox(); w = face.width
top = box[1]; side = int(w * .62); left = (w - side) // 2
head = face.crop((left, max(0, top - side // 20), left + side, max(0, top - side // 20) + side))
icon = Image.new("RGBA", head.size, (14, 22, 16, 255)); icon.alpha_composite(head)
icon.resize((256, 256), Image.NEAREST).save("art_source/icon.ico", sizes=[(s, s) for s in (16, 24, 32, 48, 64, 128, 256)])
img = Image.new("RGB", (1920, 1080), (4, 5, 4)); f = lambda s: ImageFont.truetype("C:/Windows/Fonts/consolab.ttf", s)
big = head.resize((900, 900), Image.NEAREST); a = np.asarray(big).astype(float); shade = np.clip(np.linspace(-.35, .75, 900), 0, 1)[None, :, None]
dark = Image.fromarray(np.concatenate([a[..., :3] * shade * .55, a[..., 3:]], 2).astype("uint8"), "RGBA"); img.paste(dark, (1000, 180), dark)
d = ImageDraw.Draw(img); [d.text((156, 370 + i * 92), t, font=f(84), fill=(239, 230, 204)) for i, t in enumerate(("HELLO,", "HOW CAN I", "HELP YOU"))]
d.text((158, 670), "Der Laden öffnet gleich.", font=f(28), fill=(165, 156, 132)); img.save("art_source/startup.png")
