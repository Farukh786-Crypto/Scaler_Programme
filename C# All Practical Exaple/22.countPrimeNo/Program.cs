// You will be given an integer n. You need to return the count of prime numbers less than or equal to n.
// Ex 1 : 19 = count is 8 i.e Primes <= 19 are 2, 3, 5, 7, 11, 13, 17, 19  
//  Ex 2: input 1 = count is 0 i.e There are no primes <= 1

Console.WriteLine("Enter N0:");
int n =Convert.ToInt32(Console.ReadLine());


int countNo = 0;
for (int i = 1; i <= n; i++)
{
    int count = 0;
    for (int j = 1; j <= n; j++)  // find range to i only
    {
        if(i%j==0)
        {
            count++;
        }
    }
    if(count==2)
    {
        countNo++;
        //Console.Write(i+" ");
    }
}
Console.WriteLine($"count is {countNo}");

