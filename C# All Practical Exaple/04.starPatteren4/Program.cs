//            *
//        *   *   *
//    *   *   *   *   *  
//*   *   *   *   *   *   *

// here rows are 4 and columns are 2(rows-1)
// print spaces also (i-1)

int n = 4;

for (int i = 1; i <= n; i++)
{
    // print spaces N-i 
    for (int space = 1; space <= (n - i); space++)
    {
        Console.Write(" ");
    }
    // print *  (2*i-1)
    for (int j = 1; j <= ((2* i) -1); j++)
    {
       
        Console.Write("* ");
    }
    // new line
    Console.WriteLine(" ");
}
Console.ReadKey();