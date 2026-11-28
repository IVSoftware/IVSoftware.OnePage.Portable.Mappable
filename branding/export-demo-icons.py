from pathlib import Path
from collections import deque
import json
import io
import struct
import shutil
import numpy as np
from PIL import Image

ROOT = Path(__file__).resolve().parents[2]
SOURCE = ROOT / 'IVSoftware.OnePage.Portable.Mappable/IVSoftware.OnePage.Maui.Prisma.Demo/Resources/Images/onepage.png'
OUT = ROOT / 'artifacts/onepage-icons-20261128'
BRANDING = ROOT / 'IVSoftware.OnePage.Portable.Mappable/branding'
MASTER = BRANDING / 'onepage-transparent-master.png'


def components(mask):
    height, width = mask.shape
    labels = np.zeros(mask.shape, dtype=np.int32)
    stats = []
    label = 0
    for y, x in np.argwhere(mask):
        if labels[y, x]:
            continue
        label += 1
        queue = deque([(int(y), int(x))])
        labels[y, x] = label
        count = 0
        left = right = int(x)
        top = bottom = int(y)
        while queue:
            cy, cx = queue.popleft()
            count += 1
            left, right = min(left, cx), max(right, cx)
            top, bottom = min(top, cy), max(bottom, cy)
            for ny, nx in ((cy-1, cx), (cy+1, cx), (cy, cx-1), (cy, cx+1)):
                if 0 <= ny < height and 0 <= nx < width and mask[ny, nx] and not labels[ny, nx]:
                    labels[ny, nx] = label
                    queue.append((ny, nx))
        stats.append(dict(label=label, count=count, box=[left, top, right+1, bottom+1]))
    return labels, sorted(stats, key=lambda item: item['count'], reverse=True)


def icon_frame(cropped, size):
    padding = 1 if size <= 32 else 2
    artwork = cropped.copy()
    artwork.thumbnail((size - 2 * padding, size - 2 * padding), Image.Resampling.LANCZOS)
    frame = Image.new('RGBA', (size, size))
    frame.alpha_composite(artwork, ((size-artwork.width)//2, (size-artwork.height)//2))
    pixels = np.array(frame)
    pixels[pixels[:, :, 3] == 0, :3] = 0
    return Image.fromarray(pixels)


def write_ico(cropped, path):
    sizes = [16, 20, 24, 32, 40, 48, 64, 96, 128, 256]
    payloads = []
    for size in sizes:
        stream = io.BytesIO()
        icon_frame(cropped, size).save(stream, format='PNG')
        payloads.append(stream.getvalue())
    offset = 6 + 16 * len(sizes)
    directory = bytearray(struct.pack('<HHH', 0, 1, len(sizes)))
    for size, data in zip(sizes, payloads):
        directory.extend(struct.pack('<BBBBHHII', size % 256, size % 256, 0, 0, 1, 32, len(data), offset))
        offset += len(data)
    path.write_bytes(bytes(directory) + b''.join(payloads))


if __name__ == '__main__':
    OUT.mkdir(parents=True, exist_ok=True)
    BRANDING.mkdir(parents=True, exist_ok=True)
    backup = OUT / 'original-onepage.png'
    if not backup.exists():
        shutil.copy2(SOURCE, backup)
    original = Image.open(backup).convert('RGBA')
    rgba = np.array(original)
    labels, stats = components(rgba[:, :, 3] >= 32)
    print(json.dumps(dict(size=original.size, components=stats[:12]), indent=2))
    # Retain the connected artwork and its original antialiased edge, removing
    # detached alpha debris without altering any retained RGB or alpha values.
    keep = labels == stats[0]['label']
    padded = np.pad(keep, 1)
    keep_edge = np.zeros_like(keep)
    for dy in range(3):
        for dx in range(3):
            keep_edge |= padded[dy:dy+keep.shape[0], dx:dx+keep.shape[1]]
    rgba[~keep_edge, 3] = 0
    rgba[rgba[:, :, 3] == 0, :3] = 0
    cleaned = Image.fromarray(rgba)
    cropped = cleaned.crop(cleaned.getbbox())
    master = Image.new('RGBA', original.size)
    master.alpha_composite(cropped, ((master.width-cropped.width)//2, (master.height-cropped.height)//2))
    master.save(MASTER)
    icon_frame(cropped, 512).save(OUT / 'appicon.png')
    write_ico(cropped, OUT / 'appicon.ico')

    targets = []
    for platform in ('Maui', 'WinForms'):
        for component in ('Prisma', 'Clickables', 'Deck', 'NavSearchBar', 'Views'):
            repo = 'IVSoftware.OnePage.Portable.Mappable' if component == 'Prisma' else f'IVSoftware.OnePage.{platform}.{component}'
            demo = ROOT / repo / f'IVSoftware.OnePage.{platform}.{component}.Demo'
            if platform == 'Maui':
                shutil.copy2(OUT / 'appicon.png', demo / 'Resources/AppIcon/appicon.png')
                shutil.copy2(MASTER, demo / 'Resources/Images/onepage.png')
            else:
                shutil.copy2(OUT / 'appicon.ico', demo / 'Resources/appicon.ico')
                shutil.copy2(MASTER, demo / 'Resources/onepage.png')
            targets.append(str(demo))

    # Inspect both cutouts at their coordinates in the centered original artwork.
    original_box = cleaned.getbbox()
    shift_x = (master.width-cropped.width)//2 - original_box[0]
    shift_y = (master.height-cropped.height)//2 - original_box[1]
    holes = [(270+shift_x, 410+shift_y), (560+shift_x, 410+shift_y)]
    assert all(master.getpixel(point)[3] == 0 for point in holes)
    assert master.getpixel((0, 0))[3] == 0
    report = dict(master=str(MASTER), native_size=master.size, artwork_box=master.getbbox(), transparent_hole_samples=holes, targets=targets)
    (OUT / 'export-report.json').write_text(json.dumps(report, indent=2))
    print(json.dumps(report, indent=2))

    preview = Image.new('RGB', (master.width*2, master.height), 'white')
    preview.paste(master, (0, 0), master)
    dark = Image.new('RGBA', master.size, '#002b36')
    dark.alpha_composite(master)
    preview.paste(dark.convert('RGB'), (master.width, 0))
    preview.save(OUT / 'master-light-dark.png')
