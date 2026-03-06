using System;
class Dynamic{
	static void Main(){
		int num=Convert.ToInt32(Console.ReadLine());
		if(num==44){
			Console.WriteLine("Enter Another number of 44");
		}else{
		Console.WriteLine("num= "+num);
		num=44;
		}
		Console.WriteLine("num= "+num);
	}
}