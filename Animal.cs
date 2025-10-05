using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5.OOP.Arv
{
    // Abstract base class representing a generic animal 
    internal abstract class Animal
    {
        // Properties shared by all animals, with default values
        public string Name { get; set; } = "Djur";
        public string Species { get; set; } = "Art";
        public int Age { get; set; } = 0;
        public double Weight { get; set; } = 1.5;
        public string Color { get; set; } = "Svart";
        public int NumberOfLegs { get; set; } = 0;

        // Constructor that sets all the common properties
        public Animal(string species,string name, int age, double weight, string color, int numberOfLegs)
        {
            Species = "Art";
            Name = name;
            Age = age;
            Weight = weight;
            Color = color;
            NumberOfLegs = numberOfLegs;

        }
        // Virtual method to print general information about the animal
        public virtual void PrintInfo() 
        {
            Console.WriteLine($"Art: {Species}");
            Console.WriteLine($"Namn: {Name}");
            Console.WriteLine($"Ålder: {Age}");
            Console.WriteLine($"Vikt: {Weight} kg");
            Console.WriteLine($"Färg: {Color}");
            Console.WriteLine($"Antal ben: {NumberOfLegs}");
        }
        // Virtual method to print what animal eat
        public virtual void Eat()
        {
            Console.WriteLine("Djuret äter");
        }
        // Virtual method to print animals sound
        public virtual void MakeSound()
        {
            Console.WriteLine("Djuret gör ett läte");
        }
        // Virtual method to print swimming description
        public virtual void CanSwim() 
        {
            Console.WriteLine("Djuret kan simma");
        }
        
    }
}
