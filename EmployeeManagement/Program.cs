using EmployeeManagement.Model;

namespace EmployeeManagement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Creating an Employee
                Employee emp = new Employee(101, "Jerin", "Manager", 9500);
                Console.WriteLine("Employee Details:");
                emp.DisplayEmployeeDetails();

                // Creating an Executive with valid basic pay > 10,000
                Executive exec = new Executive(102, "Gopal", "Team Lead", 12000);
                Console.WriteLine("Executive Details:");
                exec.DisplayEmployeeDetails();
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}