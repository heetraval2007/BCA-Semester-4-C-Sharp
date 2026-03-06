using System;
class abstract{
	static void Main(){
		xya x=new xyz();
		x.fun();
		x.abc_method();

		Console.ReadLine();
	}
}

public abstract class abc{
	public abstract void abc_method();
	public void fun(){
		Console.WriteLine("hi abc");

	}
}

public class xyz : abc{
	public override void abc_method(){
		Console.WriteLine("hi abstract");
	}
}

public class pqr : xyz
{
	
}