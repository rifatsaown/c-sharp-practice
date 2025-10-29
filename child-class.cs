using System;

public class Inherit
{
    protected string str;

    public Inherit(string initialValue)
    {
        str = initialValue;
        Console.WriteLine("Inherit class constructor called.");
    }

    public void inheritmethod()
    {
        Console.WriteLine($"--- Inside inheritmethod ---");
        Console.WriteLine($"Accessing 'str' from Inherit class: {str}");
    }
}

public class InheritChild : Inherit
{
    public InheritChild(string initialValue) : base(initialValue)
    {
        Console.WriteLine("InheritChild class constructor called.");
        Console.WriteLine($"Accessing 'str' from InheritChild constructor: {str}");
    }

   
    public void inheritchildmethod()
    {
        Console.WriteLine($"\n--- Inside inheritchildmethod ---");
        Console.WriteLine($"This is a method in InheritChild.");
        Console.WriteLine($"It can also access 'str' from its parent: {str}");
    }
}

public class Child : InheritChild
{
    public Child(string initialValue) : base(initialValue)
    {
        Console.WriteLine("Child class constructor called.");
        Console.WriteLine($"Accessing 'str' from Child constructor: {str}");
    }

    public void ShowAllAccess()
    {
        Console.WriteLine($"\n--- Inside Child's ShowAllAccess method ---");
        Console.WriteLine("The Child class can access everything from its parents.");

        Console.WriteLine($"Accessing 'str' from the Inherit class: {str}");

        inheritmethod();

        inheritchildmethod();
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Creating an instance of the most derived class 'Child'...");
        Console.WriteLine("=====================================================");

        Child myChild = new Child("Hello from the top!");

        Console.WriteLine("\n=====================================================");
        Console.WriteLine("Now, calling methods from the Child object to show access...");
        Console.WriteLine("=====================================================");

        myChild.ShowAllAccess();
    }
}