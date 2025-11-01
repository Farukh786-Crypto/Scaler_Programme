

StringDataStructure stringDataStructure = new StringDataStructure();
stringDataStructure.GetAllPossible("abc");
Console.ReadKey();

class StringDataStructure
{
    public void GetAllPossible(string str)
    {
        if(!string.IsNullOrEmpty(str))
        {
            for (int i = 1; i < str.Length; i++)
            {
                for (int j = 0; j <= str.Length-i; j++)
                {
                    Console.WriteLine(str.Substring(j,i));
                }
            }
            Console.ReadLine();
        }
    }
}
