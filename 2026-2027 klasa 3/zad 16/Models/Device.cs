using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace ConsoleApp16.Models
{
    public class Device
    {
        protected string Name;

        public Device(string name)
        {
            Name = name;
        }

        public virtual void TurnOn()
        {
            Console.WriteLine($"Urządzenie {Name} zostało włączone.");
        }
        public virtual void TurnOff()
        {
            Console.WriteLine($"Urządzenie {Name} zostało wyłączone.");
        }
        public virtual void ShowType()
        {
            Console.WriteLine($"Typ urządzenia {Name}.");
        }
    }
}
