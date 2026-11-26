string text = "омск,политех,омск,привет,омск,политех,отлично";
text = text.TrimEnd('.');
string[] words = text.Split(',');

for (int i = 1; i < words.Length - 1; i++)
{
    if (words[i - 1] == words[i + 1])
        Console.WriteLine(words[i]);
}