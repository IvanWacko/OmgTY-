string[] words = { "омск", "ксмо", "мир", "рим", "политех", "хетилоп" };
bool[] used = new bool[words.Length];
int groups = 0;

for (int i = 0; i < words.Length; i++)
{
    if (used[i]) continue;
    string first = words[i];
    string key = SortChars(first);
    bool hasGroup = false;

    for (int j = i + 1; j < words.Length; j++)
    {
        if (!used[j] && SortChars(words[j]) == key)
        {
            if (!hasGroup)
            {
                Console.WriteLine($"Анаграммы: {first}");
                hasGroup = true;
                groups++;
            }
            Console.WriteLine(words[j]);
            used[j] = true;
        }
    }
    used[i] = true;
}

Console.WriteLine($"Групп анаграмм: {groups}");

// вспомогательная функция
string SortChars(string s)
{
    char[] arr = s.ToCharArray();
    Array.Sort(arr);
    return new string(arr);
}