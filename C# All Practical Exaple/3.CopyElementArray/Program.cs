using System.Transactions;

Console.WriteLine("Enter the Size of an Array");
int n = Convert.ToInt32(Console.ReadLine());

int[] arr1 = new int[n];

Console.WriteLine("Enter Element");
for (int i = 0; i < arr1.Length; i++)
{
    arr1[i] = Convert.ToInt32(Console.ReadLine());
}

// Disaply element
Console.WriteLine("Element in Array 1");
foreach (var item in arr1)
{
    Console.WriteLine(item);
}

// copy element of arr1 to arr2
Console.WriteLine("Enter the section of the first array that has to be Copied ");
int m = Convert.ToInt32(Console.ReadLine());

if (m <= n)
{
    int[] arr2 = new int[m];
    Console.WriteLine("Enter Element");
    //for (int i = 0; i < arr2.Length; i++)
    //{
    //    arr2[i] = arr1[i];
    //}
    
    // use array.copy method
    Array.Copy(arr1, arr2, m);

    Console.WriteLine("Display arr2 method data");

    foreach (var item in arr2)
    {
        Console.WriteLine(item);
    }   
}
Console.ReadKey();