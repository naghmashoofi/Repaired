using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public sealed class HA04AudioCreditsTests
{
    private static Type Runtime(string name) => Type.GetType(name + ", Assembly-CSharp", true);
    [Test]
    public void CueRecipesAreDeterministicFiniteBoundedAndComplete()
    {
        var type=Runtime("ChapterAudioSynthesis"); var ids=(string[])type.GetField("CueIds").GetValue(null);
        Assert.AreEqual(31,ids.Length);Assert.AreEqual(ids.Length,ids.Distinct().Count());
        foreach(var id in ids) {
            var first=(float[])type.GetMethod("Build").Invoke(null,new object[]{id,44100});
            var second=(float[])type.GetMethod("Build").Invoke(null,new object[]{id,44100});
            CollectionAssert.AreEqual(first,second,id);Assert.Greater(first.Length,1000);
            Assert.AreEqual(0,first[0]);Assert.AreEqual(0,first[first.Length-1]);
            Assert.IsTrue(first.All(v=>!float.IsNaN(v) && !float.IsInfinity(v) && Math.Abs(v)<=1),id);
        }
    }
    [Test]
    public void UnknownCueAndInvalidSampleRateReject()
    {
        var method=Runtime("ChapterAudioSynthesis").GetMethod("Build");
        Assert.Throws<TargetInvocationException>(()=>method.Invoke(null,new object[]{"not-a-cue",44100}));
        Assert.Throws<TargetInvocationException>(()=>method.Invoke(null,new object[]{"Button",0}));
    }
    [Test]
    public void CreditsRequireActualTextAndHideWithoutChangingOwner()
    {
        var host=new GameObject("Credits test");TextAsset text=null;
        try {
            var component=host.AddComponent(Runtime("ChapterCreditsOverlay"));
            Assert.IsFalse((bool)component.GetType().GetMethod("Show").Invoke(component,null));
            text=new TextAsset("Test notice\nExact punctuation: A & B.");component.GetType().GetMethod("SetCredits").Invoke(component,new object[]{text});
            Assert.IsFalse((bool)component.GetType().GetMethod("Show").Invoke(component,null),"Uncleared font is not substituted");
            var font=UnityEditor.AssetDatabase.LoadAssetAtPath<Font>("Assets/Scripts/Presentation/Credits/Fonts/Inter-Regular.ttf");Assert.IsNotNull(font);
            component.GetType().GetMethod("SetFont").Invoke(component,new object[]{font});
            Assert.IsTrue((bool)component.GetType().GetMethod("Show").Invoke(component,null));
            Assert.IsTrue((bool)component.GetType().GetProperty("IsOpen").GetValue(component));
            foreach(var label in host.GetComponentsInChildren<UnityEngine.UI.Text>(true)) Assert.AreSame(font,label.font);
            component.GetType().GetMethod("Hide").Invoke(component,null);Assert.IsFalse((bool)component.GetType().GetProperty("IsOpen").GetValue(component));
        } finally {UnityEngine.Object.DestroyImmediate(host);if(text)UnityEngine.Object.DestroyImmediate(text);}
    }
    [Test]
    public void CreditExportPreservesMultilineNoticesAndRejectsUnclearedRows()
    {
        string folder=System.IO.Path.Combine(System.IO.Path.GetTempPath(),"RepairedCredits-"+Guid.NewGuid().ToString("N"));
        System.IO.Directory.CreateDirectory(folder);
        try {
            string asset=System.IO.Path.Combine(folder,"asset.txt"),notice=System.IO.Path.Combine(folder,"notice.txt"),manifest=System.IO.Path.Combine(folder,"manifest.tsv"),output=System.IO.Path.Combine(folder,"credits.txt");
            System.IO.File.WriteAllText(asset,"fixture");string exact="First notice: A & B.\nSecond line, punctuation preserved.";System.IO.File.WriteAllText(notice,exact);
            System.IO.File.WriteAllText(manifest,asset+"\tyes\t@"+notice+"\n"+asset+"\tyes\t@"+notice);
            var export=Type.GetType("HA04AudioSetup, Assembly-CSharp-Editor",true).GetMethod("ExportCredits");
            export.Invoke(null,new object[]{manifest,output});Assert.AreEqual(exact,System.IO.File.ReadAllText(output));
            System.IO.File.WriteAllText(manifest,asset+"\tno\tUncleared notice");
            Assert.Throws<TargetInvocationException>(()=>export.Invoke(null,new object[]{manifest,output}));
            Assert.AreEqual(exact,System.IO.File.ReadAllText(output));
        } finally {System.IO.Directory.Delete(folder,true);}
    }    public static void VerifyInPlayMode()
    {
        if (!Application.isPlaying) throw new InvalidOperationException("Play Mode required");
        var host = new GameObject("Disposable HA04 audio probe");
        var component=(MonoBehaviour)host.AddComponent(Runtime("ChapterAudioPresentation"));
        var runnerHost = new GameObject("Disposable HA04 probe runner");
        if (!UnityEngine.Object.FindAnyObjectByType<AudioListener>()) runnerHost.AddComponent<AudioListener>();
        var runner=(MonoBehaviour)runnerHost.AddComponent(Runtime("ChapterAudioPresentation"));
        runner.StartCoroutine(Probe(host,component,runnerHost));
    }
    private static System.Collections.IEnumerator Probe(GameObject host,MonoBehaviour component,GameObject runnerHost)
    {
        var type=component.GetType();var clip=AudioClip.Create("Disposable tone fixture",4410,1,44100,false);
        bool completed=false,message=false;Exception failure=null;
        try {
            foreach(var field in new[]{"gameplay","maraVerse","linaSong","linaMessage"}) type.GetField(field,BindingFlags.NonPublic|BindingFlags.Instance).SetValue(component,clip);
            Assert.IsTrue((bool)type.GetMethod("StartGameplay").Invoke(component,null));
            Assert.IsTrue((bool)type.GetMethod("PlayCue").Invoke(component,new object[]{"Button"}));
            Assert.IsFalse((bool)type.GetMethod("PlayCue").Invoke(component,new object[]{"unknown"}));
            Assert.IsTrue((bool)type.GetMethod("PlayFinalRecording",new[]{typeof(Action),typeof(Action)}).Invoke(component,new object[]{(Action)(()=>message=true),(Action)(()=>completed=true)}));
        } catch(Exception e) {failure=e;}
        if(failure==null) {
            yield return new WaitForSecondsRealtime(1.5f);
            try {
                Assert.IsTrue(message);Assert.IsTrue(completed);
                var music=(AudioSource)type.GetField("music",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(component);Assert.IsFalse(music.isPlaying,"Gameplay stays paused after final recording");
                completed=false;type.GetMethod("PlayMaraVerse").Invoke(component,new object[]{(Action)(()=>completed=true)});
                type.GetMethod("StopAllForReplay").Invoke(component,null);
            } catch(Exception e) {failure=e;}
            yield return new WaitForSecondsRealtime(.2f);
            try {Assert.IsFalse(completed,"Stopped sequence cannot call a stale completion");Assert.IsFalse((bool)type.GetProperty("IsRecording").GetValue(component));}catch(Exception e){failure=e;}
        }
        UnityEngine.Object.Destroy(host);UnityEngine.Object.Destroy(clip);
        if(failure!=null)Debug.LogException(failure);else Debug.Log("HA04_AUDIO_LIFECYCLE_PASS: playback sequence/message cue, final music priority, cue validity and Replay cancellation.");
        UnityEngine.Object.Destroy(runnerHost);
    }}