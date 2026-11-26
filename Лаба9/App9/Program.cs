string[] words = { "a", "b", "c", "a", "b", "d", "c" };
string[] required = { "a", "c" };

int minLength = int.MaxValue;

for (int start = 0; start < words.Length; start++)
{
    for (int end = start; end < words.Length; end++)
    {
        bool allFound = true;
        foreach (string req in required)
        {
            bool found = false;
            for (int k = start; k <= end; k++)
            {
                if (words[k] == req)
                {
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                allFound = false;
                break;
            }
        }
        if (allFound)
        {
            int length = end - start + 1;
            if (length < minLength)
                minLength = length;
        }
    }
}

Console.WriteLine(minLength == int.MaxValue ? "-1" : minLength.ToString());