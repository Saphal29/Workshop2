using System;

class Data
{
    static void Main()
    {
        // Variable declarations and initialization
        byte b = 10;
        short s = 3000;
        int i = 42000;
        long l = 10000000000L;
        float f = 3.14f;
        double d = 9.87654321;
        decimal dec = 123.456m;
        char c = 'A';
        bool flag = true;

        // Type conversions
        string strFromInt = i.ToString(); // Convert int to string
        string strNumber = "3.14";
        double parsedDouble = Convert.ToDouble(strNumber); // Convert string to double

        // Print all variables
        Console.WriteLine("byte: " + b);
        Console.WriteLine("short: " + s);
        Console.WriteLine("int: " + i);
        Console.WriteLine("long: " + l);
        Console.WriteLine("float: " + f);
        Console.WriteLine("double: " + d);
        Console.WriteLine("decimal: " + dec);
        Console.WriteLine("char: " + c);
        Console.WriteLine("bool: " + flag);
        Console.WriteLine("Converted int (to string): " + strFromInt);
        Console.WriteLine("Converted string (to double): " + parsedDouble);
    }
}
