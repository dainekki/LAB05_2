using System;
namespace LAB05
{
    internal class CustomDate
    {
        private int year;
        private int month;
        private int day;
        private int GetDaysInMonth(int m)
        {

            if (m == 2)
            {
                return 28;
            }

            else if (m == 4 || m == 6 || m == 9 || m == 11)
            {
                return 30;
            }
            else
            {
                return 31;
            }
        }

        public int Year
        {
            get { return year; }
            set
            {
                if (value <= 0) throw new ArgumentException("Год должен быть больше 0");
                year = value;
            }
        }

        public int Month
        {
            get { return month; }
            set
            {
                if (value < 1 || value > 12) throw new ArgumentException("Месяц должен быть от 1 до 12");
                month = value;
            }
        }

        public int Day
        {
            get { return day; }
            set
            {
                if (value < 1 || value > GetDaysInMonth(month))
                    throw new ArgumentException($"В {month} месяце не может быть {value} дней");
                day = value;
            }
        }

        public CustomDate(int year, int month, int day)
        {
            Year = year;
            Month = month;
            Day = day;
        }   

        public int DaysToNewYear()
        {
            int TotalDays = GetDaysInMonth(month) - day;
            for (int i = month + 1; i <= 12; i++) 
            { 
                   TotalDays += GetDaysInMonth(i);
            }
            TotalDays += 1;
            return TotalDays;
        }

        public void PrintDate() 
        {
            Console.WriteLine($"Дата: {day:D2}.{month:D2}.{year}");
        }
    }
}
