long FactorialRecursive(int n)
{
    if (n <= 1) return 1;
    return n * FactorialRecursive(n - 1);
}

long FactorialIterative(int n)
{
    long result = 1;
    for (int i = 2; i <= n; i++)
        result *= i;
    return result;
}

Console.WriteLine(FactorialRecursive(5));
Console.WriteLine(FactorialIterative(5));