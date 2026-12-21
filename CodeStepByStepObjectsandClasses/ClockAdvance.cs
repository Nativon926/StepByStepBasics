namespace CodeStepByStepObjectsandClasses
    {
        internal class ClockAdvance
        {
            public static void Main()
            {
                ClockAdvance clock1 = new ClockAdvance(12, 00, "AM");
                ClockAdvance clock2 = new ClockAdvance(1, 1, "am");
                ClockAdvance clock3 = new ClockAdvance(1, 2, "am");

                Console.WriteLine();
                Console.WriteLine(clock1.ToString());
                clock1.Advance2(59);
                Console.WriteLine(clock1.ToString());


            }

            private int hour;
            private int minute;
            private string amPm;

            public ClockAdvance(int h, int m, string aP)
            {
                this.hour = h;
                this.minute = m;
                this.amPm = aP;
            }

            // read-only, 1-12
            public int Hour
            {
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
                if (this.ToString().Equals(clock2.ToString()))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }

            public void Advance2(int mins)
            {
                int total = 0;
                int currentHour = this.hour % 12;

                if (amPm.Equals("PM"))
                {
                    currentHour += 12;
                }

                total = (currentHour * 60) + this.minute;
                total = (total + mins) % 1440;

                int hour24 = total / 60;
                this.minute = total % 60;


                if (hour24 >= 12)
                {
                    amPm = "PM";
                }
                else
                {
                    amPm = "AM";
                }

                this.hour = hour24 % 12;
                if (this.hour == 0)
                {
                    this.hour = 12;
                }
            }

            public void Advance(int mins)
            {
                int bareHours = mins / 60;
                // int bareMinutes = mins % 60;

                this.minute = this.minute + mins;
                if (this.minute > 60)
                {
                    this.minute = this.minute - 61;
                    this.hour = this.hour + 1;
                }

                // this.minute = this.minute + bareMinutes;
                this.hour = this.hour + bareHours;

                // if (this.minute > 59)
                //{
                //    this.minute = (this.minute + bareMinutes) - 59;
                //   this.hour = this.hour + 1;
                //}

                if (this.hour > 12)
                {
                    this.hour = (this.hour + bareHours) - 12;
                    if (this.amPm.Equals("AM"))
                    {
                        this.amPm = "PM";
                    }
                    else
                    {
                        this.amPm = "AM";
                    }
                }

            }

        }
    }
