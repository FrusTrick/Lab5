using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5
{
    internal class BoaConstrictor : Snake
    {
        public bool IsConstricting { get; set; }

        public BoaConstrictor(string name, int age, string color, string diet, bool hungry, bool hasShed, bool isConstricting) : base(name, age, color, diet, hungry, hasShed)
        {
            IsConstricting = isConstricting;
        }

        public void Strangling()
        {
            if(IsConstricting) 
            {
                Console.WriteLine($"{Name} is constricting!");
            }
            else
            {
                Console.WriteLine($"{Name} is not constricting!");
            }
        }
    }
}
