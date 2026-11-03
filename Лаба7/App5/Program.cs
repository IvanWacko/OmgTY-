Console.Write("Введите n: ");
int n = Convert.ToInt32(Console.ReadLine());

int[][] a = new int[n][];

for (int i = 0; i < n; i++)
{
    a[i] = new int[i + 1];
    for (int j = 0; j <= i; j++)
        a[i][j] = i + j;
}
Console.WriteLine("Массив:");
for (int i = 0; i < n; i++)
{
    for (int j = 0; j < a[i].Length; j++)
        Console.Write(a[i][j] + "\t");
    Console.WriteLine();
}
Console.ReadLine();