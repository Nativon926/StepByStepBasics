using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepArrays
{
    internal class Banish
    {
        public static void Main()
        {
            int[] first = new int[] { 42, 3, 9, 42, 42, 0, 42, 9, 42, 42, 17, 8, 2222, 4, 9, 0, 1 };
            int[] second = new int[] { 42, 2222, 9 };
            int[] third = new int[] { 1, 2, 3, 4, 5 };
            int[] forth = new int[] { 2, 3 };

            BanishMethod(first, second);

            for (int i = 0; i < first.Length; i++)
            {
                Console.WriteLine(first[i]);
            }


        }

        public static void MoveLeft(int[] a)
        {
            for (int i = 0; i < a.Length - 1; i++)
            {
                a[i] = a[i + 1];
            }
        }

        public static void FindDuplicates(int[] a1, int[] a2)
        {
            for (int i = 0; i < a1.Length; i++)
            {
                for (int j = 0; j < a2.Length; j++)
                {
                    if (a1[i] == a2[j])
                    {
                        a1[i] = 0;
                    }
                }
            }
        }


        public static void BanishMethod(int[] a1, int[] a2)
        {
            int index = 0;
            for (int i = 0; i < a1.Length; i++)
            {
                bool shouldBanish = false;
                for(int j = 0; j < a2.Length; j++)
                {
                    if (a1[i] == a2[j])
                    {
                        shouldBanish = true;
                        break;
                    }
                }
                if(!shouldBanish)
                {
                    a1[index] = a1[i];
                    index++;
                }
            }

            while(index < a1.Length)
            {
                a1[index] = 0;
                index++;
            }
        }
    }
}
