using ConsoleApp13.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;

namespace ConsoleApp13.Services
{
    public class StudentManager
    {
        public List<Student> students = new List<Student>();

        public void AddStudent(Student student)
        {
            students.Add(student);
        }
        public void ShowAll()
        {
            foreach (var student in students)
            {
                student.ShowInfo();
            }
        }
        public double GetClassAverage()
        {
            double avg = 0;
            foreach (var student in students)
            {
                avg += student.average;
            }
            return avg / students.Count;
        }
    }
}
