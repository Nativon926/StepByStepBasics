using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepObjectsandClasses
{
    public class MainClass
    {
        public static void Main()
        {
            int month = 8;
            int day = 5;
            int lastDay = 31;

            Date birthday = new Date(month, day);
            Console.WriteLine(birthday.ToString());
            Console.WriteLine(birthday.Day);
            Console.WriteLine(birthday.Month);
            Console.WriteLine(birthday.DaysInMonth());

            Date lastDayOfMonth = new Date(month, lastDay);
            lastDayOfMonth.NextDay();
            Console.WriteLine(lastDayOfMonth.ToString());
            

        }
    }
    internal class Date
    {
        private int month;
        private int day;

        // Constructs a new date representing the given month and day
        public Date(int m, int d)
        {
            this.month = m;
            this.day = d;
        }

        public int DaysInMonth()
        {
            if(month == 4 || month == 6 || month == 9 || month == 11)
            {
                return 30;
            }
            if(month == 2)
            {
                return 28;
            }
            else
            {
                return 31;
            }
        }

        public int Day
        {
            get { return day; }
        }

        public int Month
        {
            get { return month; }
        }

        public void NextDay()
        {
            if (day < DaysInMonth())
            {
                day++;
            }
            else
            {
                // Mod checks if the month is 12, and if so carry over to January. 
                month = (month % 12) + 1;
                day = 1;
            }
        }

        public override string ToString()
        {
            return month.ToString("D2") +"/" + day.ToString("D2");
        }
    }
}
