using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepParameters
{
    internal class FitnessGoal
    {
        public static void Main()
        {

        }

        public static void FitnessGoalMethod(int goal)
        {
            // Keeps track of the days up until the goal day to determine in
            // the user has increased their exercise duration the past inputted days.
            int daysInRow = 1;
            int minutes = 0; // The duration of the exercise in minutes
            int previousTotal = 0; // the previous period of exercise durations
            int currentTotal = 0; // the current period of exercise durations
            int totalDays = 0; // total days of exercise

            // Prompt the user for the days amount of exercise
            System.Console.Write("Minutes? ");
            minutes = Convert.ToInt32(Console.ReadLine()); // Convert input to int store into minutes
            totalDays++;  // Start day, may be useful for input validation in future.


            // Keep getting new 
            while (previousTotal >= currentTotal)
            {

                // If the daysInRow reach the goal day 
                // but the user hasn't met their goal to increase duration of exercise
                // reset the daysInRow count.
                if (daysInRow == 3 && previousTotal >= currentTotal)
                {
                    daysInRow = 0;
                    Console.WriteLine("Start Over.");
                }
                currentTotal = +minutes;
                Console.WriteLine("Great job!");

                minutes = Convert.ToInt32(Console.ReadLine());

                totalDays++;
                daysInRow++;


            }

            Console.WriteLine("Reached your goal in ");
        }
    }
}
