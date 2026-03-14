using GraphObject;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Reflection;
namespace lab10
{
    internal class Program
    {

       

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
            //Лабораторная 10
            //1. Использовать классы Point, Circle, Shape, Scene из пердыдущих проектов
            //2. Сделать метод сохранения сцены в формате JSON используя библиотеку Newtonsoft.JSON
            //3*. Сделать метод загрузки сцены из формата JSON
            Console.WriteLine("Сохранение сцены в файл...");
            SaveToFile(scene, "full_scene.json");
            
            Console.WriteLine("Чтение сцены из файла...");

            Scene loadedScene = LoadFromFile("full_scene.json");
            Console.WriteLine("Вывод загруженной сцены:");
            loadedScene.DrawScene();

            lab11();

            lab12();

            lab13();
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
                List<Shape>? shapes = JsonConvert.DeserializeObject<List<Shape>>(json, settings);
                if (shapes == null)
                    throw new Exception("Не удалось десериализовать массив фигур из файла.");
                Console.WriteLine($"Сцена загружена из файла {Path.GetFullPath(fileName)}");
                return new Scene(shapes.ToArray());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"При чтении сцены произошла ошибка: {ex.Message}");
                throw;
            }
        }

        //Лабораторная 11
        //1. Переделать класс Scene из предыдущих примеров на хранения набора
        //графических фигур в виде коллекции(List<Shape>).
        //2. Добавить методы Add(Shape shape) и Clear() классу Scene
        static void lab11() 
        {
            Console.WriteLine("\n-------------------------\n\n");
            Circle circle = new Circle("red");
            Line line = new Line("blue");
            Point point = new Point("yellow");
            Scene scene = new Scene();
            scene.Add(line);
            scene.Add(point);
            scene.Add(circle);
            Console.WriteLine("Вывод  сцены:");
            scene.DrawScene();
        }

        //Лабораторная 12
        //1. Правильно перегрузить операцию сравнения
        //для класса Circle
        //(== !=, реализовать Equals, GetHashCode)
        static void lab12()
        {
            Console.WriteLine("\n-------------------------\n\n");
            Circle a = new Circle("red") { X = 1, Y = 2, Radius = 5 };
            Circle b = new Circle("red") { X = 1, Y = 2, Radius = 5 };
            Circle c = new Circle("green") { X = 1, Y = 2, Radius = 5 };
            Console.Write("Круг а :");
            a.Draw();
            Console.Write("Круг b :");
            b.Draw();
            Console.Write("Круг c :");
            c.Draw();
            string ab = a == b ? "Да" : "Нет";
            string ac = a == c ? "Да" : "Нет";
            Console.WriteLine($"Круг a равен кругу b ? {ab}");
            Console.WriteLine($"Круг a равен кругу c ? {ac}");

        }


        //Лабораторная 13
        //1. Добавить в класс Circle событие, которое будет возникать
        //при изменении Radius: создать свой тип делегата(или использовать
        //Action<Circle sender, int, int>), добавить поле типа делегат event OnRadiusChanged,
        //сгенерировать это событие в set свойства Radius
        //2. В программе подписаться на событие OnRadiusChanged анонимным
        //делегатом или лямбда выражением, которые перерисуют Circle метод Draw
        static void lab13() 
        {
            Console.WriteLine("\n-------------------------\n\n");
            Circle a = new Circle("red") { X = 1, Y = 2, Radius = 5 };
            Circle b = new Circle("red") { X = 1, Y = 2, Radius = 5 };
            Circle c = new Circle("green") { X = 1, Y = 2, Radius = 5 };
            Console.Write("Круг а :");
            a.Draw();
            Console.Write("Круг b :");
            b.Draw();
            Console.Write("Круг c :");
            c.Draw();
            // подписка на событие изменения радиуса
            a.OnRadiusChanged += (sender, oldR, newR) =>
            {
                Console.WriteLine($"\nРадиус круга a изменился: {oldR} -> {newR}");
                Console.Write("Перерисовка круга a: ");
                sender.Draw();
            };
            Console.WriteLine("\nМеняем радиус круга a на 10...");
            a.Radius = 10;
        }
    }
}
