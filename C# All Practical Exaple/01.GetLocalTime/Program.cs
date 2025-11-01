
TimeZone timeZone = TimeZone.CurrentTimeZone;
DateTime localTime = timeZone.ToLocalTime(DateTime.Now);
Console.WriteLine("The Local Time :{0}",localTime);
Console.ReadKey();