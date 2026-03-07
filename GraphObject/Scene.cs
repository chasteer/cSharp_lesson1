using GraphObject;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraphObject
{
    public class Scene :IEnumerable
    {
        private Shape[] shapes = [];

        public Scene(Shape[] shape) 
        {
            shapes = shape;
        }
        public static void DrawScene(Shape[] shapes)
        {
            foreach (Shape shape in shapes)
            {
                shape.Draw();
            }
        }

        public IEnumerator GetEnumerator()
        {
            foreach (var shape in shapes)
            {
                yield return shape;
            }
        }

        public void Scale(double factor) { }

    }
}
