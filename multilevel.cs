using System;

class multilevel
{
    static void Main()
    {
        pqr p = new pqr();
        p.method();
    }
}

public class abc
{
    protected void disp()
    {
        Console.WriteLine("disp");
    }
}

public class xyz : abc
{
}

public class pqr : xyz
{
    public void method()
    {
        Console.WriteLine("hello sub child:-");
        disp();   // Accessible because disp() is protected and inherited
        Console.WriteLine("back to sub child");
    }
}