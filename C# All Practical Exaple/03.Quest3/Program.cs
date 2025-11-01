//A string having lowercase latin characters is considered special if it begins with some consecutive 
//'a's (atleast one) and then immediately contains some consecutive 'b's (atleast one) till the end (A string of the form 
//    "a...b..."  is special). 
//In other words, a string is special if it is a concatenation of two non-empty strings  and  such that  contains all 'a's and 
// contains all 'b's.Given a string , you have to tell it is special or not. 

// Note :  A special string must contain atleast one 'a' and atleast one 'b'.

// input 1 : A = "aab" 
// solution yes

// input 2: "axb"
// solution no

// input 2> "bb"
// solution  : no


Console.WriteLine("Enter String");
string str = Console.ReadLine();

List<char> chars = new List<char>(str);

int countA = 0;
int countB = 0;

for(int i=0;i< chars.Count;i++)
{
    if ((chars[i]) == 'a')
    {
        countA++;
    }
    else
        break;
}

for(int i=chars.Count-1;i>=0;i--)
{
    if ((chars[i]) == 'b')
    {
        countB++;
    }
    else
        break;
}

if(countA>0 && countB>0 && (countA + countB == chars.Count))
{
    Console.WriteLine("Yes");
}
else
{
    Console.WriteLine("No");
}

Console.ReadKey();
