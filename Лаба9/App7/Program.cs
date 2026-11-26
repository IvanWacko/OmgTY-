string[] words = { "Отлично", "отлично", "Хорошо", "Удовлетворительно", "хорошо", "хорошо" };
string[] keys = new string[words.Length];
int[] counts = new int[words.Length];
int keyCount = 0;

foreach (string w in words)
{
    string lower = w.ToLower();
    int index = -1;
    for (int i = 0; i < keyCount; i++)
    {
        if (keys[i] == lower)
        {
            index = i;
            break;
        }
    }
    if (index == -1)
    {
        keys[keyCount] = lower;
        counts[keyCount] = 1;
        keyCount++;
    }
    else
    {
        counts[index]++;
    }
}

for (int i = 0; i < keyCount - 1; i++)
{
    for (int j = 0; j < keyCount - 1 - i; j++)
    {
        if (string.Compare(keys[j], keys[j + 1]) > 0)
        {
            string tmpKey = keys[j]; keys[j] = keys[j + 1]; keys[j + 1] = tmpKey;
            int tmpCount = counts[j]; counts[j] = counts[j + 1]; counts[j + 1] = tmpCount;
        }
    }
}

for (int i = 0; i < keyCount; i++)
    Console.WriteLine($"{keys[i]}: {counts[i]}");