// File: datatypes.cs
using System;

namespace BasicDataTypesExamples
{
    enum Color { Red, Green = 5, Blue }
    struct Point { public int X; public int Y; public override string ToString() => $"({X}, {Y})"; }

    class Program
    {
        static void Main()
        {
            // Integral signed
            sbyte sbyteVal = -100;
            short shortVal = -32000;
            int intVal = 123456789;
            long longVal = 1234567890123456789L;

            // Integral unsigned
            byte byteVal = 200;
            ushort ushortVal = 60000;
            uint uintVal = 3000000000u;
            ulong ulongVal = 12345678901234567890UL;

            // Floating point & high-precision
            float floatVal = 3.14F;
            double doubleVal = 2.718281828459045;
            decimal decimalVal = 79228162514264337593543950335M; // high precision money type

            // Other primitives
            char charVal = 'A';
            bool boolVal = true;
            string stringVal = "Hello, C#";
            object objectVal = new Point { X = 1, Y = 2 }; // boxed struct as object

            // Type inference and dynamic
            var inferredInt = 42;         // compile-time typed as int
            dynamic dyn = "dynamic string"; // runtime-dispatched

            // Nullable types
            int? nullableInt = null;
            nullableInt = 5;

            // Arrays and tuples
            int[] numbers = { 1, 2, 3, 4, 5 };
            (int, string) person = (30, "Alice");

            // Enum and struct usage
            Color favorite = Color.Blue;
            Point p = new Point { X = 10, Y = 20 };

            // Print values and some metadata
            Console.WriteLine("Integral signed:");
            Console.WriteLine($"sbyte: {sbyteVal}");
            Console.WriteLine($"short: {shortVal}");
            Console.WriteLine($"int: {intVal}");
            Console.WriteLine($"long: {longVal}");
            Console.WriteLine();

            Console.WriteLine("Integral unsigned:");
            Console.WriteLine($"byte: {byteVal}");
            Console.WriteLine($"ushort: {ushortVal}");
            Console.WriteLine($"uint: {uintVal}");
            Console.WriteLine($"ulong: {ulongVal}");
            Console.WriteLine();

            Console.WriteLine("Floating & decimal:");
            Console.WriteLine($"float: {floatVal}");
            Console.WriteLine($"double: {doubleVal}");
            Console.WriteLine($"decimal: {decimalVal}");
            Console.WriteLine();

            Console.WriteLine("Other primitives:");
            Console.WriteLine($"char: {charVal}");
            Console.WriteLine($"bool: {boolVal}");
            Console.WriteLine($"string: {stringVal}");
            Console.WriteLine($"object (Point boxed): {objectVal}");
            Console.WriteLine();

            Console.WriteLine("Inference, dynamic, nullable, collections:");
            Console.WriteLine($"var inferredInt: {inferredInt}");
            Console.WriteLine($"dynamic dyn: {dyn}");
            Console.WriteLine($"nullableInt: {nullableInt}");
            Console.WriteLine($"numbers[]: [{string.Join(", ", numbers)}]");
            Console.WriteLine($"tuple person: Age={person.Item1}, Name={person.Item2}");
            Console.WriteLine();

            Console.WriteLine("Enum & Struct:");
            Console.WriteLine($"enum Color favorite: {favorite} ({(int)favorite})");
            Console.WriteLine($"struct Point p: {p}");
            Console.WriteLine();

            // Min/Max examples
            Console.WriteLine("Ranges (some examples):");
            Console.WriteLine($"int: {int.MinValue} to {int.MaxValue}");
            Console.WriteLine($"double: {double.MinValue} to {double.MaxValue}");
            Console.WriteLine($"decimal: {decimal.MinValue} to {decimal.MaxValue}");
        }
    }
}