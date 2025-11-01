using System.Text;

FindUniqueCharacter findUniqueCharacter = new FindUniqueCharacter();
// find unique character in a string
var uniqueCharacter = findUniqueCharacter.GetUniqueCharacter("google");
Console.WriteLine(uniqueCharacter);
Console.ReadKey();

public class FindUniqueCharacter
{
    public StringBuilder GetUniqueCharacter(string str)
    {
        StringBuilder stringBuilder = new StringBuilder();
        HashSet<char> hashSet = new HashSet<char>();

        foreach (var item in str)
        {
            if(!hashSet.Contains(char.ToLower(item)))
            {
                hashSet.Add(char.ToLower(item));
                stringBuilder.Append(item);
            }
        }
        return stringBuilder;
    }

}















