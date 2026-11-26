string text = "AbCdeFGhijKLmnOPqrS";
foreach (char c in text)
{
    if (c >= 'a' && c <= 'z')
        Console.Write(c);
}
Console.WriteLine();