string[] students = { "Давыдов Иван", "Алексеев Даниил", "Дугаров Евгений", "Титов Илья" };

foreach (string s in students)
    Console.WriteLine(s);

string[] sorted = (string[])students.Clone();
Array.Sort(sorted);
Console.WriteLine("--- Отсортировано ---");
foreach (string s in sorted)
    Console.WriteLine(s);

Console.WriteLine("--- Имя на 'А' ---");
foreach (string s in students)
{
    string[] parts = s.Split(' ');
    if (parts.Length >= 2 && parts[1].StartsWith("А"))
        Console.WriteLine(s);
}

int total = 0;
foreach (string s in students)
    total += s.Length;
Console.WriteLine($"Общая длина: {total}");