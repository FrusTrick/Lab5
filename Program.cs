namespace Lab5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cat myCat = new Cat("Sixten", 3, "brown", "wet cat food", true, true);
            Dog myDog = new Dog("Fido", 5, "Black", "dry pellets", false, 5);
            Snake mySnake = new Snake("Bosse", 4, "Green", "mice", true, false);
            BoaConstrictor myBoa = new BoaConstrictor("Choky", 1, "Brown", "small animals", true, false, true);
            RattleSnake myRattlesnake = new RattleSnake("Shaky", 1, "Brown", "rodents", false, true, true);

            myCat.MakeSound();
            myDog.MakeSound();
            myRattlesnake.MakeSound();
        }
    }
}
