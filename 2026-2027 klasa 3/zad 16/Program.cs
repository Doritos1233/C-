using ConsoleApp16.Models;

namespace ConsoleApp16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var d = new Device("Samsung Galaxy S25");
            var p = new Phone("Iphone 17 Pro Max");
            var sp = new SmartPhone("Oppo reno 5", "Android");

            d.TurnOn();
            p.TurnOn();
            sp.TurnOn();

            Console.WriteLine("=========");

            d.TurnOff();
            p.TurnOff();
            sp.TurnOff();

            Console.WriteLine("=========");
            
            d.ShowType();
            p.ShowType();
            sp.ShowType();

        }
    }
}
