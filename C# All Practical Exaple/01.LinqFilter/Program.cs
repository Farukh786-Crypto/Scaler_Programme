// filtering with LINQ

var lstNum = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8 };

var evenNumbers = lstNum.Where(x=>x%2==0).ToList();
var oddNumbers = lstNum.Where(x=>x%2==1).ToList();


Console.ReadKey();