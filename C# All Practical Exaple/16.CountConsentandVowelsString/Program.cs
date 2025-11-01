Console.WriteLine("Enter String");
string str = Console.ReadLine();
int countVowels = 0;
int countConsonants = 0;
foreach (char ch in str)
{
    if(Char.IsLetter(ch) && ("aeiouAEIOU".IndexOf(ch)==-1))
    {
        Console.WriteLine("character is consonants");
        countConsonants++;
    }
    else
    {
        Console.WriteLine("character is vowels");
        countVowels++;
    }
}
Console.WriteLine("countVowels", countVowels);
Console.WriteLine("countConsonants", countConsonants);


Console.ReadKey();