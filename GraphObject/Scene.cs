using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections;
using System.Text.Json;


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

        public void DrawScene()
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
