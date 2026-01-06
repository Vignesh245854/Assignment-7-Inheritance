using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Model
{
    public class Employee
    {
        public int EmployeeNo { get; set; }
        public string Name { get; set; }
        public string Designation { get; set; }
        public double BasicPay { get; set; }

        public Employee(int employeeNo, string name, string designation, double basicPay)
        {
            EmployeeNo = employeeNo;
            Name = name;
            Designation = designation;
            BasicPay = basicPay;
        }

        // Method to display employee details
        public virtual void DisplayEmployeeDetails()
        {
            Console.WriteLine($"Employee No: {EmployeeNo}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Designation: {Designation}");
            Console.WriteLine($"Basic Pay: Rs. {BasicPay}");
        }
    }

    // Derived class: Executive
    public class Executive : Employee
    {
        // Executive must have a basic pay greater than 10,000
        public Executive(int employeeNo, string name, string designation, double basicPay)
            : base(employeeNo, name, designation, basicPay)
        {
            if (basicPay <= 10000)
            {
                throw new ArgumentException("Basic Pay for an Executive must be greater than Rs. 10,000");
            }
        }

        // Overriding the DisplayEmployeeDetails method to include a special message for executives
        public override void DisplayEmployeeDetails()
        {
            base.DisplayEmployeeDetails();
            Console.WriteLine("Designation: Executive (Special Role)");
        }
    }
}