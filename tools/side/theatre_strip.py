# theatre_strip.py folder title [seconds between frames, 0.5]: of the frames in folder/clip makes strips of twelve (strip-1.jpg ...) and clip.webp. Ends with 3 when more than an eighth of the frames is missing
import glob, os, re, sys
from PIL import Image, ImageDraw
folder, title = sys.argv[1:3]; gap = float(sys.argv[3]) if len(sys.argv) > 3 else 0.5; FPS = 15
frames = sorted(glob.glob(os.path.join(folder, 'clip', 'f*.jpg')))
if not frames: print('   no frames in', folder); sys.exit(3)
at = lambda f: (int(os.path.basename(f)[1:5]) - 1) / FPS  # the numbers are moments: a slow computer leaves some out
picked, due = [], 0
for f in frames:
    if at(f) >= due - 1e-6: picked.append(f); due = at(f) + gap
W, H, COLS = 960, 540, 3
for page in range(0, len(picked), 12):
    part = picked[page:page + 12]; s = Image.new('RGB', (W * COLS, (H + 6) * ((len(part) + COLS - 1) // COLS)))
    for i, f in enumerate(part):
        im = Image.open(f).resize((W, H), Image.LANCZOS); ImageDraw.Draw(im).text((8, H - 16), '%s  %.1f s' % (title, at(f)), fill='white', stroke_width=2, stroke_fill='black'); s.paste(im, (i % COLS * W, i // COLS * (H + 6)))
    s.save(os.path.join(folder, 'strip-%d.jpg' % (page // 12 + 1)), quality=88)
small = [Image.open(f).resize((W, H), Image.LANCZOS) for f in frames]; ends = [at(f) for f in frames[1:]] + [at(frames[-1]) + 1 / FPS]
small[0].save(os.path.join(folder, 'clip.webp'), save_all=True, append_images=small[1:], duration=[max(1, round((b - at(f)) * 1000)) for f, b in zip(frames, ends)], loop=0, quality=72, method=2)
log = open(os.path.join(folder, 'log.txt'), encoding='utf8', errors='replace').read(); due = re.search(r'theatre: .* (\d+) frames due', log); due = int(due.group(1)) if due else len(frames)
print('   %d frames of %d, %d strips, clip.webp %.1f MB' % (len(frames), due, (len(picked) + 11) // 12, os.path.getsize(os.path.join(folder, 'clip.webp')) / 1e6))
if len(frames) < due * 0.875: sys.exit(3)
