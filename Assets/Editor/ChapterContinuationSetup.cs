using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class ChapterContinuationSetup
{
    private static RectTransform Rect(Transform parent,string name,Vector2 pos,Vector2 size)
    {
        var r=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();r.SetParent(parent,false);r.anchorMin=r.anchorMax=new Vector2(.5f,.5f);r.anchoredPosition=pos;r.sizeDelta=size;return r;
    }
    private static Image Image(Transform p,string name,Vector2 pos,Vector2 size,Color color)
    {var i=Rect(p,name,pos,size).gameObject.AddComponent<Image>();i.color=color;return i;}
    private static Text Label(Transform p,string name,string text,Vector2 pos,Vector2 size,int font=24)
    {var t=Rect(p,name,pos,size).gameObject.AddComponent<Text>();t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");t.text=text;t.fontSize=font;t.alignment=TextAnchor.MiddleCenter;t.color=new Color(.15f,.19f,.2f);t.raycastTarget=false;return t;}
    private static Button Button(Transform p,string name,Vector2 pos,Vector2 size,bool caption=true)
    {var image=Image(p,name,pos,size,new Color(.81f,.72f,.5f));var b=image.gameObject.AddComponent<Button>();b.targetGraphic=image;b.navigation=new Navigation{mode=Navigation.Mode.None};if(caption)Label(image.transform,"Caption",name,Vector2.zero,size-Vector2.one*8);return b;}
    private static void Ref(UnityEngine.Object c,string field,UnityEngine.Object value)
    {var s=new SerializedObject(c);s.FindProperty(field).objectReferenceValue=value;s.ApplyModifiedPropertiesWithoutUndo();}
    private static void Items(UnityEngine.Object c,string field,UnityEngine.Object[] values)
    {var s=new SerializedObject(c);var a=s.FindProperty(field);a.arraySize=values.Length;for(int i=0;i<values.Length;i++)a.GetArrayElementAtIndex(i).objectReferenceValue=values[i];s.ApplyModifiedPropertiesWithoutUndo();}
    private static void Story(UnityEngine.Object c,string field,string section)
    {
        var text=new List<string>();var npc=new List<bool>();
        foreach(var raw in section.Split('\n')){var m=Regex.Match(raw.Trim(),@"^(Mara|Elin|Celestia(?: \(thought\))?): (.+)$");if(!m.Success)continue;
            foreach(var part in Regex.Split(m.Groups[2].Value,@"(?<=[.!?])\s+(?=[A-Z])")){text.Add(part);npc.Add(!m.Groups[1].Value.StartsWith("Celestia"));}}
        if(text.Count==0)throw new InvalidOperationException("Authored exchange missing: "+field);
        var s=new SerializedObject(c);s.FindProperty(field+".text").arraySize=text.Count;s.FindProperty(field+".npc").arraySize=text.Count;
        for(int i=0;i<text.Count;i++){s.FindProperty(field+".text").GetArrayElementAtIndex(i).stringValue=text[i];s.FindProperty(field+".npc").GetArrayElementAtIndex(i).boolValue=npc[i];}s.ApplyModifiedPropertiesWithoutUndo();
    }
    private static Sprite Symbol(string name,int shape)
    {
        string path="Assets/Settings/ChapterRoute"+name+".asset";
        var sprite=AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().FirstOrDefault();if(sprite)return sprite;
        var texture=new Texture2D(64,64,TextureFormat.RGBA32,false){name="Functional "+name+" placeholder",filterMode=FilterMode.Point};
        texture.SetPixels(Enumerable.Repeat(Color.clear,4096).ToArray());
        void Dot(int x,int y,int radius){for(int a=-radius;a<=radius;a++)for(int b=-radius;b<=radius;b++)if(a*a+b*b<=radius*radius && x+a>=0 && x+a<64 && y+b>=0 && y+b<64)texture.SetPixel(x+a,y+b,new Color(.15f,.2f,.18f));}
        void Line(float x,float y,float u,float v,int width=2){int count=Mathf.CeilToInt(Mathf.Max(Mathf.Abs(u-x),Mathf.Abs(v-y)));for(int n=0;n<=count;n++){float t=count==0?0:(float)n/count;Dot(Mathf.RoundToInt(Mathf.Lerp(x,u,t)),Mathf.RoundToInt(Mathf.Lerp(y,v,t)),width);}}
        void Circle(float x,float y,float radius,int width=2){for(int n=0;n<100;n++){float a=n*Mathf.PI*2/100;Dot(Mathf.RoundToInt(x+Mathf.Cos(a)*radius),Mathf.RoundToInt(y+Mathf.Sin(a)*radius),width);}}
        if(shape==0){for(int row=0;row<3;row++)for(int x=6;x<57;x++)Line(x,15+row*15+Mathf.Sin(x*.25f)*4,x+1,15+row*15+Mathf.Sin((x+1)*.25f)*4);}
        else if(shape==1){Line(15,8,42,38,4);for(int n=35;n<320;n++){float a=n*Mathf.Deg2Rad;Dot(Mathf.RoundToInt(43+Mathf.Cos(a)*12),Mathf.RoundToInt(44+Mathf.Sin(a)*12),3);}}
        else if(shape==2){Line(32,6,32,26,2);Line(32,13,22,19,2);Circle(32,39,7,4);for(int n=0;n<8;n++){float a=n*Mathf.PI/4;Circle(32+Mathf.Cos(a)*15,39+Mathf.Sin(a)*15,5,2);}}
        else if(shape==3){for(int n=0;n<10;n++){float a=(90+n*36)*Mathf.Deg2Rad,b=(90+(n+1)*36)*Mathf.Deg2Rad;float r=n%2==0?25:11,q=n%2==0?11:25;Line(32+Mathf.Cos(a)*r,32+Mathf.Sin(a)*r,32+Mathf.Cos(b)*q,32+Mathf.Sin(b)*q);}}
        else if(shape==4){Line(7,12,7,51);Line(57,12,57,51);Line(7,51,32,45);Line(32,45,57,51);Line(7,12,32,7);Line(32,7,57,12);Line(32,7,32,45);Line(14,39,25,36,1);Line(39,36,50,39,1);}
        else if(shape==5){Vector2[] p={new(6,30),new(22,23),new(40,25),new(49,40),new(58,39),new(51,46),new(42,44),new(32,36),new(14,52),new(22,30),new(6,30)};for(int i=0;i<p.Length-1;i++)Line(p[i].x,p[i].y,p[i+1].x,p[i+1].y);}
        else{Circle(32,32,25);Line(32,32,32,49);Line(32,32,46,32);}
        texture.Apply();AssetDatabase.CreateAsset(texture,path);sprite=Sprite.Create(texture,new Rect(0,0,64,64),new Vector2(.5f,.5f),64);sprite.name=name+" functional symbol";AssetDatabase.AddObjectToAsset(sprite,texture);return sprite;
    }
    private static ChapterContinuationTarget Target(Transform parent,string name,Vector2 position,ChapterContinuation c,int kind,bool visual)
    {
        var go=new GameObject(name);go.transform.SetParent(parent,false);go.transform.localPosition=position;
        var collider=go.AddComponent<BoxCollider2D>();collider.isTrigger=true;collider.size=new Vector2(1.4f,2.4f);
        var target=go.AddComponent<ChapterContinuationTarget>();Ref(target,"continuation",c);var so=new SerializedObject(target);so.FindProperty("kind").intValue=kind;so.ApplyModifiedPropertiesWithoutUndo();
        if(visual){var v=new GameObject("Box placeholder");v.transform.SetParent(go.transform,false);v.transform.localPosition=new Vector3(.6f,.6f,0);v.transform.localScale=new Vector3(.7f,.5f,1);var r=v.AddComponent<SpriteRenderer>();r.sprite=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Settings/PlaceholderSquare.asset");r.color=new Color(.6f,.4f,.25f);r.sortingOrder=32;}
        return target;
    }
    [MenuItem("Repaired/Add Remaining Chapter Route")]
    public static void Apply()
    {
        var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();if(EditorApplication.isPlayingOrWillChangePlaymode || scene.name!="Chapter" || scene.isDirty)throw new InvalidOperationException("Open the saved Chapter in Edit Mode.");
        var roots=scene.GetRootGameObjects();if(roots.SelectMany(r=>r.GetComponentsInChildren<ChapterContinuation>(true)).Any())throw new InvalidOperationException("Continuation already exists.");
        var opening=roots.SelectMany(r=>r.GetComponentsInChildren<ChapterOpening>(true)).Single();var old=new SerializedObject(opening);
        var world=roots.SelectMany(r=>r.GetComponentsInChildren<ChapterWorld>(true)).Single();var player=roots.SelectMany(r=>r.GetComponentsInChildren<PlayerInteraction>(true)).Single();var movement=player.GetComponent<HorizontalMovement>();
        var dialogue=roots.SelectMany(r=>r.GetComponentsInChildren<ChapterDialogue>(true)).Single();var notebook=roots.SelectMany(r=>r.GetComponentsInChildren<ChapterNotebookUI>(true)).Single();var view=roots.SelectMany(r=>r.GetComponentsInChildren<Camera>(true)).Single();
        var repair=roots.Single(r=>r.name=="Repair Shop").transform;var bakery=roots.Single(r=>r.name=="Bakery").transform;var elin=roots.Single(r=>r.name=="Elin's Flowers").transform;
        var mara=(Transform)old.FindProperty("mara").objectReferenceValue;var maraAnchor=(Transform)old.FindProperty("maraAnchor").objectReferenceValue;var celestia=(Transform)old.FindProperty("celestiaAnchor").objectReferenceValue;
        // Only the confirmed unintended duplicate of Mara; preserve the functional original.
        var duplicate=bakery.Find("Art Reconciliation/Shopkeeper Visual Anchor");if(duplicate)UnityEngine.Object.DestroyImmediate(duplicate.gameObject);
        var canvas=new GameObject("Chapter Continuation",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));canvas.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;canvas.GetComponent<Canvas>().sortingOrder=46;
        var scaler=canvas.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1280,720);
        var c=canvas.AddComponent<ChapterContinuation>();var receiver=canvas.AddComponent<ChapterPuzzleReceiver>();
        var elinVisual=elin.Find("Art Reconciliation/Shopkeeper Visual Anchor");var elinTrigger=elinVisual.gameObject.AddComponent<BoxCollider2D>();elinTrigger.isTrigger=true;elinTrigger.size=new Vector2(2.4f,3.4f);
        var elinTarget=elinVisual.gameObject.AddComponent<ChapterContinuationTarget>();Ref(elinTarget,"continuation",c);
        var head=new GameObject("Elin head anchor").transform;head.SetParent(elinVisual,false);head.localPosition=new Vector3(0,2,0);head.gameObject.AddComponent<ChapterSpeakerVoice>();
        Target(elin,"Elin parts box",new Vector2(3.6f,1.1f),c,1,true);
        var box=Target(repair,"Lina box",new Vector2(1.8f,1.1f),c,2,true).gameObject;
        var note=new GameObject("Bring to Celestia note").AddComponent<TextMesh>();note.transform.SetParent(box.transform,false);note.transform.localPosition=new Vector3(0,1,0);note.text="Bring to Celestia.";note.fontSize=64;note.characterSize=.1f;note.anchor=TextAnchor.MiddleCenter;note.GetComponent<MeshRenderer>().sortingOrder=33;box.SetActive(false);
        foreach(var target in repair.GetComponentsInChildren<ChapterOpeningTarget>(true))Ref(target,"continuation",c);
        var frame=Image(canvas.transform,"Repair and box panels",Vector2.zero,new Vector2(1080,620),new Color(.95f,.9f,.77f));
        var sections=new GameObject[4];for(int i=0;i<4;i++)sections[i]=Rect(frame.transform,"Content "+i,new Vector2(0,40),new Vector2(1000,480)).gameObject;
        var status=Label(frame.transform,"Observation","",new Vector2(0,-200),new Vector2(1000,65),22);var close=Button(frame.transform,"Close (Esc)",new Vector2(0,-265),new Vector2(240,55));
        var action=Button(sections[0].transform,"Fit assembly / test wings",new Vector2(0,30),new Vector2(440,65));
        var token=Image(sections[0].transform,"Final module",new Vector2(-220,0),new Vector2(95,65),new Color(.25f,.45f,.45f));
        var socket=Image(sections[0].transform,"Empty socket",new Vector2(220,0),new Vector2(110,80),new Color(.22f,.22f,.22f));
        Label(token.transform,"Module label","Module",Vector2.zero,new Vector2(90,40),20);Label(socket.transform,"Socket label","Socket",new Vector2(0,70),new Vector2(180,40),20);
        var drag=token.gameObject.AddComponent<ChapterModuleDrag>();Ref(drag,"continuation",c);Ref(drag,"socket",socket.rectTransform);
        string[] names={"Sea","Tool","Sunflower","Star","Book","Bird"};var symbols=new Sprite[6];for(int i=0;i<6;i++)symbols[i]=Symbol(names[i],i);
        var icon=Image(sections[1].transform,"Clock icon",new Vector2(0,150),new Vector2(80,80),Color.white);icon.sprite=Symbol("Clock",6);
        var digits=new Button[4];float[] dx={-150,-65,65,150};for(int i=0;i<4;i++)digits[i]=Button(sections[1].transform,"0",new Vector2(dx[i],30),new Vector2(75,85));
        Label(sections[1].transform,"Separator",":",new Vector2(0,30),new Vector2(35,80),32);var pinLatch=Button(sections[1].transform,"Latch",new Vector2(0,-95),new Vector2(140,45));
        var board=Rect(sections[2].transform,"Circuit board",Vector2.zero,new Vector2(320,320));var rotate=new List<Button>();var ports=new List<Image>();
        int[] rows={0,0,1,1,2,2,3};int[] cols={0,1,1,2,1,3,1};
        for(int row=0;row<4;row++)for(int col=0;col<4;col++){
            int index=-1;for(int candidate=0;candidate<7;candidate++)if(rows[candidate]==row && cols[candidate]==col)index=candidate;
            bool fixedTrace=(row==1&&col==3)||(row==2&&col==2)||(row==3&&col==0);
            if(index<0 && !fixedTrace){Image(board,"Fixed component",new Vector2((col-1.5f)*70,(1.5f-row)*70),new Vector2(64,64),new Color(.6f,.62f,.59f));continue;}
            var tile=Button(board,index>=0?"Rotatable cell "+index:"Fixed trace",new Vector2((col-1.5f)*70,(1.5f-row)*70),new Vector2(64,64),false);
            tile.interactable=index>=0;Color copper=row<2?new Color(.12f,.45f,.55f):new Color(.65f,.28f,.12f);
            var localPorts=new Image[4];for(int p=0;p<4;p++){Vector2 pos=p==0?new Vector2(0,16):p==1?new Vector2(16,0):p==2?new Vector2(0,-16):new Vector2(-16,0);Vector2 size=p%2==0?new Vector2(6,32):new Vector2(32,6);localPorts[p]=Image(tile.transform,"Port "+p,pos,size,copper);localPorts[p].raycastTarget=false;if(index<0)localPorts[p].gameObject.SetActive(p%2==1);}
            if(index>=0){while(rotate.Count<=index)rotate.Add(null);rotate[index]=tile;while(ports.Count<(index+1)*4)ports.Add(null);for(int p=0;p<4;p++)ports[index*4+p]=localPorts[p];}
        }
        Label(board,"A source","● A",new Vector2(-190,105),new Vector2(80,40));Label(board,"A output","● A",new Vector2(190,35),new Vector2(80,40));Label(board,"B source","◆ B",new Vector2(-190,-105),new Vector2(80,40));Label(board,"B output","◆ B",new Vector2(190,-35),new Vector2(80,40));
        var connectors=new Button[2];var bars=new RectTransform[2];
        for(int i=0;i<2;i++){connectors[i]=Button(board,"Connector "+i,new Vector2(70,i==0?35:-35),new Vector2(28,50),false);connectors[i].GetComponent<Image>().color=Color.clear;
            foreach(int y in new[]{0,-18})foreach(int x in new[]{-9,9}){var pad=Image(connectors[i].transform,"Pad",new Vector2(x,y),new Vector2(5,5),Color.black);pad.raycastTarget=false;}
            var bar=Image(connectors[i].transform,"Loose connector",Vector2.zero,new Vector2(22,5),new Color(.2f,.2f,.2f));bar.raycastTarget=false;bars[i]=bar.rectTransform;}
        var circuitTest=Button(sections[2].transform,"Test board",new Vector2(0,-165),new Vector2(200,45));
        Label(sections[3].transform,"Attached note","Bring to Celestia.",new Vector2(0,175),new Vector2(450,45),24);
        var wheels=new Button[3];var wheelImages=new Image[3];for(int i=0;i<3;i++){wheels[i]=Button(sections[3].transform,"Wheel "+i,new Vector2((i-1)*180,35),new Vector2(130,130),false);wheelImages[i]=Image(wheels[i].transform,"Symbol",Vector2.zero,new Vector2(100,100),Color.white);wheelImages[i].raycastTarget=false;wheelImages[i].sprite=symbols[3];}
        var latch=Button(sections[3].transform,"Latch",new Vector2(0,-100),new Vector2(120,40),false);
        var playback=Image(canvas.transform,"Final recording",Vector2.zero,new Vector2(1000,400),new Color(.95f,.9f,.77f));
        var recording=Label(playback.transform,"Recording","",new Vector2(0,30),new Vector2(900,170),30);var replay=Button(playback.transform,"Replay",new Vector2(0,-130),new Vector2(220,60));playback.gameObject.SetActive(false);replay.gameObject.SetActive(false);
        Ref(c,"world",world);Ref(c,"dialogue",dialogue);Ref(c,"receiver",receiver);Ref(c,"notebook",notebook);Ref(c,"movement",movement);Ref(c,"interaction",player);Ref(c,"view",view);
        Ref(c,"mara",mara);Ref(c,"maraAnchor",maraAnchor);Ref(c,"elinAnchor",head);Ref(c,"celestiaAnchor",celestia);Ref(c,"repair",repair);Ref(c,"finalBox",box);Ref(c,"frame",frame.gameObject);Items(c,"sections",sections);
        Ref(c,"status",status);Ref(c,"close",close);Ref(c,"repairAction",action);Ref(c,"moduleToken",token.gameObject);Ref(c,"moduleSocket",socket.rectTransform);
        Items(c,"digits",digits);Ref(c,"pinLatch",pinLatch);Items(c,"tiles",rotate.ToArray());Items(c,"ports",ports.ToArray());Items(c,"connectors",connectors);Items(c,"connectorBars",bars);Ref(c,"circuitTest",circuitTest);
        Items(c,"wheels",wheels);Items(c,"wheelImages",wheelImages);Items(c,"symbols",symbols);Ref(c,"symbolLatch",latch);Ref(c,"playbackPanel",playback.gameObject);Ref(c,"recordingText",recording);Ref(c,"replay",replay);
        var brief=File.ReadAllText("Docs/Repaired_Design_Brief.md");string Section(string id,string next)=>brief.Split(new[]{"### "+id},StringSplitOptions.None)[1].Split(new[]{"### "+next},StringSplitOptions.None)[0];
        var b=Section("S04 —","S05");var parts=b.Split(new[]{"[Mara disappears"},StringSplitOptions.None);Story(c,"bakeryBefore",parts[0]);Story(c,"bakeryAfter",parts[1]);Story(c,"gearFit",Section("S05 —","S06"));
        var e=Section("S06 —","S07");Story(c,"elinIntro",e.Split(new[]{"[Proposed order"},StringSplitOptions.None)[0]);Story(c,"elinHandoff",e.Split(new[]{"[Proposed order"},StringSplitOptions.None)[1].Split(new[]{"After solve:"},StringSplitOptions.None)[0]);Story(c,"circuitAfter",e.Split(new[]{"After solve:"},StringSplitOptions.None)[1]);
        var m=Section("S07 —","S08").Split(new[]{"[Mara appears"},StringSplitOptions.None);Story(c,"boardThought",m[0]);Story(c,"maraBox",m[1]);
        frame.gameObject.SetActive(false);AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new InvalidOperationException("Scene save failed");
        Debug.Log("Remaining Chapter route saved through Editor APIs. Confirmed duplicate bakery Mara removed; playback is silent placeholder, with Replay only and no menu/fade.");
    }
}