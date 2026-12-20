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

            Date mar10 = new Date(3, 10);
            Console.WriteLine("Absolute day for " + mar10.ToString() + " is " + mar10.AbsoluteDay());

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

        public int AbsoluteDay()
        {
            // start at current day of month
            int totalDay = day;

            // go through and add the previous month's days to totalDay.
            for(int i = 1; i < month; i++)
            {
                if(i == 4 || i == 6 || i == 9 || i == 11)
                {
                    totalDay += 30;
                }
                else if(i == 2)
                {
                    totalDay += 28;
                }
                else
                {
                    totalDay += 31;
                }
            }

            return totalDay;
        }
    }
}
