// C# Program to Count Number of Vowels and Consonants in a String

Console.WriteLine("Enter a String :");
string str = Console.ReadLine();

int consonantCount = 0;
int vowelsCount = 0;

for (int i = 0; i< str.Length;i++)
{
    if (char.IsLetter(str[i]) && "aeiouAEIOU".IndexOf(str[i]) == -1)
    {
        //Console.Write($"{str[i]} is  consonant\n");
        consonantCount ++;
    }
    else if (char.IsLetter(str[i]))
    {
        //Console.WriteLine($" {str[i]} is a vowel\n");
        vowelsCount++;
    }
}
Console.WriteLine($"consonantCount is {consonantCount}");
Console.WriteLine($"vowel is {vowelsCount}");

Console.ReadKey();