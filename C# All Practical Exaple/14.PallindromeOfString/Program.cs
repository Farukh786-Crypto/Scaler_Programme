// You have a string (A) and you have to return 1 if it is palindrome otherwise return 0.

using System.Text;

Console.WriteLine("Enter a String =:");
string str = Console.ReadLine();

int result = checkPallindrome(str);
if (result == 1)
{
    Console.WriteLine("string is Pallindrome");
}
else
{
    Console.WriteLine("string is not pallindrome");
}

int checkPallindrome(string str)
{
    string temp = str;
    StringBuilder stringBuilder = new StringBuilder();
    if (string.IsNullOrEmpty(str))
    {
        return 0;
    }
    for (int i = str.Length - 1; i >= 0; i--)
    {
        stringBuilder.Append(str[i]);
    }
    //Console.WriteLine(stringBuilder);
    if (temp == stringBuilder.ToString())
    {
        return 1;
    }
    return 0;
}


Console.ReadKey();