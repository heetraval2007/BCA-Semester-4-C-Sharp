using System;
class sgsh{
static void Main(){
	int num=474;
	object ob=num;
	float num1=232.334f;
	object ob1=num1;
	String st="fsfxcv";
	object ob2=st;
	Console.WriteLine("num="+num);
	Console.WriteLine("ob={0}",ob);
	Console.WriteLine("num1={0}",num1);
	Console.WriteLine("ob1={0}",ob1);
	Console.WriteLine("st={0}",st);
	Console.WriteLine("ob2={0}",ob2);
	Console.ReadLine();
	Console.WriteLine("Now, Unboxing Section:\n");
	int unb;
	object a=112;
	unb=(int)a;
	Console.WriteLine("n={0}",unb);
	Console.ReadLine();
}
}