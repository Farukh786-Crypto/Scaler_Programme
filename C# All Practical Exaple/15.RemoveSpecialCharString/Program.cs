using System.Text;

Console.WriteLine("Enter String =");
string str = Console.ReadLine();
StringBuilder stringBuilder = new StringBuilder();

if (str.StartsWith("*") || str.EndsWith("*"))
{
    str = str.Trim('*');  // trim remove single character so need to use '' here not string ""
}
stringBuilder.Append(str);
Console.WriteLine(stringBuilder);

    Console.ReadKey();