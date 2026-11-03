Console.Write("Введите n (размер квадратной матрицы): ");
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
int count = 0;
for (int i = 0; i < n; i++)
    for (int j = 0; j < i; j++)
        count++;

double[] b = new double[count];
int k = 0;
for (int i = 0; i < n; i++)
    for (int j = 0; j < i; j++)
    {
        b[k] = a[i, j];
        k++;
    }
Console.Write("Последовательность b: ");
for (int i = 0; i < b.Length; i++) Console.Write($"{b[i]:f2} ");
Console.WriteLine();

if (b.Length < 3)
{
    Console.WriteLine("Элементов меньше 3");
}
else
{
    double[] copy = new double[b.Length];
    for (int i = 0; i < b.Length; i++) copy[i] = b[i];

    for (int i = 0; i < 3; i++)
    {
        int minIdx = i;
        for (int j = i + 1; j < copy.Length; j++)
            if (copy[j] < copy[minIdx]) minIdx = j;

        double t = copy[i];
        copy[i] = copy[minIdx];
        copy[minIdx] = t;
    }
    Console.Write("Три наименьших: ");
    for (int i = 0; i < 3; i++) Console.Write($"{copy[i]:f2} ");
    Console.WriteLine();
}
Console.ReadLine();