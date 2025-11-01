Console.WriteLine("Enter the size of an Array");
int n = Convert.ToInt32(Console.ReadLine());

int[] arr = new int[n];
int max = 0;
int secondMax = 0;

Console.WriteLine("Enter Element");
for (int i = 0; i < arr.Length; i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}

// Find the second largest element in an array
foreach (var item in arr)
{
    if(item>max)
    {
        max = item;
        //secondMax = max;
    }
    else if (item != max)
    {
        secondMax = item;
    }

}

if(secondMax != 0)
{
    Console.WriteLine($"{secondMax} is maximum value");
}
else
{
    Console.WriteLine("Array is empty");
}

Console.WriteLine("Display element");
for (int i = 0; i < arr.Length; i++)
{
    Console.WriteLine(arr[i]);
}

Console.ReadKey();

