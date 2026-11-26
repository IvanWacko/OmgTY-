string text = "понедельник,вторник,среда,четверг,пятница.";
text = text.TrimEnd('.');
string[] words = text.Split(',');

Array.Reverse(words);
Console.WriteLine(string.Join(",", words) + ".");