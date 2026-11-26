string text = "Тест программы окей привет пока круто крутяк";
text = text.TrimEnd('.');
string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
int count = 0;

foreach (string word in words)
{
    if (word.Length % 2 == 0)
        count++;
}

Console.WriteLine($"Слов с чётным числом символов: {count}");