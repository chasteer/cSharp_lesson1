using System.Numerics;
using static System.Net.Mime.MediaTypeNames;

namespace lab3
{
    internal class Program
    {
        static string crowWord = "ворон";
        static void Main(string[] args)
        {
            // Lab 3.1
            {
                Console.WriteLine("Введите число ворон");
                string countCrow = Console.ReadLine();
                string result = GetPadej(countCrow);
                Console.WriteLine(result);
                
            }
            
            // Lab 3.2       
            {
                Console.WriteLine("Числа Фиббоначи до 1000:");
                Console.WriteLine(new string('-', 40));
                int a = 0;
                int b = 1;
                int next;

                do
                {
                    if( a != 0)
                        Console.Write(a + " ");

                    next = a + b;
                    a = b; 
                    b = next;

                } while (a <= 1000);

                Console.WriteLine();
            }
            // lab 3.3
            {

                //x² + 2x + 5 = 0
                //x² - 6x + 9 = 0
                //x² - 5x + 6 = 0
                double a, b, c;
                Console.WriteLine("Введите параметры квадратного уравнения");
                Console.Write("a = ");
                double.TryParse(Console.ReadLine(), out a);
                Console.Write("b = ");
                double.TryParse(Console.ReadLine(), out b);
                Console.Write("c = ");
                double.TryParse(Console.ReadLine(), out c);
                Console.WriteLine($"Уравнение: {a}*x^2 + {b}*x + {c} = 0");
                var result = QuadraticEquation(a, b, c);
                if (result.HasRoots)
                {
                    if (result.IsSingleRoot)
                    {
                        Console.WriteLine($"Результат: x = {result.X1}, Имеет корни - {(result.HasRoots ? "Да" : "Нет")}, Количество корней - {(result.IsSingleRoot ? 1 : 2)}");
                    }
                    else
                    {
                        Console.WriteLine($"Результат: x1 = {result.X1}, x2 = {result.X2} Имеет корни - {(result.HasRoots ? "Да" : "Нет")}, Количество корней - {(result.IsSingleRoot ? 1 : 2)}");
                    }
                }
                else {
                    Console.WriteLine($"Результат: Корней нет");
                }
                
            }

            Console.ReadKey();
        }

        static string GetPadej(string n) 
        {
            string crow = crowWord;

            if (!int.TryParse(n, out int nubmerN)) {
                return "Введено неверное число";
            }

            int lastDigit = nubmerN % 10;
            int twoLastDigits = nubmerN % 100;

            crow = (twoLastDigits, lastDigit) switch
            {
                ( >= 11 and <= 14, _) => "ворон",
                (_, 1) => "ворона",
                (_, >= 2 and <= 4) => "вороны",
                _ => "ворон"
            };

            return $"На ветке {n} {crow}";
        }

        static (double? X1, double? X2, bool HasRoots, bool IsSingleRoot) QuadraticEquation(double a, double b, double c)
        {
            double x1, x2;
            bool HasRoots = true, IsSingleRoot = false;
            //d = b * b - 4 * a * c
            //d < 0 нет корней
            //d == 0 x = -b / (2 * a)
            //d > 0 x1 = (-b + Math.Sqrt(d)) / (2 * a) x2 = (-b - Math.Sqrt(d)) / (2 * a)
            double d = b * b - 4 * a * c;

            HasRoots = d switch
            {
                < 0 => false,
                _ => true
            };
            IsSingleRoot = d switch
            {
                double i when i == 0 => true,
                _ => false
            };

            if (IsSingleRoot) {
                x1 = -b / (2 * a);
                return (x1, null, HasRoots, IsSingleRoot);
            }

            if (HasRoots)
            {
                x1 = (-b + Math.Sqrt(d)) / (2 * a);
                x2 = (-b - Math.Sqrt(d)) / (2 * a);
                return (x1, x2, HasRoots, IsSingleRoot);
            }
            else {
                return (null, null, HasRoots, IsSingleRoot);
            } 
        }
    }
}
