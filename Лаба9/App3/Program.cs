string[] words = { "Apple", "apple", "alexander", "Omsk", "Programm" };
char symbol = 'a';

foreach (string w in words)
{
    if (w.Length > 0 && w[0] == symbol)
        Console.WriteLine(w);
}