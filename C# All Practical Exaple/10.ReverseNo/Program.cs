// C# Program to Reverse a Number

Console.WriteLine("Enter a No = ");
int n = Convert.ToInt32(Console.ReadLine());

int rev = 0;

while (n!=0)
{
    
    rev = rev * 10 + n % 10;
    n = n / 10;
}
Console.WriteLine("Reverse of the Number is : {0}", rev);

Console.ReadKey();