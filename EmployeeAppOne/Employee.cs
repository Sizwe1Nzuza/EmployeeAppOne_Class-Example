using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace EmployeeAppOne
{
    //Update the employee calss as abstract
        // To prevent direct instantation (creation of an object)
    internal abstract class Employee
    {

        // Field data /attributes
        private string employeeName;
        private int employeeId;
        private float currentPay;
        private int employeeAge;
        // Contain a benefitPackage object
        //this data field is visible to the base class (this class) and subclasses
        protected BenefitPackage EmployeeBenefits = new BenefitPackage();

        // Constructor chaining
        //constructor helps us create object for class

        public Employee() { } //default constructor with no parameters
        public Employee(string name, int id, float pay) : this(name, id, pay, 0) // --> [ : this] this is our master constructor that will hold 3 parameters
        { 
        
        }
        // why we do it --> need this to make our code conscise and not redundant

        public Employee(string name, int pay) : this(name, 0, pay, 0) // only 2 parameters
        { 
        
        }

        //master constructor --> will hold/contain max amount of parameters
        public Employee(string name, int id, float pay, int age)
        {
            /* started off with this:
             employeeName = name;
             employeeId = id;
             currentPay = pay;
             employeeAge = age;
                    ~~ smae with the DisplayStats
             * then we replaced it with this:
            */
           Name = name;
           Id = id;
           Pay = pay;
           Age = age;
        }

        //Method to assign a bonus to the employee
            //this method can now be "overridden" by subclass
        public virtual void GiveBonus(float amount) //virtual --. virtual method that can be overridden in subclasses
        { 
            currentPay += amount; 
        }

        public void displayStats()
        {
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Age: {Age}");
            Console.WriteLine($"Pay: {Pay}");
        }

        // Property is a box for the get and set methods of teh attributes
        // Property for employee name
        public string Name
        {
            get { return employeeName; }
            set
            {
                // check that the string name has 15 characters or less
                // the string is not valid if the string name has more than 15 characters
                if (value.Length > 15)
                {
                    Console.WriteLine("Error! Name length exceeds 15 characters!");
                }
                else
                {
                    employeeName = value; // default name for the parameter for the set method
                }
            }
        }

        //property for employee ID
        public int Id
        {
            get { return employeeId; }
            set { employeeId = value; }
        }

        public float Pay
        {
            get { return currentPay; }
            set { currentPay = value; }
        }

        public int Age
        {
            get { return employeeAge; }
            set { employeeAge = value; }

        }

        public BenefitPackage Benefits
        {
            get { return EmployeeBenefits; }
            set { EmployeeBenefits = value;}
        }
        // Auto property would be:
                //  public BenefitPackage Benefits {get; set;}

        //method to expose the ComputePayDeduction() method of EmployeeBenefits
        public double GetbenefitCost()
        {
            return EmployeeBenefits.ComputePayDeduction(); //value should be 125
        }

        //Will forv\ce the subclasses to define how it should be rendered
        public abstract void Work(); //not implementing, just declaring

    }
}

    

