string text = "Омск Омь Омск";
string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

int minLength = words[0].Length;
foreach (string w in words)
    if (w.Length < minLength) minLength = w.Length;

for (int pos = 0; pos < minLength; pos++)
{
    bool same = true;
    for (int i = 1; i < words.Length; i++)
    {
        if (words[i][pos] != words[0][pos])
        {
            same = false;
            break;
        }
    }
    if (same)
        Console.WriteLine($"Позиция {pos}: '{words[0][pos]}'");
}