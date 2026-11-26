string text = "Омск казак топот завод Омск";
string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
string last = words[^1];

foreach (string word in words)
{
    if (word == last) continue;

    bool palindrome = true;
    for (int i = 0; i < word.Length / 2; i++)
    {
        if (word[i] != word[word.Length - 1 - i])
        {
            palindrome = false;
            break;
        }
    }
    if (palindrome)
        Console.WriteLine(word);
}