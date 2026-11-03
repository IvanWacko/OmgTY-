double[,] a = {
    { 1.84, 2.25, 2.53 },
    { 2.32, 2.60, 2.82 },
    { 1.86, 2.06, 2.24 }
};
double[] b = { -6.09, -6.98, -5.52 };

int n = 3;

for (int k = 0; k < n - 1; k++)
{
    for (int i = k + 1; i < n; i++)
    {
        double factor = a[i, k] / a[k, k];
        for (int j = k; j < n; j++)
            a[i, j] -= factor * a[k, j];
        b[i] -= factor * b[k];
    }
}
double[] x = new double[n];
for (int i = n - 1; i >= 0; i--)
{
    double sum = b[i];
    for (int j = i + 1; j < n; j++)
        sum -= a[i, j] * x[j];
    x[i] = sum / a[i, i];
}
for (int i = 0; i < n; i++)
    Console.WriteLine($"x{i + 1} = {x[i]:f4}");
Console.ReadLine();