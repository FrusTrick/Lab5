using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5
{
    internal class Animal
    {
        public string Name { get; set; } = "No_name_set";
        public int Age { get; set; } = 0;
        public string Color { get; set; } = "No_Color_set";
        public string Diet { get; set; } = "No_Diet_Set";
        public bool Hungry { get; set; } = false;

        public Animal(string name, int age, string color, string diet, bool hungry)
        {
            Name = name;
            Age = age;
            Color = color;
            Diet = diet;
            Hungry = hungry;
        }

        public void AnimalInfo()
        {
            Console.WriteLine($"\n The animal is named {Name} and is {Age} years old." +
                $"\n They are {Color} and eats a {Diet} diet.");
        }

        public void AnimalAge()
        {
            Console.WriteLine($"{Name} is {Age} years old");
        }

        public void IsHungry()
        {
            string status;

            if (Hungry)
            {
                status = "hungry";
            }
            else 
            {
                status = "not hungry";
            }

            Console.WriteLine($"{Name} is {status}");
        }
    }



}
