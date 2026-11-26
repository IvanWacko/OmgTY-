string text = "арбуз утка кенгуру какаду ананас рука утро";
string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

foreach (string word in words)
{
    if (word.StartsWith("а"))
        Console.WriteLine($"Начинается на 'а': {word}");
    if (word.EndsWith("у"))
        Console.WriteLine($"Оканчивается на 'у': {word}");
}