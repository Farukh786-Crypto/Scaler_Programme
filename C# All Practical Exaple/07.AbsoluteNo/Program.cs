// C# Program to Print the Absolute Value of a Number

// “Absolute value” means to remove any negative sign in front of a number,
// and to think of all numbers as positive (or zero).

Console.WriteLine("Enter Number =");
int n= Int32.Parse(Console.ReadLine()!);
int absoluteValue = n < 0 ? -n : n;
Console.WriteLine(  );

Console.ReadKey();
