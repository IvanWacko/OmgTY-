string[] words = { "bb", "a", "cc", "aa", "b" };

for (int i = 0; i < words.Length - 1; i++)
{
    for (int j = 0; j < words.Length - 1 - i; j++)
    {
        bool swap = false;
        if (words[j].Length > words[j + 1].Length)
            swap = true;
        else if (words[j].Length == words[j + 1].Length &&
                 string.Compare(words[j], words[j + 1]) > 0)
            swap = true;

        if (swap)
        {
            string tmp = words[j];
            words[j] = words[j + 1];
            words[j + 1] = tmp;
        }
    }
}

foreach (string w in words)
    Console.WriteLine(w);