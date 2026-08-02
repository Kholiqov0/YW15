try
{
    DateTime dt = new DateTime(2016, 8, 16, 3, 57, 32, 11);
    Console.WriteLine("year = " + dt.Year);
    Console.WriteLine("month = " + dt.Month);
    Console.WriteLine("day = " + dt.Day);
    Console.WriteLine("hour = " + dt.Hour);
    Console.WriteLine("minute = " + dt.Minute);
    Console.WriteLine("second = " + dt.Second);
    Console.WriteLine("millisecond = " + dt.Millisecond);
}
catch (Exception ex)
{
    Console.WriteLine("Date Error: " + ex.Message);
}