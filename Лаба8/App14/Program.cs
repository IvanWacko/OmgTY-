string text = "programming";
string result = "";

foreach (char c in text)
{
    if (!result.Contains(c))
        result += c;
}

Console.WriteLine(result);