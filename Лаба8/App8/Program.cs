string text = "abakan bait banan after bafter alexander";
int countA = 0, countB = 0;

foreach (char c in text)
{
    if (c == 'a') countA++;
    if (c == 'b') countB++;
}

Console.WriteLine($"Буква 'a': {countA}");
Console.WriteLine($"Буква 'b': {countB}");