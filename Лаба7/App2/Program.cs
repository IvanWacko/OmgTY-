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
int bestIdx = -1;
int bestLen = -1;

for (int i = 0; i < n; i++)
{
    bool hasPositive = false;
    for (int j = 0; j < a[i].Length; j++)
        if (a[i][j] > 0) { hasPositive = true; break; }
    if (!hasPositive) continue;
    if (a[i].Length > bestLen)
    {
        bestLen = a[i].Length;
        bestIdx = i;
    }
}
if (bestIdx == -1)
    Console.WriteLine("Нет подходящих строк");
else
    Console.WriteLine($"Самая длинная подходящая строка: {bestIdx} (длина {bestLen})");
Console.ReadLine();