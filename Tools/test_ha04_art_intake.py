import tempfile,unittest
from pathlib import Path
from PIL import Image
from ha04_art_intake import decode,trim,normalize_npc,normalize_interior,sha,immutable_copy

class ArtIntakeTests(unittest.TestCase):
    def test_cutout_preserves_every_nonzero_alpha_and_original(self):
        image=Image.new('RGBA',(40,30));image.paste((70,100,90,254),(5,4,35,26));image.putpixel((4,3),(80,90,100,1))
        cropped,box=trim(image)
        self.assertEqual((4,3,35,26),box);self.assertEqual((0,254),cropped.getchannel('A').getextrema());self.assertEqual((40,30),image.size)
        self.assertEqual((80,90,100,1),cropped.getpixel((0,0)))
    def test_npc_aspect_baseline_and_alpha(self):
        image=Image.new('RGBA',(60,120));image.paste((40,120,100,254),(15,15,45,105))
        output,op=normalize_npc(image)
        self.assertEqual((256,256),output.size);self.assertEqual([75,224],op['contentSize']);self.assertEqual((90,16,165,240),output.getchannel('A').getbbox());self.assertLessEqual(output.getchannel('A').getextrema()[1],255)
    def test_npc_peripheral_specks_do_not_shift_body_baseline(self):
        image=Image.new('RGBA',(100,200));image.paste((40,120,100,254),(40,20,60,180));image.putpixel((0,0),(50,80,90,1));image.putpixel((99,199),(50,80,90,7))
        output,op=normalize_npc(image)
        self.assertEqual(2,op['removedPeripheralAlpha1To7Pixels']);self.assertEqual((40,20,60,180),op['sourceCrop']);self.assertEqual((114,16,142,240),output.getchannel('A').getbbox())
    def test_only_negligible_background_crop(self):
        output,op=normalize_interior(Image.new('RGBA',(1671,941),(90,110,120,255)))
        self.assertEqual((1280,720),output.size);self.assertLess(op['croppedAreaFraction'],.005)
        with self.assertRaises(ValueError):normalize_interior(Image.new('RGBA',(100,100)))
    def test_format_detection_webp_not_filename_and_immutable_archive(self):
        with tempfile.TemporaryDirectory() as temp:
            source=Path(temp)/'misnamed.png';Image.new('RGBA',(18,12),(20,50,80,254)).save(source,format='WEBP',lossless=True)
            image,detected=decode(source);self.assertEqual('WEBP',detected);self.assertEqual((18,12),image.size)
            target=Path(temp)/'archive'/'original.png';immutable_copy(source,target);self.assertEqual(sha(source),sha(target));immutable_copy(source,target)
            source.write_bytes(b'different');self.assertRaises(ValueError,immutable_copy,source,target)

if __name__=='__main__':unittest.main()