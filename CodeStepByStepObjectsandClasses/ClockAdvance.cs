using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepObjectsandClasses
{
    internal class ClockAdvance
    {
        public static void Main()
        {
            ClockAdvance clock1 = new ClockAdvance(1, 1, "am");
            ClockAdvance clock2 = new ClockAdvance(1, 1, "am");
            ClockAdvance clock3 = new ClockAdvance(1, 2, "am");

            Console.WriteLine(clock1.Equals(clock2));
            Console.WriteLine(clock1.Equals(clock3));

        }

        private int hour;
        private int minute;
        private string amPm;

        public ClockAdvance (int h, int m, string aP) {
            this.hour = h;
            this.minute = m;
            this.amPm = aP;
        }

        // read-only, 1-12
        public int Hour {
            get { return hour; }
        }

        // read-only 00-59
        public int Minute
        {
            get { return minute; }
        }

        // read-only AM or PM
        public string AmPm
        {
            get { return amPm; }
        }

        public override string ToString()
        {
            return hour.ToString("D2") + ":" + minute.ToString("D2") + " " + amPm.ToUpper();
        }

        public bool Equals(ClockAdvance clock2)
        {
            if(this.ToString().Equals(clock2.ToString()))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

    }
}
