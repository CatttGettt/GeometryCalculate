using System;

namespace GeometryCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Расчет параметров круга и шара ===");
            CalculateCircleAndSphere();
        }

        static void CalculateCircleAndSphere()
        {
            Console.Write("Введите радиус: ");
            if (double.TryParse(Console.ReadLine(), out double radius) && radius > 0)
            {
                // 1. Длина окружности
                double circumference = 2 * Math.PI * radius;
                Console.WriteLine($"Длина окружности: {circumference:F2}");

                // 2. Площадь круга
                double circleArea = Math.PI * Math.Pow(radius, 2);
                Console.WriteLine($"Площадь круга: {circleArea:F2}");

                // 3. Объем шара (новый функционал)
                double sphereVolume = (4.0 / 3.0) * Math.PI * Math.Pow(radius, 3);
                Console.WriteLine($"Объем шара: {sphereVolume:F2}");
            }
            else
            {
                Console.WriteLine("Некорректный радиус!");
            }
        }
    }
}