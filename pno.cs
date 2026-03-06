using System;
class pno{
	public static void Main(String[] args){
		Console.WriteLine("Enter your number:-");
		int en=Convert.ToInt32(Console.ReadLine());

		if(en < 0){
			Console.WriteLine(en + "  Number is negative");
		}
		else if(en == 0){
			Console.WriteLine(en + " Number is Zero");
		}
		else if (en < 0		){
			Console.WriteLine(en + "  Number is positive");
		}
	}
}