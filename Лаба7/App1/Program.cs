Console.Write("Введите n (количество строк): ");
int n = Convert.ToInt32(Console.ReadLine());

int[][] a = new int[n][];

Console.WriteLine("Введите строки (сначала длину, затем элементы через пробел):");
for (int i = 0; i < n; i++)
{
    Console.Write($"Строка {i}: ");
    string[] parts = Console.ReadLine().Split(' ');

    int len = Convert.ToInt32(parts[0]);    // длина строки
    a[i] = new int[len];

    for (int j = 0; j < len; j++)
        a[i][j] = Convert.ToInt32(parts[j + 1]);
}
Console.WriteLine("Суммы по строкам:");
for (int i = 0; i < n; i++)
{
    int sum = 0;
    for (int j = 0; j < a[i].Length; j++)
        sum += a[i][j];

    Console.WriteLine($"Строка {i}: сумма = {sum}");
}
Console.ReadLine();