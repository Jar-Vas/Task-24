using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Numerics;
using System.Text;

namespace Task_24.HelpClass
{
    internal class Points
    {
        public List<Vector2> Point {  get; set; }
        public int Index { get; set; }
        public Points(List<Vector2> points, int index) { Point = points; Index = index; }
        public Points(Points other) { Point = other.Point; Index = other.Index; }
        public Points() { Point = new List<Vector2>(0); Index = -1; }

        public Vector2 Get() { try { return Point[Index]; } catch (Exception e) { Console.WriteLine("List Points is empty"); return new Vector2(0, 0); } }
        public void Next() { Index++; }
        public void Clear() { Point = new List<Vector2>(0); Index = -1; }
        public bool IsLast() { return Index == Point.Count; } // Why? Because after last adding index with .Next, we get index = .Count
        public void Add(Vector2 item) { Point.Add(item); if (Index == -1) { Index = 0; } }
        public void TryNext(Vector2 pos)
        {
            if (Index == -1) { return; }

            if (!Settings.area.CanGoStraight(pos, Point[Index]))
            {
                if (Index > 0) { Index--; }
                else
                {
                    Vector2 temp = Point[Point.Count - 1];
                    Point = Algorithm.ThetaStarAlg.ThetaStar(pos, temp);
                    Index = 0;
                }
            }

            if (Index >= Point.Count - 1) { return; }


            if (Settings.area.CanGoStraight(pos, Point[Index + 1]))
            {
                Index++;
            }
        }
    }
}
