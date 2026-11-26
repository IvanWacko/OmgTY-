int FindSubstring(string text, string sub)
{
    if (sub.Length == 0) return 0;
    for (int i = 0; i <= text.Length - sub.Length; i++)
    {
        bool match = true;
        for (int j = 0; j < sub.Length; j++)
        {
            if (text[i + j] != sub[j])
            {
                match = false;
                break;
            }
        }
        if (match) return i;
    }
    return -1;
}

Console.WriteLine(FindSubstring("политех", "тех"));