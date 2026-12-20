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
            else if (input == "help")
            {
                Console.WriteLine("Доступные команды:");
                Console.WriteLine("  help                 - список команд");
                Console.WriteLine("  profile              - данные пользователя");
                Console.WriteLine("  add \"текст задачи\"   - добавить задачу");
                Console.WriteLine("  view                 - показать задачи");
                Console.WriteLine("  exit                 - выход из программы");
            }
            else if (input == "profile")
            {
                Console.WriteLine($"{firstName} {lastName}, {birthYear}");
            }
            else if (input.StartsWith("add "))
            {
                string[] parts = input.Split('"', StringSplitOptions.RemoveEmptyEntries);
                string taskText = parts.Length >= 2 ? parts[1].Trim() : "";

                if (string.IsNullOrWhiteSpace(taskText))
                {
                    Console.WriteLine("Неверный формат. Используйте: add \"текст задачи\"");
                    continue;
                }

                if (taskCount >= todos.Length)
                {
                    string[] expanded = new string[todos.Length * 2];
                    for (int i = 0; i < todos.Length; i++)
                    {
                        expanded[i] = todos[i];
                    }
                    todos = expanded;
                }

                todos[taskCount] = taskText;
                taskCount++;
                Console.WriteLine("Задача добавлена.");
            }
            else if (input == "view")
            {
                bool hasTasks = false;
                for (int i = 0; i < taskCount; i++)
                {
                    if (!string.IsNullOrWhiteSpace(todos[i]))
                    {
                        Console.WriteLine($"{i + 1}. {todos[i]}");
                        hasTasks = true;
                    }
                }

                if (!hasTasks)
                {
                    Console.WriteLine("Задач пока нет.");
                }
            }
            else
            {
                Console.WriteLine("Неизвестная команда. Введите help для списка команд.");
            }
        }
    } 
}