using System;
using Newtonsoft.Json;

namespace Project
{
    class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
    }

    class Program
    {
        public static void Main()
        {
            var person = new Person
            {
                Name = "Дмитро",
                Age = 23
            };

            string jsonString = JsonConvert.SerializeObject(person);

            Console.WriteLine(jsonString);
        }
    }
}