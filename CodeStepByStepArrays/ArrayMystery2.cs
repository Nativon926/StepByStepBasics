using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepArrays
{
    internal class ArrayMystery2
    {
        public static void Main(string[] args)
        {
            int[] list = {2, 4, 6};
            Mystery(list);
            Console.WriteLine(string.Join(", ", list));
        }

        public static void Mystery(int[] list)
        {
            for (int i = 1; i < list.Length; i++)
            {
                list[i] = list[i] + list[i - 1];
            }
        }

        public static void ArrayMysteryExam4(int[] a)
        {
            for(int i = 1; i < a.Length; i++) {
                a[i] = a[a.Length - 1 - i] - a[i - 1];
            }
            Console.WriteLine(a);
        }

        public static void ArrayMysteryExam5(int[] a)
        {
            for (int i = 1; i < a.Length - 1; i++)
            {
                a[i] = a[i - 1] + a[i + 1];
                if (a[i] % 2 == 0)
                {
                    a[i] = a[i] / 2;
                }
            }
            Console.WriteLine(a);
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
