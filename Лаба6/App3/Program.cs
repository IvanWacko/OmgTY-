Console.Write("Введите n и m через пробел: ");
string[] nm = Console.ReadLine().Split(' ');
int n = Convert.ToInt32(nm[0]);
int m = Convert.ToInt32(nm[1]);

double[,] a = new double[n, m];

Console.WriteLine("Введите матрицу построчно:");
for (int i = 0; i < n; i++)
{
    Console.Write($"Строка {i + 1}: ");
    string[] parts = Console.ReadLine().Split(' ');
    for (int j = 0; j < m; j++)
        a[i, j] = Convert.ToDouble(parts[j]);
}
Console.Write("Столбцы с возрастающей последовательностью: ");
bool any = false;

for (int j = 0; j < m; j++)
{
    bool ok = true;
    for (int i = 1; i < n; i++)
        if (a[i, j] <= a[i - 1, j]) { ok = false; break; }

    if (ok)
    {
        Console.Write($"{j + 1} ");
        any = true;
    }
}
if (!any) Console.Write("нет");
Console.WriteLine();
Console.ReadLine();