using System;

namespace BasicLoops
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== C# Basic Loops ===\n");

            // 1. FOR LOOP
            Console.WriteLine("1. For Loop:");
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"   Iteration {i}");
            }

            // 2. WHILE LOOP
            Console.WriteLine("\n2. While Loop:");
            int count = 0;
            while (count < 5)
            {
                Console.WriteLine($"   Count: {count}");
                count++;
            }

            // 3. DO-WHILE LOOP
            Console.WriteLine("\n3. Do-While Loop:");
            int num = 0;
            do
            {
                Console.WriteLine($"   Number: {num}");
                num++;
            } while (num < 5);

            // 4. FOREACH LOOP
            Console.WriteLine("\n4. Foreach Loop:");
            string[] fruits = { "Apple", "Banana", "Orange", "Mango" };
            foreach (string fruit in fruits)
            {
                Console.WriteLine($"   Fruit: {fruit}");
            }

            // 5. NESTED LOOPS
            Console.WriteLine("\n5. Nested Loop (Multiplication Table):");
            for (int i = 1; i <= 3; i++)
            {
                for (int j = 1; j <= 3; j++)
                {
                    Console.Write($"   {i}x{j}={i * j}\t");
                }
                Console.WriteLine();
            }

            // 6. BREAK STATEMENT
            Console.WriteLine("\n6. Break Statement:");
            for (int i = 0; i < 10; i++)
            {
                if (i == 5)
                {
                    Console.WriteLine("   Breaking at i = 5");
                    break;
                }
                Console.WriteLine($"   i = {i}");
            }

            // 7. CONTINUE STATEMENT
            Console.WriteLine("\n7. Continue Statement:");
            for (int i = 0; i < 5; i++)
            {
                if (i == 2)
                {
                    Console.WriteLine("   Skipping i = 2");
                    continue;
                }
                Console.WriteLine($"   i = {i}");
            }

            // 8. INFINITE LOOP (commented out)
            Console.WriteLine("\n8. Infinite Loop (Example - commented out):");
            Console.WriteLine("   // while (true) { /* code */ }");
        }
    }
}