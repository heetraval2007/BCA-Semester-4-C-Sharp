using System;
class abstract1{
	static void Main(){
		//abc a=new abc(); 
		//e can't create object of abc because it is abstract
		xyz x=new xyz();
		x.fun();
		Console.ReadLine();
	}
}

public abstract class abc //it is always be parent class
{
	public void fun(){
		Console.WriteLine("hi abc");
	}
}

public class xyz : abc
{
	
}