
using System;
class Program
{
    static void Main()
    {
        //Console.Write("Введите n: ");
        //int n = int.Parse(Console.ReadLine());

        double h = 0;

        for (int i = 1; i <= 10; i++)
        {
            Console.Write($"a {i}: ");
            double c = double.Parse(Console.ReadLine());
            h += c * c;

        } 


        Console.WriteLine($"{h}");
    }
}