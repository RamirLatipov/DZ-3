static class Exercise41
{
    public static void Run()
    {
        Console.WriteLine("Упражнение 4.1. Дата по номеру дня в невисокосном году.");
        Console.Write("Введите номер дня от 1 до 365: ");
        if (int.TryParse(Console.ReadLine(), out int day) && day >= 1 && day <= 365)
            CalendarDay.Print(day);
        else
            Console.WriteLine("Ожидалось целое число от 1 до 365.");
    }
}
