
Console.WriteLine("Enter the size of an element");
int n = Convert.ToInt32(Console.ReadLine());

int[] arr = new int[n];

for (int i = 0; i < arr.Length; i++)
{
    arr[i] = Convert.ToInt32(Console.ReadLine());
}

Console.WriteLine("Enter the element to be searched");
int x = Convert.ToInt32(Console.ReadLine());


// solution 1 using LINQ

if (arr.Contains(x))
{
    Console.WriteLine($"Element is Found {x}");
}
else
{
    Console.WriteLine($"Element is Not Found {x}");
}


// solution 3 : using hashset

// Contains() is very fast, even for big arrays.
// No need to loop manually.

//HashSet<int> numbers = new HashSet<int>(arr); // here array store in hashset
//if(numbers.Contains(x))
//{
//    Console.WriteLine($"Element is Found {x}");
//}
//else
//{
//    Console.WriteLine($"Element is Not Found {x}");
//}



// Solution 2

//bool found = false;

//for (int i = 0; i < arr.Length; i++)
//{
//    if (arr[i]== x)
//    {
//        found = true;
//        break;
//    }
//}
//if(found==true)
//{
//    Console.WriteLine($"Element is Found {x}");
//}
//else
//{
//    Console.WriteLine($"Element is Not Found {x}");
//}



Console.ReadKey();