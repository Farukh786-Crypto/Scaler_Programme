
// distinct number from list using LINQ

var listNumbers = new List<int> { 1,2,2,4,5,6,6 };
var distinctNumbers = listNumbers.Distinct().ToList();

Console.ReadKey();