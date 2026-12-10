using System;
class Program
{
    static long Fib(int n)
    {
        if (n == 0 || n == 1) return 0;
        if (n == 2) return 1;
        return Fib(n - 1) + Fib(n - 2);
    }
    static void Main()
    {
        Console.Write("Введите n: ");
        int n = Convert.ToInt32(Console.ReadLine());

        if (n < 0)
        {
            Console.WriteLine("Ошибка: n должно быть неотрицательным");
        }
        else
        {
            Console.WriteLine($"f{n} = {Fib(n)}");
        }
    }
}