using System;
class demo{
	static void Main(){
	abc obj = new abc();
	obj[0] = 10;
	obj[1] = 20;
	obj[2] = 30;
	for(int h=0 ; h < obj.a ; h++){
		Console.WriteLine("value for proparty:-" + obj[h]);
	}
	Console.ReadLine();
	}
}

class abc{
	public int a;
	int[] aa = new int[10];
	public abc(){
		a=aa.Length;
	}
	public int this [int i]{
		set{
			aa[i] = value;
		}

		get{
			if(i>0 && i<aa.Length)
			return aa[i];

			else{
				return 0;
			}
		}
	}
}