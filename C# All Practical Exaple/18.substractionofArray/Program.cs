Console.WriteLine("Enter rows and Column");
int n = Convert.ToInt32(Console.ReadLine());

int[,] arr = new int[n,n];
int[,] arr1 = new int[n,n];

Console.WriteLine("First Array");
for(int i=0;i<n;i++)
{
    for(int j=0;j<n;j++)
    {
        Console.WriteLine($"Enter arr[{i},{j}] = ");
        arr[i,j] = Convert.ToInt32(Console.ReadLine());
    }
}

Console.WriteLine("Second Array");
for (int i = 0; i < n; i++)
{
    for (int j = 0; j < n; j++)
    {
        Console.WriteLine($"Enter arr1[{i},{j}] = ");
        arr1[i, j] = Convert.ToInt32(Console.ReadLine());
    }
}

Console.WriteLine("Display 2d of First array");
for(int i=0;i<n;i++)
{
    for(int j=0;j<n;j++)
    {
        Console.Write(arr[i,j] + "\t");
    }
    Console.WriteLine();
}

Console.WriteLine("---------------------------------------------------------");

Console.WriteLine("Display 2d of second array ");
for (int i = 0; i < n; i++)
{
    for (int j = 0; j < n; j++)
    {
        Console.Write(arr[i, j] + "\t");
    }
    Console.WriteLine();
}

Console.WriteLine("----------------------------------------------------------------");
Console.WriteLine("Substraction of an array");
// create new array
int[,] c = new int[n, n];

// perform substraction here

//for (int i = 0; i < n; i++)
//{
//    for(int j = 0; j < n; j++)
//    {
//        c[i, j] = arr[i,j] - arr1[i,j];
//    }
//}

// Perform Addition here

for (int i = 0; i < n; i++)
{
    for (int j = 0; j < n; j++)
    {
        c[i, j] = arr[i, j] + arr1[i, j];
    }
}


Console.WriteLine("Display substraction array ");
for (int i = 0; i < n; i++)
{
    for (int j = 0; j < n; j++)
    {
        Console.Write(c[i, j] + "\t");
    }
    Console.WriteLine();
}


Console.ReadKey();