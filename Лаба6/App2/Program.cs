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
double max = a[0, 0];
int maxRow = 0;
for (int i = 0; i < n; i++)
    for (int j = 0; j < m; j++)
        if (a[i, j] > max) { max = a[i, j]; maxRow = i; }

Console.WriteLine($"Максимум {max} в строке {maxRow + 1}");

for (int i = 0; i < n; i++)
{
    if (i == maxRow) continue;
    for (int j = 0; j < m; j++)
        a[i, j] -= a[maxRow, j];
}

Console.WriteLine("Результат:");
for (int i = 0; i < n; i++)
{
    for (int j = 0; j < m; j++)
        Console.Write($"{a[i, j]:f2}\t");
    Console.WriteLine();
}
Console.ReadLine();