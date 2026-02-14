namespace practicTwo;

enum GeometryFigure
{
    Triangle,
    Square,
    Rectangle,
    Circle
}

struct Figure
{
    public GeometryFigure Type;// тип фигуры
    public double Param1;// первый параметр (радиус, сторона, основание, ширина)
    public double Param2;// второй параметр (высота - для прямоугольника, треугольника)
    public double Param3;// третий параметр (для треугольника - вторая сторона, если нужна)

    // (круг, квадрат)
    public Figure(GeometryFigure type, double param1)
    {
        Type = type;
        Param1 = param1;
        Param2 = 0;
        Param3 = 0;
    }

    // прямоугольник, треугольник по основанию/высоте
    public Figure(GeometryFigure type, double param1, double param2)
    {
        Type = type;
        Param1 = param1;
        Param2 = param2;
        Param3 = 0;
    }

    // треугольник по трем сторонам
    public Figure(GeometryFigure type, double param1, double param2, double param3)
    {
        Type = type;
        Param1 = param1;
        Param2 = param2;
        Param3 = param3;
    }

    private string GetName()
    {
        switch (Type)
        {
            case GeometryFigure.Triangle: return "Треугольник";
            case GeometryFigure.Square: return "Квадрат";
            case GeometryFigure.Rectangle: return "Прямоугольник";
            case GeometryFigure.Circle: return "Круг";
            default: return "Неизвестная фигура";
        }
    }

    // Метод для форматированного вывода параметров
    public override string ToString()
    {
        string result = $"{GetName()}: ";

        switch (Type)
        {
            case GeometryFigure.Circle:
                result += $"радиус = {Param1}";
                break;

            case GeometryFigure.Square:
                result += $"сторона = {Param1}";
                break;

            case GeometryFigure.Rectangle:
                result += $"ширина = {Param1}, высота = {Param2}";
                break;

            case GeometryFigure.Triangle:
                if (Param3 > 0)
                    result += $"стороны = {Param1}, {Param2}, {Param3}";
                else if (Param2 > 0)
                    result += $"основание = {Param1}, высота = {Param2}";
                else
                    result += $"сторона = {Param1} (равносторонний)";
                break;
        }

        return result;
    }
}

public class Program {
    public static void Main(string[] args)
    {
        Console.WriteLine(" Примеры геометрических фигур \n");

        Figure triangle1 = new Figure(GeometryFigure.Triangle, 8, 5);
        Console.WriteLine(triangle1);
        Console.WriteLine();

        Figure square = new Figure(GeometryFigure.Square, 4);
        Console.WriteLine(square);
        Console.WriteLine();

        Figure rectangle = new Figure(GeometryFigure.Rectangle, 6, 3);
        Console.WriteLine(rectangle);

        Console.ReadKey();
    }
}