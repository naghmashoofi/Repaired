using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public static class ChapterOpeningSetup
{
    private static GameObject Child(Transform parent, string name)
    {
        var go = new GameObject(name); go.transform.SetParent(parent, false); return go;
    }
    private static RectTransform Rect(Transform parent, string name, Vector2 position, Vector2 size)
    {
        var rt = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rt.SetParent(parent, false); rt.anchorMin = rt.anchorMax = new Vector2(.5f,.5f);
        rt.anchoredPosition = position; rt.sizeDelta = size; return rt;
    }
    private static Text Label(Transform parent, string name, string value, Vector2 position, Vector2 size, int font = 24)
    {
        var text = Rect(parent,name,position,size).gameObject.AddComponent<Text>();
        text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); text.fontSize=font;
        text.alignment=TextAnchor.MiddleCenter; text.color=new Color(.15f,.19f,.2f); text.text=value; text.raycastTarget=false; return text;
    }
    private static Button Button(Transform parent, string name, Vector2 position, Vector2 size)
    {
        var rt=Rect(parent,name,position,size); var image=rt.gameObject.AddComponent<Image>(); image.color=new Color(.81f,.72f,.5f);
        var button=rt.gameObject.AddComponent<Button>(); button.targetGraphic=image;
        button.navigation=new Navigation {mode=Navigation.Mode.None};
        Label(rt,"Caption",name,Vector2.zero,size-Vector2.one*8); return button;
    }
    private static void Ref(UnityEngine.Object target, string field, UnityEngine.Object value)
    {
        var so=new SerializedObject(target); so.FindProperty(field).objectReferenceValue=value; so.ApplyModifiedPropertiesWithoutUndo();
    }
    private static void Array(UnityEngine.Object target,string field,UnityEngine.Object[] values)
    {
        var so=new SerializedObject(target); var p=so.FindProperty(field); p.arraySize=values.Length;
        for(int i=0;i<values.Length;i++)p.GetArrayElementAtIndex(i).objectReferenceValue=values[i]; so.ApplyModifiedPropertiesWithoutUndo();
    }
    private static void Block(Transform parent,string name,Vector2 position,Vector2 size,Color color,int order)
    {
        var go=Child(parent,name);go.transform.localPosition=position;go.transform.localScale=new Vector3(size.x,size.y,1);
        var r=go.AddComponent<SpriteRenderer>(); r.sprite=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Settings/PlaceholderSquare.asset");r.color=color;r.sortingOrder=order;
    }
    private static ChapterOpeningTarget Target(Transform parent,string name,Vector2 position,ChapterOpening opening,bool bird)
    {
        var go=Child(parent,name);go.transform.localPosition=position;var collider=go.AddComponent<BoxCollider2D>();collider.isTrigger=true;collider.size=new Vector2(1.2f,2.4f);
        var target=go.AddComponent<ChapterOpeningTarget>();Ref(target,"opening",opening);
        var so=new SerializedObject(target);so.FindProperty("bird").boolValue=bird;so.ApplyModifiedPropertiesWithoutUndo();return target;
    }
    [MenuItem("Repaired/Add Chapter Opening Only")]
    public static void Apply()
    {
        var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if(EditorApplication.isPlayingOrWillChangePlaymode || scene.name!="Chapter" || scene.isDirty)throw new InvalidOperationException("Open the saved Chapter in Edit Mode.");
        var roots=scene.GetRootGameObjects();
        if(roots.SelectMany(r=>r.GetComponentsInChildren<ChapterOpening>(true)).Any())throw new InvalidOperationException("Opening already wired; preserve it.");
        var world=roots.SelectMany(r=>r.GetComponentsInChildren<ChapterWorld>(true)).Single();
        var player=roots.SelectMany(r=>r.GetComponentsInChildren<PlayerInteraction>(true)).Single();
        var movement=player.GetComponent<HorizontalMovement>();var view=roots.SelectMany(r=>r.GetComponentsInChildren<Camera>(true)).Single();
        var shop=roots.Single(r=>r.name=="Repair Shop").transform;var bakery=roots.Single(r=>r.name=="Bakery").transform;
        var owner=new GameObject("Chapter Opening",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        var canvas=owner.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=40;
        var scaler=owner.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1280,720);
        var opening=owner.AddComponent<ChapterOpening>();
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(AssetDatabase.FindAssets("ChapterDialogue t:Prefab").Single()));
        var presenter=(GameObject)PrefabUtility.InstantiatePrefab(prefab,scene);presenter.name="Opening Dialogue";
        var dialogue=presenter.GetComponent<ChapterDialogue>();
        if(!roots.SelectMany(r=>r.GetComponentsInChildren<EventSystem>(true)).Any()) {
            var events=new GameObject("Chapter Opening Events",typeof(EventSystem),typeof(InputSystemUIInputModule));events.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
        }
        var mara=Target(shop,"Mara",new Vector2(.5f,.85f),opening,false).transform;
        Block(mara,"Mara placeholder",Vector2.zero,new Vector2(.65f,1.5f),new Color(.73f,.51f,.64f),15);
        Block(mara,"Face",new Vector2(0,.8f),new Vector2(.5f,.5f),new Color(.96f,.76f,.58f),16);
        var maraAnchor=Child(mara,"Mara head anchor").transform;maraAnchor.localPosition=new Vector3(0,1.15f,0);maraAnchor.gameObject.AddComponent<ChapterSpeakerVoice>();
        var celestiaAnchor=Child(player.transform,"Celestia head anchor").transform;celestiaAnchor.localPosition=new Vector3(0,1.1f,0);
        var voice=celestiaAnchor.gameObject.AddComponent<ChapterSpeakerVoice>();var vs=new SerializedObject(voice);vs.FindProperty("pitch").floatValue=1.05f;vs.ApplyModifiedPropertiesWithoutUndo();
        var bird=Target(shop,"Mechanical Bird",new Vector2(3.6f,1.1f),opening,true).transform;
        Block(bird,"Bird placeholder",new Vector2(.7f,.65f),new Vector2(.8f,.5f),new Color(.72f,.82f,.88f),32);
        var objective=Label(owner.transform,"Current objective","Talk to Mara",new Vector2(0,310),new Vector2(850,45));
        var vocal=Rect(owner.transform,"Opening vocal placeholder",Vector2.zero,new Vector2(900,130));
        vocal.gameObject.AddComponent<Image>().color=new Color(1,.94f,.8f,.98f);
        Label(vocal,"Vocal placeholder label","Opening singing — silent timing placeholder\nMara's vocal asset is not yet integrated.",Vector2.zero,new Vector2(850,110));vocal.gameObject.SetActive(false);
        var panel=Rect(owner.transform,"Bird side inspection",Vector2.zero,new Vector2(1120,620));panel.gameObject.AddComponent<Image>().color=new Color(.95f,.9f,.77f);
        Label(panel,"Title","Mechanical bird — side access panel",new Vector2(0,265),new Vector2(1050,50),30);
        var mechanism=Rect(panel,"Internal mechanism",new Vector2(0,40),new Vector2(800,300));
        var choices=new Button[3];choices[0]=Button(mechanism,"Winding spring",new Vector2(-260,0),new Vector2(210,140));
        choices[1]=Button(mechanism,"Intact gears",new Vector2(0,0),new Vector2(210,140));
        choices[2]=Button(mechanism,"Empty gear mount",new Vector2(260,0),new Vector2(210,140));
        Label(mechanism,"Stationary wings","Wings",new Vector2(0,140),new Vector2(300,40));
        var cover=Rect(panel,"Side cover",new Vector2(0,40),new Vector2(850,300));cover.gameObject.AddComponent<Image>().color=new Color(.63f,.68f,.68f);
        Label(cover,"Cover label","Side access panel",new Vector2(0,45),new Vector2(400,45));
        var screws=new Button[3];for(int i=0;i<3;i++)screws[i]=Button(cover,"Screw "+(i+1),new Vector2((i-1)*300,-60),new Vector2(100,60));
        var winding=Button(panel,"Test winding key",new Vector2(260,-165),new Vector2(300,55));
        var key=Rect(panel,"Winding input indicator",new Vector2(440,-165),new Vector2(8,35));key.gameObject.AddComponent<Image>().color=new Color(.2f,.3f,.3f);
        var close=Button(panel,"Close (Esc)",new Vector2(0,-265),new Vector2(240,55));
        var observation=Label(panel,"Observation","",new Vector2(0,-220),new Vector2(1050,65),22);
        panel.gameObject.SetActive(false);
        Ref(opening,"world",world);Ref(opening,"dialogue",dialogue);Ref(opening,"movement",movement);Ref(opening,"interaction",player);Ref(opening,"view",view);
        Ref(opening,"mara",mara);Ref(opening,"bakery",bakery);Ref(opening,"maraAnchor",maraAnchor);Ref(opening,"celestiaAnchor",celestiaAnchor);
        Ref(opening,"vocalPlaceholder",vocal.gameObject);Ref(opening,"inspectionPanel",panel.gameObject);Ref(opening,"cover",cover.gameObject);Ref(opening,"mechanism",mechanism.gameObject);
        Ref(opening,"windingVisual",key);Ref(opening,"winding",winding);Ref(opening,"close",close);Ref(opening,"observation",observation);Ref(opening,"objective",objective);
        Array(opening,"screws",screws);Array(opening,"components",choices);
        string brief=File.ReadAllText("Docs/Repaired_Design_Brief.md");var section=brief.Split(new[]{"### S01 — Mara's first visit"},StringSplitOptions.None)[1].Split(new[]{"### S02"},StringSplitOptions.None)[0];
        var texts=new List<string>();var speakers=new List<bool>();int singingAt=-1;
        foreach(string raw in section.Split('\n')) {
            var line=raw.Trim();if(line.StartsWith("[Brief natural pause"))singingAt=texts.Count;
            var match=Regex.Match(line,@"^(Mara|Celestia(?: \(thought\))?): (.+)$");if(!match.Success)continue;
            // Split long turns only at existing sentence boundaries; retain authored words.
            foreach(var part in Regex.Split(match.Groups[2].Value,@"(?<=[.!?])\s+(?=[A-Z])")) { texts.Add(part);speakers.Add(match.Groups[1].Value=="Mara"); }
        }
        if(texts.Count<20 || singingAt<=0)throw new InvalidOperationException("Authored opening script not found.");
        var fields=new SerializedObject(opening);fields.FindProperty("openingText").arraySize=texts.Count;fields.FindProperty("maraSpeaking").arraySize=texts.Count;
        for(int i=0;i<texts.Count;i++){fields.FindProperty("openingText").GetArrayElementAtIndex(i).stringValue=texts[i];fields.FindProperty("maraSpeaking").GetArrayElementAtIndex(i).boolValue=speakers[i];}
        fields.FindProperty("singingAt").intValue=singingAt;fields.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new InvalidOperationException("Chapter save failed.");
        Debug.Log("Chapter opening added. Vocal timing is a labeled silent placeholder; Mara/P1 use real guarded progression.");
    }
}