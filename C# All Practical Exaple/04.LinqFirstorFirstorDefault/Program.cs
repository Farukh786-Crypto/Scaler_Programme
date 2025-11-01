// First and FirstOrDefault are
// LINQ methods used to retrieve the first element of a sequence, but they handle the case where the sequence is empty differently.

var listNum = new List<int> { 1, 2, 3, 4, 5 };
var lstEmpty = new List<int>();

var firstnum = listNum.First();
//firstnum = lstEmpty.First();
// System.InvalidOperationException: 'Sequence contains no elements'

var firstOrDefaultNum = listNum.FirstOrDefault();
firstOrDefaultNum = lstEmpty.FirstOrDefault();


// Last and LastOrDefault are similar to First and FirstOrDefault, but they retrieve the last element of a sequence instead.

var lastNum = listNum.Last();

var lastOrDefaultNum = listNum.LastOrDefault();
var lastOrDefaultOrDefaultOrDefaultNum = lstEmpty.LastOrDefault();

Console.ReadKey();