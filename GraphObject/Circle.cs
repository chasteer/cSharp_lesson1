using lab9.GraphObject;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace GraphObject
{
    internal delegate void RadiusChangedHandler(Circle sender, int oldRadius, int newRadius);

    internal class Circle : Shape, IScaleable, IEquatable<Circle>
    {
        private int x, y, radius;

        public event RadiusChangedHandler? OnRadiusChanged;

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
            set 
            { 
                if (value > 0 && value != radius)
                {
                    int oldRadius = radius;
                    radius = value;
                    OnRadiusChanged?.Invoke(this, oldRadius, radius);
                }
            }
        }

        public override string Color { get; set; }

        public Circle(string color) : base(color)
        {
            Color = color;
            X = 0;
            Y = 0;
            Radius = 1;
        }

        public override void Draw() {
            Console.WriteLine($"Круг с координатами и радиусом: x = {X}; y = {Y}; Radius = {Radius}; Цвет = {Color}");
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

        public bool Equals(Circle? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            return X == other.X &&
                   Y == other.Y &&
                   Radius == other.Radius &&
                   Color == other.Color;
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as Circle);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y, Radius, Color);
        }

        public static bool operator ==(Circle? left, Circle? right)
        {
            if (ReferenceEquals(left, right)) return true;
            if (left is null || right is null) return false;
            return left.Equals(right);
        }

        public static bool operator !=(Circle? left, Circle? right)
        {
            return !(left == right);
        }
    }
}
