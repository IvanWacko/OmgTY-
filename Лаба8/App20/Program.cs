string text = "Politech";
int n = 3;

string encrypted = "";
foreach (char c in text)
{
    if (c >= 'a' && c <= 'z')
        encrypted += (char)('a' + (c - 'a' + n) % 26);
    else if (c >= 'A' && c <= 'Z')
        encrypted += (char)('A' + (c - 'A' + n) % 26);
    else
        encrypted += c;
}

string decrypted = "";
foreach (char c in encrypted)
{
    if (c >= 'a' && c <= 'z')
        decrypted += (char)('a' + (c - 'a' - n + 26) % 26);
    else if (c >= 'A' && c <= 'Z')
        decrypted += (char)('A' + (c - 'A' - n + 26) % 26);
    else
        decrypted += c;
}

Console.WriteLine($"Зашифровано: {encrypted}");
Console.WriteLine($"Расшифровано: {decrypted}");