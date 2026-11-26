string text = "test text, test text, test text";
int count = 0;

foreach (char c in text)
{
    if (c == 't')
        count++;
}

Console.WriteLine($"Количество букв 't': {count}");