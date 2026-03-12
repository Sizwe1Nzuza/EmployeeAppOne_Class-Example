using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeAppOne
{
    //Manager class extends Employee class --> Inheritance, meaning it inherits all the properties and methods of the Employee class.
    internal class Manager : Employee
    {
        public int StockOptions { get; set; }

        //Default Constructor
        public Manager() { }

        //constructor with parameters, all subclasses should explicitly call an appropriate base class constructor
        public Manager(string name, int id, float pay, int age, int numStockOptions) : base(name, id, pay, age)
        { 
            //This  property is defined by the manager class
            StockOptions = numStockOptions;
        }

        public override void Work()
        {
            Console.WriteLine("Manages the business");
   
        }
    }
}
