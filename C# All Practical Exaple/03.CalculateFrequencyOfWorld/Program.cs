// C# Program to Find the Frequency of “is” Word in a String

Console.WriteLine("Enter a String :");
string input = Console.ReadLine();
string ischeck = "is";
int count = 0;

if (string.IsNullOrEmpty(input))
{
    Console.WriteLine("Input cannot be empty.");
    return;
}
// check "is" present or not

//bool isWrdFound = input.IndexOf(ischeck) == -1? false : true;

//if (isWrdFound)
//{
int index = 0;
    while((index = input.IndexOf(ischeck,index))!=-1)
    {
        count++;
        index += ischeck.Length; // Move index forward to avoid counting the same occurrence again  
}
//}

Console.WriteLine($"Frequency is {ischeck} = {count}");

Console.ReadKey();