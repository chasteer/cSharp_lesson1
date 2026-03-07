using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace practic5
{
    internal class Circle : Shape
    {
        private int x, y, radius;

        public int Y 
        {
            get { return y; } 
            set { y = value; }
        }

        public int X
        {
            get { return x; }
            set { x = value; }
        }

        public int Radius 
        {
            get { return radius; }
            set { if (value > 0 ) radius = value; }
        }

        public override string Color { get; set; }

        public Circle(string color) : base(color)
        {
            Color = color;
        }

        public override void Draw() {
            Console.WriteLine($"Круг с координатами и радиусом: x = {X}; y = {Y}; Radius = {Radius}");
        }


        public void MoveBy(int x,int y)
        {
            X += x;
            Y += y;
        }

        public void MoveBy(int delta)
        {
            MoveBy(delta,delta); 
        }

        public void Scale(double scale) 
        {        
            if (scale > 0)
            {
                radius = (int)(radius * scale);
            }
        }
    }
}
