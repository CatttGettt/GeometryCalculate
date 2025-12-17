using System;

namespace GeometryCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Расчет параметров круга ===");
            CalculateCircle();
        }

        static void CalculateCircle()
        {
            Console.Write("Введите радиус: ");
            if (double.TryParse(Console.ReadLine(), out double radius) && radius > 0)
            {
                // 1. Длина окружности (из предыдущего коммита)
                double circumference = 2 * Math.PI * radius;
                Console.WriteLine($"Длина окружности: {circumference:F2}");

                // 2. Площадь круга (новый функционал)
                double circleArea = Math.PI * Math.Pow(radius, 2);
                Console.WriteLine($"Площадь круга: {circleArea:F2}");
            }
            else
            {
                Console.WriteLine("Некорректный радиус!");
            }
        }
    }
}