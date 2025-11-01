

DateTime currentTime = DateTime.Now;
Console.WriteLine("Current Date and Time: {0}", currentTime);
Console.WriteLine("Formatted Date: {MM-dd-yyyy}", currentTime);
Console.WriteLine("Formatted Time: {dd-MMM-yy}", currentTime);
Console.WriteLine("Formatted Date and Time: {0:dd/MM/yyyy HH:mm:ss}", currentTime);
Console.WriteLine(currentTime.ToString("yyyy-MM-dd"));
Console.WriteLine(currentTime.ToString("M/d/y"));
Console.WriteLine(currentTime.ToString("M/d/yyyy"));

Console.ReadKey();