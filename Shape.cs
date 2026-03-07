using System;
using System.Collections.Generic;
using System.Text;

namespace practic5
{
    public abstract class Shape
    {
        public abstract void Draw();
        public abstract string Color { get; set; }
        public Shape(string color) 
        {
            Color = color;
        }
    }
}
