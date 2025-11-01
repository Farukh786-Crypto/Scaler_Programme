// Little Ponny is given an array, , of integers. In a particular operation, he can set any element of the array equal to
// He wants your help in finding out the minimum number of operations required such that
// the maximum element of the resulting array is

// Input = A = [1,2,3,3,5,100];
// B = 3;
// here he can make 5,100 as  -1 bcoz they are large than B = 3 so array is [1,2,3,3] = [1,2,3,3]  so now 3 is maximum here


// Input  = A = [1,2,3,99]
 // B = 99
 // potput =0 operation here 99 is already maximum element



using System.Text;

Console.WriteLine("How many elements do you want in an array :");
int n = Convert.ToInt32(Console.ReadLine());

int[] A = new int[n];
int countOp=0;

for (int i=0;i<n;i++)
{
    A[i] = Convert.ToInt32(Console.ReadLine());
}

Console.WriteLine("Enter Element");
int ele = Convert.ToInt32(Console.ReadLine());

Array.Sort(A);

List<int> temp = new List<int>();

for(int i=0;i<A.Length;i++)
{
    if (A[i]>ele)
    {
        countOp++;
    }
    else
    {
        temp.Add(A[i]);
    }
    Console.WriteLine($"Count is = {countOp}");
}
Console.WriteLine(temp.Count);



Console.WriteLine("Display Element of Temp");
for (int j = 0; j < temp.Count; j++)
{
    Console.WriteLine(temp[j]);
}

Console.ReadKey();
