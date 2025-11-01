
int money = 100;
int realMoney = shopping("Apples","Oranges",money);
Console.WriteLine(money);
Console.WriteLine(realMoney);

static int shopping(string iteam1, string iteam2,int money)
{
    int cost1 = 25;
    int cost2 = 60;
    Console.WriteLine("Bringing "+iteam1+" and "+ iteam2);
    return money - cost1 - cost2;
}



Console.ReadKey();