using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] names = new string[3];

            for (int i = 0; i < names.Length; i++)
            {
                Console.Write($"Enter name #{i + 1}: ");
                names[i] = Console.ReadLine();
            }
            Console.WriteLine("\n Character Details:");
            foreach (string name in names)
            {
                if (name.Length > 0)
                {
                    char firstChar = name[0];
                    char lastChar = name[name.Length - 1];

                    Console.WriteLine($"\nOriginal Name: {name}");
                    Console.WriteLine($"First Character: {firstChar}");
                    Console.WriteLine($"Last Character: {lastChar}");
                    Console.WriteLine($"Uppercase Name: {name.ToUpper()}");
                    Console.WriteLine($"Lowercase Name: {name.ToLower()}");
                }
                else
                {
                    Console.WriteLine("Name cannot be empty.");
                }

                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey();
            }
        }

        }
    }

