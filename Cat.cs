using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5
{
    internal class Cat : Animal
    {
        public bool HasChip { get; set; } = false;
        public Cat(string name, int age, string color, string diet, bool hungry, bool hasChip) : base(name, age, color, diet, hungry)
        {
            HasChip = hasChip;
        }


        public void MakeSound()
        {
            Console.WriteLine("Mjau!");
        }

        public void IsChipped()
        {
            if (HasChip)
            {
                Console.WriteLine($"{Name} has a chip");
            }
            else
            {
                Console.WriteLine($"{Name} does not haev a chip");
            }
        }
    }
}
