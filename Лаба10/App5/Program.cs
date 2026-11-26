int Divide(int a, int b, out int remainder)
{
    remainder = a % b;
    return a / b;
}

int q = Divide(17, 5, out int r);
Console.WriteLine($"Частное: {q}, остаток: {r}");