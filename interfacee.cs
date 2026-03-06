using System;

class InterfaceExample
{
    static void Main()
    {
        D obj = new D();
        obj.m1();
        Console.ReadLine();
    }
}

interface intr1
{
    void m1();  // By default public and abstract
}

class D : intr1
{
    public void m1()
    {
        Console.WriteLine("Hello m1");
    }
}