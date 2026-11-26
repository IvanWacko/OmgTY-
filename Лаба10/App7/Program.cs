double Calculate(double a, double b, char op)
{
    switch (op)
    {
        case '+': return a + b;
        case '-': return a - b;
        case '*': return a * b;
        case '/':
            if (b == 0) return double.NaN;
            return a / b;
        default: return double.NaN;
    }
}

Console.WriteLine(Calculate(10, 3, '+'));
Console.WriteLine(Calculate(10, 3, '/'));