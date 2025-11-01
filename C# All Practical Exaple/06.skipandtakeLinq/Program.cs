// skip() in linq it skip the specified number of elements in a sequence and then returns the remaining elements.
// take() in linq it returns a specified number of contiguous elements from the start of a sequence.


var firstList = new List<int> { 1, 2, 3, 4, 5 ,6,7};

var firstThree = firstList.Take(3).ToList(); // it will take first 3 elements from the list
var skipThree = firstList.Skip(3).ToList(); // it will skip first 3 elements from the list

Console.ReadKey();