"""R12a PV-01..05. Run with Python and Pillow 13.0.0 from this directory."""
from pathlib import Path
from PIL import Image, ImageDraw

OUT = Path(__file__).resolve().parents[1] / "Assets/Art/Decor"
INK, LINEN, BRASS, CLAY, TEAL = "#293138", "#FFF0CE", "#DDA547", "#A95440", "#367570"


def master(glaze):
    """Only the glaze changes. Keep all foliage and trim indices fixed."""
    im = Image.new("RGBA", (768, 768))
    draw = ImageDraw.Draw(im)
    def scaled(points):
        return [(round(x*8), round(y*8)) for x,y in points]

    def polygon(points, colour):
        draw.polygon(scaled(points), colour, INK, width=16)

    # Paired pointed leaves and contrasting veins. No flowers or puzzle symbols.
    for x, y in [(22, 10), (69, 7), (45, 4), (8, 28), (86, 26), (28, 23), (64, 21)]:
        dx, dy = x - 47, y - 55
        mid = (47 + dx * .53, 55 + dy * .53)
        sides = [(mid[0] + sign * dy * .42, mid[1] - sign * dx * .42)
                 for sign in (-1, 1)]
        edge = []
        for side, steps in zip(sides, (range(65), range(64, -1, -1))):
            for step in steps:
                t = step / 64
                # Quadratic leaf, broad midpoint and tapered tip.
                edge.append(tuple((1-t)**2 * base + 2*(1-t)*t * control + t*t * tip
                                  for base, control, tip in zip((47,55), side, (x,y))))
        polygon(edge, TEAL)
        draw.line(scaled([(47, 55), (47 + dx * .74, 55 + dy * .74)]), LINEN, 1*8)
    draw.rounded_rectangle((160, 688, 600, 736), radius=24, fill=BRASS, outline=INK, width=16)
    polygon([(14, 50), (81, 50), (72, 88), (23, 88)], glaze)
    draw.polygon(scaled([(67, 55), (77, 55), (70, 85), (62, 85)]), INK)
    draw.line(scaled([(21, 59), (26, 78)]), LINEN, 2*8)
    draw.line(scaled([(25, 80), (62, 80)]), BRASS, 2*8)
    draw.rounded_rectangle((72, 344, 688, 448), radius=40, fill=glaze, outline=INK, width=16)
    draw.line(scaled([(15, 47), (75, 47)]), LINEN, 1*8)
    for x in (36, 47, 58):
        draw.polygon(scaled([(x, 63), (x+5, 68), (x, 73), (x-5, 68)]), BRASS)
    return im


def planter(glaze):
    return master(glaze).resize((96,96), Image.Resampling.BOX)


def tile():
    """Symmetric linen lattice on teal, periodic even through corners."""
    im = Image.new("RGBA", (16, 16), TEAL)
    for y in range(16):
        for x in range(16):
            distance = abs(2*x - 15) + abs(2*y - 15)
            if distance in (14, 16) or distance <= 4:
                im.putpixel((x, y), (255, 240, 206, 255))
    return im


def outputs():
    return {"CodePlanterClay.png": planter(CLAY), "CodePlanterTeal.png": planter(TEAL),
            "CodeBorder.png": tile()}


def panel(cols, rows):
    """Whole tiles around a clean 16 pixel margin outside the content well."""
    if min(cols, rows) < 5:
        raise ValueError("At least five tiles per axis required")
    im = Image.new("RGBA", (16*cols, 16*rows), LINEN)
    border = tile()
    for y in range(rows):
        for x in range(cols):
            if x in (0, cols-1) or y in (0, rows-1):
                im.paste(border, (16*x, 16*y))
    return im


if __name__ == "__main__":
    OUT.mkdir(parents=True, exist_ok=True)
    for filename, image in outputs().items():
        image.save(OUT / filename, compress_level=9)

