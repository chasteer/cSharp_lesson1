using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace GraphObject
{
    internal class Point : Shape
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

        public override string Color { get; set; }

        public Point(string color) : base (color)
        { 
            Color = color;
            X = 0;
            Y = 0;
        }

        public override void Draw()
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
