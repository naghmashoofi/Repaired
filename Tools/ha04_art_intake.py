"""Deterministic approved HA04 intake. Originals are immutable; outputs are copies.
Requires Pillow and NumPy. No generation, painted edits, scene or prefab writes.
"""
from __future__ import annotations
import argparse, hashlib, io, json, math, re, shutil, uuid
from pathlib import Path
import numpy as np
from PIL import Image

ROWS = [
 ('Bakery-background-v01.png','BakeryCustomerArea','interior','World/Interiors/BakeryCustomerArea.png'),
 ('Bakery-display-counter-v01.png','BakeryDisplayCounter','archive',None),
 ('Bakery-exterior-v01.png','BakeryExterior','cutout','World/Exteriors/BakeryExterior.png'),
 ('Bakery-kitchen-v01.png','BakeryBakingArea','interior','World/Interiors/BakeryBakingArea.png'),
 ('Bird-master-v01.png','Bird','cutout','Items/Bird/Bird-closed.png'),
 ('Celestia-idle-v04 (2).png','Celestia','reuse','Characters/Celestia/Celestia-idle-v04.png'),
 ('Elin-idle-v01.png','Elin','npc','Characters/Elin/Elin-idle.png'),
 ('FlowerShop-background-v01.png','ElinFlowerShopInterior','interior','World/Interiors/ElinFlowerShopInterior.png'),
 ('FlowerShop-exterior-v01.png','ElinFlowerShopExterior','cutout','World/Exteriors/ElinFlowerShopExterior.png'),
 ('Ivo-idle-v01.png','Ivo','npc','Characters/Ivo/Ivo-idle.png'),
 ('Mara-idle-v01.png','Mara','npc','Characters/Mara/Mara-idle.png'),
 ('MechanicShop-background-v01.png','IvoWorkshopInterior','interior','World/Interiors/IvoWorkshopInterior.png'),
 ('MechanicShop-counter-v01..png','MechanicShopCounter','archive',None),
 ('MechanicShop-exterior-v01.png','IvoWorkshopExterior','cutout','World/Exteriors/IvoWorkshopExterior.png'),
 ('RepairShop-background-v04.png','RepairShopInterior','interior','World/Interiors/RepairShopInterior.png'),
 ('RepairShop-exterior-v01.png','RepairShopExterior','cutout','World/Exteriors/RepairShopExterior.png'),
 ('RepairShop-workbench-v01.png','RepairWorkbench','cutout','World/Props/RepairWorkbench.png'),
 ('Street-bench-v01.png','StreetBench','cutout','World/Props/StreetBench.png'),
 ('Street-lamp-v01.png','StreetLamp','cutout','World/Props/StreetLamp.png'),
 ('Street-pavement-v01.png','StreetPavement','street','World/Street/StreetPavement.png'),
 ('Street-planter-v01.png','StreetPlanter','cutout','World/Props/StreetPlanter.png'),
 ('Street-sky-v01.png','StreetSky','street','World/Street/StreetSky.png'),
 ('Street-town-background-v01.png','StreetDistantTown','street','World/Street/StreetDistantTown.png'),
 ('Universal-counter-side-v01.png','UniversalShopCounter','cutout','World/Props/UniversalShopCounter.png')]
CELESTIA_SOURCE='b5d6bffde1b3c9cbc1cfb3c84eab466f398a63f2ee67da751bd332507863adda'

def sha(path): return hashlib.sha256(Path(path).read_bytes()).hexdigest()
def decode(path):
    with Image.open(path) as image:
        detected=image.format
        if detected not in ('PNG','WEBP'): raise ValueError(f'Unsupported detected image format: {detected}')
        return image.convert('RGBA'), detected

def stats(image):
    alpha=image.getchannel('A')
    return dict(width=image.width,height=image.height,alphaMin=alpha.getextrema()[0],alphaMax=alpha.getextrema()[1],alphaBounds=alpha.getbbox())

def trim(image):
    box=image.getchannel('A').getbbox()
    if box is None: raise ValueError('Empty approved cutout')
    return image.crop(box),box

def resize_linear(image,size,box=None):
    rgba=np.asarray(image,dtype=np.float32)/255
    rgb=rgba[:,:,:3]
    linear=np.where(rgb<=.04045,rgb/12.92,((rgb+.055)/1.055)**2.4)
    alpha=rgba[:,:,3]
    channels=[linear[:,:,i]*alpha for i in range(3)]+[alpha]
    resized=np.stack([np.asarray(Image.fromarray(c).resize(size,Image.Resampling.LANCZOS,box=box)) for c in channels],axis=2)
    a=np.clip(resized[:,:,3],0,1)
    straight=np.divide(resized[:,:,:3],a[:,:,None],out=np.zeros_like(resized[:,:,:3]),where=a[:,:,None]>1e-7)
    straight=np.clip(straight,0,1)
    srgb=np.where(straight<=.0031308,straight*12.92,1.055*straight**(1/2.4)-.055)
    result=np.concatenate((np.clip(srgb,0,1),a[:,:,None]),axis=2)
    return Image.fromarray(np.rint(result*255).astype(np.uint8),'RGBA')

def normalize_npc(image):
    alpha=np.asarray(image.getchannel('A'))
    box=image.getchannel('A').point(lambda value:255 if value>=8 else 0).getbbox()
    if box is None: raise ValueError('No significant NPC silhouette')
    cut=image.crop(box)
    outside=np.ones(alpha.shape,dtype=bool);outside[box[1]:box[3],box[0]:box[2]]=False
    peripheral=int(np.count_nonzero(outside & (alpha>0) & (alpha<8)))
    width=round(cut.width*224/cut.height)
    if width>256: raise ValueError('Approved NPC cannot fit 224px height without cropping; ask student')
    resized=resize_linear(cut,(width,224))
    canvas=Image.new('RGBA',(256,256))
    canvas.paste(resized,((256-width)//2,16))
    return canvas,dict(sourceCrop=box,cropThreshold=8,removedPeripheralAlpha1To7Pixels=peripheral,retainFullRGBAInsideCrop=True,contentSize=[width,224],canvasOffset=[(256-width)//2,16],method='approved significant-alpha>=8 NPC crop; linear-light premultiplied-alpha Lanczos; no stretch')

def normalize_interior(image):
    target=1280/720
    if image.width/image.height>target:
        width=image.height*target;box=((image.width-width)/2,0,(image.width+width)/2,image.height)
    else:
        height=image.width/target;box=(0,(image.height-height)/2,image.width,(image.height+height)/2)
    removed=1-((box[2]-box[0])*(box[3]-box[1]))/(image.width*image.height)
    if removed>.005: raise ValueError('Interior crop exceeds negligible 0.5%; ask student')
    return resize_linear(image,(1280,720),box),dict(sourceCrop=box,croppedAreaFraction=removed,method='proportional cover crop, linear-light premultiplied-alpha Lanczos')

def immutable_copy(source,dest):
    dest.parent.mkdir(parents=True,exist_ok=True)
    if dest.exists():
        if sha(source)!=sha(dest): raise ValueError(f'Original collision: {dest}')
    else: shutil.copyfile(source,dest)

def png_bytes(image):
    output=io.BytesIO();image.save(output,format='PNG',compress_level=9);return output.getvalue()

def guid(path): return uuid.uuid5(uuid.NAMESPACE_URL,'repaired-ha04-world-art-v1/'+path).hex

def metadata(root,reuse):
    art=root/'Assets/Art';art.mkdir(parents=True,exist_ok=True)
    (root/'Assets/Art.meta').write_text('fileFormatVersion: 2\nguid: 4f5f7c5d869b44944911b0e70d63fe92\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n',encoding='utf-8')
    for folder in sorted(art.rglob('*')):
        if folder.is_dir():
            rel=folder.relative_to(root).as_posix();meta=Path(str(folder)+'.meta')
            inherited=reuse/(rel+'.meta')
            if inherited.exists():
                if not meta.exists():immutable_copy(inherited,meta)
                elif re.search(r'guid: (\w+)',meta.read_text()).group(1)!=re.search(r'guid: (\w+)',inherited.read_text()).group(1):raise ValueError('Inherited folder GUID changed')
            elif not meta.exists(): meta.write_text(f'fileFormatVersion: 2\nguid: {guid(rel)}\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {{}}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n',encoding='utf-8')
    for f in sorted(art.rglob('*')):
        if f.is_file() and f.suffix!='.meta':
            meta=Path(str(f)+'.meta');rel=f.relative_to(root).as_posix()
            if not meta.exists():
                importer='TextureImporter' if f.suffix=='.png' else 'TextScriptImporter'
                shape='  textureShape: 1\n' if f.suffix=='.png' else ''
                meta.write_text(f'fileFormatVersion: 2\nguid: {guid(rel)}\n{importer}:\n  externalObjects: {{}}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n',encoding='utf-8')

def run(source,root,reuse,intake_date):
    rows=[]
    for filename,role,kind,destination in ROWS:
        path=source/filename
        image,detected=decode(path)
        archive=root/'ArtSource/HA04'/role/'Original'/filename
        immutable_copy(path,archive)
        row=dict(role=role,sourceName=filename,sourcePath=str(path),sourceSha256=sha(path),archivePath=archive.relative_to(root).as_posix(),detectedFormat=detected,sourceStats=stats(image),status='archive_only' if kind=='archive' else 'reused_existing' if kind=='reuse' else 'selected',tool='unknown',model='unknown',prompt='unknown; not reconstructed from historical prompt packs',licence='unknown; source publishing clearance pending',generationDate='unknown',intakeDate=intake_date,path='',ppu=0,pivotX=.5,pivotY=0,maxSize=0)
        if destination:
            output=root/'Assets/Art'/destination;output.parent.mkdir(parents=True,exist_ok=True)
            if kind=='reuse':
                if row['sourceSha256']!=CELESTIA_SOURCE:raise ValueError('Celestia original differs from approved source')
                existing=reuse/'Assets/Art/Characters/Celestia/Celestia-idle-v04.png'
                immutable_copy(existing,output)
                original_meta=Path(str(existing)+'.meta');copied_meta=Path(str(output)+'.meta')
                if not copied_meta.exists():shutil.copyfile(original_meta,copied_meta)
                elif re.search(r'guid: (\w+)',copied_meta.read_text()).group(1)!=re.search(r'guid: (\w+)',original_meta.read_text()).group(1):raise ValueError('Celestia GUID changed')
                derived,_=decode(output);operation=dict(method='byte-exact approved C image reuse; metadata GUID reused, new copy settings corrected through Editor only',metadataSourceSha256=sha(original_meta),originalMetadataDiscrepancy='Existing C meta had100PPU/center pivot/Tight/fallback physics/default compression; old C remains untouched')
            else:
                if kind=='npc':derived,operation=normalize_npc(image)
                elif kind=='interior':derived,operation=normalize_interior(image)
                elif kind=='street':derived=image;operation=dict(method='native 3:1 image retained, no crop/resize')
                else:derived,crop=trim(image);operation=dict(method='trim alpha==0 padding only; all nonzero alpha/glow retained; no scale',sourceCrop=crop)
                output.write_bytes(png_bytes(derived))
            ppu=128 if kind in ('npc','reuse') else 72
            row.update(path=output.relative_to(root).as_posix(),derivedSha256=sha(output),derivedStats=stats(derived),operation=operation,ppu=ppu,pivotY=.0625 if kind in ('npc','reuse') else 0,maxSize=2**math.ceil(math.log2(max(derived.size))),nativeFootprintUnits=[derived.width/ppu,derived.height/ppu],placementStatus='NPC approved baseline' if kind in ('npc','reuse') else '72PPU reference only; final scene scale/position deliberately unassigned',importSettings=dict(textureType='Sprite',spriteMode='Single',sRGB=True,alpha='FromInput; preserve source coverage',filter='Bilinear',wrap='Clamp',mipmaps=False,compression='Uncompressed',mesh='FullRect',npotScale='None',generatePhysicsShape=False,verification='expected targets; actual settings recorded separately in Docs/Verification/HA04-Art-ImportSettings.json'))
        rows.append(row)
    manifest=dict(schemaVersion=1,intakeDate=intake_date,sourceFolder=str(source),originalCount=24,selectedCount=22,archiveOnlyCount=2,assets=rows)
    manifest_path=root/'Assets/Art/HA04ArtIntakeManifest.json';manifest_path.write_text(json.dumps(manifest,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
    metadata(root,reuse)
    docs=root/'Docs/AssetLog-ArtIntake.md';docs.parent.mkdir(parents=True,exist_ok=True)
    lines=['# HA04 approved static-art intake','',f'Intake date: {intake_date}. 24 unchanged originals;22 selected imports including one reused Celestia;2 excluded counters archived only. No generation, painted edits, scene changes or licence inference.','', 'Actual tool/model/prompts/licence/generation dates were not supplied: UNKNOWN. Source path, exact byte hashes, user selection and deterministic processing are known. Publishing clearance remains pending; old prepared prompts are not represented as actual generation prompts.','', 'Manifest: `Assets/Art/HA04ArtIntakeManifest.json` contains per-file hashes, original/derived dimensions and alpha, crop/resampling, pivots,PPU/maxSize/import targets and status. 72PPU is an import reference with native footprint recorded, not final scene placement. NPCs use128PPU/224px visible target/16px baseline. NPC crop uses the existing approved significant-alpha>=8 rule, records exactly removed peripheral alpha1..7 pixels and retains full RGBA inside crop. Props/bird retain all alpha>0 including approved glow; no opaque-alpha forcing. Celestia image/GUID are reused, while default settings in its NEW metadata copy require Editor correction; old C image/meta remain untouched.','', '| Role/status | Source dimensions / alpha | Source SHA256 | Unity copy / derived SHA256 | Derived dimensions / alpha | Pivot / PPU / maxSize |','| --- | --- | --- | --- | --- | --- |']
    for r in rows:
        src=r['sourceStats'];dst=r.get('derivedStats');description=f"{dst['width']}x{dst['height']} / {dst['alphaMin']}..{dst['alphaMax']}" if dst else 'archive only'
        settings=f"({r['pivotX']},{r['pivotY']}) / {r['ppu']} / {r['maxSize']}" if dst else 'not imported'
        lines.append(f"| {r['role']} / {r['status']} | {src['width']}x{src['height']} / {src['alphaMin']}..{src['alphaMax']} | `{r['sourceSha256']}` | `{r['path'] or 'not imported'}` / `{r.get('derivedSha256','—')}` | {description} | {settings} |")
    lines += ['', 'Selected PNG import rules: Sprite Single, Texture2D, FullRect, sRGB, alpha FromInput/transparency enabled, Bilinear, Clamp, no mipmaps, no compression, NPOT None, no fallback physics. Per-file maximum size and pivot/PPU are listed above. Actual imported GUID/settings are recorded in Docs/Verification/HA04-Art-ImportSettings.json; generator target rows do not themselves claim a Unity pass.']
    lines += ['', '## Verification boundary','Offline originals/derivatives and deterministic recipes are checked separately. Unity import/PPU/pivot/alpha readability remain pending until the exclusive lane is granted. No scene binding, route acceptance, final ledger clearance or submission pass is inferred.','', '## Session notes for coordinator','Approved user source folder was read only; all24 originals archived byte-for-byte. Two shop-specific counters excluded; one universal counter selected. Celestia approved derivative/meta reused. No tool/provider/prompt/licence guesses. No commit/push/merge/PR. Student How I verified it and Time spent remain for student completion.']
    docs.write_text('\n'.join(lines)+'\n',encoding='utf-8')
    return manifest

if __name__=='__main__':
    parser=argparse.ArgumentParser();parser.add_argument('--source',type=Path,required=True);parser.add_argument('--reuse-root',type=Path,required=True);parser.add_argument('--intake-date',required=True);args=parser.parse_args()
    manifest=run(args.source,Path(__file__).resolve().parents[1],args.reuse_root,args.intake_date)
    print(f"Archived {manifest['originalCount']}; selected {manifest['selectedCount']}; archive-only {manifest['archiveOnlyCount']}")