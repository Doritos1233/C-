using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp16.Models
{
    public class Phone : Device
    {
        public Phone(string name) : base(name) 
        { 
        }

        public override void TurnOn()
        {
            Console.WriteLine($"Telefon: {Name} podaj pin.");
        }

        public override void ShowType()
        {
            Console.WriteLine($"Telefon: {Name}.");
        }
    }
}
