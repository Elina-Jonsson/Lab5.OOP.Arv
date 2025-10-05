using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5.OOP.Arv
{
    // class representing a Crocodile, inheriting from the Animal base class
    internal class Crocodile : Animal
    {
        // Unique property for Crocodile indicating its claw size or information
        public string LongClaws { get; set; }

        // Constructor that calls the base Animal constructor and sets the longClaws property
        public Crocodile(string species, string name, int age, double weight, string color, int numberOfLegs, string longClaws) : base(species, name, age, weight, color, numberOfLegs) 
        {
            LongClaws = longClaws;

        }

        // Override the base PrintInfo method to include crocodile-specific details
        public override void PrintInfo()
        {
            // Call the base class method (from Animal) to print shared animal details
            base.PrintInfo();

            // Print crocodile-specific info
            Console.WriteLine($"Klor: {LongClaws}");        
            Console.WriteLine();
            Console.WriteLine("Lite mer info om Toby: ");

            // Call other methods that describe additional crocodile behavior
            DeathRoll();
            Eat();
            CanSwim();
            Console.WriteLine();
        }

        // Method specific to crocodiles that prints out how they kill prey
        public void DeathRoll() 
        {
            Console.WriteLine("Krokodiler kan döda sitt byte med hjälp av deathroll.");
        }

        // Override the Eat method to describe the crocodile's diet
        public override void Eat()
        {
            Console.WriteLine("Han är en köttätare");
        }

        // Override the MakeSound method to provide a custom crocodile sound
        public override void MakeSound()
        {
            Console.WriteLine($"Krokodilen {Name} gör ett läte som låter såhär: Grrrr!");
        }

        // Override the CanSwim method with crocodile-specific swimming description
        public override void CanSwim()
        {
            Console.WriteLine("Han är en bra simmare pga sin långa och muskulösa svans");
        }
    }
}
