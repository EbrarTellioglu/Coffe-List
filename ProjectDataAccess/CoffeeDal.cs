using ProjectEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDataAccess
{
    public class CoffeeDal:ICoffeeDal
    {
        List<Coffee> _coffees;
        public CoffeeDal()
        {
            _coffees = new List<Coffee>
            {
                new Coffee{CoffeeId = 1, CoffeeName = "Türk Kahvesi", CoffeePrice = 50 },
                new Coffee{CoffeeId = 2, CoffeeName = "Latte", CoffeePrice = 50 },
                new Coffee{CoffeeId = 3, CoffeeName = "Americano", CoffeePrice = 50 },
                new Coffee{CoffeeId = 4, CoffeeName = "Espresso", CoffeePrice = 50 },
                new Coffee{CoffeeId = 5, CoffeeName = "Filtre Kahve", CoffeePrice = 50 }
            };
        }

        public List<Coffee> GetCoffees()
        {
            return _coffees;
        }

        public void Add(Coffee coffee)
        {
            _coffees.Add(coffee);
            Console.WriteLine("Kahve eklendi");
        }

    }
}