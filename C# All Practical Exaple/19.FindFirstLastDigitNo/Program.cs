
Console.WriteLine("Enter Number =");
int num = Convert.ToInt32(Console.ReadLine());

int firstDigit = 0, lastDigit = 0 , rem=0;

lastDigit = num%10;

while(num!=0)
{
    rem = num%10;
    num = num / 10;
}

firstDigit = rem;

Console.WriteLine($"First Digit {firstDigit}");
Console.WriteLine($"Last Digit {lastDigit}");


// solution 2 : find last digit

//while(num>10)
//{
//    num = num / 10;
//}
//firstDigit = num;
//Console.WriteLine($"First Digit {firstDigit}");

Console.ReadKey();