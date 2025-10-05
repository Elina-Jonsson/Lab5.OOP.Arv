using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5.OOP.Arv
{
    // class representing a Swan, inheriting from the Bird class
    internal class Swan : Bird
    {
        // Unique property for Swan describing a style
        public string IsRoyal { get; set; }

        // Constructor for Swan – calls Bird's constructor and sets the unique isRoyal property
        public Swan(string species, string name, int age, double weight, string color, int numberOfLegs, string wings, string isRoyal) : base(species, name, age, weight, color, numberOfLegs, wings)
        {
            IsRoyal = isRoyal;

        }

        // Overrides the base bird behavior method to show swan-specific information.
        // Prints the swans's unique transformation ability and flying capability.
        protected override void PrintBehavior()
        {
           
            Console.WriteLine($"Stil: {IsRoyal}");
            Console.WriteLine();
            Console.WriteLine($"Lite mer info om {Name}:");

            // Call custom and overridden behavior methods specific to swan
             CanFly();
             CanTransform();
        }
      
        // Custom method unique to Swan – describes a transformation ability
        public void CanTransform()
        {
            Console.WriteLine("En gång i månaden förvandlas Rudolf till en människa.");
        }

        // Override the CanFly method to show swan-specific flying distance
        public override void CanFly()
        {
            Console.WriteLine("Han kan flyga över 1000km utan att landa.");
        }

        // Override the MakeSound method to provide a swan-specific sound
        public override void MakeSound()
        {
            Console.WriteLine($"Svanen {Name} gör ett läte som låter såhär: Pip Pip!");
        }
    }
}
