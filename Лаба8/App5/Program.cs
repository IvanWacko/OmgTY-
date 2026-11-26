string text = "nnn!nn!!n!nnnn";
int maxRun = 0, currentRun = 0;

foreach (char c in text)
{
    if (c == 'n')
    {
        currentRun++;
        if (currentRun > maxRun) maxRun = currentRun;
    }
    else
    {
        currentRun = 0;
    }
}

string replaced = text.Replace('!', '.');
Console.WriteLine($"Максимальная последовательность 'n': {maxRun}");
Console.WriteLine($"Строка после замены: {replaced}");