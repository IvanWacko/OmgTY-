using System;
class Program
{
    static string Reverse(string s)
    {
        if (s.Length <= 1) return s;
        return Reverse(s.Substring(1)) + s[0];
    }
    static void Main()
    {
        Console.Write("Введите строку: ");
        string s = Console.ReadLine();
        Console.WriteLine($"Обратная строка: {Reverse(s)}");
    }
}