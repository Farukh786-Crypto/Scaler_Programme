
using System.Text;

string str = "madam";
Console.WriteLine(str.ToLower().Trim());
string tempstring = str.ToLower().Trim();
StringBuilder stringBuilder = new StringBuilder();
for (int i = str.Length-1; i >=0; i--)
{
    stringBuilder.Append(str[i]);
}
if(tempstring == stringBuilder.ToString())
{
    Console.WriteLine($"{tempstring} is pallindrom string");
}
else
{
    Console.WriteLine($"{tempstring} is not pallindrom string");
}

Console.ReadKey();
