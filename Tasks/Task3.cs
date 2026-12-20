static class Task3
{
    public static void Run()
    {
        Console.WriteLine("Задача 3. Выбор напитка по таблице.");
        Console.Write("Введите название категории на английском: ");
        string category = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
        string drink = category switch
        {
            "jabroni" => "Patron Tequila",
            "school counselor" => "Anything with Alcohol",
            "programmer" => "Hipster Craft Beer",
            "bike gang member" => "Moonshine",
            "politician" => "Your tax dollars",
            "rapper" => "Cristal",
            _ => "Beer"
        };
        Console.WriteLine(drink);
    }
}
