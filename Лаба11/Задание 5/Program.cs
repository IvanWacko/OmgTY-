using System;
class Program
{
    static int SumDigits(int n)
    {
        if (n == 0) return 0;
        return n % 10 + SumDigits(n / 10);
    }
    static void Main()
    {
        Console.Write("Введите число: ");
        int n = Convert.ToInt32(Console.ReadLine());

        int abs = n < 0 ? -n : n;  // работаем с модулем
        Console.WriteLine($"Сумма цифр числа {n}: {SumDigits(abs)}");
    }
}