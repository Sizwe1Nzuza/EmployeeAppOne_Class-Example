using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeAppOne
{
    internal class Program
    {
        static void Main(string[] args)
        {


        }
        static void GivePromotion(Employee emp)
        {
            //To increase the pay/give raise
            Console.WriteLine($"{emp.Name} was promoted!!");

            if (emp is Manager)
            {
                Console.WriteLine($"{emp.Name} had {((Manager)emp).StockOptions}"); //explicit cast
            }
            else if (emp is SalesPerson)
            {
                Console.WriteLine($"{emp.Name} made {((SalesPerson)emp).SalesNumber}");
            }
        }
    }
}
