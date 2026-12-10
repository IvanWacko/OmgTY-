using System;
class Program
{
    static string ToBinary(int n)
    {
        if (n == 0) return "0";
        if (n == 1) return "1";
        return ToBinary(n / 2) + (n % 2);
    }
    static void Main()
    {
        Console.Write("Введите число: ");
        int n = Convert.ToInt32(Console.ReadLine());

        if (n < 0)
        {
            Console.WriteLine("Ошибка: число должно быть неотрицательным");
        }
        else
        {
            Console.WriteLine($"Двоичное представление {n}: {ToBinary(n)}");
        }
    }
}