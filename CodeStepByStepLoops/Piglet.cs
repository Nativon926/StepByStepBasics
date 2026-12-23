using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepLoops
{
    internal class Piglet
    {
        public static void Main()
        {
            var rand = new Random();
            var score = 0;
            var roll = 0;
            string response = "";
            bool play = true;

            Console.WriteLine("Welcome to Piglet!");

            roll = rand.Next(6);
            Console.WriteLine("You rolled a {0} !", roll);
            score += roll;

            while(roll != 1 && play)
            {
                Console.Write("Roll again? ");
                response = Console.ReadLine();
                if (response.Equals("yes"))
                {
                    play = true;
                }
                else
                {
                    play = false;
                    break;
                }
                roll = rand.Next(6);
                Console.WriteLine("You rolled a {0} !", roll);
                if(roll == 1)
                {
                    break;
                }
                score += roll;
            }
            Console.Write("You got {0} points.", score);
        }
    }
}
