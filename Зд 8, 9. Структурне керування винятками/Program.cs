using System;       //Завдання 8-9

class Divider
{
    private string inputA;
    private string inputB;

    public Divider(string a, string b)
    {
        inputA = a;
        inputB = b;
    }

    public double ParseAndDivide()
    {
        // Перевірка на null
        if (inputA == null || inputB == null)
        {
            throw new ArgumentNullException("Вхідні значення не можуть бути null.");
        }

        double a;
        double b;

        // Використовуємо TryParse для більш контрольованого перетворення
        if (!double.TryParse(inputA, out a))
        {
            throw new FormatException($"Некоректне значення для числа A: '{inputA}'. Очікується число.");
        }

        if (!double.TryParse(inputB, out b))
        {
            throw new FormatException($"Некоректне значення для числа B: '{inputB}'. Очікується число.");
        }

        if (b == 0)
            throw new DivideByZeroException("Спроба поділити на нуль.");

        return a / b;
    }
}

class Program
{
    // Метод, який демонструє поліморфну обробку Divider
  static void ProcessDivision(Divider divider)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8; // Для коректного відображення українських символів
        try
        {
            double result = divider.ParseAndDivide();
            Console.WriteLine($"Результат: {result}");
        }
        catch (FormatException ex) // Додано ex для виведення детального повідомлення
        {
            Console.WriteLine($"Помилка формату: {ex.Message}"); // Виводимо ex.Message
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Інша помилка: " + ex.Message);
        }

        Console.WriteLine(); // Для розділення результатів
    }

    static void Main()
    {
        // Створення об'єктів через конструктор — умова виконана
        Divider d1 = new Divider("abc", "2");  // FormatException
        Divider d2 = new Divider("10", "0");   // DivideByZeroException
        Divider d3 = new Divider("8", "2");    // Успішне ділення

        // Поліморфна обробка: один метод — багато об'єктів
        ProcessDivision(d1);
        ProcessDivision(d2);
        ProcessDivision(d3);

        Console.WriteLine("Програма завершила роботу.");
    }
}
