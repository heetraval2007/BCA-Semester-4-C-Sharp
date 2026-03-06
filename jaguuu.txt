using System;

class jagged
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter number of rows:-");
        int rr = Convert.ToInt32(Console.ReadLine());

        int[][] jag = new int[rr][];

        // Set column sizes
        for (int i = 0; i < rr; i++)
        {
            Console.Write("Enter number of columns:-");
            int cc = Convert.ToInt32(Console.ReadLine());
            jag[i] = new int[cc];
        }

        // Read values
        for (int v = 0; v < rr; v++)
        {
            for (int vv = 0; vv < jag[v].Length; vv++)
            {
                Console.Write("Enter value [v][vv]: ");
                jag[v][vv] = Convert.ToInt32(Console.ReadLine());
            }
        }

        // Display values
        Console.WriteLine("\nJagged Array:");
        for (int v = 0; v < rr; v++)
        {
            for (int vv = 0; vv < jag[v].Length; vv++)
            {
                Console.Write(jag[v][vv] + " ");
            }
            Console.WriteLine();
        }
    }
}
