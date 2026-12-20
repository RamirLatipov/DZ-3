Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("1 — Возрастание последовательности");
Console.WriteLine("2 — Достоинство карты");
Console.WriteLine("3 — Напиток по таблице");
Console.WriteLine("4 — День недели");
Console.WriteLine("5 — Куклы в сумке");
Console.Write("Выберите задачу от 1 до 5: ");
switch (Console.ReadLine())
{
    case "1": Task1.Run(); break;
    case "2": Task2.Run(); break;
    case "3": Task3.Run(); break;
    case "4": Task4.Run(); break;
    case "5": Task5.Run(); break;
    default: Console.WriteLine("Такой задачи нет."); break;
}
