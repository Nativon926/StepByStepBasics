using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepArrays
{
    internal class ComputeAverage
    {
        public static void Main()
        {
            int[] array1 = new int[] { 1, -2, 4, -4, 9, -6, 16, -8, 25, -10 };

            System.Console.WriteLine(ComputeAverageMethod(array1));
        }

        public static double ComputeAverageMethod(int[] a)
        {
            int sum = 0;

            for(int i = 0; i < a.Length; i++)
            {
                sum += a[i];
            }

            return (double)sum / a.Length;
        }
    }
}
