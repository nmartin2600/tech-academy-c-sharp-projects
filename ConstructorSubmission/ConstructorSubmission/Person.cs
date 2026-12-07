using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConstructorSubmission
{
    internal class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Person(string name) : this(name, 18)
        {
            // This constructor calls the below constructor
            // using the provided name and default age of 18
        }

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }
    }
}
