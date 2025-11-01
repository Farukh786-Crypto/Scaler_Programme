
Console.WriteLine("Some Random Numbers that are generated are :");
for (int i = 1; i < 10; i++)
{
    RandFunc();
}

static void RandFunc()
{
    Random rand = new Random();
    int n= rand.Next();
    Console.WriteLine(n);
    Console.ReadLine();
}


Console.ReadKey();