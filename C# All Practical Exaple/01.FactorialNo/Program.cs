Console.WriteLine("Enter Factorial Number :");
int n = Int32.Parse(Console.ReadLine()!);
int ans = getFact(n);
Console.WriteLine($"Factorial is { ans }");
//int fact = 1;
//for (int i = 1; i <= n; i++)
//{
//    //Console.WriteLine(i);
//    fact = fact * i;
//}
//Console.WriteLine($"Factorial Number {fact}");



// solution 2 using Recursive Functions

static int getFact(int n)
{
    if (n == 0)
    {
        return 1;
    }
    else
    {
        int ans = n * getFact(n - 1);
        return ans;
    }
}


Console.ReadKey();