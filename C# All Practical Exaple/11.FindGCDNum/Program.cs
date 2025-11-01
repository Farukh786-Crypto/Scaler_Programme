Console.WriteLine("Enter a Numbers");
string[] tokens = Console.ReadLine().Split(' ');

int n1 = Convert.ToInt32(tokens[0]);
int n2 = Convert.ToInt32(tokens[1]);
int gcd = 1;

// 12 24 are two no so we need to find min of two number then we will check from 1 to min no i.e use Math.min for that

// option 1 :  instead of using Math.min we can also use below logic

//int smallest = 0;
//if(n1>n2)
//{
//    smallest = n2;
//}
//else
//{
//    smallest = n1;
//}

// option 2
// i<=n1 && i<=n2

for (int i = 1; i <= Math.Min(n1,n2); i++)
{
    if (n1 % i == 0 && n2 % i == 0) // both no should be divisible by i
        {
            gcd = i;  // here we get common divisor
        }
    }
Console.WriteLine("GCD of "+n1+" and "+n2+" is: "+gcd);

Console.ReadKey();