using System;

namespace task7 //завдання 1
{
    class Program
    {
        public static double Divide(int a, int b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("Ділення на нуль заборонено");
            }
            return (double)a / b;
        }

        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Спроба ділення 10 на 2:");
                double result1 = Divide(10, 2);
                Console.WriteLine($"Результат: {result1}");

                // для ділення на нуль
                Console.WriteLine("\nСпроба ділення 10 на 0:");
                double result2 = Divide(10, 0);
                Console.WriteLine($"Результат: {result2}"); 
            }
            catch (ArgumentException ex)
            {
                // Перехоплення винятку типу ArgumentException
                Console.WriteLine($"\nСталася помилка: {ex.Message}");
            }
            catch (Exception ex)
            {
                // Перехоплення будь-якого іншого винятку (як запасний варіант)
                Console.WriteLine($"\nВиникла неочікувана помилка: {ex.Message}");
            }
            Console.ReadLine();
        }
    }
}

