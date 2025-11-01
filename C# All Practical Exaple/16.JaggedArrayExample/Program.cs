// create jagged Array Example

Console.WriteLine("Enter Rows");
int rows = Convert.ToInt32(Console.ReadLine());
int[][] arr = new int[rows][];
int colums = 0;

for(int i=0; i<rows;i++)
{
    Console.WriteLine($"Enter columns in {i} row");
    colums = Convert.ToInt32(Console.ReadLine());
    arr[i] = new int[colums];  // creating memory for ith row
    // take input in i th row

    for(int j=0;j<colums;j++)
    {
        arr[i][j] = Convert.ToInt32(Console.ReadLine());
    
    }
}
// Display Jagged Array
Console.WriteLine("\nJagged Array Elements:");
for (int i = 0; i < rows; i++)
{
    for (int j = 0; j < arr[i].Length; j++)
    {
        Console.Write($"arr[{i}][{j}] = {arr[i][j]}  ");
    }
}




Console.ReadKey();