//*
//*   *
//*   *   *
//*   *   * 

Console.WriteLine("Enter the Rows");
int rows = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Enter the Columns");
int columns = Convert.ToInt32(Console.ReadLine());


for (int i = 1; i <= rows; i++)
{
    for (int j = 1; j <= columns; j++)
    {
        if(j<=i)
        Console.Write("* ");
    }
    Console.WriteLine();
}

Console.ReadKey();