using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq.Expressions;
using System.Numerics;
using System.Text;

namespace Task_24
{
    internal class Area
    {
        public int Height { get; set; }
        public int Width { get; set; }
        public Cell[,] Arr {  get; set; }
        public Area (int Height, int Width) 
        { 
            Arr = new Cell[Width, Height];
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    Arr[x, y] = new Cell();
                }
            }
        }

        public List<Unit> GetAllUnitAt(Vector2 start, Vector2 end)
        {
            List<Unit> units = new List<Unit>();

            float left = Math.Min(start.X, end.X);
            float right = Math.Max(start.X, end.X);
            float top = Math.Min(start.Y, end.Y);
            float bottom = Math.Max(start.Y, end.Y);

            foreach (Obj obj in Obj.Objs)
            {
                if (obj is Unit unit &&
                    unit.Coord.X >= left && unit.Coord.X <= right &&
                    unit.Coord.Y >= top && unit.Coord.Y <= bottom)
                {
                    units.Add(unit);
                }
            }

            return units;
        }

        public bool CanGoStraight(Vector2 start, Vector2 end)
        {
            int x0 = ((int)(start.X/Settings.cellSize)), y0 = ((int)(start.Y / Settings.cellSize));
            int x1 = ((int)(end.X / Settings.cellSize)), y1 = ((int)(end.Y / Settings.cellSize));

            int dx = Math.Abs(x1 - x0);
            int dy = Math.Abs(y1 - y0);
            int sx = x0 < x1 ? 1 : -1;
            int sy = y0 < y1 ? 1 : -1;
            int err = dx - dy;

            while (true)
            {
                float zFactor = Arr[x0, y0].zFactor;
                if (x0 == x1 && y0 == y1) break;

                int e2 = 2 * err;
                if (e2 > -dy) { err -= dy; x0 += sx; }
                if (e2 < dx) { err += dx; y0 += sy; }
                if (Math.Abs(Arr[x0, y0].zFactor - zFactor) > 0.7f)
                {
                    return false;
                }
            }
            return true;
        }
    }
}
