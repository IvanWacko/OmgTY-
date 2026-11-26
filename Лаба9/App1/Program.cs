string[] words = { "Omsk", "World", "Politech" };

for (int i = 0; i < words.Length; i++)
{
    words[i] = words[i].ToUpper();
}

foreach (string w in words)
    Console.WriteLine(w);