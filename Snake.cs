using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5
{
    internal class Snake : Animal
    {
        public bool HasShed { get; set; } = false;

        public Snake(string name, int age, string color, string diet, bool hungry, bool hasShed) : base(name, age, color, diet, hungry)
        {
            HasShed = HasShed;
        }

        public void MakeSound()
        {
            Console.WriteLine("Hiss!");
        }

        public void Shedding()
        {
            if (HasShed)
            {
                Console.WriteLine($"{Name} has shed their skin");
            }
            else 
            {
                Console.WriteLine($"{Name} has not shed their skin");
            }
                
        }
    }
}
