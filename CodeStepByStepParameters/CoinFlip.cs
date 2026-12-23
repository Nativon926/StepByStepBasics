using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepParameters
{
    internal class CoinFlip
    {
        public static void Main()
        {

        }

        public static void CoinFlip(int k, char side)
        {
            var rand = new Random();
            int sideCount = 0;
            int sideInt = 0;
            char result = ' ';

            while(sideCount < k)
            {
                sideInt = rand.Next(2);

                if(side == 0)
                {
                    // 0 means heads
                    result = 'H';
                }
                if (side == 1)
                {
                    // 1 means tails
                    result = 'T';
                }

                // Display the result next to the previous result, space inbetween. 
                Console.Write("{0} ", result);

                if(result == side)
                {
                    // a consecutive result has either started or been found.
                    sideCount++;
                }
                else
                {
                    // Reset the count since consecutive results failed.
                    sideCount = 0;
                }


            }
        }
    }
}
