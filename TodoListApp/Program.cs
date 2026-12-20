using System;
using System.Text;

class Program
{
    private const int InitialCapacity = 2;
    private const int GrowthFactor = 2;
    private const string DateFormat = "yyyy-MM-dd HH:mm";
    private const int PreviewLength = 30;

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

        string[] todos = new string[InitialCapacity];
        bool[] statuses = new bool[InitialCapacity];
        DateTime[] dates = new DateTime[InitialCapacity];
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
                PrintHelp();
            }
            else if (input == "profile")
            {
                PrintProfile(firstName, lastName, birthYear);
            }
            else if (input.StartsWith("add "))
            {
                AddTask(input, ref todos, ref statuses, ref dates, ref taskCount);
            }
            else if (input == "view")
            {
                ViewTasks(todos, statuses, dates, taskCount);
            }
            else if (input.StartsWith("done "))
            {
                MarkTaskDone(input, statuses, dates, taskCount);
            }
            else if (input.StartsWith("update "))
            {
                UpdateTask(input, todos, dates, taskCount);
            }
            else if (input.StartsWith("delete "))
            {
                DeleteTask(input, todos, statuses, dates, ref taskCount);
            }
            else
            {
                Console.WriteLine("Неизвестная команда. Введите help для списка команд.");
            }
        }
    }

static bool HasFlag(string input, string longFlag, char shortFlag)
    {
        string[] tokens = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        foreach (string token in tokens)
        {
            if (token == longFlag)
            {
                return true;
            }

            if (token.StartsWith("-") && !token.StartsWith("--"))
            {
                string flags = token.Replace("-", "");
                if (flags.Contains(shortFlag))
                {
                    return true;
                }
            }
        }

        return false;
    }

    static void PrintHelp()
    {
        Console.WriteLine("Доступные команды:");
        Console.WriteLine("  help                         - список команд");
        Console.WriteLine("  profile                      - данные пользователя");
        Console.WriteLine("  add \"текст\"                  - добавить задачу (однострочно)");
        Console.WriteLine("  add --multiline | -m         - добавить многострочную задачу (конец: ! end)");
        Console.WriteLine("  view [флаги]                 - таблица задач (-i/--index, -s/--status, -d/--update-date, -a/--all)");
        Console.WriteLine("  read <idx>                   - полный текст, статус и дата задачи");
        Console.WriteLine("  done <idx>                   - отметить задачу выполненной");
        Console.WriteLine("  update <idx> \"новый_текст\"   - обновить текст задачи");
        Console.WriteLine("  delete <idx>                 - удалить задачу по индексу");
        Console.WriteLine("  exit                         - выход из программы");
    }


    static void PrintProfile(string firstName, string lastName, int birthYear)
    {
        Console.WriteLine($"{firstName} {lastName}, {birthYear}");
    }

    static void EnsureCapacity(ref string[] todos, ref bool[] statuses, ref DateTime[] dates, int taskCount)
    {
        if (taskCount < todos.Length)
        {
            return;
        }

        int newCapacity = todos.Length * GrowthFactor;
        string[] newTodos = new string[newCapacity];
        bool[] newStatuses = new bool[newCapacity];
        DateTime[] newDates = new DateTime[newCapacity];

        for (int i = 0; i < todos.Length; i++)
        {
            newTodos[i] = todos[i];
            newStatuses[i] = statuses[i];
            newDates[i] = dates[i];
        }

        todos = newTodos;
        statuses = newStatuses;
        dates = newDates;
    }
    
static void AddTask(
        string input,
        ref string[] todos,
        ref bool[] statuses,
        ref DateTime[] dates,
        ref int taskCount)
    {
        string taskText;

        if (HasFlag(input, "--multiline", 'm'))
        {
            Console.WriteLine("Многострочный ввод. Завершите строкой: ! end");
            var builder = new StringBuilder();

            while (true)
            {
                Console.Write("> ");
                string? line = Console.ReadLine();
                if (line is null)
                {
                    break;
                }

                if (line.Trim() == "! end")
                {
                    break;
                }

                if (builder.Length > 0)
                {
                    builder.Append('\n');
                }

                builder.Append(line);
            }

            taskText = builder.ToString().Trim();
        }
        else
        {
            string[] parts = input.Split('"', StringSplitOptions.RemoveEmptyEntries);
            taskText = parts.Length >= 2 ? parts[1].Trim() : "";
        }

        if (string.IsNullOrWhiteSpace(taskText))
        {
            Console.WriteLine("Неверный формат. Используйте: add \"текст\" или add --multiline");
            return;
        }

        EnsureCapacity(ref todos, ref statuses, ref dates, taskCount);

        todos[taskCount] = taskText;
        statuses[taskCount] = false;
        dates[taskCount] = DateTime.Now;
        taskCount++;

        Console.WriteLine("Задача добавлена.");
    }

    static void ViewTasks(string[] todos, bool[] statuses, DateTime[] dates, int taskCount)
    {
        if (taskCount == 0)
        {
            Console.WriteLine("Задач пока нет.");
            return;
        }

        for (int i = 0; i < taskCount; i++)
        {
            string statusText = statuses[i] ? "сделано" : "не сделано";
            string dateText = dates[i].ToString(DateFormat);
            Console.WriteLine($"{i} {todos[i]} {statusText} {dateText}");
        }
    }

    static void MarkTaskDone(string input, bool[] statuses, DateTime[] dates, int taskCount)
    {
        string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 2 || !int.TryParse(parts[1], out int index))
        {
            Console.WriteLine("Неверный формат. Используйте: done <idx>");
            return;
        }

        if (index < 0 || index >= taskCount)
        {
            Console.WriteLine("Некорректный индекс задачи.");
            return;
        }

        statuses[index] = true;
        dates[index] = DateTime.Now;
        Console.WriteLine("Задача отмечена выполненной.");
    }

    static void UpdateTask(string input, string[] todos, DateTime[] dates, int taskCount)
    {
        string[] parts = input.Split('"', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length < 2)
        {
            Console.WriteLine("Неверный формат. Используйте: update <idx> \"new_text\"");
            return;
        }

        string[] prefixParts = parts[0].Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (prefixParts.Length != 2 || !int.TryParse(prefixParts[1], out int index))
        {
            Console.WriteLine("Неверный индекс задачи.");
            return;
        }

        if (index < 0 || index >= taskCount)
        {
            Console.WriteLine("Некорректный индекс задачи.");
            return;
        }

        string newText = parts[1].Trim();
        if (string.IsNullOrWhiteSpace(newText))
        {
            Console.WriteLine("Текст задачи не может быть пустым.");
            return;
        }

        todos[index] = newText;
        dates[index] = DateTime.Now;
        Console.WriteLine("Задача обновлена.");
    }

    static void DeleteTask(
        string input,
        string[] todos,
        bool[] statuses,
        DateTime[] dates,
        ref int taskCount)
    {
        string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 2 || !int.TryParse(parts[1], out int index))
        {
            Console.WriteLine("Неверный формат. Используйте: delete <idx>");
            return;
        }

        if (index < 0 || index >= taskCount)
        {
            Console.WriteLine("Некорректный индекс задачи.");
            return;
        }

        for (int i = index; i < taskCount - 1; i++)
        {
            todos[i] = todos[i + 1];
            statuses[i] = statuses[i + 1];
            dates[i] = dates[i + 1];
        }

        taskCount--;
        todos[taskCount] = string.Empty;
        statuses[taskCount] = false;
        dates[taskCount] = default;

        Console.WriteLine("Задача удалена.");
    }
}
