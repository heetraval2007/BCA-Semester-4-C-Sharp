using System;

class jagged{
	public static void Main(String[] args){
		Console.WriteLine("Enter number of rows:-");
		int rr=Convert.ToInt32(Console.ReadLine());
		int [][]jag=new int[rr][];

		
		for(int i=1; i <= 4; i++){
			Console.WriteLine("Enter number of colums:-");
		    int cc=Convert.ToInt32(Console.ReadLine());
		    jag[i]=new int[cc];
		}

		for(int v=1; v <= 4; v++){
			for(int vv=0; vv <= jag[vv].Length; vv++){
				Console.WriteLine(jag[v][vv]);
			}
		}

}
}