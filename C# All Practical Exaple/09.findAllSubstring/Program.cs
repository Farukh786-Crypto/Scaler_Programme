// C# Program to Find All Substrings in a String

Console.WriteLine("Enter a string:");
string input = Console.ReadLine();

string[] a= new string[5];


for (int i = 1; i < input.Length; i++)
{
	for (int j = 0; j < input.Length-i; j++)
	{
		string substring = input.Substring(i,j);
        if (substring.Length > 0 && !a.Contains(substring))
        {
            a[j] = substring;
            Console.WriteLine(substring);
        }
    }
}


Console.ReadKey();