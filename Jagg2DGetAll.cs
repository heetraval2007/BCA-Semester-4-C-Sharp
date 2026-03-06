using System;
class TwodArray{
	static void Main(){
		Console.WriteLine("Enter Dimanction :");
		int r=Convert.ToInt32(Console.ReadLine());
		int n;
		int [][]arr2d=new int[r][]; 
		for(int i=0;i<r;i++){
			Console.WriteLine("Enter row numbe:arr2d[{0}]:",i);
			n=Convert.ToInt32(Console.ReadLine());
			
				arr2d[i]=new int[n];
			
			
		}
		Console.WriteLine("\n");
		for(int i=0;i<arr2d.GetLength(0);i++){
			for(int j=0;j<arr2d[i].Length;j++){
				Console.Write("arr2d[{0}][{1}]:",i,j);
				arr2d[i][j]=Convert.ToInt32(Console.ReadLine());
				
	}
	Console.WriteLine();
	
}

	
}

	}
