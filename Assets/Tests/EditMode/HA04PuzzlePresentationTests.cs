using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Repaired.Tests
{
    public sealed class HA04PuzzlePresentationTests
    {
        private static Type Runtime(string name)=>Type.GetType("Repaired.Presentation."+name+", Assembly-CSharp",true);
        private static object Geometry(string method,params object[] args)=>Runtime("ChapterPuzzleGeometry").GetMethod(method).Invoke(null,args);
        [TestCase(12)] [TestCase(24)]
        public void GearOutlineHasExactRepeatedToothCountAndPitch(int teeth)
        {
            float pitch=(float)Geometry("PitchRadius",teeth);
            var points=(Vector2[])Geometry("GearOutline",teeth,pitch);
            Assert.AreEqual(teeth*4,points.Length);
            Assert.AreEqual(teeth*2,points.Count(p=>Mathf.Abs(p.magnitude-(pitch+3))<.001f));
            Assert.AreEqual(teeth*2,points.Count(p=>Mathf.Abs(p.magnitude-(pitch-3))<.001f));
            for(int i=0;i<points.Length;i++)Assert.Greater(Vector2.Distance(points[i],points[(i+1)%points.Length]),0);
            Assert.AreEqual(teeth*2.5f,pitch);
        }
        [TestCase(1,12,false,30)] [TestCase(2,24,false,60)]
        [TestCase(3,12,true,-30)] [TestCase(4,24,true,-60)]
        public void ApprovedAxlesPreserveMeshDistancesAndObservedOutput(int route,int driver,bool idler,int rpm)
        {
            var shaft=(Vector2)Geometry("CompoundAxle",route);
            Assert.AreEqual(90,shaft.magnitude,.001f,"12T input meshes with24T rear layer");
            float driverRadius=(float)Geometry("PitchRadius",driver);
            var end=new Vector2(160,0);
            if(idler) {
                var middle=(Vector2)Geometry("IdlerAxle",route);
                Assert.AreEqual(driverRadius+30,Vector2.Distance(shaft,middle),.001f);
                Assert.AreEqual(90,Vector2.Distance(middle,end),.001f);
            } else Assert.AreEqual(driverRadius+60,Vector2.Distance(shaft,end),.001f);
            var draft=new[]{route,driver,idler?1:0};var before=(int[])draft.Clone();
            var model=Type.GetType("Repaired.Puzzles.GearModel, Assembly-CSharp",true);
            var result=model.GetMethod("EvaluateGear",new[]{typeof(int[])}).Invoke(null,new object[]{draft});
            Assert.AreEqual(rpm,result.GetType().GetProperty("SignedRpm").GetValue(result));CollectionAssert.AreEqual(before,draft);
        }
        [Test]
        public void CircuitLayoutHasSevenUniqueApprovedRotatableCells()
        {
            var expected=new[]{new Vector2Int(0,0),new Vector2Int(1,0),new Vector2Int(1,1),new Vector2Int(2,1),new Vector2Int(1,2),new Vector2Int(3,2),new Vector2Int(1,3)};
            var actual=Enumerable.Range(0,7).Select(i=>(Vector2Int)Geometry("CircuitCell",i)).ToArray();
            CollectionAssert.AreEqual(expected,actual);Assert.AreEqual(7,actual.Distinct().Count());
        }
        [Test]
        public void EveryProceduralShapeBuildsFiniteNoninteractiveGeometry()
        {
            var type=Runtime("ChapterPuzzleGraphic");var shape=type.GetNestedType("Shape");
            var go=new GameObject("Disposable procedural graphic",typeof(RectTransform),typeof(CanvasRenderer));
            var mesh=new Mesh();
            try {
                var rect=go.GetComponent<RectTransform>();rect.sizeDelta=new Vector2(256,256);
                var graphic=go.AddComponent(type);var property=type.GetProperty("Kind");
                foreach(var kind in Enum.GetValues(shape)) {
                    property.SetValue(graphic,kind);
                    using(var vertices=new VertexHelper()) {
                        type.GetMethod("OnPopulateMesh",BindingFlags.NonPublic|BindingFlags.Instance,null,new[]{typeof(VertexHelper)},null).Invoke(graphic,new object[]{vertices});
                        Assert.Greater(vertices.currentVertCount,0,kind.ToString());vertices.FillMesh(mesh);
                        foreach(var v in mesh.vertices)Assert.IsTrue(float.IsFinite(v.x) && float.IsFinite(v.y),kind.ToString());
                    }
                }
                Assert.IsFalse(((Graphic)graphic).raycastTarget);
            } finally {UnityEngine.Object.DestroyImmediate(mesh);UnityEngine.Object.DestroyImmediate(go);}
        }
        [TestCase("Box",1024,768,.98f,.8f)]
        [TestCase("Module",384,256,.95f,.7f)]
        [TestCase("Wing",400,160,.825f,.575f)]
        public void NoncircularShapesUseBothCanvasAxes(string name,float width,float height,float coverageX,float coverageY)
        {
            var type=Runtime("ChapterPuzzleGraphic");
            var go=new GameObject("Disposable aspect fixture",typeof(RectTransform),typeof(CanvasRenderer));var mesh=new Mesh();
            try {
                go.GetComponent<RectTransform>().sizeDelta=new Vector2(width,height);var graphic=go.AddComponent(type);
                type.GetProperty("Kind").SetValue(graphic,Enum.Parse(type.GetNestedType("Shape"),name));
                using(var vertices=new VertexHelper()) {
                    type.GetMethod("OnPopulateMesh",BindingFlags.NonPublic|BindingFlags.Instance,null,new[]{typeof(VertexHelper)},null).Invoke(graphic,new object[]{vertices});vertices.FillMesh(mesh);
                    float actualWidth=mesh.vertices.Max(v=>v.x)-mesh.vertices.Min(v=>v.x);
                    float actualHeight=mesh.vertices.Max(v=>v.y)-mesh.vertices.Min(v=>v.y);
                    Assert.AreEqual(width*coverageX,actualWidth,.02f,name+" width");Assert.AreEqual(height*coverageY,actualHeight,.02f,name+" height");
                }
            } finally {UnityEngine.Object.DestroyImmediate(mesh);UnityEngine.Object.DestroyImmediate(go);}
        }
        [Test]
        public void ReapplyingDrawingReusesChildAndUndoRestoresPriorStyle()
        {
            var scene=EditorSceneManager.NewPreviewScene();var root=new GameObject("Disposable Undo fixture",typeof(RectTransform));
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(root,scene);Undo.IncrementCurrentGroup();int start=Undo.GetCurrentGroup();
            try {
                var type=Type.GetType("HA04PuzzleGraphicsSetup, Assembly-CSharp-Editor",true);
                var draw=type.GetMethod("Draw",BindingFlags.NonPublic|BindingFlags.Static);var graphicType=Runtime("ChapterPuzzleGraphic");var shapeType=graphicType.GetNestedType("Shape");
                var first=(Component)draw.Invoke(null,new object[]{root.transform,"Owned drawing",Enum.Parse(shapeType,"Box"),Vector2.zero,new Vector2(90,60),Color.red,12});
                Undo.FlushUndoRecordObjects();Undo.IncrementCurrentGroup();
                var second=(Component)draw.Invoke(null,new object[]{root.transform,"Owned drawing",Enum.Parse(shapeType,"Module"),Vector2.one,new Vector2(180,100),Color.blue,12});
                Undo.FlushUndoRecordObjects();Assert.AreSame(first,second);Assert.AreEqual(1,root.transform.childCount);
                Undo.PerformUndo();
                Assert.AreEqual(new Vector2(90,60),first.GetComponent<RectTransform>().sizeDelta);
                Assert.AreEqual(Color.red,((Graphic)first).color);Assert.AreEqual("Box",graphicType.GetProperty("Kind").GetValue(first).ToString());
            } finally {Undo.RevertAllDownToGroup(start);UnityEngine.Object.DestroyImmediate(root);EditorSceneManager.ClosePreviewScene(scene);}
        }
        [Test]
        public void GearPresentationCopiesDraftAndCannotMutateCaller()
        {
            var root=new GameObject("Disposable gear presentation");
            try {
                RectTransform Part(string name) {
                    var go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer));go.transform.SetParent(root.transform,false);
                    go.AddComponent(Runtime("ChapterPuzzleGraphic"));return go.GetComponent<RectTransform>();
                }
                var parts=Enumerable.Range(0,10).Select(i=>Part(i.ToString())).ToArray();
                var view=root.AddComponent(Runtime("ChapterGearPresentation"));
                view.GetType().GetMethod("Configure").Invoke(view,new object[]{parts[0],parts[1],parts[2],parts[3],parts[4],parts.Skip(5).Take(4).ToArray(),parts[9]});
                var draft=new[]{3,12,1};var before=(int[])draft.Clone();
                view.GetType().GetMethod("TestGear").Invoke(view,new object[]{draft});CollectionAssert.AreEqual(before,draft);
                Assert.AreEqual(-30,view.GetType().GetField("outputRpm",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(view));
                draft[0]=0;
                var stored=(int[])view.GetType().GetField("state",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(view);
                Assert.AreEqual(3,stored[0]);Assert.IsTrue(parts[4].gameObject.activeSelf);
            } finally {UnityEngine.Object.DestroyImmediate(root);}
        }
    }
}


