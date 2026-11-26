string text = "Ivan 100 баллов";
int letters = 0, digits = 0, spaces = 0, others = 0;

foreach (char c in text)
{
    if (char.IsLetter(c)) letters++;
    else if (char.IsDigit(c)) digits++;
    else if (char.IsWhiteSpace(c)) spaces++;
    else others++;
}

Console.WriteLine($"Латинские/буквы: {letters}");
Console.WriteLine($"Цифры: {digits}");
Console.WriteLine($"Пробельные: {spaces}");
Console.WriteLine($"Остальные: {others}");