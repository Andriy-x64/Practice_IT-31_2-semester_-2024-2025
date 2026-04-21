using System;

namespace task4
{
    public class Vector2D<T>
    {
        public T X { get; set; }
        public T Y { get; set; }

        public Vector2D(T x, T y)
        {
            X = x;
            Y = y;
        }

        public override string ToString()
        {
            return $"({X}, {Y})";
        }
    }
    // Перевантаження оператора додавання
    public class Vector2D_int : Vector2D<int>
    {
        public Vector2D_int(int x, int y) : base(x, y) { }
        public static Vector2D_int operator +(Vector2D_int a, Vector2D_int b)
        {
            return new Vector2D_int(a.X + b.X, a.Y + b.Y);
        }
    }
    



    class Program
    {
        static void Main(string[] args)
        {
            var vector1 = new Vector2D_int(1, 2);
            var vector2 = new Vector2D_int(3, 4);
            var sumVector = vector1 + vector2;
            Console.WriteLine($"1 Вектор: {vector1}");
            Console.WriteLine($"2 Вектор: {vector2}");
            Console.WriteLine();
            Console.WriteLine($"Сума векторів: {sumVector}");
        }
    }
}