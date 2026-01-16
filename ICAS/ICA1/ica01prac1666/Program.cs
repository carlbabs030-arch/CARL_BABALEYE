using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ica01prac1666
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rand = new Random();
            char choice;

            do
            {
                int value;
                value = GetValue("Enter the size of arry to generate between (10-100): ", 10, 100);

                int num = 0;
                int min = 0, max = 0;

                GetRange(out min, out max);

                int[] array = new int[value];

                GenerateArray(array, min, max);
                DisplayArray(array);

                // loop until valid in-range value is entered
                bool validInput = false;
                while (!validInput)
                {
                    Console.Write($"Enter a value to be searched ({min}-{max - 1}): ");

                    if (int.TryParse(Console.ReadLine(), out num))
                    {
                        if (num >= min && num < max)
                        {
                            validInput = true;
                        }
                        else
                        {
                            Console.WriteLine("Value outside the range of array values.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Enter an integer.");
                    }
                }

                int count = 0;

                // 🔴 ONLY FIX HERE: pass num, not count
                count = CountOccurrences(array, num);

                if (count == 0)
                {
                    Console.WriteLine($"Value {num} not found");
                }
                else
                {
                    Console.WriteLine($"Number of occurrences of {num} is {count}");
                }

                // ask for another run
                do
                {
                    Console.Write("Do you want another run? (y/n): ");
                    choice = Console.ReadKey().KeyChar;
                    Console.WriteLine();
                }
                while (choice != 'y' && choice != 'Y' && choice != 'n' && choice != 'N');

            } while (choice == 'y' || choice == 'Y');
        }

        // --------------------------------------------------

        static private int GetValue(string msg, int min, int max)
        {
            bool bvalid = false;
            int value = 0;

            while (!bvalid)
            {
                Console.Write(msg);

                if (int.TryParse(Console.ReadLine(), out value))
                {
                    if (value < min)
                    {
                        Console.WriteLine("The size can not be less than min!");
                    }
                    else if (value > max)
                    {
                        Console.WriteLine("The size can not be greater than the maximum");
                    }
                    else
                    {
                        bvalid = true;
                    }
                }
                else
                {
                    Console.WriteLine("Not a valid value, Enter a valid integer.");
                }
            }
            return value;
        }

        // --------------------------------------------------

        static private void GetRange(out int min, out int max)
        {
            while (true)
            {
                min = GetValue("Enter the lower limit(0-100): ", 0, 100);
                max = GetValue("Enter the upper limit(0-100): ", 0, 100);

                if (max > min)
                {
                    return;
                }

                Console.WriteLine("Max cannot be less than or equal to min");
            }
        }

        // --------------------------------------------------

        static private int GenerateArray(int[] array, int min, int max)
        {
            Random random = new Random();

            for (int i = 0; i < array.Length; i++)
            {
                array[i] = random.Next(min, max);
            }

            return array.Length;
        }

        // --------------------------------------------------

        static private void DisplayArray(int[] array)
        {
            Console.WriteLine("Generated array:");

            for (int i = 0; i < array.Length; i++)
            {
                Console.Write(array[i]);

                if (i < array.Length - 1)
                {
                    Console.Write(", ");
                }
            }
            Console.WriteLine();
        }

        // --------------------------------------------------

        static private int CountOccurrences(int[] array, int count)
        {
            int value = 0;

            foreach (int item in array)
            {
                if (item == count)
                {
                    value++;
                }
            }
            return value;
        }
    }
}
