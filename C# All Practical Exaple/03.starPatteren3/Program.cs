//1
//2   3
//4   5   6

Console.WriteLine("Enter Rows and Colums");
string[] parts = Console.ReadLine().Split(' ');

int rows = Convert.ToInt32(parts[0]);
int columns = Convert.ToInt32(parts[1]);
int cnt = 0;
for(int i=1;i<=rows;i++)
{
    for(int j=1;j<=i;j++)
    {
        cnt++;
        Console.Write(cnt+" ");
    }
    Console.WriteLine(" ");
}
Console.ReadKey();
    