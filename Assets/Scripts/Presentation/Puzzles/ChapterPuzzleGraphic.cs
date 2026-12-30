using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Repaired.Presentation
{
    // Mesh-only artwork. Never handles clicks or owns puzzle state.
    public sealed class ChapterPuzzleGraphic : MaskableGraphic
    {
        public enum Shape { Gear, Screw, Spring, Socket, Wing, Key, Waves, Wrench, Sunflower, Star, Book, Bird, Module, Latch, Clock, Box }
        [SerializeField] private Shape shape;
        [SerializeField] private int teeth=12;
        private static readonly Color Ink=new(.16f,.19f,.22f), Linen=new(1,.94f,.81f), Brass=new(.87f,.65f,.28f), Teal=new(.21f,.46f,.44f);
        public Shape Kind {get=>shape;set{shape=value;SetVerticesDirty();}}
        public int Teeth {get=>teeth;set{teeth=value;SetVerticesDirty();}}
        protected override void Awake(){base.Awake();raycastTarget=false;}
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();var rect=GetPixelAdjustedRect();var center=rect.center;
            float unit=Mathf.Min(rect.width,rect.height)/2;
            bool perAxis=shape is Shape.Box or Shape.Module or Shape.Wing or Shape.Spring;
            Vector2 P(float x,float y)=>center+Vector2.Scale(new Vector2(x,y),perAxis?rect.size/2:Vector2.one*unit);
            void Fan(IReadOnlyList<Vector2> p,Color tint) {
                int start=vh.currentVertCount;Vector2 middle=Vector2.zero;foreach(var point in p)middle+=point;middle/=p.Count;
                vh.AddVert(middle,tint,Vector2.zero);foreach(var point in p)vh.AddVert(point,tint,Vector2.zero);
                for(int i=0;i<p.Count;i++)vh.AddTriangle(start,start+i+1,start+(i+1)%p.Count+1);
            }
            void Disc(float x,float y,float radius,Color tint) {
                var points=new Vector2[48];for(int i=0;i<points.Length;i++){float a=i*Mathf.PI*2/points.Length;points[i]=P(x+Mathf.Cos(a)*radius,y+Mathf.Sin(a)*radius);}Fan(points,tint);
            }
            void Line(float x,float y,float u,float v,float width,Color tint) {
                var a=P(x,y);var b=P(u,v);var d=(b-a).normalized;var n=new Vector2(-d.y,d.x)*width*unit/2;
                Fan(new[]{a+n,b+n,b-n,a-n},tint);
            }
            void Rect(float x,float y,float w,float h,Color tint)=>Fan(new[]{P(x,y),P(x+w,y),P(x+w,y+h),P(x,y+h)},tint);
            void Circle(float x,float y,float radius,float width,Color tint) {
                for(int i=0;i<48;i++){float a=i*Mathf.PI*2/48,b=(i+1)*Mathf.PI*2/48;Line(x+Mathf.Cos(a)*radius,y+Mathf.Sin(a)*radius,x+Mathf.Cos(b)*radius,y+Mathf.Sin(b)*radius,width,tint);}
            }
            if(shape==Shape.Gear) {
                int count=teeth==24?24:12;float pitch=ChapterPuzzleGeometry.PitchRadius(count);
                var outline=ChapterPuzzleGeometry.GearOutline(count,pitch);
                for(int i=0;i<outline.Length;i++)outline[i]=center+outline[i]*(unit/(pitch+3));
                Fan(outline,Ink);
                Disc(0,0,.71f,color);Circle(0,0,.65f,.045f,Brass);
                for(int i=0;i<3;i++){float a=i*Mathf.PI*2/3;Line(0,0,Mathf.Cos(a)*.62f,Mathf.Sin(a)*.62f,.08f,Ink);}
                Disc(0,0,.19f,Brass);Disc(0,0,.08f,Ink);
            } else if(shape==Shape.Screw) {Disc(0,0,.85f,Ink);Disc(0,0,.7f,Brass);Line(-.5f,-.35f,.5f,.35f,.14f,Ink);}
            else if(shape==Shape.Spring) {
                for(int i=0;i<9;i++){float x=-.8f+i*.18f;Line(x,-.5f,x+.12f,.5f,.08f,Brass);Line(x+.12f,.5f,x+.18f,-.5f,.08f,Ink);}
                Line(-.95f,-.5f,-.8f,-.5f,.1f,Ink);Line(.82f,-.5f,.95f,-.5f,.1f,Ink);
            } else if(shape==Shape.Socket) {Disc(0,0,.85f,Ink);Circle(0,0,.7f,.1f,Brass);Disc(0,0,.13f,Linen);}
            else if(shape==Shape.Wing) {Fan(new[]{P(-.85f,.5f),P(.8f,.1f),P(.3f,-.65f),P(-.6f,-.35f)},Teal);Line(-.6f,.3f,.15f,-.4f,.06f,Ink);}
            else if(shape==Shape.Key) {Circle(-.3f,0,.45f,.17f,Brass);Line(.1f,0,.85f,0,.17f,Brass);Line(.65f,0,.65f,-.25f,.16f,Brass);}
            else if(shape==Shape.Waves) {for(int row=0;row<3;row++)for(int i=0;i<25;i++){float x=-.85f+i*.068f,y=-.5f+row*.5f;Line(x,y+Mathf.Sin(x*8)*.12f,x+.068f,y+Mathf.Sin((x+.068f)*8)*.12f,.07f,Ink);}}
            else if(shape==Shape.Wrench) {Line(-.55f,-.7f,.3f,.32f,.28f,Ink);Line(.3f,.32f,.65f,.37f,.16f,Ink);Line(.65f,.37f,.8f,.7f,.16f,Ink);Line(.3f,.32f,.15f,.65f,.16f,Ink);Line(.15f,.65f,.4f,.85f,.16f,Ink);}
            else if(shape==Shape.Sunflower) {Line(0,-.9f,0,.1f,.09f,Ink);Line(0,-.6f,-.3f,-.38f,.08f,Ink);for(int i=0;i<8;i++){float a=i*Mathf.PI/4;Disc(Mathf.Cos(a)*.42f,.3f+Mathf.Sin(a)*.42f,.2f,Ink);}Disc(0,.3f,.25f,Brass);}
            else if(shape==Shape.Star) {var points=new Vector2[10];for(int i=0;i<10;i++){float a=(90+i*36)*Mathf.Deg2Rad;points[i]=P(Mathf.Cos(a)*(i%2==0?.9f:.4f),Mathf.Sin(a)*(i%2==0?.9f:.4f));}Fan(points,Ink);}
            else if(shape==Shape.Book) {Rect(-.85f,-.65f,.78f,1.3f,Ink);Rect(.07f,-.65f,.78f,1.3f,Ink);Line(0,-.75f,0,.55f,.08f,Ink);for(int i=0;i<3;i++){float y=.35f-i*.3f;Line(-.65f,y,-.25f,y,.05f,Linen);Line(.25f,y,.65f,y,.05f,Linen);}}
            else if(shape==Shape.Bird) {Fan(new[]{P(-.9f,-.1f),P(-.25f,-.4f),P(.45f,-.25f),P(.65f,.3f),P(.95f,.3f),P(.6f,.6f),P(.2f,.25f),P(-.5f,.75f),P(-.35f,.05f)},Ink);}
            else if(shape==Shape.Module) {Rect(-.95f,-.65f,1.9f,1.3f,Ink);Rect(-.8f,-.5f,1.6f,1,Teal);for(int i=0;i<4;i++)Rect(-.6f+i*.35f,-.75f,.18f,.25f,Brass);}
            else if(shape==Shape.Latch) {Rect(-.35f,-.85f,.7f,1.7f,Ink);Rect(-.23f,-.7f,.46f,1.4f,Brass);Disc(0,-.35f,.12f,Ink);}
            else if(shape==Shape.Clock) {Circle(0,0,.9f,.09f,Ink);for(int i=0;i<12;i++){float a=i*Mathf.PI/6;Line(Mathf.Sin(a)*.73f,Mathf.Cos(a)*.73f,Mathf.Sin(a)*.83f,Mathf.Cos(a)*.83f,.05f,Ink);}Line(0,0,0,.55f,.07f,Ink);Line(0,0,.4f,0,.07f,Ink);}
            else if(shape==Shape.Box) {Rect(-.98f,-.8f,1.96f,1.6f,Ink);Rect(-.92f,-.73f,1.84f,1.46f,color);Line(-.9f,.4f,.9f,.4f,.05f,Brass);Line(-.85f,-.45f,.85f,-.45f,.015f,Brass);}
        }
    }
}

