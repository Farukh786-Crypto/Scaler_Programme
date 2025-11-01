
StringDataStructure stringDataStructure = new StringDataStructure();
stringDataStructure.GetFirstCharacterUpper("hello world from csharp");
Console.ReadKey();

class StringDataStructure
{

    public void GetFirstCharacterUpper(string str)
    {
        string[] words = str.Split(' ');
        foreach (var word in words)
        {
            if(!string.IsNullOrWhiteSpace(word))
            {
                Console.WriteLine(word.Substring(0,1).ToUpper()+"");
            }
        }

    }

}



