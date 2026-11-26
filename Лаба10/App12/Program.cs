long FibRecursive(int n)
{
    if (n <= 1) return n;
    return FibRecursive(n - 1) + FibRecursive(n - 2);
}

long FibIterative(int n)
{
    long a = 0, b = 1;
    for (int i = 0; i < n; i++)
    {
        long temp = a + b;
        a = b;
        b = temp;
    }
    return a;
}

Console.WriteLine(FibRecursive(10));
Console.WriteLine(FibIterative(10));