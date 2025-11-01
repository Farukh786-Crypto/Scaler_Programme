
var numbers = new List<int> { 1,9,2,4,5,6,8 };

var ascendingNum = numbers.OrderBy(x=>x).ToList();

var descendingNum = numbers.OrderByDescending(x=>x).ToList();

Console.ReadKey();