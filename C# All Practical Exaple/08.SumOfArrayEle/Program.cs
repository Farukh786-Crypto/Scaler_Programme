
Console.WriteLine("How many element in an Array ?");
int n = Convert.ToInt32(Console.ReadLine());

int[] arr = new int[n];

Console.WriteLine("Enter Element");
for(int i=0;i<n;i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}

Console.WriteLine("Sum of an array");
int sum = 0;
for (int i = 0; i < arr.Length; i++)
{
    sum = sum + arr[i];
}
Console.WriteLine($"Sum is {sum}");

//Console.WriteLine("Display Elements");
//for (int i = 0; i < n; i++)
//{
//    Console.WriteLine(arr[i]);
//}


Console.ReadKey();