using System;
class ary{
	//this is jagged array program
	public static void Main(String[] args){
		int [][]jary=new int[3][];

		//This is initialization of the colum..
		jary[0]=new int[1];
		jary[1]=new int[2];
		jary[2]=new int[3];

		//This is element initialization of jagged array..
		jary[0][0]=1;
		jary[1][0]=2;
		jary[1][1]=3;
		jary[2][0]=4;
		jary[2][1]=5;
		jary[2][2]=6;

		Console.WriteLine("Columnsize:-" + jary[0].Length);
		Console.WriteLine("Columnsize" + jary[1].Length);
		Console.WriteLine("Columnsize" + jary[2].Length);

	}
}