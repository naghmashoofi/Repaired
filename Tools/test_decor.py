import unittest
from PIL import Image, ImageColor
from generate_decor import OUT, outputs, panel, tile, master, CLAY, TEAL


class DecorTests(unittest.TestCase):
    def test_planters_differ_only_by_glaze(self):
        clay, teal, _ = outputs().values()
        self.assertEqual(clay.size, (96, 96))
        self.assertEqual(teal.size, clay.size)
        allowed = {ImageColor.getcolor(c, "RGBA") for c in
                   ("#293138", "#FFF0CE", "#DDA547", "#A95440", "#367570")}
        allowed.add((0, 0, 0, 0))
        differences = set()
        clay_master, teal_master = master(CLAY), master(TEAL)
        for a, b in zip(clay_master.get_flattened_data(), teal_master.get_flattened_data()):
            self.assertEqual(a[3], b[3])
            self.assertIn(a, allowed)
            self.assertIn(b, allowed)
            if a != b:
                differences.add((a, b))
        self.assertEqual(differences, {((169,84,64,255), (54,117,112,255))})
        self.assertEqual(clay.getchannel("A").tobytes(), teal.getchannel("A").tobytes())
        self.assertEqual(clay.getchannel("A").getextrema(), (0, 255))
        self.assertGreater(len(clay.getchannel("A").getcolors()), 2)

    def test_two_opaque_colours_and_edges(self):
        im = tile()
        self.assertEqual(im.size, (16, 16))
        self.assertEqual(set(im.get_flattened_data()), {(255,240,206,255), (54,117,112,255)})
        for n in range(16):
            self.assertEqual(im.getpixel((0,n)), im.getpixel((15,n)))
            self.assertEqual(im.getpixel((n,0)), im.getpixel((n,15)))

    def test_sample_panel_clearances(self):
        for w, h in [(20, 12), (44, 16)]:
            im = panel(w,h)
            self.assertEqual(im.size, (16*w,16*h))
            well = im.crop((16,16,16*w-16,16*h-16))
            self.assertEqual(set(well.get_flattened_data()), {(255,240,206,255)})
            for x, y in [(0,0), (w-1,h-1), (0,h//2), (w//2,0)]:
                self.assertEqual(im.crop((16*x,16*y,16*x+16,16*y+16)).tobytes(), tile().tobytes())

    def test_repeatable_and_matches_saved_png(self):
        for filename, im in outputs().items():
            self.assertEqual(im.tobytes(), outputs()[filename].tobytes())
            with Image.open(OUT / filename) as saved:
                self.assertEqual(saved.mode, "RGBA")
                self.assertEqual(saved.size, im.size)
                self.assertEqual(saved.tobytes(), im.tobytes())


if __name__ == "__main__":
    unittest.main()

