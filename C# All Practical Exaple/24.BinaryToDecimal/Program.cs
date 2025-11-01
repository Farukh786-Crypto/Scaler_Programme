// Binary to decimal

// 10101  =  find last digit * power of 2

Console.WriteLine("Enter No in Binary Format =");
int Num = Convert.ToInt32(Console.ReadLine());
int ans = 0, lastdigit;
int p=1; // a^0 is always 1
while(Num!=0)
{
    lastdigit = Num % 10;
    ans = ans + lastdigit * p;
    p = p * 2;
    Num = Num / 10;
}

Console.WriteLine($"Decimal No is {ans}");


Console.ReadKey();