static class Task2
{
    public static void Run()
    {
        Console.WriteLine("Задача 2. Достоинство карты по номеру.");
        Console.Write("Введите номер карты от 6 до 14: ");
        try
        {
            int k = int.Parse(Console.ReadLine() ?? "");
            string[] cards = { "Шестёрка", "Семёрка", "Восьмёрка", "Девятка", "Десятка",
                               "Валет", "Дама", "Король", "Туз" };
            if (k < 6 || k > 14)
                throw new ArgumentOutOfRangeException(nameof(k));
            Console.WriteLine(cards[k - 6]);
        }
        catch (FormatException)
        {
            Console.WriteLine("Введите целое число.");
        }
        catch (Exception error) when (error is OverflowException or ArgumentOutOfRangeException)
        {
            Console.WriteLine("Номер карты должен быть от 6 до 14.");
        }
        finally
        {
            Console.WriteLine("Проверка карты завершена.");
        }
    }
}
