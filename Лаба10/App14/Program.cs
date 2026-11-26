string LongestCommonPrefix(string[] words)
{
    if (words.Length == 0) return "";

    string prefix = words[0];
    for (int i = 1; i < words.Length; i++)
    {
        while (!words[i].StartsWith(prefix))
        {
            prefix = prefix.Substring(0, prefix.Length - 1);
            if (prefix.Length == 0) return "";
        }
    }
    return prefix;
}

Console.WriteLine(LongestCommonPrefix(new[] { "Политех", "Полигон", "Полимер" }));