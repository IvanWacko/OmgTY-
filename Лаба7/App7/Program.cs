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
int bestIdx = -1;
double bestAvg = double.MinValue;

for (int i = 0; i < n; i++)
{
    if (a[i].Length == 0) continue;
    int sum = 0;
    for (int j = 0; j < a[i].Length; j++)
        sum += a[i][j];
    double avg = (double)sum / a[i].Length;

    if (avg > bestAvg)
    {
        bestAvg = avg;
        bestIdx = i;
    }
}
if (bestIdx == -1)
    Console.WriteLine(-1);
else
    Console.WriteLine($"Строка с наибольшим средним: {bestIdx} (среднее = {bestAvg:f4})");
Console.ReadLine();