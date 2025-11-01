//	1
//	1	2	3
//	1	2	3	4



Console.WriteLine("Enter rows and colums");
string tokens = Console.ReadLine();  // or we can directly write string[] parts = Console.ReadLine().Split(' ');

string[] parts = tokens.Split(' ');

int rows = Convert.ToInt32(parts[0]);
int colums = Convert.ToInt32(parts[1]);

for (int i = 1; i <= rows; i++)
{
	for (int j = 1; j <=i; j++)
	{
        Console.Write(j+" ");
	}
    Console.WriteLine();
}

Console.ReadKey();