string text = "Отлично Хорошо Отлично Плохо Отлично";
string word = "Отлично";
string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
int count = 0;

foreach (string w in words)
{
    if (w == word)
        count++;
}

Console.WriteLine($"Слово '{word}' встречается {count} раз");