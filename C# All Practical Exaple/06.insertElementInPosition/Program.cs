// insert one element 4 in pos 2

// prev arrar =1 2 3
// after add one element = 1 4 2 3   

// position always start with 1 and index start with 0 
// i.e  index = pos - 1;


Console.WriteLine("Enter Number of Element in an Array :");
int n = Convert.ToInt32(Console.ReadLine());
int[] arr1 = new int[n+1]; // one more element added so 

for (int i = 0; i < n; i++)
{
    arr1[i] =Convert.ToInt32(Console.ReadLine());
}

// Enter Position
Console.WriteLine("Please enter position to add element in an array");
int x= Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Enter element do you want to add :");
int ele = Convert.ToInt32(Console.ReadLine());

// shift element in an array after new element added

for(int i=n-1;i>=(x-1);i--) // n-1 represent second last position
{
    arr1[i + 1] = arr1[i];  // here i= i + 1 means next position
}
// add element in position by overright
arr1[x-1] = ele;


Console.WriteLine(" Display the array after insert element ");
for (int j = 0;j<arr1.Length;j++)
{
    Console.WriteLine(arr1[j]);
}
Console.ReadKey();