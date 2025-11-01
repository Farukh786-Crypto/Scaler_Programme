
// Declaring the jagged array
int[][] arr = new int[2][];

// initializing the array Elements

arr[0] = new int[] { 4,3,8,6 };
arr[1] = new int[] { 1,5,7 };

// Traversing the array elements

for(int i=0;i<arr.Length;i++)
{
    for(int j = 0; j < arr[i].Length;j++)
    {
        Console.Write(arr[i][j]+" ");
    }
    Console.WriteLine("");
}

Console.ReadKey();