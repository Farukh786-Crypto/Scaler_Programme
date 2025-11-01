// create function who return number of occurence of element
// Ex [1,2,3,4,2,2]
// out  = [1,4,5] // in pos = 1,4,5 element 2 is occur

static int[] searchElements(int[] arr,int search)
{
    // int[] ret = new int[arr.Length]; // here we give arr.length but we dont know exactly how must time element duplicate so
    // traverse array to count how many time element duplicate and found array length here
    int count = 0;
    for(int i=0;i<arr.Length;i++)
    {
        if (arr[i]==search)
            count++;
    }

    int[] ret = new int[count];

    for (int i=0;i< ret.Length; i++)
    {
        if (arr[i]==search)
        {
            ret[i] = i;
        }
    }
    return ret;
}

Console.WriteLine("Enter how many element");
int n = Convert.ToInt32(Console.ReadLine()) ;

// create array of this size
int[] arr = new int[n];

Console.WriteLine("Enter Element");
for (int i = 0 ; i < n ; i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}

Console.WriteLine("Enter element do you want to search");
int search = Convert.ToInt32(Console.ReadLine());

int[] ans = searchElements(arr,search); // called function here
Console.WriteLine("get position of duplicate element");
for(int i=0;i<ans.Length;i++)
{
    Console.WriteLine(ans[i]);
}

Console.ReadKey();