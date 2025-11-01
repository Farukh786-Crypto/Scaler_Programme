// C# Program to Check if a Given Year is a Leap Year

LeapYear leapYear = new LeapYear();
leapYear.Leap();


class LeapYear
{
    public void Leap()
    {
        Console.WriteLine("Enter a year to check if it is a leap year:");
        int year = Convert.ToInt32(Console.ReadLine());
        // A year is a leap year if it is divisible by 4,
        // except for end-of-century years, which must be divisible by 400.
        if ((year % 4 == 0 && year % 100 != 0) || (year % 400 == 0))
        {
            Console.WriteLine($"{year} is a leap year.");
        }
        else
        {
            Console.WriteLine($"{year} is not a leap year.");
        }
        Console.ReadLine();
    }
}


