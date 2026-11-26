void Swap(ref int a, ref int b)
{
    int temp = a;
    a = b;
    b = temp;
}

int x = 3, y = 5;
Swap(ref x, ref y);
Console.WriteLine($"{x} {y}");