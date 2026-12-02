using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp16.Models
{
    public class SmartPhone : Phone
    {
        protected string Platform;

        public SmartPhone(string name, string platform) : base(name)
        {
            Platform = platform;
        }

        public override void TurnOn()
        {
            Console.WriteLine($"SmartPhone: {Name}, platforma: {Platform} wybierz aplikacje.");
        }

        public override void ShowType()
        {
            Console.WriteLine($"SmartPhone: {Name}.");
        }
    }
}
