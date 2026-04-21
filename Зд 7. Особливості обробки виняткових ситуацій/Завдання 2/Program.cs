using System;

namespace task7_2   // Завдання 2
{
    class Program
    {
        static string GetGreeting(string name)
        {
            // Перевірка на null
            if (name == null)
            {
                throw new ArgumentNullException(nameof(name), "Ім'я не може бути null. Ви не ввели ім'я.");
            }

            return $"Привіт, {name}!";
        }

        static void Main(string[] args)
        {
            try
            {
                // Виклик методу з null для перевірки винятку
                string greeting = GetGreeting(null);
                Console.WriteLine(greeting);
            }
            catch (ArgumentNullException ex)
            // Перехоплення та обробка винятку
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

             catch (Exception ex)
            {
                // Загальний обробник для інших можливих винятків
                Console.WriteLine($"Невідома помилка: {ex.Message}");
            }
        }
    }
}
