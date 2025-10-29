using System;
using System.Collections.Generic;

public enum FuelType
{
    Gasoline,
    Diesel,
    Electric,
    Hybrid
}

public abstract class Vehicle
{
    public string Model { get; set; }
    public int Year { get; set; }
    public FuelType Fuel { get; set; }

    public Vehicle(string model, int year, FuelType fuel)
    {
        Model = model;
        Year = year;
        Fuel = fuel;
    }

    public abstract double CalculateFuelEfficiency();
    public abstract double GetMaximumSpeed();

    public double CalculateDistanceTraveled(double fuelConsumed)
    {
        return CalculateFuelEfficiency() * fuelConsumed;
    }
}

public class Car : Vehicle
{
    public Car(string model, int year, FuelType fuel) : base(model, year, fuel) { }

    public override double CalculateFuelEfficiency()
    {
        double baseEfficiency = 15.0;
        if (Year < 2010)
        {
            return baseEfficiency * 0.8;
        }
        return baseEfficiency;
    }

    public override double GetMaximumSpeed()
    {
        return 220.0;
    }
}

public class Truck : Vehicle
{
    public Truck(string model, int year, FuelType fuel) : base(model, year, fuel) { }

    public override double CalculateFuelEfficiency()
    {
        return 5.5;
    }

    public override double GetMaximumSpeed()
    {
        return 140.0;
    }
}

public class Motorcycle : Vehicle
{
    public Motorcycle(string model, int year, FuelType fuel) : base(model, year, fuel) { }

    public override double CalculateFuelEfficiency()
    {
        return 25.0;
    }

    public override double GetMaximumSpeed()
    {
        return 250.0;
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("--- Vehicle Hierarchy Demonstration ---");

        List<Vehicle> garage = new List<Vehicle>
        {
            new Car("Toyota Camry", 2021, FuelType.Hybrid),
            new Truck("Ford F-150", 2018, FuelType.Diesel),
            new Motorcycle("Harley-Davidson Sportster", 2022, FuelType.Gasoline),
            new Car("Honda Civic", 2008, FuelType.Gasoline)
        };

        foreach (var vehicle in garage)
        {
            Console.WriteLine("\n------------------------------------------");
            Console.WriteLine($"Vehicle Type: {vehicle.GetType().Name}");
            Console.WriteLine($"Model: {vehicle.Model} ({vehicle.Year})");
            Console.WriteLine($"Fuel Type: {vehicle.Fuel}");
            Console.WriteLine($"Maximum Speed: {vehicle.GetMaximumSpeed():F1} km/h");
            Console.WriteLine($"Fuel Efficiency: {vehicle.CalculateFuelEfficiency():F1} km/l");

            double fuelToUse = 10;
            double distance = vehicle.CalculateDistanceTraveled(fuelToUse);
            Console.WriteLine($"Distance travelled with {fuelToUse}L of fuel: {distance:F1} km");
        }

        Console.WriteLine("\n------------------------------------------");
        Console.WriteLine("Demonstration complete.");
    }
}