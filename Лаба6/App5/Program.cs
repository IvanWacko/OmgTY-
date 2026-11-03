Console.Write("Введите нечётное n (размер квадратной матрицы): ");
int n = Convert.ToInt32(Console.ReadLine());

int[,] a = new int[n, n];

Console.WriteLine("Введите матрицу построчно:");
for (int i = 0; i < n; i++)
{
    Console.Write($"Строка {i + 1}: ");
    string[] parts = Console.ReadLine().Split(' ');
    for (int j = 0; j < n; j++)
        a[i, j] = Convert.ToInt32(parts[j]);
}
int ci = n / 2, cj = n / 2;   // центр
Console.Write("Спираль: ");
Console.Write(a[ci, cj] + " ");

int[] di = { 0, 1, 0, -1 };
int[] dj = { 1, 0, -1, 0 };

int step = 1;
int dir = 0;
int total = n * n - 1;

while (total > 0)
{
    for (int rep = 0; rep < 2 && total > 0; rep++)
    {
        for (int s = 0; s < step && total > 0; s++)
        {
            ci += di[dir];
            cj += dj[dir];
            Console.Write(a[ci, cj] + " ");
            total--;
        }
        dir = (dir + 1) % 4;
    }
    step++;
}
Console.WriteLine();
Console.ReadLine();