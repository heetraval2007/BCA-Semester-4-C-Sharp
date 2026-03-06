using System;
class muti_inter{
	static void Main(){
	cls1 c1= new cls1();
	c1.m1();
	c1.m2();
	Console.ReadLine();
	}
}

interface intr1
{
	void m1();

}
interface intr2
{
	void m2();
}
class cls1 : intr1,intr2
{
	public void m1()
	{
		Console.WriteLine("hello h1");
	}
	public void m2()
	{
		Console.WriteLine("hello m2");
	}
}
