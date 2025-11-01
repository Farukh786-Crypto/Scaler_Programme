using System.Text;

ReverseWordSent reverseWordSent = new ReverseWordSent();
var reversTring = reverseWordSent.GetReverseStringSent("My name is mukesh");
Console.WriteLine(reversTring);

Console.ReadKey();


class ReverseWordSent
{
    public string GetReverseStringSent(string str)
    {
        if(string.IsNullOrWhiteSpace(str))
        {
            return String.Empty;
        }

        string[] words = str.Split(' ');

        foreach (var item in words)
        {
            StringBuilder stringBuilder = new StringBuilder();
            for(int i=item.Length-1;i>=0;i--)
            {
                stringBuilder.Append(item[i]);
            }
            // reverse string replace with original string
            str = str.Replace(item, stringBuilder.ToString());
        }
        return str;
    }
}