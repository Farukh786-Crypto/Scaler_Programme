//Ananya and Bhavya are two loving sisters. They have many hobbies in common.
//    Singing is one such hobby.
//    They are wonderful singers. The sisters love to sing. But there is one sad problem.
//    When they sing at the same time, they do not coordinate very well, i.e. Ananya sings in high tones while
//    Kavya sings in low tones and when they sing at same time,
//    the resultant voice becomes sometimes awful to hear. Now to solve this issue,
//    they decided to sing at same tone when their performances overlap to give a heart-touching performance.
//    Ananya decided that she will start her performance at minutes and end at minutes from now,
//    while Bhavya decided to start her performance at minutes and end at minutes.
//    input : [2,5,4,6]
//    output : 1
//    explanation: Both of them sing together in the time interval [4,5].
//    Ananya and Bhavya are two loving sisters. They have many hobbies in common.


// solution Ananya start with 2->5 and Bhavya start with 4->6
// common is 4->5 i.e 1


int[] A = { 2,5,4,6 };

// Ananya
int A1 = A[0];
int A2 = A[1];

// Bhavya
int B1 = A[2];
int B2 = A[3];

// Find start common by find max

int commonStart = Math.Max(A1,B1);
int commonEnd  = Math.Min(A2,B2);

int commonsign =  commonEnd - commonStart;

Console.WriteLine($"They both sing common {commonsign} times");

Console.ReadKey();