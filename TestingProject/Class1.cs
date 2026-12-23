using System;
using System.Collections.Generic;
using System.Text;

namespace TestingProject
{
    internal class Class1
    {
        public static void Main()
        {
            int x = 5;
            int y = 1;
            int z = 9;
            int w = y + 2;

            Surprise(x, y);
            x = Surprise(z, w);
            w++;
            z = Surprise(w, x);
            Surprise(y, z);
        }

        public static int Surprise(int y, int x)
        {
            x++;
            Console.WriteLine(x + " " + y);
            y--;
            return x;
        }
    }
    
}
