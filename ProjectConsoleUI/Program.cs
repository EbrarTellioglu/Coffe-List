using ProjectBuisness;
using ProjectDataAccess;
using ProjectEntities;

namespace ProjectConsoleUI
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CoffeeManager coffeeManager = new CoffeeManager(new CoffeeDal());
            foreach (var coffee in coffeeManager.GetCoffees())
            {
                Console.WriteLine(coffee.CoffeeName);
            }
        }
    }
}
