using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp13.Models
{
    public class Plant
    {
        public string name;
        public double height;
        public double averageGrowth;

        public Plant(string name, double height, double averageGrowth)
        {
            this.name = name;
            this.height = height;
            this.averageGrowth = averageGrowth;
        }

        public void Grow(double grow = 0)
        {
            if (grow <= 0)
            {
                grow = averageGrowth;
            }
            height += grow;
        }

        public void ShowInfo()
        { 
            Console.WriteLine($"{name}, wysokość: {height} cm, sredni przyrost: {averageGrowth} cm/tydzień");
        }
    }
}
