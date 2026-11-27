using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Task_24
{
    internal class Cell
    {
        public Vector2Int Coord {  get; set; }
        public float zFactor { get; set; } // ground high: 0 - lg, 1 - ng, 2 - hg
        public List<Obj> Objs { get; set; }
        public Raylib_cs.Color Col { get; set; }
        public Cell(Vector2Int coord, int zfactor, List<Obj> objs)            { Coord = coord; zFactor = zfactor; Objs = objs; Col = Settings.DefColor; }
        public Cell(Vector2Int coord, int zfactor)                            { Coord = coord; zFactor = zfactor; Objs = new List<Obj>(); Col = Settings.DefColor; }
        public Cell(Vector2Int coord)                                         { Coord = coord; zFactor = 0; Objs = new List<Obj>(); Col = Settings.DefColor; }
        public Cell()                                                         { Coord = new Vector2Int(); zFactor = 0; Objs = new List<Obj>(); Col = Settings.DefColor; }
        public Cell(Vector2Int coord, int zfactor, List<Obj> objs, Color col) { Coord = coord; zFactor = zfactor; Objs = objs; Col = col; }
        public Cell(Vector2Int coord, int zfactor, Color col)                 { Coord = coord; zFactor = zfactor; Objs = new List<Obj>(); Col = col; }
        public Cell(Vector2Int coord, Color col)                              { Coord = coord; zFactor = 0; Objs = new List<Obj>(); Col = col; }
        public Cell(Cell other)                                               { Coord = other.Coord; zFactor = other.zFactor; Objs = other.Objs; Col = other.Col; }
    }
}
