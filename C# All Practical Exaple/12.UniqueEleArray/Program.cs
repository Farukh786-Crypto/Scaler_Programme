Console.WriteLine("How many Element");
int ele = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[ele];

for (int i = 0; i < arr.Length; i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}

Console.WriteLine("Display Unique Element");
HashSet<int> set = new HashSet<int>();
for(int j=0;j<arr.Length;j++)
{
    if (!set.Contains(arr[j]))
    {
        set.Add(arr[j]);
    }
}

foreach (int unique in set)
{
    Console.WriteLine(unique);
}

Console.ReadKey();