using ProjectDataAccess;
using ProjectEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectBuisness
{
    public class CoffeeManager 
    {
        ICoffeeDal _coffeeDal;
        public CoffeeManager(ICoffeeDal coffeeDal)
        {
            _coffeeDal = coffeeDal;
        }
        public List<Coffee> GetCoffees()
        {
            
            return _coffeeDal.GetCoffees();
        }
    }
}
