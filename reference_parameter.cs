using System;
class function_parameter{
	static void Main(){
	abc a = new abc();
	int x=20;
	Console.WriteLine("Before" + x);
	a.m1(ref x);
	Console.ReadLine();
	}
}

class abc{
	public void m1(ref int a){
		Console.WriteLine("before a:-" + a);
		a+=10;
		Console.WriteLine("After a:-"  + a);
	}
}
