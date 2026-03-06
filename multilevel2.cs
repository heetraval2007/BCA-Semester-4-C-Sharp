using System;

class multilevel2
{
    static void Main()
    {
        pqr p = new pqr();
        p.method();
        p.print();
    }
}

public class abc
{
    protected void disp()
    {
        Console.WriteLine("Disp");
    }
}

public class xyz : abc
{
    public void print()
    {
        Console.WriteLine("hello print");
    }
}

public class pqr : xyz
{
    public void method()   // ✅ Correct
    {
        Console.WriteLine("hello child class");
        disp();
        Console.WriteLine("back to child class");
    }
}