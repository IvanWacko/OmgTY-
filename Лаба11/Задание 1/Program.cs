using System;
class Program
{
    static long Factorial(int n)
    {
        if (n == 0 || n == 1) return 1;
        return n * Factorial(n - 1);
    }
    static void Main()
    {
        Console.Write("Введите n: ");
        int n = Convert.ToInt32(Console.ReadLine());

        if (n < 0)
        {
            Console.WriteLine("Ошибка: факториал определён только для неотрицательных чисел");
        }
        else
        {
            Console.WriteLine($"{n}! = {Factorial(n)}");
        }
    }
}