using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5.OOP.Arv
{
    // class representing a Bird, inheriting from the Animal base class
    internal class Bird : Animal
    {
        // Unique property for Bird indicating its wings type or information
        public string Wings { get; set; }

        // Constructor that calls the base Animal constructor and sets the wings property
        public Bird(string species, string name, int age, double weight, string color, int numberOfLegs, string wings) : base(species,name, age, weight, color, numberOfLegs)
        {
            Wings = wings;

        }

        // Override the PrintInfo method to include bird-specific details
        public override void PrintInfo()
        {
            // Call the base class method (from Animal) to print shared animal details
            base.PrintInfo();

            // Print bird-specific info
            Console.WriteLine($"Vingar: {Wings}");

            PrintBehavior();
            Console.WriteLine();
        }

        // A virtual method that prints behavior-related information about the bird.
        // Can be overridden by subclasses to customize what behaviors are shown.
        protected virtual void PrintBehavior()
        {
            Console.WriteLine();
            Console.WriteLine($"Lite mer info om {Name}:");

            // Call methods that describe bird-behavior 
            CanFly();
            Eat();
            CanSwim();
        }
        // Method specific to bird that prints out distance they can fly
        public virtual void CanFly()
        {
            Console.WriteLine("Han kan flyga 4 mil utan att vila.");
        }

        // Override the Eat method to describe the bird's diet
        public override void Eat()
        {
            Console.WriteLine("Han äter alger och växter.");
        }

        // Override the MakeSound method to provide a custom bird sound
        public override void MakeSound()
        {
            Console.WriteLine($"Fågeln {Name} gör ett läte som låter såhär: Kvitt kvitt!");
        }

        // Override the CanSwim method with bird-specific swimming description
        public override void CanSwim()
        {
            Console.WriteLine("Han är även en väldigt bra simmare pga hans simfötter.");
        }
    }
}
