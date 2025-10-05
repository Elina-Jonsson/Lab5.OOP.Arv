using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5.OOP.Arv
{
    // class representing a Snake, inheriting from the Animal base class
    internal class Snake : Animal
    {
        // Unique property for Snake indicating its poison type or information
        public string Posion {  get; set; }
        
        // Constructor that calls the base Animal constructor and sets the poison property
        public Snake(string species,string name, int age, double weight, string color,int numberOfLegs, string posion) : base(species, name, age, weight, color, numberOfLegs)
        {
            Posion = posion;

        }

        // Override the base PrintInfo method to include snake-specific details
        public override void PrintInfo()
        {
            // Call the base class method (from Animal) to print shared animal details
            base.PrintInfo();

            // Print snake-specific information
            Console.WriteLine($"Gift: {Posion}");    
            Console.WriteLine();
            Console.WriteLine($"Lite mer info om Bodil: ");

            // Call other methods that describe additional snake behavior
            CanSlither();
            Eat();
            CanSwim();
            Console.WriteLine();
        }
        
        // Method specific to snakes showing how they move
        public void CanSlither() 
        {
            Console.WriteLine("Hon slingrar sig fram.");
        }

        // Override the Eat method to describe the snake's diet
        public override void Eat()
        {
            Console.WriteLine("Hon är även är en köttätare.");
        }

        // Override the MakeSound method to provide a custom snake sound
        public override void MakeSound() 
        {
            Console.WriteLine($"Ormen {Name} gör ett läte som låter såhär: Hisssss!");
        }

        // Override the CanSwim method with snake-specific swimming description
        public override void CanSwim()
        {
            Console.WriteLine("Pga sin långa och muskulösa kropp är hon väldgt bra på att simma.");
        }
    }
}
