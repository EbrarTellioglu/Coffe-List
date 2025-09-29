using ProjectEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectDataAccess
{
    public interface ICoffeeDal
    {
        List<Coffee> GetCoffees();
        void Add(Coffee coffee);
    }
}
