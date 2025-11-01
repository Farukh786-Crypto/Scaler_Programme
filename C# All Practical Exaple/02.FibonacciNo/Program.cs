Console.WriteLine("Enter a Number  :");
int n = Int32.Parse(Console.ReadLine());

int f0 = 0, f1 = 1, f2 = 0;

for (int i = 0; i < n; i++)
{
    f2 = f0 + f1;
    Console.WriteLine(f2);
    f0 = f1;
    f1 = f2;
}
Console.ReadKey();
