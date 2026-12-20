static class Task1
{
    public static void Run()
    {
        Console.WriteLine("Задача 1. Проверка строгого возрастания последовательности.");
        Console.WriteLine("Введите 10 чисел через пробел:");
        string[] input = (Console.ReadLine() ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (input.Length != 10)
        {
            Console.WriteLine("Нужно ровно 10 чисел.");
            return;
        }

        decimal[] numbers = new decimal[10];
        for (int i = 0; i < numbers.Length; i++)
        {
            if (!decimal.TryParse(input[i].Replace(',', '.'), System.Globalization.NumberStyles.Float,
                                  System.Globalization.CultureInfo.InvariantCulture, out numbers[i]))
            {
                Console.WriteLine($"Ошибка ввода в позиции {i + 1}.");
                return;
            }
        }

        int position = 0;
        for (int i = 1; i < numbers.Length; i++)
        {
            if (numbers[i] <= numbers[i - 1])
            {
                position = i + 1;
                break;
            }
        }
        Console.WriteLine(position == 0
            ? "Последовательность строго возрастает."
            : $"Номер первого числа, нарушающего порядок: {position}");
    }
}
