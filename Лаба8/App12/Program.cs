string text = "ghgcbcbhkkfcbkkdb";
string result = "";

for (int i = 0; i < text.Length; i++)
{
    if (text[i] == 'b' && i > 0 && text[i - 1] == 'c')
        continue;
    result += text[i];
}

Console.WriteLine(result);