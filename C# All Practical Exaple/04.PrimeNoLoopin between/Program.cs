// C# Program to Print All the Prime Numbers between 1 to 10


//for (int i = 1; i <= 10; i++)
//{
//    Boolean is_divisor = false;
//    for (int j = 2; j < i; j++)
//    {
//        if (i % j == 0)
//        {
//            is_divisor = true;
//            break;
//        }
//    }
//    if (!is_divisor)
//    {
//        Console.WriteLine($"{i} is prime number");
//    }
//}

// Solution 2

// solution 1 : create func

// 12 = 1,2,3,4,6,12  these are common divisor of no 12
// here we check 1---> 3 | 4-->12  square root of n that why i*i we use here


Console.WriteLine("Enter Start No =");
int A = Int32.Parse(Console.ReadLine());

Console.WriteLine("Enter End Number =");
int B = Int32.Parse(Console.ReadLine());
printPrimNo(A, B);
bool isPrimeNoFunc(int n)
{
    for (int i = 2; (i * i) < n; i++)  // or you can write  for (int i = 2; i < n; i++) 
    {
        if ((n % i == 0))
        {
            return false;
        }
    }
    return true;
}
 
void printPrimNo(int A,int B)
{
    for (int i = A; i <= B; i++)
    {
        if (isPrimeNoFunc(i))
        {
            Console.WriteLine($"Prime No is {i}");
        }
    }
}


Console.ReadKey();