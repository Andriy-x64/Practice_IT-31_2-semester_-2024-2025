using System;

namespace task3
{
	// Шаблонний клас
	public class KeyValue<T1, T2>
	{
		public T1 Key { get; set; }
		public T2 Value { get; set; }

		 // Конструктор
		public KeyValue(T1 key, T2 value)
		{
			Key = key;
			Value = value;
		}

		public void Print()
		{
			Console.WriteLine($"Ключ: {Key}, Значення: {Value}");
		}
	}
	
	
    class Program
    {
		static void Main(string[] args)
		{
			Console.WriteLine();
			var key_value1 = new KeyValue<string, int>("Вік", 39);
			key_value1.Print();
			Console.WriteLine();

			var key_value2= new KeyValue<int, string>(1, "Один");
			key_value2.Print(); 
			Console.WriteLine();
        }
    }
}

