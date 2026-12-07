using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConstructorSubmission
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Constant string cannot be changed after initialization
            const string name = "Nicholas";
            // Variable integer can be changed after initialization
            var age = 29;
            // Create new instance of Person class using chained constructor
            // This will call the constructor that takes only a name and defaults age to 18
            Person nick = new Person(name);

            Console.WriteLine($"Name: {nick.Name}, Age: {nick.Age}");
            Console.WriteLine("Press any key to exit...");
            Console.ReadLine();
        }
    }
}