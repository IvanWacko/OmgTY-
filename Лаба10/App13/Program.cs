int[] Unique(int[] source)
{
    int[] result = new int[source.Length];
    int count = 0;
    foreach (int x in source)
    {
        bool found = false;
        for (int i = 0; i < count; i++)
        {
            if (result[i] == x)
            {
                found = true;
                break;
            }
        }
        if (!found)
        {
            result[count] = x;
            count++;
        }
    }
    int[] trimmed = new int[count];
    Array.Copy(result, trimmed, count);
    return trimmed;
}

int[] unique = Unique(new[] { 1, 2, 2, 3, 1, 4 });
Console.WriteLine(string.Join(", ", unique));