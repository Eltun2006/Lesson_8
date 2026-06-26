using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_8
{
    public class Teacher : Person
    {

        public string ID { get; set; } = Guid.NewGuid().ToString();
        public decimal Salary { get; set; }
        public string? GroupID { get; set; }

        public Teacher(string name, string surname, decimal salary, string? groupID) : base(name, surname)
        {
            this.Salary = salary;
            this.GroupID = groupID;
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Muellim Adi: {Name}, Soyadi: {Surname}");
        }
    }
}
