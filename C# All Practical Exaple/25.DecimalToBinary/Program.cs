// long division method

Console.WriteLine("Enter No=");
int n = Convert.ToInt32(Console.ReadLine());
int ans = 0;
int p = 1;
while(n!=0)
{
    ans = ans + (n % 2)*p;  // divide num by 2 so we get remainder
    p= p * 10;  // to get reverse number of binary digit
    n = n / 2;   // means half of nu Ex : 48/2 then next 24/2
}

Console.WriteLine($"binary number is {ans}");

Console.ReadKey();