static class Task5
{
    public static void Run()
    {
        Console.WriteLine("Задача 5. Подсчёт кукол Hello Kitty и Barbie doll в сумке.");
        string[] toys = { "Hello Kitty", "Ball", "Barbie doll", "Car", "Hello Kitty" };
        Console.WriteLine("Игрушки: " + string.Join(", ", toys));
        int count = 0;
        foreach (string toy in toys)
        {
            if (toy == "Hello Kitty" || toy == "Barbie doll")
                count++;
        }
        Console.WriteLine($"Кукол в сумке: {count}");
    }
}
