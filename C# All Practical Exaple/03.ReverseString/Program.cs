using System.Text;

ReverseStr reverseStr = new ReverseStr();
var reverseString = reverseStr.GetReverseString("My name is mukesh");
Console.WriteLine(reverseString);

Console.ReadKey();

class ReverseStr
{
    public StringBuilder GetReverseString(string str)
    {
        StringBuilder sb = new StringBuilder();

        if (string.IsNullOrWhiteSpace(str))
            return sb.Append(string.Empty);

        for(int i=str.Length-1;i>=0;i--)
        {
            sb.Append(str[i]);
        }

        return sb;
    }
}




