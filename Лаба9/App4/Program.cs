string[] words = { "Омск", "омск", "ОМСК", "МИР", "Политех" };
string target = "омск";
int count = 0;

foreach (string w in words)
{
    if (string.Equals(w, target, StringComparison.OrdinalIgnoreCase))
        count++;
}

Console.WriteLine($"Совпадений: {count}");