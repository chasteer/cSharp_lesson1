namespace practic3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             * Лабораторная 4
             */
            {
                lab4(args);
            }
        }

        public static void lab4(string[] args) {
            if (args.Length != 0)
            {
                double[] doubles = new double[0];
                int index = 0;
                double sum = 0;
                foreach (string arg in args)
                {
                    if (double.TryParse(arg, out var d))
                    {
                        sum += d;
                        Array.Resize(ref doubles, ++index);
                        doubles[--index] = d;
                        index++;
                    }
                    else
                    {
                        Console.WriteLine($"Параметр {arg} не является числом");
                    }
                }

                if (doubles.Length > 0 && sum > 0)
                {
                    Array.Sort(doubles);
                    Console.WriteLine("Массив чисел: " + string.Join(" ", doubles));
                    Console.WriteLine($"Сумма чисел = {sum}");
                }

            }
            else
            {
                Console.WriteLine("Не переданы параметры");
            }
        }
    }
}
