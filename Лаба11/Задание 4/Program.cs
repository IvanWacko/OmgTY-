using System;
class Program
{
    static int CountWays(int[] coins, int index, int sum)
    {
        if (sum == 0) return 1;
        if (sum < 0) return 0;
        if (index >= coins.Length) return 0;

        return CountWays(coins, index, sum - coins[index])
             + CountWays(coins, index + 1, sum);
    }
    static void Main()
    {
        int[] coins = { 1, 2, 5, 10 };
        Console.Write("Введите сумму S: ");
        int s = Convert.ToInt32(Console.ReadLine());

        if (s < 0)
        {
            Console.WriteLine("Ошибка: сумма должна быть неотрицательной");
        }
        else
        {
            int ways = CountWays(coins, 0, s);
            Console.WriteLine($"Количество способов набрать {s}: {ways}");
        }
    }
}