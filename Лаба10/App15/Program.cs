bool AreAnagrams(string a, string b)
{
    if (a.Length != b.Length) return false;

    char[] arrA = a.ToLower().ToCharArray();
    char[] arrB = b.ToLower().ToCharArray();
    Array.Sort(arrA);
    Array.Sort(arrB);

    return new string(arrA) == new string(arrB);
}

Console.WriteLine(AreAnagrams("омск", "ксмо"));
Console.WriteLine(AreAnagrams("политех", "омск"));