using System;

class array2
{
    public static void Main(string[] args)
    {
        int[,] a = new int[2, 3];

        a[0, 0] = 10;
        a[0, 1] = 11;
        a[0, 2] = 12;
        a[1, 0] = 13;
        a[1, 1] = 14;
        a[1, 2] = 15;

        Console.WriteLine("Total number of rows: " + a.GetLength(0));
        Console.WriteLine("Total number of columns: " + a.GetLength(1));
        Console.WriteLine("Total number of elements: " + a.Length);

        for (int i = 0; i < a.GetLength(0); i++)
        {
            for (int j = 0; j < a.GetLength(1); j++)
            {
                Console.WriteLine(a[i, j]);
            }
        }

        Console.ReadLine();
    }
}
