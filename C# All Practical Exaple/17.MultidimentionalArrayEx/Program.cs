//int[,] → multidimensional, all rows have equal columns.
//int[][] → jagged, each row can have different columns.

Console.WriteLine("How many rows or column you want ?");
int count = Convert.ToInt32(Console.ReadLine());

// create 2 d array
int[,] arr = new int[count,count];

for (int i = 0; i < count; i++)
{
	for (int j = 0; j < count; j++)
	{
        Console.Write($"Element [{i},{j}]= ");
		arr[i, j] = Convert.ToInt32(Console.ReadLine());
	}
}

Console.WriteLine("Display Elements in matrix Format");
for(int i=0;i<count;i++)
{
	for(int j=0;j<count;j++)
	{
		Console.Write(arr[i,j]+"\t");
	}
    Console.WriteLine();
}


Console.ReadKey();