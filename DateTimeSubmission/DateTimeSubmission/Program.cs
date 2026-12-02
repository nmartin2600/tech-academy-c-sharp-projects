using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DateTimeSubmission
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create new DateTime object and get the current date / time
            DateTime dateTime = DateTime.Now;
            Console.WriteLine(dateTime.ToString() + "\n");
            // Ask user to enter a whole number and store as int
            Console.WriteLine("Please enter a whole number:");
            int num = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("\n");
            // Print what the time will be in the amount of hours equal
            // to the number provided by the user, num must be casted as double
            // for .AddHours() method
            Console.WriteLine("The exact time in " + num + " hours will be: " +
                dateTime.AddHours((double) num));

            Console.WriteLine("\n");
            Console.WriteLine("Press any key to exit...");
            Console.ReadLine();
        }
    }
}
