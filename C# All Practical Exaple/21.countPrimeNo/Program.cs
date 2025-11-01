
int limit = 7;

for(int cnt=0,n=2;cnt<limit;n++)
{
    int i;
    for (i=2;i<n;i++)
    {
        if(n%i==0)
        {
            break;
        }
    }
    if(i==n)
    {
        Console.WriteLine(i);
        cnt++;
    }

}


Console.ReadKey();