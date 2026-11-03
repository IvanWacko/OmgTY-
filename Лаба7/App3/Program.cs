Console.Write("Введите n (количество строк): ");
int n = Convert.ToInt32(Console.ReadLine());

int[][] a = new int[n][];

Console.WriteLine("Введите строки (сначала длину, затем элементы):");
for (int i = 0; i < n; i++)
{
    Console.Write($"Строка {i}: ");
    string[] parts = Console.ReadLine().Split(' ');
    int len = Convert.ToInt32(parts[0]);
    a[i] = new int[len];
    for (int j = 0; j < len; j++)
        a[i][j] = Convert.ToInt32(parts[j + 1]);
}
for (int i = 0; i < n; i++)
{
    if (a[i].Length == 0)
    {
        Console.WriteLine($"Строка {i}: EMPTY");
        continue;
    }
    int max = a[i][0];
    for (int j = 1; j < a[i].Length; j++)
        if (a[i][j] > max) max = a[i][j];

    Console.WriteLine($"Строка {i}: максимум = {max}");
}
Console.ReadLine();