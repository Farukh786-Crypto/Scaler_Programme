// Find GCD of number using euclid's algorithm

Console.WriteLine("How many rows do you want to check TWo GCd No each");
int lines = Convert.ToInt32(Console.ReadLine());

for(int i=1;i<=lines;i++)
{
    Console.WriteLine("Enter two numbers");
    string[] parts = Console.ReadLine().Split(' ');
    int A = Convert.ToInt32(parts[0]);
    int B = Convert.ToInt32(parts[1]);
    int gcd = GCD(A,B);
    Console.WriteLine($"GCD of {A} and {B} is {gcd}");
}


static int GCD(int A,int B)
{
    while(A!=0)
    {
        int A_ = B % A;
        int B_ = A;
        A = A_;
        B = B_;
    }
    return B;
}

Console.ReadKey();