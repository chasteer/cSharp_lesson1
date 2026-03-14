using System;
using System.Collections.Generic;
using System.Text;

namespace GraphObject
{
    internal class Line : Shape
    {
        private int x1, y1, x2, y2;

        public int X1
        {
            get { return x1; }
            set { x1 = value; }
        }

        public int Y1
        {
            get { return y1; }
            set { y1 = value; }
        }

        public int X2
        {
            get { return x2; }
            set { x2 = value; }
        }

        public int Y2
        {
            get { return y2; }
            set { y2 = value; }
        }

        public override string Color { get; set; }

        public Line(string color): base(color)
        {
            Color = color;
            X1 = 0;
            Y1 = 0;
            X2 = 1;
            Y2 = 1;
        }

        public override void Draw()
        {
            Console.WriteLine($"Линия с координатами: x1 = {X1}; y1 = {Y1}; x2 = {X2}; y2 = {Y2}");
        }

        public void MoveBy(int x, int y)
        {
            X1 += x;
            X2 += x;
            Y1 += y;
            Y2 += y;
        }

        public void MoveBy(int delta)
        {
            MoveBy(delta, delta);
        }


    }
}
