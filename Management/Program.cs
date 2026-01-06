using Management.Model;

namespace Management
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int i = 1; i <= 2; i++)
            {
                if (i == 1)
                {
                    Console.WriteLine("STUDENT DETAILS");
                    Student s = new Student();
                    s.Get_Data();
                    s.Compute_Grade();
                    s.Show_Data();
                }

                if (i == 2)
                {
                    Console.WriteLine("\nEMPLOYEE DETAILS");
                    Employee e = new Employee();
                    e.Get_Data();
                    e.Compute_Salary();
                    e.Show_Data();
                }


            }
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();

        }

    }
}
    