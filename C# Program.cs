
using System;

class Program
{
    //why i called this because program want to execute 3 functions inside the Main() function one bye one
    static void Main()
    {
        Text1();
        Text2();
        Text3();
    }
    static void Text1()
    {
        int x = 10;
        int y = 10;

        Console.WriteLine (x + y);
    }

    
    static void Text2()
    {
         int x = 5;
         int y = 10;

        Console.WriteLine (x + y);
    }

    
    static void Third()
    {
        const int x = 20;

        Console.WriteLine(x == 20);
    }
}
