using GraphObject;
using Newtonsoft.Json;
namespace lab10
{
    internal class Program
    {

        //Лабораторная 10
        //1. Использовать классы Point, Circle, Shape, Scene из пердыдущих проектов
        //2. Сделать метод сохранения сцены в формате JSON используя библиотеку Newtonsoft.JSON
        //3*. Сделать метод загрузки сцены из формата JSON

        static void Main(string[] args)
        {
            Circle circle = new Circle("red");
            Line line = new Line("blue");
            Point point = new Point("yellow");

            circle.Scale(20);

            Shape[] shapes = [line, point, circle];

            Scene scene = new Scene(shapes);

            foreach (Shape shape in shapes)
            {
                if (shape is Line l)
                {
                    shape.Draw();
                    l.MoveBy(5);
                }
                shape.Draw();
            }

            Console.WriteLine("Сохранение сцены в файл...");
            SaveToFile(scene, "full_scene.json");
            
            Console.WriteLine("Чтение сцены из файла...");

            Scene loadedScene = LoadFromFile("full_scene.json");
            Console.WriteLine("Вывод загруженной сцены:");
            loadedScene.DrawScene();


        }

        static void SaveToFile(Scene scene, string fileName = @"..\..\..\scene.json")
        {
            try
            {
                scene.SaveToFile(fileName);
                Console.WriteLine($"Файл сохранен по пути {Path.GetFullPath(fileName)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"При записи сцены произошла ошибка: {ex.Message}");
            }           
        }

        public static Scene LoadFromFile(string fileName = @"..\..\..\scene.json")
        {
            try
            {
                string json = File.ReadAllText(fileName);
                var settings = new JsonSerializerSettings
                {
                    TypeNameHandling = TypeNameHandling.All
                };
                Shape[]? shapes = JsonConvert.DeserializeObject<Shape[]>(json, settings);
                if (shapes == null)
                    throw new Exception("Не удалось десериализовать массив фигур из файла.");
                Console.WriteLine($"Сцена загружена из файла {Path.GetFullPath(fileName)}");
                return new Scene(shapes);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"При чтении сцены произошла ошибка: {ex.Message}");
                throw;
            }
        }
    }
}
