using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp13.Models
{
    public class Student
    {
        public string name;
        public int age;
        public double average;

        public Student(string name, int age, double average) 
        { 
            this.name = name;
            this.age = age;
            this.average = average;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"{name}, wiek: {age}, średnia: {average}");
        }
    }
}
