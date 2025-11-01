// In Exclusive OR we are getting unique element 
// same element is 0 i.e duplicate element  binary sum is 0
// 1 ^ 1 = 0
// 1 ^ 0 = 1
// 0 ^ 1 = 1
// 0 ^ 0 = 0



List<int> arr = new List<int>{ 2,8,1,5,7,1,2,7,5 };

Console.WriteLine(Solve(arr));

static int Solve(List<int> arr)
{
    int res = 0;
    for(int x=0;x<arr.Count;x++)
    {
        res = res ^ arr[x];
    }
    return res;
}


Console.ReadKey();