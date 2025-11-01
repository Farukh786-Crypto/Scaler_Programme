// ask in interview
int i = 0;
for (; i <= 10; i++)
{
    if (i <= 7)
    {
        break; // jump out of the immediate loop
    }
}
Console.WriteLine($"value inside for loop of i is {i}"); // here we get i value 0

Console.ReadKey();