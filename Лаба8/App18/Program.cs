string text = "6A3F1";
bool isBinary = true, isDecimal = true, isHex = true;

foreach (char c in text)
{
    if (c != '0' && c != '1') isBinary = false;
    if (c < '0' || c > '9') isDecimal = false;
    bool hexDigit = (c >= '0' && c <= '9') || (c >= 'A' && c <= 'F') || (c >= 'a' && c <= 'f');
    if (!hexDigit) isHex = false;
}

if (isBinary) Console.WriteLine("Двоичная запись");
else if (isDecimal) Console.WriteLine("Десятичная запись");
else if (isHex) Console.WriteLine("Шестнадцатеричная запись");
else Console.WriteLine("Не является числом в этих системах");