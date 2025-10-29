using System;
using System.Collections.Generic;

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
        List<Shape> shapes = new List<Shape>
        {
            new Circle { Radius = 10 },
            new Rectangle { Length = 15, Width = 7 },
            new Triangle { Base = 8, Height = 5 }
        };

        Console.WriteLine("Calculating Areas of Different Shapes:");
        Console.WriteLine("-------------------------------------");

        foreach (Shape shape in shapes)
        {
            double area = shape.CalculateArea();
            Console.WriteLine($"The area of the {shape.GetType().Name} is: {area:F2}");
        }
    }
}