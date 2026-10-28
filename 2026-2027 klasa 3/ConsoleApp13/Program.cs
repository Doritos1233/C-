using ConsoleApp13.Models;
using ConsoleApp13.Services;
using System.Diagnostics;
using System.Globalization;

namespace ConsoleApp13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StudentManager manager = new StudentManager();

            manager.AddStudent(new Student("Anna", 16, 5.6));
            manager.AddStudent(new Student("Anna", 16, 4.2));
            manager.AddStudent(new Student("Anna", 17, 3.6));

            manager.ShowAll();
            Console.WriteLine(manager.GetClassAverage());


            //var rosliny = new List<Plant>();
            //rosliny.Add(new Plant("Róża", 15.8, 5));
            //rosliny.Add(new Plant("Bratek", 6.4, 3));
            //rosliny.Add(new Plant("Marchewka", 12.9, 7));

            //foreach (var roslina in rosliny)
            //{
            //    roslina.ShowInfo();
            //}

            //Console.Write("wybierz rosline: ");
            //int ktoraRoslina = int.Parse(Console.ReadLine());
            //Console.Write("o ile urosnie: ");
            //double wartosc = double.Parse(Console.ReadLine());
            //rosliny[ktoraRoslina - 1].Grow(wartosc);

            //foreach (var roslina in rosliny)
            //{
            //    roslina.ShowInfo();
            //}
        }
    }
}
