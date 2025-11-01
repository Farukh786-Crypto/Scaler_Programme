
StringDataStrcture stringDataStrcture = new StringDataStrcture();
int count = stringDataStrcture.GetCountWordString("Hello My Name is Farukh");
Console.WriteLine(count);
Console.ReadKey();

class StringDataStrcture
{
    public int GetCountWordString(string str)
    {
        if(string.IsNullOrWhiteSpace(str))
        {
            return 0;
        }

        string[] words = str.Split(' ');
        int wordCount = words.Length;

        return wordCount;

    }

}

