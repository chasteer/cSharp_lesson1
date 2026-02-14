// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
int result = 0;
if (int.TryParse(Console.ReadLine(), null, out result))
{
    Console.WriteLine("this int");
}
else {
    Console.WriteLine("not int");
}

