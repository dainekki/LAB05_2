using LAB05_2;
using System;

namespace LAB05_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Range range1 = new Range(2, 5);
                range1.PrintRange();

                Console.WriteLine($"range1.IsInside(2) = {range1.IsInside(2)}");
                Console.WriteLine($"range1.IsInside(4) = {range1.IsInside(4)}");
                Console.WriteLine($"range1.IsInside(5) = {range1.IsInside(5)}");
                Console.WriteLine();

                range1.A = 1;
                range1.B = 10;
                Console.WriteLine($"После изменения: A = {range1.A}, B = {range1.B}");
                range1.PrintRange();
                Console.WriteLine();

                Range range2 = new Range(0, 1);
                range2.PrintRange();
                Console.WriteLine($"range2.IsInside(0.5) = {range2.IsInside(0.5)}");
                Console.WriteLine();

                Console.WriteLine("Попытка установить A > B...");
                range1.A = 20;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            try
            {
                Console.WriteLine("Попытка создать интервал с A > B...");
                Range range3 = new Range(10, 5);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}
