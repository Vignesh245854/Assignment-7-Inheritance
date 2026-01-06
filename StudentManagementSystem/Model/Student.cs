using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementSystem.Model
{
    public class Student
    {
        // Attributes
        public string Name { get; set; }
        public string StudentID { get; set; }
        public string Major { get; set; }

        // Constructor to initialize Student object
        public Student(string name, string studentID, string major)
        {
            Name = name;
            StudentID = studentID;
            Major = major;
        }

        // Method to simulate the study behavior
        public void Study()
        {
            Console.WriteLine($"{Name} is studying in the {Major} program.");
        }
    }

    // Professor Class
    public class Professor
    {
        // Attributes
        public string Name { get; set; }
        public string EmpID { get; set; }
        public string Major { get; set; }

        // Constructor to initialize Professor object
        public Professor(string name, string empID, string major)
        {
            Name = name;
            EmpID = empID;
            Major = major;
        }

        // Method to simulate the teach behavior
        public void Teach()
        {
            Console.WriteLine($"{Name}, the professor of {Major}, is teaching.");
        }
    }

    // Course Class
    public class Course
    {
        // Attributes
        public string Title { get; set; }
        public string Duration { get; set; }

        // Constructor to initialize Course object
        public Course(string title, string duration)
        {
            Title = title;
            Duration = duration;
        }

        // Method to display course information
        public void DisplayCourseInfo()
        {
            Console.WriteLine($"Course Title: {Title}");
            Console.WriteLine($"Duration: {Duration}");
        }

        // Getter and Setter methods for Title and Duration
        public string GetTitle()
        {
            return Title;
        }

        public void SetTitle(string title)
        {
            Title = title;
        }

        public string GetDuration()
        {
            return Duration;
        }

        public void SetDuration(string duration)
        {
            Duration = duration;
        }
    }
}