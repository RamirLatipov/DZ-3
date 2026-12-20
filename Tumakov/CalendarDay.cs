static class CalendarDay
{
    public static void Print(int day, bool leap = false)
    {
        int[] lengths = { 31, leap ? 29 : 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
        string[] months = { "января", "февраля", "марта", "апреля", "мая", "июня",
                            "июля", "августа", "сентября", "октября", "ноября", "декабря" };
        int month = 0;
        while (day > lengths[month])
        {
            day -= lengths[month];
            month++;
        }
        Console.WriteLine($"{day} {months[month]}");
    }

    public static int ReadDay(bool leap = false)
    {
        int max = leap ? 366 : 365;
        Console.Write($"Введите номер дня от 1 до {max}: ");
        if (!int.TryParse(Console.ReadLine(), out int day) || day < 1 || day > max)
            throw new ArgumentOutOfRangeException(nameof(day), $"Номер дня должен быть целым числом от 1 до {max}.");
        return day;
    }
}
