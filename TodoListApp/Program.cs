using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Работу выполнил: Строгецкий");

        Console.Write("Введите имя: ");
        string firstName = Console.ReadLine() ?? "";

        Console.Write("Введите фамилию: ");
        string lastName = Console.ReadLine() ?? "";

        Console.Write("Введите год рождения: ");
        int birthYear = int.Parse(Console.ReadLine() ?? "0");

        int age = DateTime.Now.Year - birthYear;
        Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст {age}");

        string[] todos = new string[2];
        int taskCount = 0;

        while (true)
        {
            Console.Write("> ");
            string input = (Console.ReadLine() ?? "").Trim();

            if (input == "exit")
            {
                break;
            }

            Console.WriteLine("Неизвестная команда. Введите help для списка команд.");
        }
    }
}