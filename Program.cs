using System;
using System.Collections.Generic;

namespace Candies
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Candy Colors separated by commas:");
            string input = Console.ReadLine();



            var count = new Dictionary<string, int>();
            
            string[] candies = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            foreach (string c in candies)
            {
                count[c] = count.GetValueOrDefault(c, 0) + 1;

            }

            foreach (var kv in count)
            {
                Console.WriteLine($"{kv.Key}: {kv.Value}");
            }

        }
    }
}