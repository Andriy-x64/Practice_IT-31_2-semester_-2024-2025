using System;
using System.Collections.Generic;

namespace task2
{
    // Узагальнений клас
    public class SequenceBuilder<T>
    {
        private List<T> items = new List<T>();

        // Метод для додавання елементів до колекції
        public void Add(T item)
        {
            items.Add(item);
        }

        // Повертає список усіх елементів
        public List<T> GetAll()
        {
            return new List<T>(items);
        }

        // Виводить усі елементи на екран
        public void PrintAll()
        {
            foreach (T item in items)
            {
                Console.WriteLine(item?.ToString());
            }
        }
    }

// Демонстрація використання
public class Program
{
        public static void Main()
        {
            // Створення об'єкта для типу int
            SequenceBuilder<int> intSequence = new SequenceBuilder<int>();
            intSequence.Add(19);
            intSequence.Add(1823);
            intSequence.Add(42);
            Console.WriteLine("\nПерелік цілих чисел:");
            intSequence.PrintAll();

            // Створення об'єкта для типу string
            SequenceBuilder<string> stringSequence = new SequenceBuilder<string>();
            stringSequence.Add("Перше");
            stringSequence.Add("Друге");
            stringSequence.Add("Hellou World");
            Console.WriteLine("\nПерелік слів:");
            stringSequence.PrintAll();
        
            Console.WriteLine();
    }
}


}