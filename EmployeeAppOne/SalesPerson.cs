using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeAppOne
{
    //SalesPerson class extends Employee class --> Inheritance, meaning it inherits all the properties and methods of the Employee class.
    internal class SalesPerson : Employee
    {
        public int SalesNumber { get; set; }

        //Default Constructor for SalesPerson class
        public SalesPerson() { }


        //General Rule --> all subclasses should explicitly call an appropriate base class constructor to ensure that the base class is properly initialized.
        //Base class (Employee) constructor is called using the base keyword in the constructor of the subclass (SalesPerson).

        public SalesPerson(string name, int id, float pay, int age, int numSales) : base(name, id, pay, age)
        {
            //need to give SalesNumber a value:
            SalesNumber = numSales; // the property is defined by the SalesPerson class --> can assigne without base keyword
        }

        //salesperson bonus depends on the number of sales
            // Overriding the GiveBonus() method of the Employee Class
        public override void GiveBonus(float amount)
        {
            int salesBonus = 0;
            if (SalesNumber >= 0 && SalesNumber >= 100)
            {
                salesBonus = 10;
            }
            else
            {
                if (SalesNumber >= 101 & SalesNumber <= 200)

                    salesBonus = 15;
                else
                    salesBonus = 20;
            }

            //will call the giveBonus() method of the base calss (employee)
            base.GiveBonus(amount * salesBonus); // from the employee (parent) class
        }


        //You have to implement the abstract method in subclasses
        public override void Work()
        {
            Console.WriteLine("The sales Person Makes Sales");

        }
    }
}
    
