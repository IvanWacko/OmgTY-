int DigitSum(int n)
{
    n = Math.Abs(n);
    if (n < 10) return n;
    return n % 10 + DigitSum(n / 10);
}

Console.WriteLine(DigitSum(12345));
Console.WriteLine(DigitSum(-987));