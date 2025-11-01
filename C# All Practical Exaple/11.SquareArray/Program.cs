using System.Collections.Concurrent;

Console.WriteLine("Enter how many elements");
int ele = Convert.ToInt32(Console.ReadLine());

//int[] arr = new int[ele];

Console.WriteLine("Enter Element");
Console.WriteLine("Enter elements (space separated):");
int[] arr = Console.ReadLine()
                   .Split(" ")
                   .Select(int.Parse)
                   .ToArray();

List<long> B = new List<long>();

for(int i=0;i<arr.Length;i++)
{
    long sqNum = arr[i] * arr[i];
    B.Add(sqNum);
}


Console.WriteLine($"Display Elements {arr.Length}");
for (int i = 0; i < arr.Length; i++)
{
    Console.WriteLine(arr[i]);
}

Console.WriteLine("Display Square Number od another Array");
for(int j=0;j<B.Count;j++)
{
    Console.WriteLine(B[j]);
}

Console.ReadKey();