string text = "AAABBCCCC";
string result = "";

int i = 0;
while (i < text.Length)
{
    char current = text[i];
    int count = 1;
    while (i + count < text.Length && text[i + count] == current)
        count++;

    result += current;
    result += count;
    i += count;
}

Console.WriteLine(result);