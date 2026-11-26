int CountVowels(string text)
{
    string vowels = "aeiouyаеёиоуыэюя";
    int count = 0;
    foreach (char c in text.ToLower())
    {
        if (vowels.Contains(c))
            count++;
    }
    return count;
}

Console.WriteLine(CountVowels("Политех"));