
int nDays, nYears, week , nMonths , DaysInWeek=7;

Console.WriteLine("Enter the number of days to convert into years, months, and days:");
nDays = Convert.ToInt32(Console.ReadLine());

nYears = nDays / 365;
week = nDays % 365  / DaysInWeek;
nDays = (nDays % 365 ) % 365;

Console.WriteLine("{0} is equivalent to {1} years , {2} Weeks and {3} days",nDays,nYears,week,nDays);

Console.ReadLine();