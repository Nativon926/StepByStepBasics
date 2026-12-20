using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepArrays
{
    internal class CountDuplicates
    {
        public static void Main()
        {
            int[] array1 = new int[] { 1, 4, 2, 4, 7, 1, 1, 9, 2, 3, 4, 1 };
            int[] simpleArray = new int[] { 1, 1, 1, 1 };
            int[] array2 = new int[] { 1, 2, 3, 1, 2, 3 };
            Console.WriteLine(CountDuplicatesMethod(array2));

        }

        public static int CountDuplicatesMethod(int[] list)
        {
            int count = 0;

            for(int i = 0; i < list.Length; i++)
            {
                // Check all indexes before i. *
                for (int j = 0; j < i; j++)
                {
                    if (list[i] == list[j])
                    {
                        count++;
                        break;
                    }
                }
            }
            return count;
        }
    }
}
