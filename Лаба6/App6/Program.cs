Console.Write("Введите n (размер квадратной матрицы): ");
int n = Convert.ToInt32(Console.ReadLine());

Console.Write("Введите k (сторона разбиения): ");
int k = Convert.ToInt32(Console.ReadLine());

if (n % k != 0)
{
    Console.WriteLine("n должно делиться на k");
    Console.ReadLine();
    return;
}
int blocks = n / k;
int count = 0;

for (int bi = 0; bi < blocks; bi++)
{
    for (int bj = 0; bj < blocks; bj++)
    {
        int rowFrom = bi * k, rowTo = bi * k + k - 1;
        int colFrom = bj * k, colTo = bj * k + k - 1;

        int lo = Math.Max(rowFrom, colFrom);
        int hi = Math.Min(rowTo, colTo);

        if (lo <= hi) count++;
    }
}
Console.WriteLine($"Число квадратов, пересекаемых диагональю: {count}");
Console.ReadLine();