
Console.WriteLine("Enter first line");
string str1 = Console.ReadLine();

Console.WriteLine("Enter second Line");
string str2 = Console.ReadLine();

// split using space in between word
string[] words1 = str1.Split(' ');

foreach (var item in words1)
{
    Console.WriteLine(item);
}

// for line 2
string[] words2 = str2.Split(' ');

foreach (var item in words2)
{
    Console.WriteLine(item);
}

Console.ReadKey();