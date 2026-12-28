using System;

namespace LAB05
{
    internal class Program
    {
        static void Main(string[] args)
        {

          
            CustomDate date1 = new CustomDate(2025, 12, 31);
            Console.WriteLine("Создана дата date1");
            date1.PrintDate();

            Console.WriteLine($"\nЧтение свойств: Год = {date1.Year}, Месяц = {date1.Month}, День = {date1.Day}");

            CustomDate date2 = new CustomDate(2024, 2, 28);
            Console.WriteLine("\nСоздана дата date2:");
            date2.PrintDate();

            Console.WriteLine("\nИзменяем свойства date2 (Day = 15, Month = 5):");
            date2.Day = 15;
            date2.Month = 5;
            date2.PrintDate();

            Console.WriteLine($"От {date1.Day:D2}.{date1.Month:D2}.{date1.Year} до Нового года: {date1.DaysToNewYear()} дн.");
            Console.WriteLine($"От {date2.Day:D2}.{date2.Month:D2}.{date2.Year} до Нового года: {date2.DaysToNewYear()} дн.");


            try
            {
                date1.Month = 13;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка при изменении месяца: {ex.Message}");
            }

            try
            {
                date1.Year = -5;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка при изменении года: {ex.Message}");
            }

            try
            {
                CustomDate febDate = new CustomDate(2025, 2, 28);
                febDate.Day = 30;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка при изменении дня: {ex.Message}");
            }

            try
            {
                CustomDate invalidDate = new CustomDate(2025, 4, 31);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка при создании даты: {ex.Message}");
            }

        }
    }
}