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

        int age = 2026 - birthYear;

        Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст {age}");
    }
}