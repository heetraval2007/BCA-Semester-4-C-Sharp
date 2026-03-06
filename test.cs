using System;

class test {
    public static void Main(string[] args) {
        int[,] arr = new int[3, 3];

         Console.WriteLine("total elements of array is:-" arr.Length);          // Total elements (3×3 = 9)

        arr[0,0]=1;
        arr[0,1]=2;
        arr[0,2]=3;
        arr[1,0]=4;
        arr[1,1]=5;
        arr[1,2]=6;
        arr[2,0]=7;
        arr[2,1]=8;
        arr[2,2]=9;

        for(int row=0; row <arr.GetLength(0); row++)
        {
        	for(int colum=0; colum <arr.GetLength(1); colum++)
        	{
        		Console.WriteLine(arr[row , colum] + " ");
        	}
        }
        Console.WriteLine(" ");

    }
}
