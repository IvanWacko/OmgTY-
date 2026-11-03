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
    int len = a[i].Length;
    for (int j = 0; j < len / 2; j++)
    {
        int t = a[i][j];
        a[i][j] = a[i][len - 1 - j];
        a[i][len - 1 - j] = t;
    }
}
Console.WriteLine("После переворота:");
for (int i = 0; i < n; i++)
{
    Console.Write($"Строка {i}: ");
    for (int j = 0; j < a[i].Length; j++)
        Console.Write(a[i][j] + " ");
    Console.WriteLine();
}
Console.ReadLine();