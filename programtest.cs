using System;

class Child
{
    protected int number;

    public void PrintValue()
    {
        Console.WriteLine("Value entered: " + number);
    }
}

class SubChild : Child
{
    public int GetAndSquare()
    {
        Console.Write("Enter a number: ");
        number = Convert.ToInt32(Console.ReadLine());
        return number * number;
    }
}

class Programtest
{
    static void Main()
    {
        SubChild obj = new SubChild();

        int result = obj.GetAndSquare();   // Input from SubChild
        obj.PrintValue();                  // Print value in Child

        Console.WriteLine("Square of number: " + result); // Print in Main

        Console.ReadLine();
    }
}