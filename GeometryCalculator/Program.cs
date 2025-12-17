using System;

namespace GeometryCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Расчет длины окружности ===");
            CalculateCircumference();
        }

        static void CalculateCircumference()
        {
            Console.Write("Введите радиус: ");
            if (double.TryParse(Console.ReadLine(), out double radius) && radius > 0)
            {
                double circumference = 2 * Math.PI * radius;
                Console.WriteLine($"Длина окружности: {circumference:F2}");
            }
            else
            {
                Console.WriteLine("Некорректный радиус!");
            }
        }
    }
}