using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5.OOP.Arv
{
    // class representing a Duck, inheriting from the Bird class
    internal class Duck : Bird
    {
        // Unique property for Duck 
        public string OneEye { get; set; }

        // Constructor for Duck – calls Bird's constructor and sets the unique OneEye property
        public Duck(string species, string name, int age, double weight, string color, int numberOfLegs, string wings, string oneEye) : base(species, name, age, weight, color, numberOfLegs, wings)
        {
            OneEye = oneEye;
        }

        // Overrides the base bird behavior method to show duck-specific information.
        // Prints the duck's unique defense mechanism and flying capability.
        protected override void PrintBehavior()
        {
         
            Console.WriteLine($"Räddningsmekanism: {OneEye}");
            Console.WriteLine();
            Console.WriteLine($"Lite mer info om {Name}:");

            // Call overridden method specific to duck
             CanFly();
            Console.WriteLine();
        }

        // Override the CanFly method to show duck-specific flying distance
        public override void CanFly()
        {
            Console.WriteLine("Hon kan flyga 800km på en dag!");
        }

        // Override the MakeSound method to provide a duck-specific sound
        public override void MakeSound()
        {
            Console.WriteLine($"Ankan {Name} gör ett läte som låter såhär: Quack!");
        }
    }
}
