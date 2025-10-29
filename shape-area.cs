using System;

public abstract class Shape
{
    public abstract double CalculateArea();
}

public class Circle : Shape
{
    public double Radius { get; set; }

    public override double CalculateArea()
    {
        return Math.PI * Radius * Radius;
    }
}

public class Rectangle : Shape
{
    public double Length { get; set; }
    public double Width { get; set; }

    public override double CalculateArea()
    {
        return Length * Width;
    }
}

public class Triangle : Shape
{
    public double Base { get; set; }
    public double Height { get; set; }

    public override double CalculateArea()
    {
        return 0.5 * Base * Height;
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Shape Area Calculator");
        Console.WriteLine("----------------------");

        while (true)
        {

            Console.WriteLine("\nSelect a shape to calculate its area:");
            Console.WriteLine("1. Circle");
            Console.WriteLine("2. Rectangle");
            Console.WriteLine("3. Triangle");
            Console.WriteLine("4. Exit");
            Console.Write("Enter your choice (1-4): ");

            string choice = Console.ReadLine();

            if (choice == "4")
            {
                Console.WriteLine("Exiting program. Goodbye!");
                break;
            }

            Shape shape = null; 

            switch (choice)
            {
                case "1":
                    shape = CreateCircle();
                    break;
                case "2":
                    shape = CreateRectangle();
                    break;
                case "3":
                    shape = CreateTriangle();
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }

            if (shape != null)
            {
                double area = shape.CalculateArea();
                Console.WriteLine($"\nThe area of the {shape.GetType().Name} is: {area:F2}");
            }
        }
    }

    private static Circle CreateCircle()
    {
        Console.Write("Enter the radius of the circle: ");
        double radius = GetPositiveDouble();
        if (radius == -1) return null;
        return new Circle { Radius = radius };
    }

    private static Rectangle CreateRectangle()
    {
        Console.Write("Enter the length of the rectangle: ");
        double length = GetPositiveDouble();
        if (length == -1) return null;

        Console.Write("Enter the width of the rectangle: ");
        double width = GetPositiveDouble();
        if (width == -1) return null;

        return new Rectangle { Length = length, Width = width };
    }

    private static Triangle CreateTriangle()
    {
        Console.Write("Enter the base of the triangle: ");
        double tBase = GetPositiveDouble();
        if (tBase == -1) return null;

        Console.Write("Enter the height of the triangle: ");
        double height = GetPositiveDouble();
        if (height == -1) return null;

        return new Triangle { Base = tBase, Height = height };
    }

     private static double GetPositiveDouble()
    {
        double value;
        while (!double.TryParse(Console.ReadLine(), out value) || value <= 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Invalid input. Please enter a positive number.");
            Console.ResetColor();
            Console.Write("Try again: ");
        }
        return value;
    }
}