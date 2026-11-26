string[] words = { "омск", "политех", "дом", "программирование" };

int minIndex = 0, maxIndex = 0;

for (int i = 1; i < words.Length; i++)
{
    if (words[i].Length < words[minIndex].Length)
        minIndex = i;
    if (words[i].Length > words[maxIndex].Length)
        maxIndex = i;
}

Console.WriteLine($"Минимальная: '{words[minIndex]}', индекс {minIndex}");
Console.WriteLine($"Максимальная: '{words[maxIndex]}', индекс {maxIndex}");