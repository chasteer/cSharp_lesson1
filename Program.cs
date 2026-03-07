using System.Numerics;

namespace lab8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int index = 0;
            try
            {
                Console.WriteLine("Тип Int32");
                for (int i = 1; i <= 100; i++)
                {                   
                    int fact = GetFactorialRecursive(i);
                    Console.WriteLine($"Факториал для числа: {i} = {fact}");
                    index = i;                    
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine($"Максимальное число для int32 было :  {index}");
            }


            index = 0;
            try
            {
                Console.WriteLine("Тип BigInteger");
                for (int i = 1; i <= 100; i++)
                {
                    var fact = GetFactorialRecursiveBI(i);
                    Console.WriteLine($"Факториал для числа: {i} = {fact}");
                    index = i;
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine($"Максимальное число для BigInteger было:  {index}");
            }
            
        }

        public static int GetFactorialRecursive(int n)
        {
            if (n < 0) throw new ArgumentException("Число должно быть неотрицательным");
            if (n == 0 || n == 1) return 1;
            checked
            {
                return n * GetFactorialRecursive(n - 1);
            }
        }

        public static BigInteger GetFactorialRecursiveBI(int n)
        {
            if (n < 0) throw new ArgumentException("Число должно быть неотрицательным");
            if (n == 0 || n == 1) return 1;
            
            return n * GetFactorialRecursiveBI(n - 1);
        }
    }
}
