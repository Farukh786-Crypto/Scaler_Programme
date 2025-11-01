//Given an Array of integers B, and a target sum A.
//Check if there exists a pair (i, j) such that Bi + Bj = A and i!=j.
// Input
// A = 8   
// B = [3, 5, 1, 2, 1, 2]

// outpur = 1 (only one pair)

// solution 1
// one array for first element and another array for except this element pair with other i.e brute force 


Console.WriteLine("How many Elements");
int n = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[n];

Console.WriteLine("Enter Elements");
for(int i=0;i<n;i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}

Console.WriteLine("Display Elements");
for (int j = 0; j < arr.Length; j++)
{
    Console.WriteLine(arr[j]);
}

Console.WriteLine("Enter Target");
int target = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Showing pair");
// solution 1 Brute Force
//for(int i=0;i<=n-2;i++) // [2,3=n-4,4=n-3,5=n-2,6=n-1] // after n-1 we dont have next element  
//{
//    for(int j=i+1;j<n;j++)
//    {
//        if (arr[i] + arr[j]==target)
//        {
//            Console.WriteLine($"({i},{j})");
//        }
//    }
//}

// solution 2 : two pointer approach


// [1,2,5,7,8,9] // first do sorting
// i is start with 0 and j start with n-1

int x = 0;
int y = arr.Length - 1;

// perform sort
Array.Sort(arr);

while(x<y)
{
    if (arr[x] + arr[y]== target)
    {
        // found pair then x go forward and y  backwards
        x++; 
        y--;
        Console.WriteLine($"({x},{y})");
    }
    else if (arr[x] + arr[y] > target)
    {
        y--; // go to n-1 to n-1  i.e backwards
    }
    else
    {
        // here sum of pair is lower that target sum to x++ forward 
        x++;
    }
}


Console.ReadKey();