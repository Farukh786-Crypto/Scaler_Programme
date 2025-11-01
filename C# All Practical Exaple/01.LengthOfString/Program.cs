string s1 = "Hello World";
Console.WriteLine($"The length of {s1} current string is {s1.Length}");
string s2 = "";
Console.WriteLine($"The length of {s2} second string is {s2.Length}");

// IndexOf: finds the index of a specified character or substring in the string

int index = s1.IndexOf("World");

string s3 = string.Empty; // how to assign empty

string subString = s1.Substring(3,7);

string upperCaseText = s1.ToUpper();

string replaceText = s1.Replace("World","Everyone");

char[] convertChar = s1.ToCharArray();
string trimmedText = s1.Trim(); // remove only one single character

Console.WriteLine("Get All Character");
string nameString = "Umarfarukh Shaikh";

for(int count = 0; count<nameString.Length;count++)
{
    Console.WriteLine(nameString[count]);
}

// Find array of strings
Console.WriteLine("Find array of strings");

string[] fileNames = { "img.jpg", "img2.jpg","d1.pdf","apple.pdf" }; 

foreach(string fileName in fileNames)
{
    if(fileName.EndsWith(".pdf"))
    {
        Console.WriteLine(fileName);
    }
    if (fileName.Contains("img.jpg"))
    {
        Console.WriteLine($"{fileName} is Present");
    }
    //else
    //{
    //    Console.WriteLine("FileName is not present");
    //}
}

Console.WriteLine("Find Character");


Console.ReadKey();