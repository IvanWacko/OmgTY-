Console.Write("Введите N: ");
int N = Convert.ToInt32(Console.ReadLine());

int[,] A = new int[N, N];
int[,] B = new int[N, N];

Console.WriteLine("Введите матрицу A построчно:");
for (int i = 0; i < N; i++)
{
    Console.Write($"Строка {i + 1}: ");
    string[] parts = Console.ReadLine().Split(' ');
    for (int j = 0; j < N; j++)
        A[i, j] = Convert.ToInt32(parts[j]);
}
Console.WriteLine("Введите матрицу B построчно:");
for (int i = 0; i < N; i++)
{
    Console.Write($"Строка {i + 1}: ");
    string[] parts = Console.ReadLine().Split(' ');
    for (int j = 0; j < N; j++)
        B[i, j] = Convert.ToInt32(parts[j]);
}
int[,] C = new int[N, N];
for (int i = 0; i < N; i++)
    for (int j = 0; j < N; j++)
    {
        int sum = 0;
        for (int k = 0; k < N; k++)
            sum += A[i, k] * B[k, j];
        C[i, j] = sum;
    }
Console.WriteLine("Матрица C = A * B:");
for (int i = 0; i < N; i++)
{
    for (int j = 0; j < N; j++)
        Console.Write(C[i, j] + "\t");
    Console.WriteLine();
}
Console.ReadLine();