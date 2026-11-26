string text = "())(";
int open = 0, insertions = 0;

foreach (char c in text)
{
    if (c == '(')
    {
        open++;
    }
    else if (c == ')')
    {
        if (open > 0) open--;
        else insertions++;
    }
}

insertions += open;
Console.WriteLine($"Нужно вставить скобок: {insertions}");