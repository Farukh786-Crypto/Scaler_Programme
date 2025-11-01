
int i = 1;
while(i<=10)
{
    if(i==6)
    {
        i = 9; // i start with 9 now
        continue; // skipping the current iteration based upon certain condition
    }
    Console.WriteLine(i);
    i++;
}

Console.ReadKey();