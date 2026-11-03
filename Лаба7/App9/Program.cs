Console.Write("Введите n (строк в A): ");
int n = Convert.ToInt32(Console.ReadLine());
int[][] a = new int[n][];
Console.WriteLine("Введите A (сначала длину, затем элементы):");
for (int i = 0; i < n; i++)
{
    Console.Write($"A[{i}]: ");
    string[] parts = Console.ReadLine().Split(' ');
    int len = Convert.ToInt32(parts[0]);
    a[i] = new int[len];
    for (int j = 0; j < len; j++)
        a[i][j] = Convert.ToInt32(parts[j + 1]);
}
Console.Write("Введите m (строк в B): ");
int m = Convert.ToInt32(Console.ReadLine());
int[][] b = new int[m][];
Console.WriteLine("Введите B (сначала длину, затем элементы):");
for (int i = 0; i < m; i++)
{
    Console.Write($"B[{i}]: ");
    string[] parts = Console.ReadLine().Split(' ');
    int len = Convert.ToInt32(parts[0]);
    b[i] = new int[len];
    for (int j = 0; j < len; j++)
        b[i][j] = Convert.ToInt32(parts[j + 1]);
}
int total = n + m;
int[][] c = new int[total][];

int ai = 0, bi = 0;
for (int k = 0; k < total; k++)
{
    if (k % 2 == 0 && ai < n)
    {
        c[k] = a[ai];
        ai++;
    }
    else if (k % 2 == 1 && bi < m)
    {
        c[k] = b[bi];
        bi++;
    }
    else if (ai < n)
    {
        c[k] = a[ai];
        ai++;
    }
    else
    {
        c[k] = b[bi];
        bi++;
    }
}
Console.WriteLine("Объединённый массив:");
for (int i = 0; i < total; i++)
{
    Console.Write($"Строка {i}: ");
    for (int j = 0; j < c[i].Length; j++)
        Console.Write(c[i][j] + " ");
    Console.WriteLine();
}
Console.ReadLine();
