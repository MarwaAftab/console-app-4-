using System;

class Animal
{
    // Virtual method (base class)
    public virtual void Speak()
    {
        Console.WriteLine("Animal makes a sound");
    }
}

class Dog : Animal
{
    // Overriding method (derived class)
    public override void Speak()
    {
        Console.WriteLine("Dog barks");
    }
}

class Cat : Animal
{
    // Overriding method (derived class)
    public override void Speak()
    {
        Console.WriteLine("Cat meows");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Base class reference, but different objects
        Animal a1 = new Dog();
        Animal a2 = new Cat();
        Animal a3 = new Animal();

        a1.Speak(); // Output: Dog barks
        a2.Speak(); // Output: Cat meows
        a3.Speak(); // Output: Animal makes a sound
    }
}
