string[] words = { "Отлично", "отлично", "Хорошо", "Удовлетворительно", "хорошо", "хорошо" };
string[] unique = new string[words.Length];
int uniqueCount = 0;

foreach (string w in words)
{
    bool found = false;
    for (int i = 0; i < uniqueCount; i++)
    {
        if (string.Equals(unique[i], w, StringComparison.OrdinalIgnoreCase))
        {
            found = true;
            break;
        }
    }
    if (!found)
    {
        unique[uniqueCount] = w;
        uniqueCount++;
    }
}

Console.WriteLine("Уникальные строки:");
for (int i = 0; i < uniqueCount; i++)
    Console.WriteLine(unique[i]);
