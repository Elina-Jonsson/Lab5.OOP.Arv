using System.Drawing;
using System.Net.NetworkInformation;
using System.Xml.Linq;

namespace Lab5.OOP.Arv
{
    internal class Program
    {
        static void Main(string[] args)
            // Elina Jonsson .NET25

        {
            // Create individual animal objects with their respective properties
            Bird myBird = new Bird("Fågel","Olle", 8, 2.5, "Grå", 2, "Har två vingar");
            Snake mySnake = new Snake("Orm","Bodil", 22, 15.7, "Brun/svart", 0, "Har farligt gift");
            Crocodile myCrocodile = new Crocodile("Krokodil", "Toby", 87, 61.4, "Grön", 4, "Har kraftiga ben med långa klor");
            Duck myDuck = new Duck("Anka","Anki", 2, 4.1, "Röd/brun", 2, "Har två vingar", "Kan sova med ett öga öppet");
            Swan mySwan = new Swan("Svan", "Rudolf", 58, 10.9, "Vit", 2, "Har två vingar", "Glider graciöst över vatten");

            // Create a list to store all animal objects (same objects as above)
            List<Animal> animalList = new List<Animal>();
            animalList.Add(myBird);
            animalList.Add(mySnake);
            animalList.Add(myCrocodile);
            animalList.Add(myDuck);
            animalList.Add(mySwan);

            //Har utökat mitt program så att det skriver ut mer info om om varje djur

            // Use a foreach loop to print detailed information about each animal
            foreach (var animal in animalList) 
            {
                animal.MakeSound();   // calls MakeSound() method to produce sound for each animal
                Console.WriteLine();
                animal.PrintInfo();   // calls the PrintInfo() method to produce more info for each animal 
            }
        }
    }
}
    
