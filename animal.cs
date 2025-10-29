using System;

// 1. The Base Class
public class Animal
{
    public void walk()
    {
        Console.WriteLine("The animal is walking.");
    }

    public void eat()
    {
        Console.WriteLine("The animal is eating.");
    }
}

// 2. Child Class of Animal: Dog
public class Dog : Animal
{
    public int NoOfLegs { get; set; }

    public void bark()
    {
        Console.WriteLine("The dog is barking: Woof! Woof!");
    }
}

// 3. Child Class of Animal: Bird
public class Bird : Animal
{
    public int NoOfWings { get; set; }

    public void fly()
    {
        Console.WriteLine("The bird is flying in the sky.");
    }
}

// 4. Child Class of Bird: Dove
public class Dove : Bird
{
    public string Color { get; set; }
}

// 5. Main Program to Demonstrate the Classes
public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("--- Testing the Dog class ---");
        Dog myDog = new Dog();
        myDog.NoOfLegs = 4;
        Console.WriteLine($"The dog has {myDog.NoOfLegs} legs.");
        myDog.bark();      // Dog's own method
        myDog.walk();      // Inherited from Animal
        myDog.eat();       // Inherited from Animal

        Console.WriteLine("\n-------------------------------");
        Console.WriteLine("--- Testing the Bird class ---");
        Bird myBird = new Bird();
        myBird.NoOfWings = 2;
        Console.WriteLine($"The bird has {myBird.NoOfWings} wings.");
        myBird.fly();      // Bird's own method
        myBird.walk();      // Inherited from Animal
        myBird.eat();       // Inherited from Animal

        Console.WriteLine("\n-------------------------------");
        Console.WriteLine("--- Testing the Dove class (inherits from Bird) ---");
        Dove myDove = new Dove();
        myDove.Color = "White";
        myDove.NoOfWings = 2; // Property from its parent (Bird)
        Console.WriteLine($"The dove is {myDove.Color} and has {myDove.NoOfWings} wings.");
        
        // The Dove class can access methods from all its parent classes
        myDove.fly();      // Inherited from Bird
        myDove.walk();      // Inherited from Animal (via Bird)
        myDove.eat();       // Inherited from Animal (via Bird)
    }
}