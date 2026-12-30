using System;
using UnityEngine;

namespace Repaired.Presentation
{
    // Coordinates are the student-approved B1 layout, independent of rendered scale.
    public static class ChapterPuzzleGeometry
    {
        public static Vector2 CompoundAxle(int route) => route switch {
            1 => new Vector2(80,41.231056f), 2 => new Vector2(60.3125f,66.801215f),
            3 => new Vector2(35,82.91562f), 4 => new Vector2(4.0625f,89.908264f),
            _ => throw new ArgumentOutOfRangeException(nameof(route)) };
        public static Vector2 IdlerAxle(int route) => route switch {
            3 => new Vector2(85,49.74937f), 4 => new Vector2(82.03125f,44.954132f),
            _ => throw new ArgumentOutOfRangeException(nameof(route)) };
        public static float PitchRadius(int teeth) => teeth switch {12=>30,24=>60,_=>throw new ArgumentOutOfRangeException(nameof(teeth))};
        public static Vector2[] GearOutline(int teeth,float pitchRadius)
        {
            if(teeth<3 || pitchRadius<=0)throw new ArgumentOutOfRangeException();
            var points=new Vector2[teeth*4];
            for(int i=0;i<points.Length;i++) {
                float radius=pitchRadius+((i%4==1 || i%4==2)?3:-3);
                float angle=(i+.5f)*Mathf.PI*2/points.Length;
                points[i]=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*radius;
            }
            return points;
        }
        public static Vector2Int CircuitCell(int index) => index switch {
            0=>new Vector2Int(0,0),1=>new Vector2Int(1,0),2=>new Vector2Int(1,1),
            3=>new Vector2Int(2,1),4=>new Vector2Int(1,2),5=>new Vector2Int(3,2),6=>new Vector2Int(1,3),
            _=>throw new ArgumentOutOfRangeException(nameof(index))};
    }
}
