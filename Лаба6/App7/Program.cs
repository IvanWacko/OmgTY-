Console.Write("Введите n: ");
int n = Convert.ToInt32(Console.ReadLine());

double[,] a = new double[n, n];

Console.WriteLine("Введите матрицу построчно:");
for (int i = 0; i < n; i++)
{
    Console.Write($"Строка {i + 1}: ");
    string[] parts = Console.ReadLine().Split(' ');
    for (int j = 0; j < n; j++)
        a[i, j] = Convert.ToDouble(parts[j]);
}
double det = 1.0;

for (int k = 0; k < n - 1; k++)
{
    if (Math.Abs(a[k, k]) < 1e-12)
    {
        int swapRow = -1;
        for (int i = k + 1; i < n; i++)
            if (Math.Abs(a[i, k]) > 1e-12) { swapRow = i; break; }

        if (swapRow == -1)
        {
            Console.WriteLine("Определитель = 0 (вырожденная матрица)");
            Console.ReadLine();
            return;
        }
        for (int j = 0; j < n; j++)
        {
            double t = a[k, j];
            a[k, j] = a[swapRow, j];
            a[swapRow, j] = t;
        }
        det = -det;
    }
    for (int i = k + 1; i < n; i++)
    {
        double factor = a[i, k] / a[k, k];
        for (int j = k; j < n; j++)
            a[i, j] -= factor * a[k, j];
    }
}
for (int i = 0; i < n; i++)
    det *= a[i, i];

Console.WriteLine($"Определитель: {det:f4}");
Console.ReadLine();