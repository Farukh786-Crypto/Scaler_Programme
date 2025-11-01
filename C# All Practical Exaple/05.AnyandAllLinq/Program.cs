// any in Linq get response in true or false if any one condition matches
// all in Linq get response in true or false if all condition matches


var firstList = new List<int> { 1, 2, 3, 4, 5 ,6,7};
var secondList = new List<int> { 1,3,7 };

var checkEvenNum = firstList.Any(a=>a%2==0); // true
var checkOdd = secondList.Any(a=>a%2==1);  // true


var checkAllEvenNum = firstList.All(a=>a%2==0); // false
var checkAllOdd = secondList.All(a=>a%2==1); // true i.e all are odd number

Console.ReadKey();