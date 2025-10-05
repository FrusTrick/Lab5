using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5
{
    internal class RattleSnake : Snake
    {
        public bool IsRattling { get; set; }
        public RattleSnake(string name, int age, string color, string diet, bool hungry, bool hasShed, bool isRattling) : base(name, age, color, diet, hungry, hasShed)
        {
            IsRattling = isRattling;
        }

        public void Rattling()
        {
            if (IsRattling)
            {
                Console.WriteLine($"{Name} is currently rattling!");
            }
            else
            {
                Console.WriteLine($"{Name} is not rattling.");
            }
        }
    }
}
