using System;
class read_write{
	static void Main(){
	abc a = new abc();
	a.nm_pr=20;
	Console.WriteLine(a.nm_pr);
	Console.ReadLine();
	}
}

class abc{
	int x;
	public int nm_pr{
	set {
	x = value;
	}
	get{
	return x;
	}
	}
}