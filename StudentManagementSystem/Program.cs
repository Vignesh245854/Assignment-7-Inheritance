using StudentManagementSystem.Model;

namespace StudentManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create Student objects
            Student student1 = new Student("Aravindh", "12345", "Graduate");
            Student student2 = new Student("Baron", "67890", "Post Graduate");

            // Create Professor objects
            Professor professor1 = new Professor("Dr. John apul", "P01", "Computer Science");
            Professor professor2 = new Professor("Dr.steve Roger", "P02", "Mathematics");

            // Create Course objects
            Course course1 = new Course("Data Structures", "6 months");
            Course course2 = new Course("Calculus", "3 months");

            // Display student study actions
            student1.Study();
            student2.Study();

            // Display professor teaching actions
            professor1.Teach();
            professor2.Teach();

            // Display course details
            course1.DisplayCourseInfo();
            course2.DisplayCourseInfo();
        }
    }
}