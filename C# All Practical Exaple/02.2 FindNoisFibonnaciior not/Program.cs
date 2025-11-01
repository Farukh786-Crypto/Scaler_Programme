
Console.WriteLine("Enter No -:");
int n = Convert.ToInt32(Console.ReadLine());
int f0 = 0;
int f1 = 1;
int f2 = 0;
int i=0;
for(;i<n;i++)
{
    f2 = f0 + f1;
    f0 = f1;
    f1 = f2;
}
if(f2==n)
{
    Console.WriteLine($"{f2} is Fibonacci No");
}
else
{
    Console.WriteLine($"{n} is not a Fibonacci number");
}
Console.ReadKey();