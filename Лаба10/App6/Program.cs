int SumAll(params int[] numbers)
{
    int sum = 0;
    foreach (int n in numbers)
        sum += n;
    return sum;
}

Console.WriteLine(SumAll(1, 2, 3, 4, 5));