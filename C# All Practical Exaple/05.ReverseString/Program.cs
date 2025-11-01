// C# Program to Reverse a String without using Reverse Function

using System;

Console.WriteLine("Enter a String =");
string input = Console.ReadLine();
string rev = string.Empty;
if (!string.IsNullOrEmpty(input))
{
    string[] tokens = input.Length > 0 ? input.Split(' ') : Array.Empty<string>();
    for (int i = 0; i < tokens.Length; i++)
    {
        string stringToReverse = tokens[i];
        for(int j=stringToReverse.Length-1;j>=0;j--)
        {
            rev = rev + stringToReverse[j];
        }
        rev = rev + " ";
    }
    Console.WriteLine("Reversed String = " + rev);
}

Console.ReadKey();