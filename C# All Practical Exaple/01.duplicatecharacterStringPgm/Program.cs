//duplicate character in a string

using System.Text;

StringDataStructure stringDataStructure = new StringDataStructure();
// Find the duplicate characters in a string
var duplicates = stringDataStructure.GetDuplicatecharacter("google");
Console.WriteLine("Duplicate character is 'google' are "+duplicates);
Console.ReadKey();

class StringDataStructure
{
    // Find the duplicate characters in a string

    public StringBuilder GetDuplicatecharacter(string str)
    {
        StringBuilder sb = new StringBuilder();
        HashSet<char> hs = new HashSet<char>();

        foreach (var item in str)
        {
            if(!hs.Contains(char.ToLower(item)))
            {
                hs.Add(char.ToLower(item));
            }
            else if(sb.ToString().IndexOf(char.ToLower(item))== -1)
            {
                sb.Append(item);
            }
        }
        return sb;
    }

}
