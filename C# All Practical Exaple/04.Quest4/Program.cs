//Write a program to input an integer A and another array B of N numbers from user and
//    print the count of elements of B such that B[i]%A is even. 
//    input= 
//    3
//    7
//    2 3 4 5 6 7 8 
//    output 5
//    Write a program to input an integer A and another array B of N numbers from user and


Console.WriteLine("Enter Value in A ");
int A = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("How many Element in an array of B");
int n = Convert.ToInt32(Console.ReadLine());
int cnt = 0;
//create Array of B
int[] B = new int[n];

Console.WriteLine("Enter Element");
for(int i=0;i<n;i++)
{
    B[i] = Convert.ToInt32(Console.ReadLine());
}

for(int j=0;j<n;j++)
{
    int x = B[j] % A;
    if (x%2==0)
    {
        cnt++; // count even no
    }
}
Console.WriteLine($"Count is {cnt}");






Console.ReadKey();