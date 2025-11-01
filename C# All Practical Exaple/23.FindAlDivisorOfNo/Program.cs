
// 12 is nu then print all divisor here 1,2,3,4,6,12

Console.WriteLine("Enter a Number  =");
int n = Convert.ToInt32(Console.ReadLine());

List<int> SumDivisor = new List<int>();
for(int i=1;i<=n;i++)
{
    if(n%i==0)
    {
        SumDivisor.Add(i);
    }
}

Console.WriteLine($"All Divisor No are follows");
foreach(int i in SumDivisor)
{
    Console.WriteLine(i);
}

Console.ReadKey();