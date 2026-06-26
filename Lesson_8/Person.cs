using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_8
{
    public abstract class Person
    {
        public string Name { get; set; }
        public string Surname { get; set; }


        public Person(string name, string surname)
        {
            Name = name;
            Surname = surname;
        }

        public abstract void ShowInfo();
    }
}
