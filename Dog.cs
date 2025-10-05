using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5
{
    internal class Dog : Animal
    {
        public int AmountWalks { get; set; } = 0;

        public Dog(string name, int age, string color, string diet, bool hungry, int amountWalks) : base(name, age, color, diet, hungry)
        {
            AmountWalks = amountWalks;
        }

        public void MakeSound()
        {
            Console.WriteLine("Woof!");
        }

        public void TotalWalks()
        {
            Console.WriteLine($"{Name} has been out on {AmountWalks} walks");
        }
    }
}
