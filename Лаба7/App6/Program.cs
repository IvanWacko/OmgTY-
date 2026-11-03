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
Console.Write("Введите k: ");
int k = Convert.ToInt32(Console.ReadLine());

Console.WriteLine($"Элементы с индексом {k}:");
bool any = false;
for (int i = 0; i < n; i++)
{
    if (k >= 0 && k < a[i].Length)
    {
        Console.WriteLine($"Строка {i}: a[{i}][{k}] = {a[i][k]}");
        any = true;
    }
}
if (!any)
    Console.WriteLine("В указанных строках нет элемента с таким индексом");
Console.ReadLine();