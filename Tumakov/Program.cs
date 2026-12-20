Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Тумаков. Глава 4");
Console.WriteLine("1 — Упражнение 4.1. Дата по номеру дня");
Console.WriteLine("2 — Упражнение 4.2. Проверка номера дня");
Console.WriteLine("3 — Домашнее задание 4.1. Учёт високосного года");
Console.Write("Выберите пункт от 1 до 3: ");
switch (Console.ReadLine())
{
    case "1": Exercise41.Run(); break;
    case "2": Exercise42.Run(); break;
    case "3": Homework41.Run(); break;
    default: Console.WriteLine("Такого пункта нет."); break;
}
