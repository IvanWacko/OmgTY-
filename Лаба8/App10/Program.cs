string text = "hi, i'm waiting for winter in omsk";
bool[] seen = new bool[26];

foreach (char c in text)
{
    if (c >= 'a' && c <= 'z')
        seen[c - 'a'] = true;
}

for (int i = 0; i < 26; i++)
{
    if (seen[i])
        Console.Write((char)('a' + i));
}
Console.WriteLine();