// Aggregate 

var numbers = new List<int> { 1,2,3,4,5,6,7 };

var aggregateNum = numbers.Aggregate((accum,num)=>accum+num); // 28

Console.ReadKey();