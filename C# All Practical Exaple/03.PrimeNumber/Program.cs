Console.WriteLine("Enter No =");
int n = Int32.Parse(Console.ReadLine());

// solution 1 : create func

// 12 = 1,2,3,4,6,12  these are common divisor of no 12
// here we check 1---> 3 | 4-->12  square root of n that why i*i we use here
bool isPrimeNoFunc(int n)
{
    for (int i = 2; (i * i) < n; i++)  // or you can write  for (int i = 2; i < n; i++) 
    {
        if (n % i == 0)
        {
            return false;
        }
    }
    return true;
}

bool isPrime = isPrimeNoFunc(n);
if (isPrime)
{
    Console.WriteLine($"{n} is prime number");
}
else
{
    Console.WriteLine($"{n} is not prime number");
}






// solution 2 : using for loop and break statement

//int count = 0;
//for (int i = 1; i <= n; i++)
//{
//    if (n % i == 0)
//    {
//        count++;
//    }
//}
//if (count == 2)
//{
//    Console.WriteLine($"{n} is Prime No");
//}

// solution 2 : using while loop and break statement
// here if we find any divisor other than 1 and n then we can say that n is not prime no
// if we find that number is prime or not
//Es = found 5 is prime or not then loop start with
// 2 to 4 id we found any number which is divisor of 5 then we can say that 5 is not prime no



// 1 is always divisible so we start from 2
// no should be divisible by itself so we go till n-1


// solution 3 

//Boolean is_divisor = false;

//for (int i=2;i<n;i++)
//{
//    if (n % i == 0)
//    {
//        is_divisor = true;
//        break;
//    }
//}
//if (!is_divisor)
//{
//    Console.WriteLine($"{n} is prime number");
//}
//else
//{
//    Console.WriteLine($"{n} is not prime number");
//}






Console.ReadKey();
