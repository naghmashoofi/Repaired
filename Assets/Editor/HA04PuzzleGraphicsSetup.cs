using System;
using System.Linq;
using Repaired.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Shape=Repaired.Presentation.ChapterPuzzleGraphic.Shape;

// Explicit Editor authoring only. No InitializeOnLoad or scene-load mutation.
public static class HA04PuzzleGraphicsSetup
{
    private static readonly Color Ink=new(.16f,.19f,.22f),Linen=new(1,.94f,.81f),Brass=new(.87f,.65f,.28f),Teal=new(.21f,.46f,.44f),Clay=new(.66f,.33f,.25f);
    private static T Read<T>(Component owner,string field) where T:UnityEngine.Object => new SerializedObject(owner).FindProperty(field).objectReferenceValue as T;
    private static T[] ReadArray<T>(Component owner,string field) where T:UnityEngine.Object {
        var array=new SerializedObject(owner).FindProperty(field);var result=new T[array.arraySize];
        for(int i=0;i<result.Length;i++)result[i]=array.GetArrayElementAtIndex(i).objectReferenceValue as T;return result;
    }
    private static T Add<T>(GameObject go) where T:Component => go.GetComponent<T>() ?? Undo.AddComponent<T>(go);
    private static RectTransform Rect(Transform parent,string name,Vector2 position,Vector2 size)
    {
        var old=parent.Find(name);RectTransform rect;
        if(old)rect=old.GetComponent<RectTransform>();
        else {var go=new GameObject(name,typeof(RectTransform));Undo.RegisterCreatedObjectUndo(go,"Add puzzle artwork");rect=go.GetComponent<RectTransform>();rect.SetParent(parent,false);}
        Undo.RecordObject(rect,"Place puzzle artwork");rect.anchorMin=rect.anchorMax=new Vector2(.5f,.5f);rect.anchoredPosition=position;rect.sizeDelta=size;return rect;
    }
    private static ChapterPuzzleGraphic Draw(Transform parent,string name,Shape kind,Vector2 position,Vector2 size,Color tint,int teeth=12)
    {
        var rect=Rect(parent,name,position,size);var graphic=Add<ChapterPuzzleGraphic>(rect.gameObject);
        Undo.RecordObject(graphic,"Style puzzle artwork");graphic.Kind=kind;graphic.Teeth=teeth;graphic.color=tint;graphic.raycastTarget=false;return graphic;
    }
    private static Text Caption(Transform parent,string name,string words,Vector2 position,Vector2 size,int fontSize=18)
    {
        var rect=Rect(parent,name,position,size);var text=Add<Text>(rect.gameObject);Undo.RecordObject(text,"Label puzzle artwork");
        text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");text.text=words;text.fontSize=fontSize;text.color=Ink;text.alignment=TextAnchor.MiddleCenter;text.raycastTarget=false;return text;
    }
    private static void Surface(Transform parent,string name,Vector2 size,Color tint)
    {var drawing=Draw(parent,name,Shape.Box,Vector2.zero,size,tint);drawing.transform.SetAsFirstSibling();}
    private static Component Find(Scene scene,string type)=>scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Component>(true)).Single(c=>c && c.GetType().Name==type);
    [MenuItem("Repaired/HA04/Apply Puzzle Graphics To Current Chapter")]
    public static void ApplyCurrent()=>Apply(SceneManager.GetActiveScene());
    public static void Apply(Scene scene)
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode || !scene.IsValid() || scene.name!="Chapter")throw new InvalidOperationException("Use the existing Chapter in Edit Mode. Never rebuild it.");
        Undo.IncrementCurrentGroup();int undo=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("HA04 procedural puzzle graphics");
        foreach(var root in scene.GetRootGameObjects())Undo.RegisterFullObjectHierarchyUndo(root,"Style existing puzzle objects");
        Opening(Find(scene,"ChapterOpening"));Gear(Find(scene,"ChapterGearPuzzle"));Continuation(Find(scene,"ChapterContinuation"));
        EditorSceneManager.MarkSceneDirty(scene);Undo.CollapseUndoOperations(undo);
        Debug.Log("HA04 puzzle artwork applied additively. Scene not saved. A must bind the two P2 presentation calls and verify before saving.");
    }
    private static void Opening(Component c)
    {
        var cover=Read<GameObject>(c,"cover");cover.GetComponent<Image>().color=new Color(.57f,.38f,.24f);
        Surface(cover.transform,"HA04 Hatch",new Vector2(845,295),new Color(.57f,.38f,.24f));
        foreach(var screw in ReadArray<Button>(c,"screws")) {
            screw.GetComponent<Image>().color=new Color(1,1,1,0);screw.GetComponentInChildren<Text>().text=string.Empty;
            var graphic=Draw(screw.transform,"HA04 Screw",Shape.Screw,Vector2.zero,new Vector2(55,55),Brass);
            Add<ChapterScrewPresentation>(screw.gameObject).Configure(screw,graphic);
        }
        var parts=ReadArray<Button>(c,"components");
        for(int i=0;i<parts.Length;i++) {
            parts[i].GetComponent<Image>().color=new Color(1,1,1,0);
            var text=parts[i].GetComponentInChildren<Text>();text.rectTransform.anchoredPosition=new Vector2(0,-95);text.rectTransform.sizeDelta=new Vector2(230,40);text.fontSize=19;
        }
        Draw(parts[0].transform,"HA04 Spring",Shape.Spring,Vector2.zero,new Vector2(180,110),Brass);
        Draw(parts[1].transform,"HA04 Gear A",Shape.Gear,new Vector2(-35,5),new Vector2(90,90),Brass,12);
        Draw(parts[1].transform,"HA04 Gear B",Shape.Gear,new Vector2(40,5),new Vector2(130,130),Teal,24);
        Draw(parts[2].transform,"HA04 Empty Mount",Shape.Socket,Vector2.zero,new Vector2(110,110),Brass);
        var key=Read<RectTransform>(c,"windingVisual");key.GetComponent<Image>().color=new Color(1,1,1,0);key.sizeDelta=new Vector2(50,30);
        Draw(key,"HA04 Winding Key",Shape.Key,Vector2.zero,key.sizeDelta,Brass);
        // Existing controller keeps this indicator stationary until mechanical repair.
        var mechanism=Read<GameObject>(c,"mechanism");
        Draw(mechanism.transform,"HA04 Stationary Wing",Shape.Wing,new Vector2(0,140),new Vector2(95,45),Teal);
        var oldWing=mechanism.transform.Find("Stationary wings");if(oldWing)oldWing.GetComponent<Text>().text=string.Empty;
    }
    private static void Gear(Component c)
    {
        var panel=Read<GameObject>(c,"panelRoot");var board=panel.transform.Find("Keyed mechanism");
        var input=Draw(board,"HA04 Input Gear",Shape.Gear,Vector2.zero,Vector2.one*99,Brass,12).rectTransform;
        var driven=Draw(board,"HA04 Rear Compound",Shape.Gear,Vector2.zero,Vector2.one*189,new Color(.8f,.57f,.39f),24).rectTransform;
        var driver=Draw(board,"HA04 Front Compound",Shape.Gear,Vector2.zero,Vector2.one*99,Teal,12).rectTransform;
        var output=Draw(board,"HA04 Output Gear",Shape.Gear,Vector2.zero,Vector2.one*189,Teal,24).rectTransform;
        var idler=Draw(board,"HA04 Idler Gear",Shape.Gear,Vector2.zero,Vector2.one*99,Brass,12).rectTransform;
        var mounts=ReadArray<Button>(c,"mounts");var reverse=Read<Button>(c,"idlerMount");
        foreach(var mount in mounts) {
            mount.GetComponent<Image>().color=new Color(.95f,.9f,.77f,.2f);mount.GetComponent<RectTransform>().sizeDelta=new Vector2(90,50);
            var caption=mount.GetComponentInChildren<Text>();caption.fontSize=15;caption.color=Ink;
            mount.transform.SetAsLastSibling();
        }
        reverse.GetComponent<Image>().color=new Color(.95f,.9f,.77f,.3f);reverse.transform.SetAsLastSibling();
        var inputLabel=board.Find("Input").GetComponent<Text>();inputLabel.rectTransform.anchoredPosition=new Vector2(-230,-100);inputLabel.rectTransform.sizeDelta=new Vector2(180,70);inputLabel.fontSize=18;
        var outputLabel=board.Find("Output").GetComponent<Text>();outputLabel.rectTransform.anchoredPosition=new Vector2(280,-60);outputLabel.rectTransform.sizeDelta=new Vector2(150,55);outputLabel.fontSize=18;
        var view=Add<ChapterGearPresentation>(panel);
        view.Configure(input,driven,driver,output,idler,mounts.Select(b=>b.GetComponent<RectTransform>()).ToArray(),reverse.GetComponent<RectTransform>());
        var serialized=new SerializedObject(c);var binding=serialized.FindProperty("presentation");
        if(binding!=null){binding.objectReferenceValue=view;serialized.ApplyModifiedProperties();}
        // Edge-on inset separates equal-size coaxial layers without changing the actual rig geometry.
        Caption(board,"HA04 Same Axle","Same axle",new Vector2(285,180),new Vector2(150,25),16);
        var shaft=Rect(board,"HA04 Legend Shaft",new Vector2(285,125),new Vector2(80,5));
        Add<Image>(shaft.gameObject).color=Ink;shaft.GetComponent<Image>().raycastTarget=false;
        var rear=Rect(board,"HA04 Rear Layer Bar",new Vector2(270,125),new Vector2(8,60));
        Add<Image>(rear.gameObject).color=new Color(.8f,.57f,.39f);rear.GetComponent<Image>().raycastTarget=false;
        var front=Rect(board,"HA04 Front Layer Bar",new Vector2(300,125),new Vector2(8,30));
        Add<Image>(front.gameObject).color=Teal;front.GetComponent<Image>().raycastTarget=false;
        Caption(board,"HA04 Rear Layer Label","Rear 24T",new Vector2(245,75),new Vector2(100,25),14);
        var frontLabel=Caption(board,"HA04 Front Layer Label","Front driver",new Vector2(325,75),new Vector2(105,25),14);
        view.ConfigureLayerLegend(frontLabel,front);
        EditorUtility.SetDirty(view);
    }
    private static void Continuation(Component c)
    {
        var sections=ReadArray<GameObject>(c,"sections");Surface(sections[1].transform,"HA04 Clock Box",new Vector2(650,345),new Color(.65f,.43f,.27f));
        Surface(sections[3].transform,"HA04 Symbol Box",new Vector2(760,345),new Color(.65f,.43f,.27f));
        var clock=sections[1].transform.Find("Clock icon");if(clock){clock.GetComponent<Image>().enabled=false;Draw(clock,"HA04 Clock Emblem",Shape.Clock,Vector2.zero,new Vector2(70,70),Brass);}
        foreach(string field in new[]{"pinLatch","symbolLatch"}){var latch=Read<Button>(c,field);latch.GetComponent<Image>().color=new Color(1,1,1,0);Draw(latch.transform,"HA04 Latch",Shape.Latch,Vector2.zero,new Vector2(30,45),Brass);}
        var symbols=ReadArray<Sprite>(c,"symbols");foreach(var source in ReadArray<Image>(c,"wheelImages")) {
            var graphic=Draw(source.transform,"HA04 Symbol",Shape.Star,Vector2.zero,new Vector2(90,90),Ink);
            Add<ChapterSymbolPresentation>(source.gameObject).Configure(source,graphic,symbols);
        }
        var module=Read<GameObject>(c,"moduleToken");module.GetComponent<Image>().color=new Color(1,1,1,0);Draw(module.transform,"HA04 Module",Shape.Module,Vector2.zero,new Vector2(95,65),Teal);
        var socket=Read<RectTransform>(c,"moduleSocket");socket.GetComponent<Image>().color=new Color(1,1,1,0);Draw(socket,"HA04 Module Socket",Shape.Box,Vector2.zero,new Vector2(110,80),Ink);
        Circuit(c,sections[2].transform.Find("Circuit board"));
    }
    private static void Circuit(Component c,Transform board)
    {
        var tiles=ReadArray<Button>(c,"tiles");var ports=ReadArray<Image>(c,"ports");
        for(int i=0;i<tiles.Length;i++) {
            tiles[i].GetComponent<Image>().color=new Color(.95f,.91f,.79f);
            Caption(tiles[i].transform,"HA04 Rotate","↻",Vector2.zero,new Vector2(25,25),17);
        }
        foreach(Transform child in board)if(child.name=="Fixed trace")child.GetComponent<Image>().color=new Color(.65f,.65f,.59f);
        void Shorten(Image image,bool east) {var rect=image.rectTransform;rect.sizeDelta=new Vector2(25,6);rect.anchoredPosition=new Vector2(east?12.5f:-12.5f,0);}
        // Only the two approved connector gaps are widened; topology and ports remain unchanged.
        Shorten(ports[3*4+1],true);Shorten(ports[5*4+3],false);
        foreach(Transform child in board)if(child.name=="Fixed trace") {
            var position=((RectTransform)child).anchoredPosition;
            if(position==new Vector2(105,35))Shorten(child.Find("Port 3").GetComponent<Image>(),false);
            if(position==new Vector2(35,-35))Shorten(child.Find("Port 1").GetComponent<Image>(),true);
        }
        var connectors=ReadArray<Button>(c,"connectors");var bars=ReadArray<RectTransform>(c,"connectorBars");
        for(int i=0;i<connectors.Length;i++) {
            foreach(Transform child in connectors[i].transform)if(child.name=="Pad")child.GetComponent<Image>().enabled=false;
            var tint=i==0?Teal:Clay;
            for(int side=0;side<2;side++) {
                Draw(connectors[i].transform,"HA04 Live Terminal "+side,Shape.Screw,new Vector2(side==0?-9:9,0),new Vector2(9,9),tint);
                Draw(connectors[i].transform,"HA04 Isolated Pad "+side,Shape.Socket,new Vector2(side==0?-9:9,-18),new Vector2(8,8),Ink);
            }
            bars[i].GetComponent<Image>().color=Brass;
            Caption(board,"HA04 Connector Label "+i,i==0?"●":"◆",new Vector2(70,i==0?57:-67),new Vector2(25,20),15);
        }
        Caption(board,"HA04 Circuit Controls","↻ Rotate traces · click connectors to move/remove",new Vector2(0,170),new Vector2(700,30),17);
    }
}




