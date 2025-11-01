string str = "Hello";

char[] chars = str.ToCharArray();

chars[0] = 'B'; // change first character

for(int i=0;i<chars.Length;i++)
{
    Console.WriteLine(chars[i]);
}

Console.ReadKey();