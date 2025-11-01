// C# Program to Check Whether a Given Number is Perfect Number
// A perfect number is a positive integer that is equal to the sum of its proper divisors.
// Ex 6  = 1 + 2 +3 = 6

Console.WriteLine("Enter the Number =");
int n = Int32.Parse(Console.ReadLine());
int sum = 0;
for (int i = 1; i < n; i++)
{
    if (n % i == 0)
    {
        sum = sum + i;
    }
}
if (sum == n)
{
    Console.WriteLine($"{n} is perfect No");
}
else
{

    Console.WriteLine($"{n} is not Perfect No");
}
Console.ReadKey();
