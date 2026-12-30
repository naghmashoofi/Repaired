using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class ChapterIvoSetup
{
    private static RectTransform Rect(Transform parent,string name,Vector2 pos,Vector2 size)
    {
        var r=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();r.SetParent(parent,false);
        r.anchorMin=r.anchorMax=new Vector2(.5f,.5f);r.anchoredPosition=pos;r.sizeDelta=size;return r;
    }
    private static Text Label(Transform p,string name,string text,Vector2 pos,Vector2 size,int font=22)
    {
        var t=Rect(p,name,pos,size).gameObject.AddComponent<Text>();t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");t.fontSize=font;
        t.text=text;t.alignment=TextAnchor.MiddleCenter;t.color=new Color(.15f,.19f,.2f);t.raycastTarget=false;return t;
    }
    private static Button Button(Transform p,string text,Vector2 pos,Vector2 size)
    {
        var r=Rect(p,text,pos,size);var image=r.gameObject.AddComponent<Image>();image.color=new Color(.81f,.72f,.5f);
        var b=r.gameObject.AddComponent<Button>();b.targetGraphic=image;b.navigation=new Navigation{mode=Navigation.Mode.None};
        Label(r,"Caption",text,Vector2.zero,size-Vector2.one*8);return b;
    }
    private static void Ref(UnityEngine.Object c,string field,UnityEngine.Object value)
    {
        var s=new SerializedObject(c);s.FindProperty(field).objectReferenceValue=value;s.ApplyModifiedPropertiesWithoutUndo();
    }
    private static void Items(UnityEngine.Object c,string field,UnityEngine.Object[] values)
    {
        var s=new SerializedObject(c);var a=s.FindProperty(field);a.arraySize=values.Length;
        for(int i=0;i<values.Length;i++)a.GetArrayElementAtIndex(i).objectReferenceValue=values[i];s.ApplyModifiedPropertiesWithoutUndo();
    }
    private static void Script(UnityEngine.Object c,string textField,string speakerField,string section)
    {
        var texts=new List<string>();var speakers=new List<bool>();
        foreach(string raw in section.Split('\n')) {
            var m=Regex.Match(raw.Trim(),@"^(Ivo|Celestia): (.+)$");if(!m.Success)continue;
            foreach(string part in Regex.Split(m.Groups[2].Value,@"(?<=[.!?])\s+(?=[A-Z])")){texts.Add(part);speakers.Add(m.Groups[1].Value=="Ivo");}
        }
        if(texts.Count==0)throw new InvalidOperationException("Missing authored Ivo lines");
        var so=new SerializedObject(c);so.FindProperty(textField).arraySize=texts.Count;so.FindProperty(speakerField).arraySize=texts.Count;
        for(int i=0;i<texts.Count;i++){so.FindProperty(textField).GetArrayElementAtIndex(i).stringValue=texts[i];so.FindProperty(speakerField).GetArrayElementAtIndex(i).boolValue=speakers[i];}so.ApplyModifiedPropertiesWithoutUndo();
    }
    [MenuItem("Repaired/Add Ivo P2 And Chapter Notebook")]
    public static void Apply()
    {
        var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if(EditorApplication.isPlayingOrWillChangePlaymode || scene.name!="Chapter" || scene.isDirty)throw new InvalidOperationException("Open clean Chapter in Edit Mode.");
        var roots=scene.GetRootGameObjects();
        if(roots.SelectMany(r=>r.GetComponentsInChildren<ChapterGearPuzzle>(true)).Any())throw new InvalidOperationException("Ivo P2 already wired.");
        var world=roots.SelectMany(r=>r.GetComponentsInChildren<ChapterWorld>(true)).Single();
        var interaction=roots.SelectMany(r=>r.GetComponentsInChildren<PlayerInteraction>(true)).Single();var movement=interaction.GetComponent<HorizontalMovement>();
        var dialogue=roots.SelectMany(r=>r.GetComponentsInChildren<ChapterDialogue>(true)).Single();var view=roots.SelectMany(r=>r.GetComponentsInChildren<Camera>(true)).Single();
        var ivo=roots.Single(r=>r.name=="Ivo's Workshop").transform.Find("Art Reconciliation/Shopkeeper Visual Anchor");
        if(!ivo)throw new InvalidOperationException("Preserve the existing Ivo visual anchor.");
        var trigger=ivo.gameObject.AddComponent<BoxCollider2D>();trigger.isTrigger=true;trigger.size=new Vector2(2.4f,3.4f);
        var receiver=ivo.gameObject.AddComponent<ChapterPuzzleReceiver>();var gear=ivo.gameObject.AddComponent<ChapterGearPuzzle>();
        var head=new GameObject("Ivo head anchor").transform;head.SetParent(ivo,false);head.localPosition=new Vector3(0,2,0);head.gameObject.AddComponent<ChapterSpeakerVoice>();
        var canvas=new GameObject("Chapter Gear Panel",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));canvas.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;canvas.GetComponent<Canvas>().sortingOrder=45;
        var scale=canvas.GetComponent<CanvasScaler>();scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scale.referenceResolution=new Vector2(1280,720);
        var panel=Rect(canvas.transform,"P2 Gear Test",Vector2.zero,new Vector2(1120,640));panel.gameObject.AddComponent<Image>().color=new Color(.95f,.9f,.77f);
        Label(panel,"Title","Bird gear train — test winding",new Vector2(0,285),new Vector2(1050,50),28);
        var board=Rect(panel,"Keyed mechanism",new Vector2(100,20),new Vector2(700,420));
        Label(board,"Input","INPUT 12T\n120 rpm clockwise",new Vector2(-240,-100),new Vector2(190,100));
        Label(board,"Output","OUTPUT 24T",new Vector2(240,-100),new Vector2(180,100));
        float[] x={80,60.3125f,35,4.0625f};float[] y={41.231056f,66.801215f,82.91562f,89.908264f};
        var mounts=new Button[4];for(int i=0;i<4;i++)mounts[i]=Button(board,"+",new Vector2((x[i]-80)*3,y[i]*3-100),new Vector2(100,50));
        var idler=Button(board,"+",new Vector2(15,49.25f),new Vector2(60,45));idler.name="Idler mount";
        var drivers=new[]{Button(panel,"12T compound driver",new Vector2(-405,195),new Vector2(255,65)),Button(panel,"24T compound driver",new Vector2(-405,115),new Vector2(255,65))};
        var selectIdler=Button(panel,"12T idler",new Vector2(-405,35),new Vector2(255,65));
        var remove=Button(panel,"Remove tool",new Vector2(-405,-45),new Vector2(255,65));
        var test=Button(panel,"Test winding key",new Vector2(260,-250),new Vector2(270,60));var close=Button(panel,"Close (Esc)",new Vector2(-260,-250),new Vector2(240,60));
        var selection=Label(panel,"Selection","",new Vector2(0,240),new Vector2(1040,48),20);
        var arrangement=Label(panel,"Arrangement","",new Vector2(0,-155),new Vector2(1050,48),20);
        var result=Label(panel,"Test result","",new Vector2(0,-200),new Vector2(1050,48),22);
        Ref(gear,"world",world);Ref(gear,"dialogue",dialogue);Ref(gear,"receiver",receiver);Ref(gear,"movement",movement);Ref(gear,"interaction",interaction);Ref(gear,"view",view);
        Ref(gear,"ivoAnchor",head);Ref(gear,"celestiaAnchor",interaction.transform.Find("Celestia head anchor"));Ref(gear,"panelRoot",panel.gameObject);
        Items(gear,"driverButtons",drivers);Items(gear,"mounts",mounts);Ref(gear,"selectIdler",selectIdler);Ref(gear,"selectRemove",remove);Ref(gear,"idlerMount",idler);
        Ref(gear,"test",test);Ref(gear,"close",close);Ref(gear,"selection",selection);Ref(gear,"arrangement",arrangement);Ref(gear,"result",result);
        var brief=File.ReadAllText("Docs/Repaired_Design_Brief.md");var section=brief.Split(new[]{"### S03 — Ivo's workshop"},StringSplitOptions.None)[1].Split(new[]{"### S04"},StringSplitOptions.None)[0];var stages=section.Split(new[]{"After solve:"},StringSplitOptions.None);
        Script(gear,"introText","introIvo",stages[0]);Script(gear,"solvedText","solvedIvo",stages[1]);
        panel.gameObject.SetActive(false);
        ChapterArtReconciliation.AddNotebook(scene);
        EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new InvalidOperationException("Chapter save failed");
        Debug.Log("Ivo/P2 and approved Chapter notebook added. Existing visual objects preserved.");
    }
}