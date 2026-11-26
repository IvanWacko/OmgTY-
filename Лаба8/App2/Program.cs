string text = "Здравствуйте, (хочу Отлично за экзамен), пожалуйста";
int open = text.IndexOf('(');
int close = text.IndexOf(')');

if (open != -1 && close != -1 && close > open)
{
    string inside = text.Substring(open + 1, close - open - 1);
    Console.WriteLine(inside);
}
else
{
    Console.WriteLine("Скобки не найдены или расположены неверно");
}