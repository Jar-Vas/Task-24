using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Task_24
{
    internal class Settings
    {
        public static int Height = 10*4;
        public static int Width = 15*4;
        public static int cellSize = 20;
        public static Color DefColor = Color.Blue;
        public static Area area = new Area(Height, Width);
        public static float dt = 1f;
        public static float repulsiveForce = 1f;
    }
}
