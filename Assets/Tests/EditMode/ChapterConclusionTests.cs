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
    public sealed class ChapterConclusionTests
    {
        private static ChapterConclusionTests active;
        private static bool replayPending;
        private ChapterIvoTests firstHalf;
        private Keyboard keyboard;
        private Mouse mouse;
        private InputSettings.BackgroundBehavior background;
        private InputSettings.EditorInputBehaviorInPlayMode editorInput;
        private bool captured;
        private int previousWorld;
        private static T Field<T>(Component c,string name)=>(T)c.GetType().GetField(name,BindingFlags.NonPublic|BindingFlags.Instance).GetValue(c);
        private static bool Flag(Component c,string name)=>(bool)c.GetType().GetProperty(name).GetValue(c);
        private static IEnumerator Wait(){yield return new WaitForFixedUpdate();yield return null;yield return null;}
        private IEnumerator Keys(params Key[] keys){InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));yield return Wait();}
        private static IEnumerator Move(Rigidbody2D body,float x){body.position=new Vector2(x,.85f);body.linearVelocity=Vector2.zero;yield return Wait();}
        private void Click(GameObject go)
        {var data=new ExtendedPointerEventData(EventSystem.current){device=mouse,button=PointerEventData.InputButton.Left};ExecuteEvents.Execute(go,data,ExecuteEvents.pointerDownHandler);ExecuteEvents.Execute(go,data,ExecuteEvents.pointerClickHandler);}
        private IEnumerator Dialogue(Component presenter)
        {int n=0;var next=presenter.transform.Find("Continue").gameObject;while(Flag(presenter,"IsOpen")){Assert.Less(++n,160);yield return null;Click(next);yield return null;}}
        private static IEnumerator Drive(IEnumerator seq,Action<Exception> done)
        {
            var stack=new System.Collections.Generic.Stack<IEnumerator>();stack.Push(seq);
            while(stack.Count>0){var c=stack.Peek();bool moved=false;Exception error=null;try{moved=c.MoveNext();}catch(Exception e){error=e;}
                if(error!=null){done(error);yield break;}if(!moved){stack.Pop();continue;}if(c.Current is IEnumerator child)stack.Push(child);else yield return c.Current;}done(null);
        }
        [Test]
        public void EarlyElinGreetingPreservesRunAndRequiredIntroduction()
        {
            var scene=EditorSceneManager.OpenPreviewScene("Assets/Scenes/Chapter.unity");
            var mouse=InputSystem.AddDevice<Mouse>();
            try {
                var roots=scene.GetRootGameObjects();var c=roots.Single(r=>r.name=="Chapter Continuation").GetComponent("ChapterContinuation");
                var world=Field<Component>(c,"world");var run=(ChapterRunState)world.GetType().GetProperty("Run").GetValue(world);
                var player=Field<Component>(c,"interaction");var movement=Field<Component>(c,"movement");var dialogue=Field<Component>(c,"dialogue");
                Assert.IsTrue(run.TryFinishMaraIntroduction() && run.TryCompleteBirdInspection());
                foreach(var pair in new[]{new[]{"Repair Shop","Return to street"},new[]{"Street","Enter Elin's Flowers"}}) {
                    var door=roots.Single(r=>r.name==pair[0]).transform.Find(pair[1]).GetComponent("ChapterDoor");
                    door.GetType().GetMethod("Interact").Invoke(door,new object[]{player});
                }
                var elin=roots.Single(r=>r.name=="Elin's Flowers").transform.Find("Art Reconciliation/Shopkeeper Visual Anchor").GetComponent("ChapterContinuationTarget");
                void Finish() {
                    var next=dialogue.transform.Find("Continue").gameObject;
                    for(int i=0;i<160 && Flag(dialogue,"IsOpen");i++) {
                        var data=new ExtendedPointerEventData(null){device=mouse,button=PointerEventData.InputButton.Left};
                        ExecuteEvents.Execute(next,data,ExecuteEvents.pointerDownHandler);ExecuteEvents.Execute(next,data,ExecuteEvents.pointerClickHandler);
                    }
                    Assert.IsFalse(Flag(dialogue,"IsOpen"));
                }
                void Greet() {
                    var milestone=run.CurrentMilestone;var objective=run.CurrentObjective;
                    var parts=Enum.GetValues(typeof(ChapterRunState.RepairComponent)).Cast<ChapterRunState.RepairComponent>().Select(run.GetComponentStatus).ToArray();
                    var puzzles=Enum.GetValues(typeof(ChapterRunState.Puzzle)).Cast<ChapterRunState.Puzzle>().ToArray();
                    var drafts=puzzles.Select(run.GetDraft).ToArray();var solved=puzzles.Select(run.IsPuzzleComplete).ToArray();
                    Assert.IsTrue(Flag(elin,"IsAvailable"));elin.GetType().GetMethod("Interact").Invoke(elin,new object[]{player});
                    Assert.IsTrue(Flag(dialogue,"IsOpen"));Assert.IsFalse(Flag(elin,"IsAvailable"));
                    var lines=(Array)Field<object>(dialogue,"lines");Assert.AreEqual(1,lines.Length);
                    var line=lines.GetValue(0);Assert.AreEqual("Good morning, Celestia. Lovely to see you.",line.GetType().GetProperty("Text").GetValue(line));
                    Assert.IsNull(Field<Action>(dialogue,"finish"));
                    foreach(var control in new[]{movement,player})Assert.IsTrue(Field<System.Collections.Generic.HashSet<UnityEngine.Object>>(control,"inputBlockers").Contains(dialogue));
                    Finish();Assert.AreEqual(milestone,run.CurrentMilestone);Assert.AreEqual(objective,run.CurrentObjective);
                    CollectionAssert.AreEqual(parts,Enum.GetValues(typeof(ChapterRunState.RepairComponent)).Cast<ChapterRunState.RepairComponent>().Select(run.GetComponentStatus).ToArray());
                    CollectionAssert.AreEqual(drafts,puzzles.Select(run.GetDraft).ToArray());CollectionAssert.AreEqual(solved,puzzles.Select(run.IsPuzzleComplete).ToArray());
                    foreach(var control in new[]{movement,player})Assert.IsFalse(Field<System.Collections.Generic.HashSet<UnityEngine.Object>>(control,"inputBlockers").Contains(dialogue));
                    Assert.IsTrue(Flag(elin,"IsAvailable"));
                }
                Greet();Greet();Assert.IsTrue(run.TryFinishIvoIntroduction());
                Assert.IsTrue(run.TryRecordDraft(ChapterRunState.Puzzle.GearTest,null,new[]{1,12,0}));Greet();
                Assert.IsTrue(run.TryCompleteGearTest(run.GetDraft(ChapterRunState.Puzzle.GearTest)));Greet();
                Assert.IsTrue(run.TryBeginBakeryRetrieval());Greet();Assert.IsTrue(run.TryFinishBakeryHandoff());Greet();
                Assert.IsTrue(run.TryInstallGearAssembly());elin.GetType().GetMethod("Interact").Invoke(elin,new object[]{player});
                Assert.IsTrue(Flag(dialogue,"IsOpen"));Assert.IsNotNull(Field<Action>(dialogue,"finish"));
                Assert.Greater(((Array)Field<object>(dialogue,"lines")).Length,1);Finish();
                Assert.AreEqual(ChapterRunState.Milestone.ClockLockAvailable,run.CurrentMilestone);
                Assert.AreEqual(ChapterRunState.ComponentStatus.Unavailable,run.GetComponentStatus(ChapterRunState.RepairComponent.SpareConnectors));
                Assert.IsFalse(Flag(Field<Component>(c,"receiver"),"IsOpen"));
            } finally {InputSystem.RemoveDevice(mouse);EditorSceneManager.ClosePreviewScene(scene);}
        }
        [Test]
        public void FinalBoxHasOnlyAuthoredNoteAndOneMaraExists()
        {
            var path=AssetDatabase.FindAssets("Chapter t:Scene").Select(AssetDatabase.GUIDToAssetPath).Single(p=>System.IO.Path.GetFileNameWithoutExtension(p)=="Chapter");var scene=EditorSceneManager.OpenPreviewScene(path);
            try{
                var roots=scene.GetRootGameObjects();var all=roots.SelectMany(r=>r.GetComponentsInChildren<Transform>(true)).ToArray();Assert.AreEqual(1,all.Count(t=>t.name=="Mara"));
                Assert.IsNull(roots.Single(r=>r.name=="Bakery").transform.Find("Art Reconciliation/Shopkeeper Visual Anchor"));
                var controller=roots.Single(r=>r.name=="Chapter Continuation").GetComponent("ChapterContinuation");
                var section=Field<GameObject[]>(controller,"sections")[3];var words=section.GetComponentsInChildren<Text>(true).Select(t=>t.text).ToArray();CollectionAssert.AreEqual(new[]{"Bring to Celestia."},words);
                Assert.AreEqual(6,Field<Sprite[]>(controller,"symbols").Length);Assert.IsFalse(Field<GameObject>(controller,"playbackPanel").activeSelf);
            }finally{EditorSceneManager.ClosePreviewScene(scene);}
        }
        [Test]
        public void BirdOffersRepairOnlyAtInstallableComponentMilestones()
        {
            var path=AssetDatabase.FindAssets("Chapter t:Scene").Select(AssetDatabase.GUIDToAssetPath).Single(p=>System.IO.Path.GetFileNameWithoutExtension(p)=="Chapter");
            var scene=EditorSceneManager.OpenPreviewScene(path);
            try {
                var roots=scene.GetRootGameObjects();var c=roots.Single(r=>r.name=="Chapter Continuation").GetComponent("ChapterContinuation");
                var world=Field<Component>(c,"world");var run=(ChapterRunState)world.GetType().GetProperty("Run").GetValue(world);
                void Check() {
                    bool expected=run.CurrentMilestone==ChapterRunState.Milestone.GearAssemblyAvailable || run.CurrentMilestone==ChapterRunState.Milestone.RepairedBoardAvailable || run.CurrentMilestone==ChapterRunState.Milestone.FinalModuleAvailable;
                    Assert.AreEqual(expected,Flag(c,"CanUseBird"),run.CurrentMilestone.ToString());
                    if(run.CurrentMilestone==ChapterRunState.Milestone.AwaitingMaraBoxConversation || run.CurrentMilestone==ChapterRunState.Milestone.SymbolLockAvailable) {
                        c.GetType().GetMethod("UseBird").Invoke(c,null);Assert.IsFalse(Field<GameObject>(c,"frame").activeSelf,"No actionless repair panel");
                    }
                }
                Check();
                Func<bool>[] events={run.TryFinishMaraIntroduction,()=>run.TryCompleteBirdInspection(),run.TryFinishIvoIntroduction,()=>run.TryCompleteGearTest(),run.TryBeginBakeryRetrieval,run.TryFinishBakeryHandoff,run.TryInstallGearAssembly,run.TryFinishElinIntroduction,()=>run.TryCompleteClockLock(),run.TryFinishElinConnectorHandoff,()=>run.TryCompleteCircuitRepair(),run.TryInstallRepairedBoard,run.TryFinishMaraBoxConversation,()=>run.TryCompleteSymbolLock(),()=>run.TryCompleteFinalAssembly(true)};
                foreach(var step in events){Assert.IsTrue(step());Check();}
            } finally {EditorSceneManager.ClosePreviewScene(scene);}
        }

        public static void VerifyBoardTransitionInPlayMode()
        {
            if(!Application.isPlaying)throw new InvalidOperationException("Fresh Editor Play Mode required");active=new ChapterConclusionTests();
            GameObject.Find("Celestia").GetComponent<MonoBehaviour>().StartCoroutine(Drive(active.BoardTransitionSequence(),error=>{
                active.Restore();if(error!=null)Debug.LogException(error);else Debug.Log("CHAPTER_EMPTY_PANEL_FIX_PASS: board panel auto-closes, authored Mara chain opens P5, bird refuses empty reopen, box interaction still works.");
            }));
        }
        private IEnumerator BoardTransitionSequence()
        {
            // Isolated boundary fixture, not a claimed fresh-to-ending playthrough.
            var world=GameObject.Find("Chapter").GetComponent("ChapterWorld");var run=(ChapterRunState)world.GetType().GetProperty("Run").GetValue(world);
            Assert.AreEqual(ChapterRunState.Milestone.AwaitingMaraIntroduction,run.CurrentMilestone);
            Assert.IsTrue(run.TryFinishMaraIntroduction() && run.TryCompleteBirdInspection() && run.TryFinishIvoIntroduction() && run.TryCompleteGearTest() && run.TryBeginBakeryRetrieval() && run.TryFinishBakeryHandoff() && run.TryInstallGearAssembly() && run.TryFinishElinIntroduction() && run.TryCompleteClockLock() && run.TryFinishElinConnectorHandoff() && run.TryCompleteCircuitRepair());
            background=InputSystem.settings.backgroundBehavior;editorInput=InputSystem.settings.editorInputBehaviorInPlayMode;captured=true;
            InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            keyboard=InputSystem.AddDevice<Keyboard>();mouse=InputSystem.AddDevice<Mouse>();
            var c=GameObject.Find("Chapter Continuation").GetComponent("ChapterContinuation");var mara=Field<Transform>(c,"mara");
            var bakery=world.gameObject.scene.GetRootGameObjects().Single(r=>r.name=="Bakery");mara.SetParent(bakery.transform,false);mara.localPosition=new Vector3(2.5f,.85f,0);
            c.GetType().GetMethod("UseBird").Invoke(c,null);yield return Wait();Assert.IsTrue(Field<GameObject>(c,"frame").activeSelf);
            Field<Button>(c,"repairAction").onClick.Invoke();
            Assert.AreEqual(ChapterRunState.Milestone.AwaitingMaraBoxConversation,run.CurrentMilestone);Assert.IsFalse(Field<GameObject>(c,"frame").activeSelf);
            var dialogue=Field<Component>(c,"dialogue");Assert.IsTrue(Flag(dialogue,"IsOpen"));Assert.IsFalse(Flag(c,"CanUseBird"));
            yield return Dialogue(dialogue);yield return Wait();
            Assert.AreEqual(ChapterRunState.Milestone.SymbolLockAvailable,run.CurrentMilestone);Assert.AreEqual(3,Field<int>(c,"panel"));Assert.AreEqual("Repair Shop",mara.parent.name);
            Assert.AreEqual(ChapterRunState.ComponentStatus.Fitted,run.GetComponentStatus(ChapterRunState.RepairComponent.RepairedBoard));
            Assert.AreEqual(ChapterRunState.ComponentStatus.Unavailable,run.GetComponentStatus(ChapterRunState.RepairComponent.FinalModule));
            Field<Button>(c,"close").onClick.Invoke();yield return Wait();Assert.IsFalse(Flag(c,"CanUseBird"));
            c.GetType().GetMethod("UseBird").Invoke(c,null);Assert.IsFalse(Field<GameObject>(c,"frame").activeSelf);
            var body=GameObject.Find("Celestia").GetComponent<Rigidbody2D>();yield return Move(body,3.6f);yield return Keys(Key.E);yield return Keys();Assert.IsFalse(Field<GameObject>(c,"frame").activeSelf);
            yield return Move(body,1.8f);yield return Keys(Key.E);yield return Keys();Assert.AreEqual(3,Field<int>(c,"panel"));
            Field<Button>(c,"close").onClick.Invoke();yield return Wait();Assert.AreEqual(ChapterRunState.Milestone.SymbolLockAvailable,run.CurrentMilestone);
        }
        public static void VerifyInPlayMode()
        {
            if(!Application.isPlaying)throw new InvalidOperationException("Fresh Chapter Play Mode required");active=new ChapterConclusionTests();replayPending=false;
            GameObject.Find("Celestia").GetComponent<MonoBehaviour>().StartCoroutine(Drive(active.Sequence(),e=>{
                if(e!=null){active.Restore();Debug.LogException(e);}else if(!replayPending){active.Restore();Debug.LogError("Route ended without Replay verification request");}
            }));
        }
        private IEnumerator Sequence()
        {
            // Complete the actual earlier route; no progression state is seeded.
            firstHalf=new ChapterIvoTests();yield return (IEnumerator)typeof(ChapterIvoTests).GetMethod("Sequence",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(firstHalf,null);
            typeof(ChapterIvoTests).GetMethod("Restore",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(firstHalf,null);
            background=InputSystem.settings.backgroundBehavior;editorInput=InputSystem.settings.editorInputBehaviorInPlayMode;captured=true;
            InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            keyboard=InputSystem.AddDevice<Keyboard>();mouse=InputSystem.AddDevice<Mouse>();yield return Wait();
            var world=GameObject.Find("Chapter").GetComponent("ChapterWorld");previousWorld=world.GetInstanceID();var run=(ChapterRunState)world.GetType().GetProperty("Run").GetValue(world);
            var c=GameObject.Find("Chapter Continuation").GetComponent("ChapterContinuation");var dialogue=Field<Component>(c,"dialogue");var body=GameObject.Find("Celestia").GetComponent<Rigidbody2D>();
            Assert.AreEqual(ChapterRunState.Milestone.AwaitingBakeryRetrieval,run.CurrentMilestone);yield return Move(body,2.5f);yield return Keys(Key.E);yield return Keys();
            Assert.IsTrue(Flag(dialogue,"IsOpen"));yield return Dialogue(dialogue);
            Assert.AreEqual(ChapterRunState.Milestone.BakeryRetrievalPending,run.CurrentMilestone);Assert.IsFalse(run.IsBakeryExitUnlocked);Assert.IsFalse(Field<Transform>(c,"mara").gameObject.activeSelf);
            var movement=body.GetComponent("HorizontalMovement");Assert.AreEqual(0,Field<System.Collections.Generic.HashSet<UnityEngine.Object>>(movement,"inputBlockers").Count,"Walking remains available during retrieval");
            yield return Move(body,-6);yield return Keys(Key.E);yield return Keys();Assert.AreEqual("Bakery",world.GetType().GetProperty("Current").GetValue(world).ToString());
            yield return new WaitForSeconds(2.2f);Assert.IsTrue(Flag(dialogue,"IsOpen"),"Mara auto-returns even near exit");yield return Dialogue(dialogue);yield return Wait();
            Assert.AreEqual(ChapterRunState.Milestone.GearAssemblyAvailable,run.CurrentMilestone);Assert.IsTrue(run.IsBakeryExitUnlocked);Assert.AreEqual(ChapterRunState.ComponentStatus.Available,run.GetComponentStatus(ChapterRunState.RepairComponent.GearAssembly));
            yield return Keys(Key.E);yield return Keys();Assert.AreEqual("Street",world.GetType().GetProperty("Current").GetValue(world).ToString());
            yield return Move(body,6);yield return Keys(Key.E);yield return Keys();yield return Move(body,3.6f);yield return Keys(Key.E);yield return Keys();
            Assert.AreEqual(0,Field<int>(c,"panel"));Field<Button>(c,"repairAction").onClick.Invoke();yield return Dialogue(dialogue);yield return Wait();
            Assert.AreEqual(ChapterRunState.Milestone.AwaitingElinIntroduction,run.CurrentMilestone);Assert.AreEqual(ChapterRunState.ComponentStatus.Fitted,run.GetComponentStatus(ChapterRunState.RepairComponent.GearAssembly));
            yield return Move(body,-6);yield return Keys(Key.E);yield return Keys();yield return Move(body,18);yield return Keys(Key.E);yield return Keys();yield return Move(body,6);yield return Keys(Key.E);yield return Keys();
            Assert.IsTrue(Flag(dialogue,"IsOpen"));yield return Dialogue(dialogue);yield return Wait();Assert.AreEqual(ChapterRunState.Milestone.ClockLockAvailable,run.CurrentMilestone);
            Assert.AreEqual(ChapterRunState.ComponentStatus.Unavailable,run.GetComponentStatus(ChapterRunState.RepairComponent.SpareConnectors));
            yield return Move(body,3.6f);yield return Keys(Key.E);yield return Keys();Assert.AreEqual(1,Field<int>(c,"panel"));Field<Button>(c,"pinLatch").onClick.Invoke();Assert.AreEqual(ChapterRunState.Milestone.ClockLockAvailable,run.CurrentMilestone);
            var digits=Field<Button[]>(c,"digits");for(int i=0;i<8;i++)digits[1].onClick.Invoke();var pinDraft=run.GetDraft(ChapterRunState.Puzzle.ClockLock);
            Field<Button>(c,"close").onClick.Invoke();yield return Wait();yield return Move(body,-6);yield return Keys(Key.E);yield return Keys();yield return Move(body,18);yield return Keys(Key.E);yield return Keys();yield return Move(body,3.6f);yield return Keys(Key.E);yield return Keys();
            Assert.AreSame(pinDraft,run.GetDraft(ChapterRunState.Puzzle.ClockLock));for(int i=0;i<3;i++)digits[2].onClick.Invoke();for(int i=0;i<5;i++)digits[3].onClick.Invoke();Field<Button>(c,"pinLatch").onClick.Invoke();
            Assert.AreEqual(ChapterRunState.Milestone.AwaitingElinConnectorHandoff,run.CurrentMilestone);Assert.AreEqual(ChapterRunState.ComponentStatus.Available,run.GetComponentStatus(ChapterRunState.RepairComponent.SpareConnectors));
            yield return Dialogue(dialogue);yield return Wait();Assert.AreEqual(ChapterRunState.Milestone.CircuitRepairAvailable,run.CurrentMilestone);Assert.AreEqual(2,Field<int>(c,"panel"));
            Field<Button>(c,"circuitTest").onClick.Invoke();Assert.AreEqual(ChapterRunState.Milestone.CircuitRepairAvailable,run.CurrentMilestone);
            var connectors=Field<Button[]>(c,"connectors");connectors[0].onClick.Invoke();connectors[0].onClick.Invoke();connectors[1].onClick.Invoke();Field<Button>(c,"circuitTest").onClick.Invoke();
            Assert.AreEqual(ChapterRunState.ComponentStatus.Available,run.GetComponentStatus(ChapterRunState.RepairComponent.SpareConnectors));var circuitDraft=run.GetDraft(ChapterRunState.Puzzle.CircuitRepair);
            Field<Button>(c,"close").onClick.Invoke();yield return Wait();yield return Move(body,6);yield return Keys(Key.E);yield return Keys();yield return Dialogue(dialogue);yield return Wait();Assert.AreSame(circuitDraft,run.GetDraft(ChapterRunState.Puzzle.CircuitRepair));
            var tiles=Field<Button[]>(c,"tiles");int[] turns={1,1,1,1,3,1,3};for(int i=0;i<7;i++)for(int n=0;n<turns[i];n++)tiles[i].onClick.Invoke();connectors[0].onClick.Invoke();connectors[0].onClick.Invoke();Field<Button>(c,"circuitTest").onClick.Invoke();
            Assert.AreEqual(ChapterRunState.Milestone.RepairedBoardAvailable,run.CurrentMilestone);yield return Dialogue(dialogue);yield return Wait();
            yield return Move(body,-6);yield return Keys(Key.E);yield return Keys();yield return Move(body,6);yield return Keys(Key.E);yield return Keys();yield return Move(body,3.6f);yield return Keys(Key.E);yield return Keys();Field<Button>(c,"repairAction").onClick.Invoke();
            Assert.AreEqual(ChapterRunState.Milestone.AwaitingMaraBoxConversation,run.CurrentMilestone);Assert.IsFalse(Field<GameObject>(c,"frame").activeSelf);
            Assert.IsTrue(Flag(dialogue,"IsOpen"));yield return Dialogue(dialogue);yield return Wait();Assert.AreEqual(ChapterRunState.Milestone.SymbolLockAvailable,run.CurrentMilestone);Assert.AreEqual(3,Field<int>(c,"panel"));
            Assert.AreEqual("Repair Shop",Field<Transform>(c,"mara").parent.name);Assert.AreEqual(1,world.gameObject.scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Transform>(true)).Count(t=>t.name=="Mara"));
            Field<Button>(c,"symbolLatch").onClick.Invoke();Assert.AreEqual(ChapterRunState.Milestone.SymbolLockAvailable,run.CurrentMilestone);
            var wheels=Field<Button[]>(c,"wheels");for(int i=0;i<3;i++)wheels[0].onClick.Invoke();var symbolDraft=run.GetDraft(ChapterRunState.Puzzle.SymbolLock);
            Field<Button>(c,"close").onClick.Invoke();yield return Wait();yield return Move(body,.5f);yield return Keys(Key.E);yield return Keys();yield return Dialogue(dialogue);yield return Wait();Assert.AreEqual(ChapterRunState.Milestone.SymbolLockAvailable,run.CurrentMilestone);
            yield return Move(body,1.8f);yield return Keys(Key.E);yield return Keys();Assert.AreSame(symbolDraft,run.GetDraft(ChapterRunState.Puzzle.SymbolLock));
            for(int i=0;i<4;i++)wheels[1].onClick.Invoke();for(int i=0;i<5;i++)wheels[2].onClick.Invoke();Field<Button>(c,"symbolLatch").onClick.Invoke();Assert.AreEqual(ChapterRunState.Milestone.FinalModuleAvailable,run.CurrentMilestone);
            yield return Wait();yield return Move(body,3.6f);yield return Keys(Key.E);yield return Keys();var token=Field<GameObject>(c,"moduleToken");var socket=Field<RectTransform>(c,"moduleSocket");Assert.IsTrue(token.activeSelf);
            var data=new ExtendedPointerEventData(EventSystem.current){device=mouse,button=PointerEventData.InputButton.Left,position=Vector2.zero};ExecuteEvents.Execute(token,data,ExecuteEvents.beginDragHandler);ExecuteEvents.Execute(token,data,ExecuteEvents.dragHandler);ExecuteEvents.Execute(token,data,ExecuteEvents.endDragHandler);Assert.AreEqual(ChapterRunState.Milestone.FinalModuleAvailable,run.CurrentMilestone);
            data.position=RectTransformUtility.WorldToScreenPoint(null,socket.position);ExecuteEvents.Execute(token,data,ExecuteEvents.beginDragHandler);ExecuteEvents.Execute(token,data,ExecuteEvents.dragHandler);ExecuteEvents.Execute(token,data,ExecuteEvents.endDragHandler);
            Assert.AreEqual(ChapterRunState.Milestone.Complete,run.CurrentMilestone);Assert.IsTrue(Field<GameObject>(c,"playbackPanel").activeSelf);Assert.IsFalse(Field<Button>(c,"replay").gameObject.activeSelf);
            yield return Keys(Key.N,Key.Escape,Key.E);Assert.IsFalse(Flag(Field<Component>(c,"notebook"),"IsOpen"));Assert.IsFalse(Field<Button>(c,"replay").gameObject.activeSelf,"Cannot skip recording placeholder");yield return Keys();yield return new WaitForSecondsRealtime(3.2f);
            Assert.AreEqual("I love you, Mama. Even seas apart.",Field<Text>(c,"recordingText").text);Assert.IsTrue(Field<Button>(c,"replay").gameObject.activeSelf);
            Debug.Log("CHAPTER_CONCLUSION_PASS: real prior route, bakery lock/release, single assembly, P4 retry/persistence, P4-before-P3, connector preservation, board install, Mara arrival, P5 retry/clue revisit, module drag, unskippable recording and authored message.");
            yield return Keys(Key.N,Key.E);replayPending=true;Debug.Log("CHAPTER_REPLAY_REQUESTED");Field<Button>(c,"replay").onClick.Invoke();
        }
        public static void VerifyReplayReset()
        {
            try{
                Assert.IsTrue(replayPending);var world=GameObject.Find("Chapter").GetComponent("ChapterWorld");Assert.AreNotEqual(active.previousWorld,world.GetInstanceID());var run=(ChapterRunState)world.GetType().GetProperty("Run").GetValue(world);
                Assert.AreEqual(ChapterRunState.Milestone.AwaitingMaraIntroduction,run.CurrentMilestone);Assert.IsFalse(run.IsRepairShopExitUnlocked);Assert.AreEqual("Repair",world.GetType().GetProperty("Current").GetValue(world).ToString());
                foreach(ChapterRunState.RepairComponent item in Enum.GetValues(typeof(ChapterRunState.RepairComponent)))Assert.AreEqual(ChapterRunState.ComponentStatus.Unavailable,run.GetComponentStatus(item));
                foreach(ChapterRunState.Puzzle puzzle in Enum.GetValues(typeof(ChapterRunState.Puzzle))){Assert.IsNull(run.GetDraft(puzzle));Assert.IsFalse(run.IsPuzzleComplete(puzzle));}
                var book=GameObject.Find("Chapter Notebook").GetComponent("ChapterNotebookUI");Assert.IsFalse(Flag(book,"IsOpen"),"Held N must not reopen after Replay");
                var c=GameObject.Find("Chapter Continuation").GetComponent("ChapterContinuation");Assert.IsFalse(Field<GameObject>(c,"frame").activeSelf);Assert.IsFalse(Field<GameObject>(c,"playbackPanel").activeSelf);Assert.AreEqual("Repair Shop",Field<Transform>(c,"mara").parent.name);Assert.IsFalse(Field<GameObject>(c,"finalBox").activeSelf);
                Assert.IsFalse(Flag(Field<Component>(c,"dialogue"),"IsOpen"));Debug.Log("CHAPTER_REPLAY_RESET_PASS: fresh run, no components/drafts/clues, original Mara, panels closed, gates restored and held N/E suppressed.");
            }finally{active?.Restore();replayPending=false;}
        }
        private void Restore()
        {
            if(firstHalf!=null)typeof(ChapterIvoTests).GetMethod("Restore",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(firstHalf,null);
            if(keyboard!=null && keyboard.added)InputSystem.RemoveDevice(keyboard);if(mouse!=null && mouse.added)InputSystem.RemoveDevice(mouse);
            if(captured){InputSystem.settings.backgroundBehavior=background;InputSystem.settings.editorInputBehaviorInPlayMode=editorInput;captured=false;}
        }
    }
}