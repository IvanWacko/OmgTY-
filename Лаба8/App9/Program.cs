string text = "alexander yes ivan";
int index = text.IndexOf('y');

if (index != -1)
    Console.WriteLine($"Позиция 'y': {index}, порядковый номер: {index + 1}");
else
    Console.WriteLine("Символ 'y' не найден");