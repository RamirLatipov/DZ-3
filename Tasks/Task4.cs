enum Weekday
{
    Понедельник = 1, Вторник, Среда, Четверг, Пятница, Суббота, Воскресенье
}

static class Task4
{
    public static void Run()
    {
        Console.WriteLine("Задача 4. Название дня недели.");
        Console.Write("Введите номер дня недели от 1 до 7: ");
        if (int.TryParse(Console.ReadLine(), out int number) && number >= 1 && number <= 7)
            Console.WriteLine((Weekday)number);
        else
            Console.WriteLine("Нужен целый номер от 1 до 7.");
    }
}
