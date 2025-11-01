Console.WriteLine("Enter a String =");
string str  = Console.ReadLine();

if(!string.IsNullOrEmpty(str))
{
    str = str.ToLower();
    Console.WriteLine(str);
}

Console.ReadKey();