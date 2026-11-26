string text = "первое второе третье последнее";
string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

if (words.Length >= 2)
{
    string temp = words[0];
    words[0] = words[^1];
    words[^1] = temp;
}

Console.WriteLine(string.Join(" ", words));