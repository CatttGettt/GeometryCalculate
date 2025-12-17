using System;

namespace GeometryCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Расчет параметров круга и шара ===");
            CalculateCircleAndSphere();
            CalculateRectangle();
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

        static void CalculateRectangle()
        {
            Console.Write("Введите длину первой стороны: ");
            if (!double.TryParse(Console.ReadLine(), out double side1) || side1 <= 0)
            {
                Console.WriteLine("Некорректная длина первой стороны!");
                return;
            }

            Console.Write("Введите длину второй стороны: ");
            if (!double.TryParse(Console.ReadLine(), out double side2) || side2 <= 0)
            {
                Console.WriteLine("Некорректная длина второй стороны!");
                return;
            }

            // 1. Периметр прямоугольника
            double perimeter = 2 * (side1 + side2);
            Console.WriteLine($"Периметр прямоугольника: {perimeter:F2}");

            // 2. Площадь прямоугольника (новый функционал)
            double area = side1 * side2;
            Console.WriteLine($"Площадь прямоугольника: {area:F2}");
        }
    }
}