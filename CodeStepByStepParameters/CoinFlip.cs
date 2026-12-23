using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepParameters
{
    internal class CoinFlip
    {
        public static void Main()
        {
            CoinFlipMethod(0, 'T');
        }

        public static void CoinFlipMethod(int k, char side)
        {
            var rand = new Random();
            int sideCount = 0;
            int sideInt = 0;
            char result = ' ';

            if(k == 0)
            {
                Console.WriteLine("You got {0} 0 times in a row!", side);
                return;
            }

            if(k < 0)
            {
                Console.Write("ERROR!");
                return;
            }

            if(side != 'T' && side != 'H')
            {
                Console.Write("ERROR!");
                return;
            }

            while(sideCount < k)
            {
                sideInt = rand.Next(2);

                // sideInt is the number representation of heads or tails (could use unicode too, but may be confusing)
                if(sideInt == 0)
                {
                    // 0 means heads
                    result = 'H';
                }
                if (sideInt == 1)
                {
                    // 1 means tails
                    result = 'T';
                }

                Console.Write("{0} ", result);


                if(result == side)
                {
                    // a consecutive result has either started or been found.
                    sideCount++;
                    if(sideCount == k)
                    {
                        Console.WriteLine();
                        Console.Write("You got {0} {1} times in a row!", side, sideCount);
                        break;
                    }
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
