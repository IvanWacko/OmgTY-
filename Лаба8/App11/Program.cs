string text = "level";
bool symmetric = true;

for (int i = 0; i < text.Length / 2; i++)
{
    if (text[i] != text[text.Length - 1 - i])
    {
        symmetric = false;
        break;
    }
}

Console.WriteLine(symmetric ? "Симметрична" : "Не симметрична");