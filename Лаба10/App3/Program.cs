string Concat(params string[] parts)
{
    return string.Join("", parts);
}

Console.WriteLine(Concat("По", "ли", "тех"));