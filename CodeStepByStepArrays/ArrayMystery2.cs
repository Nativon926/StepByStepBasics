using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepArrays
{
    internal class ArrayMystery2
    {
        public static void Main(string[] args)
        {
            int[] list = {2, 2, 2, 2, 2};
            Mystery2(list);
            Console.WriteLine(string.Join(", ", list));
        }

        public static void Mystery2(int[] list)
        {
            // iterates through the list array except for the last index, that gets left alone
            for (int i = 0; i < list.Length - 1; i++)
            {
                if (i % 2 == 0)
                {
                    // even index, increment the value at that index
                    list[i]++;
                }
                else
                {
                    // odd index, decrement the value at that index
                    list[i]--;
                }
            }


        }
    }
}
