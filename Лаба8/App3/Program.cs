string text = "Okay, tax box fox ex pax hax";
string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

foreach (string word in words)
{
    if (word.EndsWith("x"))
        Console.WriteLine(word);
}