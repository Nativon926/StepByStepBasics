using System;

public class BiggestAndSmallest
{
    public static void Main()
    {
        Console.Write("Number of numbers? ");
        int count = Convert.ToInt32(Console.ReadLine());

        Console.Write("Number 1: ");
        int first = Convert.ToInt32(Console.ReadLine());
        int biggest = first;
        int smallest = first;

        for (int i = 2; i <= count; i++)
        {
            Console.Write($"Number {i}: ");
            int current = Convert.ToInt32(Console.ReadLine());

            if (current > biggest)
            {
                biggest = current;
            }
            if (current < smallest)
            {
                smallest = current;
            }
        }

        Console.WriteLine($"Biggest = {biggest}");
        Console.WriteLine($"Smallest = {smallest}");
    }
}
