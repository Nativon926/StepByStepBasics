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
            int[] array2 = new int[] {}
            Console.WriteLine(CountDuplicatesMethod(simpleArray));

        }

        public static int CountDuplicatesMethod(int[] list)
        {
            int count = 0;

            for(int i = 0; i < list.Length; i++)
            {
                for (int j = 1; j < list.Length; j++)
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
