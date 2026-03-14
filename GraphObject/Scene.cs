using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace GraphObject
{
    public class Scene : IEnumerable
    {
        private readonly List<Shape> shapes = new();

        public Scene(Shape[] shapes)
        {
            if (shapes != null)
            {
                this.shapes = new List<Shape>(shapes);
            }
        }

        public Scene()
        {
        }

        public static void DrawScene(Shape[] shapes)
        {
            if (shapes == null) return;

            foreach (Shape shape in shapes)
            {
                shape.Draw();
            }
        }

        public void DrawScene()
        {
            foreach (Shape shape in shapes)
            {
                shape.Draw();
            }
        }

        public void Add(Shape shape)
        {
            if (shape == null) return;
            shapes.Add(shape);
        }

        public void Clear()
        {
            shapes.Clear();
        }

        public IEnumerator GetEnumerator()
        {
            foreach (var shape in shapes)
            {
                yield return shape;
            }
        }

        public void Scale(double factor)
        {
        }

        public void SaveToFile(string fileName)
        {
            var settings = new JsonSerializerSettings
            {
                TypeNameHandling = TypeNameHandling.All
            };

            string shapeString = JsonConvert.SerializeObject(shapes, settings);
            File.WriteAllText(fileName, shapeString);
        }
    }
}
