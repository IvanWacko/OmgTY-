string text = "привет политех";
string vowels = "аеёиоуыэюя";

for (int i = 0; i < text.Length; i++)
{
    if (vowels.Contains(char.ToLower(text[i])))
        Console.WriteLine($"Гласная '{text[i]}' на позиции {i}");
}