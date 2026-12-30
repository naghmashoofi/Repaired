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
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Repaired.Tests
{
    public sealed class ChapterOpeningTests
    {
        private Keyboard keyboard;
        private Mouse mouse;
        private InputSettings.BackgroundBehavior background;
        private InputSettings.EditorInputBehaviorInPlayMode editorInput;
        private bool settingsCaptured;
        private static T Field<T>(Component c,string field) => (T)c.GetType().GetField(field,BindingFlags.NonPublic|BindingFlags.Instance).GetValue(c);
        private static bool Flag(Component c,string name) => (bool)c.GetType().GetProperty(name).GetValue(c);
        private static IEnumerator Wait() { yield return new WaitForFixedUpdate(); yield return null; yield return null; }
        private IEnumerator SendKeys(params Key[] keys) { InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));yield return Wait(); }
        private static IEnumerator Move(Rigidbody2D body,float x) { body.position=new Vector2(x,.85f);body.linearVelocity=Vector2.zero;yield return Wait(); }
        private void Click(GameObject next)
        {
            var data=new ExtendedPointerEventData(EventSystem.current) { device=mouse,button=PointerEventData.InputButton.Left };
            ExecuteEvents.Execute(next,data,ExecuteEvents.pointerDownHandler);
            ExecuteEvents.Execute(next,data,ExecuteEvents.pointerClickHandler);
        }
        private IEnumerator FinishConversation(Component dialogue,GameObject next)
        {
            int attempts=0;
            while(Flag(dialogue,"IsOpen")) {
                Assert.Less(++attempts,160,"Conversation did not finish via Continue");
                yield return null;Click(next);yield return null;
            }
        }
        [Test]
        public void SavedOpeningHasTargetsAndStartsWithExitLocked()
        {
            string path=AssetDatabase.FindAssets("Chapter t:Scene").Select(AssetDatabase.GUIDToAssetPath).Single(p=>System.IO.Path.GetFileNameWithoutExtension(p)=="Chapter");
            var scene=EditorSceneManager.OpenPreviewScene(path);
            try {
                var roots=scene.GetRootGameObjects();
                var world=roots.Single(r=>r.name=="Chapter").GetComponent("ChapterWorld");
                var run=(ChapterRunState)world.GetType().GetProperty("Run").GetValue(world);
                var opening=roots.Single(r=>r.name=="Chapter Opening").GetComponent("ChapterOpening");
                Assert.AreEqual(ChapterRunState.Milestone.AwaitingMaraIntroduction,run.CurrentMilestone);
                Assert.IsFalse(run.IsRepairShopExitUnlocked);
                Assert.IsNotNull(roots.Single(r=>r.name=="Repair Shop").transform.Find("Mara").GetComponent("ChapterOpeningTarget"));
                Assert.IsNotNull(roots.Single(r=>r.name=="Repair Shop").transform.Find("Mechanical Bird").GetComponent("ChapterOpeningTarget"));
                Assert.IsFalse(Field<GameObject>(opening,"inspectionPanel").activeSelf);
                Assert.AreEqual(3,Field<Button[]>(opening,"screws").Length);
            } finally { EditorSceneManager.ClosePreviewScene(scene); }
        }

        // Explicit Pipeline verification entry: run in the real player loop, not
        // Edit Mode's synthetic test loop (which does not pump these input events).
        public static void VerifyInPlayMode()
        {
            if(!Application.isPlaying)throw new InvalidOperationException("Editor Play Mode required");
            var test=new ChapterOpeningTests();
            var host=GameObject.Find("Celestia").GetComponent<MonoBehaviour>();
            host.StartCoroutine(Drive(test.OpeningSequence(),error=>{
                test.RestoreInput();
                if(error!=null)Debug.LogException(error);else Debug.Log("CHAPTER_OPENING_PASS: actual E, Continue, P1 controls, locked gates, persistence, wrong attempts and successful Street travel.");
            }));
        }        private static IEnumerator Drive(IEnumerator sequence,Action<Exception> completed)
        {
            var stack=new System.Collections.Generic.Stack<IEnumerator>();stack.Push(sequence);
            while(stack.Count>0) {
                var current=stack.Peek();bool moved=false;Exception error=null;
                try{moved=current.MoveNext();}catch(Exception e){error=e;}
                if(error!=null){completed(error);yield break;}
                if(!moved){stack.Pop();continue;}
                if(current.Current is IEnumerator child)stack.Push(child);else yield return current.Current;
            }
            completed(null);
        }
        private IEnumerator OpeningSequence()
        {            background=InputSystem.settings.backgroundBehavior;editorInput=InputSystem.settings.editorInputBehaviorInPlayMode;settingsCaptured=true;
            InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            keyboard=InputSystem.AddDevice<Keyboard>();mouse=InputSystem.AddDevice<Mouse>();
            var world=GameObject.Find("Chapter").GetComponent("ChapterWorld");
            var run=(ChapterRunState)world.GetType().GetProperty("Run").GetValue(world);
            var opening=GameObject.Find("Chapter Opening").GetComponent("ChapterOpening");
            var player=GameObject.Find("Celestia");var body=player.GetComponent<Rigidbody2D>();
            var dialogue=Field<Component>(opening,"dialogue");var next=dialogue.transform.Find("Continue").gameObject;
            Assert.AreEqual(ChapterRunState.Milestone.AwaitingMaraIntroduction,run.CurrentMilestone);
            Assert.IsTrue(GameObject.Find("Mara").activeInHierarchy);
            Assert.IsFalse(run.IsRepairShopExitUnlocked);
            yield return Move(body,-6);yield return SendKeys(Key.E);
            Assert.AreEqual("Repair",world.GetType().GetProperty("Current").GetValue(world).ToString());
            Assert.IsFalse(Flag(dialogue,"IsOpen"));
            yield return SendKeys();yield return Move(body,.5f);yield return SendKeys(Key.E);
            Assert.IsTrue(Flag(dialogue,"IsOpen"),"Real E should open Mara dialogue; canTalk="+Flag(opening,"CanTalk")+" candidates="+Field<System.Collections.Generic.List<MonoBehaviour>>(player.GetComponent("PlayerInteraction"),"candidates").Count+" current="+Field<object>(player.GetComponent("PlayerInteraction"),"current")+" E="+keyboard.eKey.isPressed+" position="+body.position);
            yield return SendKeys(Key.D,Key.E);Assert.AreEqual(0,body.linearVelocity.x,.01f,"Dialogue movement lock");
            Assert.AreEqual(ChapterRunState.Milestone.AwaitingMaraIntroduction,run.CurrentMilestone);
            yield return SendKeys();yield return FinishConversation(dialogue,next);
            Assert.IsFalse(run.IsRepairShopExitUnlocked,"First conversation segment cannot unlock exit");
            yield return new WaitForSecondsRealtime(2.3f);yield return null;
            Assert.IsTrue(Flag(dialogue,"IsOpen"),"Dialogue resumes after labeled vocal placeholder");
            yield return FinishConversation(dialogue,next);yield return Wait();
            Assert.AreEqual(ChapterRunState.Milestone.BirdInspectionAvailable,run.CurrentMilestone);
            Assert.IsFalse(run.IsRepairShopExitUnlocked);
            Assert.AreEqual("Bakery",Field<Transform>(opening,"mara").parent.name);
            yield return Move(body,-6);yield return SendKeys(Key.E);
            Assert.AreEqual("Repair",world.GetType().GetProperty("Current").GetValue(world).ToString());
            yield return SendKeys();yield return Move(body,3.6f);yield return SendKeys(Key.E);yield return SendKeys();
            var panel=Field<GameObject>(opening,"inspectionPanel");Assert.IsTrue(panel.activeSelf,"Real E opens P1");
            var screws=Field<Button[]>(opening,"screws");var winding=Field<Button>(opening,"winding");var parts=Field<Button[]>(opening,"components");
            Assert.IsFalse(winding.interactable);screws[2].onClick.Invoke();
            Field<Button>(opening,"close").onClick.Invoke();yield return Wait();
            Assert.IsFalse(panel.activeSelf);yield return SendKeys(Key.E);yield return SendKeys();
            Assert.IsTrue(panel.activeSelf);Assert.IsFalse(screws[2].interactable,"Partial screw state persists");
            screws[0].onClick.Invoke();Assert.IsFalse(Field<GameObject>(opening,"mechanism").activeSelf);
            screws[1].onClick.Invoke();Assert.IsTrue(Field<GameObject>(opening,"mechanism").activeSelf);
            parts[2].onClick.Invoke();Assert.IsFalse(run.IsRepairShopExitUnlocked,"Empty mount before winding cannot solve");
            winding.onClick.Invoke();parts[0].onClick.Invoke();parts[1].onClick.Invoke();
            Assert.IsFalse(run.IsRepairShopExitUnlocked,"Wrong components cannot solve");
            parts[2].onClick.Invoke();Assert.IsTrue(Flag(dialogue,"IsOpen"));Assert.IsFalse(panel.activeSelf);
            Assert.IsFalse(run.IsRepairShopExitUnlocked,"S02 recognition dialogue still pending");
            yield return FinishConversation(dialogue,next);yield return Wait();
            Assert.AreEqual(ChapterRunState.Milestone.AwaitingIvoIntroduction,run.CurrentMilestone);
            Assert.IsTrue(run.IsRepairShopExitUnlocked);
            Assert.IsNull(run.GetDraft(ChapterRunState.Puzzle.BirdInspection));
            Assert.AreEqual(ChapterRunState.ComponentStatus.Unavailable,run.GetComponentStatus(ChapterRunState.RepairComponent.GearAssembly));
            yield return SendKeys(Key.E);yield return SendKeys();Assert.IsTrue(panel.activeSelf,"Solved bird can reopen");
            Assert.IsFalse(winding.interactable);Assert.IsTrue(parts.All(b=>!b.interactable));
            Field<Button>(opening,"close").onClick.Invoke();yield return Wait();
            yield return Move(body,-6);yield return SendKeys(Key.E);
            Assert.AreEqual("Street",world.GetType().GetProperty("Current").GetValue(world).ToString());
            Assert.AreEqual(7.5f,body.position.x,.1f);
            Assert.AreEqual(ChapterRunState.Milestone.AwaitingIvoIntroduction,run.CurrentMilestone);
            yield return SendKeys();
        }
        private void RestoreInput()
        {
            if(keyboard!=null&&keyboard.added)InputSystem.RemoveDevice(keyboard);
            if(mouse!=null&&mouse.added)InputSystem.RemoveDevice(mouse);
            if(settingsCaptured){InputSystem.settings.backgroundBehavior=background;InputSystem.settings.editorInputBehaviorInPlayMode=editorInput;settingsCaptured=false;}
        }
        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            RestoreInput();if(Application.isPlaying)yield return new ExitPlayMode();
        }
    }
}