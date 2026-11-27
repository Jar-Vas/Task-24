using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Dynamic;
using System.Numerics;
using System.Text;

namespace Task_24.HelpClass
{
    // help data-structure for Unit.Went //
    internal class prPos
    {
        public static int CountPos { get; set; } = 128;
        
        public List<Vector2> Poss { get; set; }
        public int Index { get; set; }
        
        public prPos(List<Vector2> poss,  int index) { Poss = poss; Index = index; }
        public prPos(prPos other) { Poss = other.Poss; Index = other.Index; }
        public prPos() { Poss = new List<Vector2>(CountPos); for (int i = 0; i < CountPos; i++) { Poss.Add(new Vector2(-1e9f, -1e9f)); } Index = 0; }

        // Add new data //
        public void Add(Vector2 d)
        {
            Poss[Index] = d;
            Index = (Index + 1) % CountPos;
        }

        public Vector2 Get()
        {
            Vector2 ret = new Vector2(0, 0);
            int c = CountPos;
            for (int i = 1; i < Poss.Count; i++)
            {
                if (Poss[i].X > 0)
                {
                    ret += Poss[i] - Poss[i - 1];
                }
                else
                {
                    c--;
                }
            }
            if (c < 31) { return new Vector2(1e9f, 1e9f); }
            return ret;
        }
    }
}
