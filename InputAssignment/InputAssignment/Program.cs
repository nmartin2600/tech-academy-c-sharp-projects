using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InputAssignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please enter a number:");
            int num = Convert.ToInt32(Console.ReadLine());
            string numString = string.Format(num.ToString());
            Console.WriteLine("\n");

            using (StreamWriter file
                = new StreamWriter(@"C:\Users\nicho\Desktop\Academy\Course 11 - C# and .NET\tech-academy-c-sharp-projects\tech-academy-c-sharp-projects\InputAssignment\log\log.txt", true))
            {
                file.WriteLine(numString);
            }

            Console.WriteLine(File.ReadAllText(@"C:\Users\nicho\Desktop\Academy\Course 11 - C# and .NET\tech-academy-c-sharp-projects\tech-academy-c-sharp-projects\InputAssignment\log\log.txt"));
            Console.WriteLine("\n");
            Console.WriteLine("Press any key to exit...");
            Console.ReadLine();
        }
    }
}
