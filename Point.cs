using System;
using System.Collections.Generic;
using System.Text;

namespace practic5
{
    internal class Point
    {
        private int x, y;

        public int X
        {
            get { return x; }
            set { x = value; }
        }

        public int Y
        {
            get { return y; }
            set { y = value; }
        }

        public void Draw()
        {
            Console.WriteLine($"Точка с координатами: x = {X}; y = {Y};");
        }

        public void MoveBy(int x, int y)
        {
            X += x;
            Y += y;
        }

        public void MoveBy(int delta)
        {
            MoveBy(delta, delta);
        }
    }
}
