using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Th_L.Act4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] names = new string[3];

                Console.WriteLine("=== Name Character Access ===");

                for (int i = 0; i < names.Length; i++)
                {
                    Console.Write($"Enter name #{i + 1}: ");
                    names[i] = Console.ReadLine().Trim();

                    while (names[i].Length == 0)
                    {
                        Console.Write("Name cannot be empty. Re-enter: ");
                        names[i] = Console.ReadLine().Trim();
                    }
                }

                Console.WriteLine("\n Character Details:");
                for (int i = 0; i < names.Length; i++)
                {
                    string name = names[i];
                    char firstChar = name[0];
                    char lastChar = name[name.Length - 1];

                    Console.WriteLine($"\nName #{i + 1}: {name}");
                    Console.WriteLine($" First Character: {firstChar} | Uppercase: {char.ToUpper(firstChar)}");
                    Console.WriteLine($" Last Character:  {lastChar} | Uppercase: {char.ToUpper(lastChar)}");
                }
            
        }

    }
}

