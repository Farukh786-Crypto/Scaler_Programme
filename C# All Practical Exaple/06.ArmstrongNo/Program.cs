// C# Program to Check Armstrong Number
// An Armstrong number (also known as a narcissistic number) is a number that is equal to the sum of its own digits each raised to the power of the number of digits.
// Ex 153 = 1^3 + 5^3 + 3^3 = 153

Console.WriteLine("Enter the Number =");
int n = Int32.Parse(Console.ReadLine());
int rem , sum = 0 , temp = n;
while (n!=0) // until n get 0
{
    rem = n % 10; // get the last digit
    sum = sum + (rem * rem * rem); // add the cube of the digit to sum
    n = n / 10; // remove the last digit
}
if (temp == sum)
{
    Console.WriteLine($"{temp} is Armstrong No");
}
else
{
    Console.WriteLine($"{temp} is not Armstrong No");
}
