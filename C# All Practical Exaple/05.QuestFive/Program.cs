// You are given an array of integers A  of size N  Return the difference between the maximum among all even numbers of 
// A  and the minimum among all odd numbers in A .

// input  
// A = [0,2,9]
// output  = -7

int[] A = { 2,3,5,1,100,99,50 };

int maxEven = int.MinValue ; // with min value
int minOdd = int.MaxValue; // started with largest value

for(int i=0;i<A.Length;i++)
{
    if (A[i]%2==0 && A[i]>maxEven)
    {
        maxEven = A[i];
    }
    if(A[i]%2==1 && A[i] < minOdd)
    {
        minOdd = A[i];
    }
}
int ans = maxEven - minOdd;
Console.WriteLine($"Output is {maxEven} - {minOdd} is : {ans}");

Console.ReadKey();