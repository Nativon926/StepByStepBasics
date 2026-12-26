using System;
using System.Collections.Generic;
using System.Text;

namespace CodeStepByStepStrings
{
    internal class AddCommasClass
    {
        public static void Main()
        {
            Console.Write(AddCommas("12345678"));
        }

        public static string AddCommas(string digits)
        {
            var result = new StringBuilder();
            int count = 0;

            for (int i = digits.Length - 1; i >= 0; i--)
            {
                if (count > 0 && count % 3 == 0)
                {
                    result.Insert(0, ',');
                }

                result.Insert(0, digits[i]);
                count++;
            }

            return result.ToString();
        }
    
    }
}
