// C# Program to Reverse an Array

Console.WriteLine("Enter the size of an array");
int n= Convert.ToInt32(Console.ReadLine());
int[] intArray = new int[n];

Console.WriteLine("Enter element in an array");
for (int i = 0; i < intArray.Length; i++)
{
    intArray[i] =Convert.ToInt32(Console.ReadLine());
}

// Reverse the array
//intArray = intArray.Reverse().ToArray();
Console.WriteLine("Reverse array");
for (int i = intArray.Length-1; i >=0; i--)
{
    Console.WriteLine(intArray[i]);
}

Console.WriteLine("Display Element");
for (int i = 0; i < intArray.Length; i++)
{
    Console.WriteLine(intArray[i]);
}

Console.ReadKey();