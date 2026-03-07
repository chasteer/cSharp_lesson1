namespace practic5
{
    //    Лабораторная 5
    //1. Создать несколько классов для описания графических фигур:
    //Point, Line, Circle
    //2. В этих классах сделать необходимы свойства и конструкторы
    //Point: int X, Y
    //Line : int X1, Y1, X2, Y2
    //Circle int X, Y Radius
    //3. Реализовать в каждом классе метод Draw() (вывести в консоль
    //информацию об объекте)
    //4. Реализовать метод MoveBy() для всех классов.Метод Scale(double)
    //для класса Circle.
    //5. В классе Circle с помощью инкапсуляции сделать так чтобы
    //Radius всегда был > 0
    //6. Проверить работу классов, создав в программе объекты этих классов.

    internal class Program
    {
        static void Main(string[] args)
        {
            Shape[] shapes = new Shape[3];
            Point point = new Point("red");
            Line line = new Line("blue");
            Circle circle = new Circle("yellow");

            point.X = point.Y = 10;
            point.Draw();
            point.MoveBy(10);
            Console.WriteLine("Точку переместили на 10 пикселей");
            point.Draw();

            line.X1 = line.Y1 = 10;
            line.X2 = line.Y2 = 20;
            line.Draw();
            line.MoveBy(15);
            Console.WriteLine("Линию переместили на 15 пикселей");
            line.Draw();
            Console.WriteLine("Линию переместили на 10 и 5 пикселей");
            line.MoveBy(-10, -5);
            line.Draw();

            circle.X = circle.Y = circle.Radius = 10;
            circle.Draw();
            Console.WriteLine("Круг переместили на 5 пикселей");
            circle.MoveBy(5);
            circle.Draw();
            Console.WriteLine("Круг увеличили в 15 раз");
            circle.Scale(15);
            circle.Draw();


            Console.WriteLine("\n-------------------------\nВывод DrawScene\n");
            shapes[0] = point;
            shapes[1] = line;
            shapes[2] = circle;

            DrawScene(shapes);

            Console.ReadKey();

        }

        public static void DrawScene(Shape[] shapes) {
            foreach (Shape shape in shapes)
            {
                shape.Draw();
            }
        }
    }
}
