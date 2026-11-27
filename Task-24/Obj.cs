using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Numerics;

namespace Task_24
{
    abstract internal class Obj
    {
        public Vector2 Coord { get; set; }
        public long Id { get; set; }
        public float UnitSize;

        public static long ObjCount { get; set; } = 0;
        public static List<Obj> Objs { get; set; } = new List<Obj>();
        public abstract void Draw();
    }
    abstract internal class Unit : Obj
    {
        public float Speed;
        public float Angle { get; set; }
        // prPos using for save prevs position
        public (bool, HelpClass.Points, HelpClass.prPos) Went { get; set; } // (IsWalk, (PointsToWalk, index), (prPos, currentIndex)) 

        public abstract void Move(Vector2 to);
        public abstract void Tick();

        public static List<Unit> Units { get; set; } = new List<Unit>();
    }
    internal class Marine : Unit
    {
        public static Texture Tex { get; set; } = new Texture(new List<RectSet> { new RectSet(new Rectangle(-5, -5, 10, 10), Color.Red)
        }); //, new RectSet(new Rectangle(-5, -5, 20, 3), Color.Magenta)
        public Marine(Vector2 coord)
        {
            Coord = coord;
            Speed = 5;
            UnitSize = 20;
            Angle = 0;
            Went = (false, new HelpClass.Points(), new HelpClass.prPos());
            Id = Obj.ObjCount;
            Settings.area.Arr[((int)(coord.X / Settings.cellSize)), ((int)(coord.Y / Settings.cellSize))].Objs.Add(this);
            Obj.Objs.Add(this);
            Unit.Units.Add(this);

            Obj.ObjCount++;
        }

        public override void Draw() { Tex.Draw(Coord, Angle); }

        public override void Move(Vector2 to)
        {
            //Went.Item2.Add(to);
            Went = (true, new HelpClass.Points(Algorithm.ThetaStarAlg.ThetaStar(Coord, to), 0), new HelpClass.prPos());
        }
        public override void Tick()
        {
            for (int i = 0; i < Obj.Objs.Count; i++)
            {
                if (Obj.Objs[i].Id == Id) { continue; }
                float d = HelpFunc.Dist(Obj.Objs[i].Coord, Coord);
                if (d < UnitSize + Obj.Objs[i].UnitSize)
                {
                    /* */
                    Vector2 Vel = -Settings.repulsiveForce * MathF.Sqrt(UnitSize + Obj.Objs[i].UnitSize - d) * (Obj.Objs[i].Coord - Coord) / d;
                    Coord += Settings.dt * Vel;
                    Obj.Objs[i].Coord -= Settings.dt * Vel;
                   
                    /*Vector2 Vel = -((Obj.Objs[i].Coord - Coord) / d) * (UnitSize + Obj.Objs[i].UnitSize - d);

                    Coord += Settings.dt * Vel;
                    Obj.Objs[i].Coord -= Settings.dt * Vel;*/
                }

                Vector2 wallVelocity = Algorithm.WallRepulsion.GetWallRepulsion(this);
                Coord += wallVelocity * Settings.dt;
            }
            if (Went.Item1)
            {
                Went.Item2.TryNext(Coord);
                float d = HelpFunc.Dist(Coord, Went.Item2.Get());
                if (d < Math.Max(UnitSize/3, 1) || HelpFunc.Modulo(Went.Item3.Get()) < Speed/2)
                {

                    Went.Item2.Next();
                    if (Went.Item2.IsLast())
                    {
                        Went.Item2.Clear();
                        Went = (false, Went.Item2, new HelpClass.prPos());
                    }
                    else
                    {
                        Went = (true, Went.Item2, new HelpClass.prPos());
                    }
                    return;
                }
                Vector2 Vel = Speed * (Went.Item2.Get() - Coord) / d;
                Coord += Settings.dt * Vel;
                Went.Item3.Add(Coord);
            }
        }
    }
}
