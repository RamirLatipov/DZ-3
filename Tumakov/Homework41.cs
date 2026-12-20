static class Homework41
{
    public static void Run()
    {
        Console.WriteLine("Домашнее задание 4.1. Дата с учётом високосного года.");
        Console.Write("Введите год: ");
        if (!int.TryParse(Console.ReadLine(), out int year) || year < 1)
        {
            Console.WriteLine("Год должен быть положительным целым числом.");
            return;
        }

        bool leap = year % 400 == 0 || (year % 4 == 0 && year % 100 != 0);
        try
        {
            int day = CalendarDay.ReadDay(leap);
            CalendarDay.Print(day, leap);
        }
        catch (ArgumentOutOfRangeException error)
        {
            Console.WriteLine(error.Message);
        }
    }
}
