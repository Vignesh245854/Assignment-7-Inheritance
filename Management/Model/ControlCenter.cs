using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Management.Model
{
    public class ControlCenter
    {
        protected string Name;
        protected int Age;

        public void Read_Data()
        {
            Console.Write("Enter Name: ");
            Name = Console.ReadLine();

            Console.Write("Enter Age: ");
            Age = Convert.ToInt32(Console.ReadLine());
        }

        public void Display_Data()
        {
            Console.WriteLine("Name : " + Name);
            Console.WriteLine("Age  : " + Age);
        }
    }

    // Student Class
    public class Student : ControlCenter
    {
        int Roll;
        int Marks;
        char Grade;

        public void Get_Data()
        {
            Read_Data();

            Console.Write("Enter Roll No: ");
            Roll = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Marks: ");
            Marks = Convert.ToInt32(Console.ReadLine());
        }

        public void Compute_Grade()
        {
            if (Marks >= 80)
                Grade = 'A';
            if (Marks < 80 && Marks >= 60)
                Grade = 'B';
            if (Marks < 60 && Marks >= 40)
                Grade = 'C';
            if (Marks < 40)
                Grade = 'F';
        }

        public void Show_Data()
        {
            Display_Data();
            Console.WriteLine("Roll  : " + Roll);
            Console.WriteLine("Marks: " + Marks);
            Console.WriteLine("Grade: " + Grade);
        }
    }

    // Employee Class
    public class Employee : ControlCenter
    {
        int BP, HR, Sal;

        public void Get_Data()
        {
            Read_Data();

            Console.Write("Enter Basic Pay: ");
            BP = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter HR: ");
            HR = Convert.ToInt32(Console.ReadLine());
        }

        public void Compute_Salary()
        {
            Sal = BP + HR;
        }

        public void Show_Data()
        {
            Display_Data();
            Console.WriteLine("Basic Pay: " + BP);
            Console.WriteLine("HR       : " + HR);
            Console.WriteLine("Salary   : " + Sal);
        }
    }
}