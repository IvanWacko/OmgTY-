Console.Write("Введите n: ");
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
int[] maxSame = new int[n];
int globalMax = -1;

for (int i = 0; i < n; i++)
{
    int best = 0;
    for (int j = 0; j < a[i].Length; j++)
    {
        int count = 0;
        for (int t = 0; t < a[i].Length; t++)
            if (a[i][t] == a[i][j]) count++;

        if (count > best) best = count;
    }
    maxSame[i] = best;
    if (best > globalMax) globalMax = best;
}
int answer = -1;
for (int i = n - 1; i >= 0; i--)
{
    if (maxSame[i] == globalMax) { answer = i; break; }
}
Console.WriteLine($"Последняя строка с максимальным кол-вом одинаковых: {answer}");
Console.ReadLine();