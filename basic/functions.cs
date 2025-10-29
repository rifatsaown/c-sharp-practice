using System;
using System.Collections.Generic;
using System.Linq;

namespace FunctionsExample
{
    public class FunctionExamples
    {
        // 1. Basic function with no parameters and no return value
        public void SimpleFunction()
        {
            Console.WriteLine("Hello from SimpleFunction");
        }

        // 2. Function with parameters
        public void Greet(string name)
        {
            Console.WriteLine($"Hello, {name}!");
        }

        // 3. Function with return value
        public int Add(int a, int b)
        {
            return a + b;
        }

        // 4. Function with multiple parameters and return value
        public double Calculate(double x, double y, char operation)
        {
            return operation switch
            {
                '+' => x + y,
                '-' => x - y,
                '*' => x * y,
                '/' => x / y,
                _ => 0
            };
        }

        // 5. Function with optional parameters
        public void PrintMessage(string message, int times = 1)
        {
            for (int i = 0; i < times; i++)
            {
                Console.WriteLine(message);
            }
        }

        // 6. Function with named parameters
        public void CreateUser(string firstName, string lastName, int age)
        {
            Console.WriteLine($"User: {firstName} {lastName}, Age: {age}");
        }

        // 7. Function with params keyword (variable number of arguments)
        public int Sum(params int[] numbers)
        {
            return numbers.Sum();
        }

        // 8. Function with out parameter
        public bool TryParse(string input, out int result)
        {
            return int.TryParse(input, out result);
        }

        // 9. Function with ref parameter
        public void Increment(ref int value)
        {
            value++;
        }

        // 10. Function with in parameter (read-only reference)
        public double CalculateArea(in double radius)
        {
            return Math.PI * radius * radius;
        }

        // 11. Static function
        public static void StaticMethod()
        {
            Console.WriteLine("This is a static method");
        }

        // 12. Expression-bodied function
        public int Multiply(int a, int b) => a * b;

        // 13. Local function (function inside a function)
        public int OuterFunction(int x)
        {
            int LocalFunction(int y)
            {
                return y * 2;
            }
            return LocalFunction(x) + 5;
        }

        // 14. Recursive function
        public int Factorial(int n)
        {
            if (n <= 1) return 1;
            return n * Factorial(n - 1);
        }

        // 15. Generic function
        public T GetDefault<T>()
        {
            return default(T);
        }

        // 16. Function with generic constraints
        public T FindMax<T>(T a, T b) where T : IComparable<T>
        {
            return a.CompareTo(b) > 0 ? a : b;
        }

        // 17. Async function
        public async Task<string> FetchDataAsync()
        {
            await Task.Delay(1000);
            return "Data fetched";
        }

        // 18. Extension method (must be in a static class)
        // Shown in separate static class below

        // 19. Lambda expression stored in a variable
        public Func<int, int, int> AddLambda = (a, b) => a + b;

        // 20. Action delegate (no return value)
        public Action<string> PrintAction = (msg) => Console.WriteLine(msg);

        // 21. Func delegate (with return value)
        public Func<int, int, int> MultiplyFunc = (a, b) => a * b;

        // 22. Method overloading
        public void Display(int value)
        {
            Console.WriteLine($"Integer: {value}");
        }

        public void Display(string value)
        {
            Console.WriteLine($"String: {value}");
        }

        public void Display(int value1, int value2)
        {
            Console.WriteLine($"Two integers: {value1}, {value2}");
        }

        // 23. Virtual method (can be overridden)
        public virtual void VirtualMethod()
        {
            Console.WriteLine("Base virtual method");
        }

        // 24. Abstract method (must be in abstract class)
        // See AbstractClass below
    }

    // Extension methods must be in a static class
    public static class StringExtensions
    {
        public static string Reverse(this string str)
        {
            char[] charArray = str.ToCharArray();
            Array.Reverse(charArray);
            return new string(charArray);
        }
    }

    // Abstract class with abstract method
    public abstract class AbstractClass
    {
        public abstract void AbstractMethod();
    }

    // Derived class implementing abstract method
    public class DerivedClass : FunctionExamples
    {
        // Override virtual method
        public override void VirtualMethod()
        {
            Console.WriteLine("Overridden virtual method");
        }
    }

    // Main program to demonstrate usage
    class Program
    {
        static void Main(string[] args)
        {
            var examples = new FunctionExamples();

            // Using various functions
            examples.SimpleFunction();
            examples.Greet("Alice");
            Console.WriteLine(examples.Add(5, 3));
            examples.PrintMessage("Hi", 3);
            Console.WriteLine(examples.Sum(1, 2, 3, 4, 5));

            // Using out parameter
            if (examples.TryParse("123", out int result))
            {
                Console.WriteLine($"Parsed: {result}");
            }

            // Using ref parameter
            int num = 10;
            examples.Increment(ref num);
            Console.WriteLine($"After increment: {num}");

            // Static method
            FunctionExamples.StaticMethod();

            // Extension method
            string text = "Hello";
            Console.WriteLine(text.Reverse());

            // Async method
            var data = examples.FetchDataAsync().Result;
            Console.WriteLine(data);
        }
    }
}