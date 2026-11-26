string text = "level boys free radar";
string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

foreach (string word in words)
{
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