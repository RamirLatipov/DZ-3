static class Exercise42
{
    public static void Run()
    {
        Console.WriteLine("Упражнение 4.2. Дата с проверкой номера дня.");
        try
        {
            int day = CalendarDay.ReadDay();
            CalendarDay.Print(day);
        }
        catch (ArgumentOutOfRangeException error)
        {
            Console.WriteLine(error.Message);
        }
    }
}
