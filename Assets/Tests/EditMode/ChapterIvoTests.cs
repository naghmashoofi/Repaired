using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Repaired.RunState;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Repaired.Tests
{
    public sealed class ChapterIvoTests
    {
        private const string Clue="Lina’s earlier repairs\nIvo said Lina had repaired the mechanical bird before.";
        private Keyboard keyboard;
        private Mouse mouse;
        private ChapterOpeningTests openingProbe;
        private InputSettings.BackgroundBehavior background;
        private InputSettings.EditorInputBehaviorInPlayMode editorInput;
        private bool captured;
        private static Type Runtime(string name)=>Type.GetType(name+", Assembly-CSharp",true);
        private static T Field<T>(Component c,string name)=>(T)c.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic).GetValue(c);
        private static bool Flag(Component c,string name)=>(bool)c.GetType().GetProperty(name).GetValue(c);
        private static string ClueFor(ChapterRunState run)=>(string)Runtime("ChapterNotebookUI").GetMethod("ClueText").Invoke(null,new object[]{run});
        [Test]
        public void NotebookAcquiresOnlyAfterSuccessfulP2AndFreshRunClearsIt()
        {
            var run=new ChapterRunState();Assert.AreEqual("No clues collected yet.",ClueFor(run));Assert.IsFalse(run.TryCompleteGearTest());
            Assert.IsTrue(run.TryFinishMaraIntroduction() && run.TryCompleteBirdInspection() && run.TryFinishIvoIntroduction());
            Assert.AreEqual("No clues collected yet.",ClueFor(run));
            Assert.IsTrue(run.TryCompleteGearTest());Assert.AreEqual(Clue,ClueFor(run));
            Assert.IsFalse(run.TryCompleteGearTest());Assert.AreEqual(Clue,ClueFor(run));
            Assert.AreEqual("No clues collected yet.",ClueFor(new ChapterRunState()));
        }
        [Test]
        public void SavedChapterWiresOneNotebookAndIvoToCurrentWorld()
        {
            var path=AssetDatabase.FindAssets("Chapter t:Scene").Select(AssetDatabase.GUIDToAssetPath).Single(p=>System.IO.Path.GetFileNameWithoutExtension(p)=="Chapter");
            var scene=EditorSceneManager.OpenPreviewScene(path);
            try {
                var components=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Component>(true)).Where(c=>c).ToArray();
                var notebook=components.Single(c=>c.GetType().Name=="ChapterNotebookUI");var gear=components.Single(c=>c.GetType().Name=="ChapterGearPuzzle");
                Assert.AreSame(Field<Component>(notebook,"world"),Field<Component>(gear,"world"));
                Assert.AreEqual(4,Field<Button[]>(gear,"mounts").Length);Assert.IsFalse(Field<GameObject>(notebook,"panelRoot").activeSelf);
                Assert.IsTrue(gear.GetComponent<BoxCollider2D>().isTrigger);
            } finally {EditorSceneManager.ClosePreviewScene(scene);}
        }
        [Test]
        public void OldNotebookCannotUnregisterItsReplacement()
        {
            var path=AssetDatabase.FindAssets("Chapter t:Scene").Select(AssetDatabase.GUIDToAssetPath).Single(p=>System.IO.Path.GetFileNameWithoutExtension(p)=="Chapter");
            var scene=EditorSceneManager.OpenPreviewScene(path);
            try {
                var roots=scene.GetRootGameObjects();var first=roots.Single(r=>r.name=="Chapter Notebook").GetComponent("ChapterNotebookUI");
                var second=first.gameObject.AddComponent(Runtime("ChapterNotebookUI"));
                var player=roots.Single(r=>r.name=="Celestia").GetComponent("PlayerInteraction");
                var property=player.GetType().GetProperty("Notebook",BindingFlags.Instance|BindingFlags.NonPublic);
                var unregister=player.GetType().GetMethod("UnregisterNotebook",BindingFlags.Instance|BindingFlags.NonPublic);
                property.SetValue(player,second);unregister.Invoke(player,new object[]{first});Assert.AreSame(second,property.GetValue(player));
                unregister.Invoke(player,new object[]{second});Assert.IsNull(property.GetValue(player));
            } finally {EditorSceneManager.ClosePreviewScene(scene);}
        }        private static IEnumerator Wait(){yield return new WaitForFixedUpdate();yield return null;yield return null;}
        private IEnumerator Keys(params Key[] keys){InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));yield return Wait();}
        private static IEnumerator Move(Rigidbody2D body,float x){body.position=new Vector2(x,.85f);body.linearVelocity=Vector2.zero;yield return Wait();}
        private void Click(GameObject next)
        {
            var data=new ExtendedPointerEventData(EventSystem.current){device=mouse,button=PointerEventData.InputButton.Left};
            ExecuteEvents.Execute(next,data,ExecuteEvents.pointerDownHandler);ExecuteEvents.Execute(next,data,ExecuteEvents.pointerClickHandler);
        }
        private IEnumerator Dialogue(Component dialogue,GameObject next)
        {
            int attempts=0;while(Flag(dialogue,"IsOpen")){Assert.Less(++attempts,100);yield return null;Click(next);yield return null;}
        }
        private static void Call(Component c,string method,params object[] args)=>c.GetType().GetMethods().Single(m=>m.Name==method && m.GetParameters().Length==args.Length).Invoke(c,args);
        private static IEnumerator Drive(IEnumerator sequence,Action<Exception> completed)
        {
            var stack=new System.Collections.Generic.Stack<IEnumerator>();stack.Push(sequence);
            while(stack.Count>0){var current=stack.Peek();bool moved=false;Exception error=null;try{moved=current.MoveNext();}catch(Exception e){error=e;}
                if(error!=null){completed(error);yield break;}if(!moved){stack.Pop();continue;}
                if(current.Current is IEnumerator child)stack.Push(child);else yield return current.Current;}
            completed(null);
        }
        public static void VerifyInPlayMode()
        {
            if(!Application.isPlaying)throw new InvalidOperationException("Fresh Chapter Editor Play Mode required");
            var probe=new ChapterIvoTests();
            GameObject.Find("Celestia").GetComponent<MonoBehaviour>().StartCoroutine(Drive(probe.Sequence(),error=>{
                probe.Restore();if(error!=null)Debug.LogException(error);else Debug.Log("CHAPTER_IVO_NOTEBOOK_PASS: actual opening, Ivo E/dialogue handoff, invalid/disconnected/reversed/too-fast P2, persistent retry, successful P2, notebook acquisition/locks/travel.");
            }));
        }
        private IEnumerator Sequence()
        {
            var notebook=GameObject.Find("Chapter Notebook").GetComponent("ChapterNotebookUI");Assert.IsFalse(Flag(notebook,"IsOpen"));
            openingProbe=new ChapterOpeningTests();
            yield return (IEnumerator)typeof(ChapterOpeningTests).GetMethod("OpeningSequence",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(openingProbe,null);
            typeof(ChapterOpeningTests).GetMethod("RestoreInput",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(openingProbe,null);
            background=InputSystem.settings.backgroundBehavior;editorInput=InputSystem.settings.editorInputBehaviorInPlayMode;captured=true;
            InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            keyboard=InputSystem.AddDevice<Keyboard>();mouse=InputSystem.AddDevice<Mouse>();yield return Wait();
            var world=GameObject.Find("Chapter").GetComponent("ChapterWorld");var run=(ChapterRunState)world.GetType().GetProperty("Run").GetValue(world);
            var player=GameObject.Find("Celestia");var body=player.GetComponent<Rigidbody2D>();var movement=player.GetComponent("HorizontalMovement");var interaction=player.GetComponent("PlayerInteraction");
            yield return Keys(Key.N);Assert.IsTrue(Flag(notebook,"IsOpen"));Assert.AreEqual("No clues collected yet.",Field<Text>(notebook,"clues").text);
            yield return Keys(Key.N,Key.E);Assert.IsTrue(Flag(notebook,"IsOpen"));
            yield return Keys();yield return Keys(Key.Escape);yield return Keys();Assert.IsFalse(Flag(notebook,"IsOpen"));
            yield return Keys(Key.N,Key.Escape);Assert.IsFalse(Flag(notebook,"IsOpen"));yield return Keys();
            yield return Move(body,-18);yield return Keys(Key.E);yield return Keys();Assert.AreEqual("Ivo",world.GetType().GetProperty("Current").GetValue(world).ToString());
            var gear=UnityEngine.Object.FindObjectsByType<Component>(FindObjectsSortMode.None).Single(c=>c.GetType().Name=="ChapterGearPuzzle");
            var dialogue=Field<Component>(gear,"dialogue");var next=dialogue.transform.Find("Continue").gameObject;var panel=Field<GameObject>(gear,"panelRoot");
            yield return Move(body,6);yield return Keys(Key.N,Key.E);Assert.IsTrue(Flag(notebook,"IsOpen"));Assert.IsFalse(Flag(dialogue,"IsOpen"),"N wins same-frame E");
            yield return Keys();yield return Keys(Key.Escape);yield return Keys();yield return Keys(Key.E);yield return Keys();Assert.IsTrue(Flag(dialogue,"IsOpen"));
            yield return Keys(Key.N);Assert.IsFalse(Flag(notebook,"IsOpen"));yield return Keys();
            yield return Dialogue(dialogue,next);yield return Wait();Assert.IsTrue(panel.activeSelf,"Intro transfers directly to P2");
            Assert.AreEqual(ChapterRunState.Milestone.GearTestAvailable,run.CurrentMilestone);Assert.AreEqual("No clues collected yet.",ClueFor(run));
            yield return Keys(Key.N);Assert.IsFalse(Flag(notebook,"IsOpen"));yield return Keys();
            var drivers=Field<Button[]>(gear,"driverButtons");var mounts=Field<Button[]>(gear,"mounts");var test=Field<Button>(gear,"test");
            drivers[0].onClick.Invoke();mounts[1].onClick.Invoke();Assert.IsNull(run.GetDraft(ChapterRunState.Puzzle.GearTest),"Invalid placement leaves arrangement untouched");
            drivers[1].onClick.Invoke();mounts[1].onClick.Invoke();test.onClick.Invoke();Assert.IsFalse(run.IsPuzzleComplete(ChapterRunState.Puzzle.GearTest));
            StringAssert.Contains("60 rpm clockwise",Field<Text>(gear,"result").text);Assert.AreEqual("No clues collected yet.",ClueFor(run));
            var draft=run.GetDraft(ChapterRunState.Puzzle.GearTest);yield return Keys(Key.Escape);yield return Keys();Assert.IsFalse(panel.activeSelf);
            yield return Keys(Key.N);Assert.IsTrue(Flag(notebook,"IsOpen"));Assert.AreEqual("No clues collected yet.",Field<Text>(notebook,"clues").text);
            var sentinel=Camera.main;Call(movement,"SetInputBlocked",sentinel,true);Call(interaction,"SetInputBlocked",sentinel,true);
            Field<Button>(notebook,"closeButton").onClick.Invoke();yield return Wait();
            Assert.IsTrue(Field<System.Collections.Generic.HashSet<UnityEngine.Object>>(movement,"inputBlockers").Contains(sentinel));
            Assert.IsTrue(Field<System.Collections.Generic.HashSet<UnityEngine.Object>>(interaction,"inputBlockers").Contains(sentinel));
            Call(movement,"SetInputBlocked",sentinel,false);Call(interaction,"SetInputBlocked",sentinel,false);yield return Keys();
            yield return Keys(Key.E);yield return Keys();yield return Dialogue(dialogue,next);yield return Wait();Assert.IsTrue(panel.activeSelf);Assert.AreSame(draft,run.GetDraft(ChapterRunState.Puzzle.GearTest));
            Field<Button>(gear,"selectRemove").onClick.Invoke();mounts[1].onClick.Invoke();drivers[0].onClick.Invoke();mounts[2].onClick.Invoke();test.onClick.Invoke();StringAssert.Contains("disconnected",Field<Text>(gear,"result").text);
            Field<Button>(gear,"selectIdler").onClick.Invoke();Field<Button>(gear,"idlerMount").onClick.Invoke();test.onClick.Invoke();
            StringAssert.Contains("30 rpm counterclockwise",Field<Text>(gear,"result").text);Assert.IsFalse(run.IsPuzzleComplete(ChapterRunState.Puzzle.GearTest));
            Field<Button>(gear,"selectRemove").onClick.Invoke();mounts[2].onClick.Invoke();drivers[0].onClick.Invoke();mounts[0].onClick.Invoke();test.onClick.Invoke();
            Assert.IsTrue(run.IsPuzzleComplete(ChapterRunState.Puzzle.GearTest));Assert.AreEqual(ChapterRunState.Milestone.AwaitingBakeryRetrieval,run.CurrentMilestone);
            Assert.IsFalse(panel.activeSelf);Assert.IsTrue(Flag(dialogue,"IsOpen"));Assert.AreEqual(Clue,ClueFor(run));
            Assert.AreEqual(ChapterRunState.ComponentStatus.Unavailable,run.GetComponentStatus(ChapterRunState.RepairComponent.GearAssembly));
            yield return Dialogue(dialogue,next);yield return Wait();yield return Keys(Key.N);Assert.IsTrue(Flag(notebook,"IsOpen"));
            Assert.AreEqual(Clue,Field<Text>(notebook,"clues").text);StringAssert.Contains("Mara",Field<Text>(notebook,"objective").text);
            yield return Keys();yield return Keys(Key.Escape);yield return Keys();yield return Move(body,-6);yield return Keys(Key.E);yield return Keys();
            Assert.AreEqual("Street",world.GetType().GetProperty("Current").GetValue(world).ToString());yield return Keys(Key.N);
            Assert.AreEqual(Clue,Field<Text>(notebook,"clues").text);yield return Keys();yield return Keys(Key.Escape);yield return Keys();
            yield return Move(body,-6);yield return Keys(Key.E);yield return Keys();Assert.AreEqual("Bakery",world.GetType().GetProperty("Current").GetValue(world).ToString());
            Assert.AreEqual(ChapterRunState.Milestone.AwaitingBakeryRetrieval,run.CurrentMilestone);
        }
        private void Restore()
        {
            if(openingProbe!=null)typeof(ChapterOpeningTests).GetMethod("RestoreInput",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(openingProbe,null);
            if(keyboard!=null && keyboard.added)InputSystem.RemoveDevice(keyboard);if(mouse!=null && mouse.added)InputSystem.RemoveDevice(mouse);
            if(captured){InputSystem.settings.backgroundBehavior=background;InputSystem.settings.editorInputBehaviorInPlayMode=editorInput;captured=false;}
        }
    }
}