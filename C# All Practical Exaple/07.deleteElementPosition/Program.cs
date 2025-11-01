Console.WriteLine("Enter Element in your Array");
int n = Convert.ToInt32(Console.ReadLine());

int[] arr = new int[n];
Console.WriteLine("Enter Element");
for (int i = 0; i < n; i++)
{
    arr[i] =Convert.ToInt32(Console.ReadLine());
}

// delete element in position
Console.WriteLine("Enter Position");
int pos = Convert.ToInt32(Console.ReadLine());

// pos is always index-1
for (int i = pos-1; i < (n-1); i++) // start with pos to end of array n-1 not n boz one lement delete so size becomes n-1
{
    arr[i]=arr[i+1];  // shift element to left side
}

Console.WriteLine("Display Element in an array");

for (int i = 0;i < n-1; i++) // to show n-1 end only 
{
    Console.WriteLine(arr[i]);
}


Console.ReadKey();