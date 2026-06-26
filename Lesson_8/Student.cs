using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_8
{
    public class Student : Person
    {
        public string ID { get; set; } = Guid.NewGuid().ToString();
 
        public decimal Score { get; set; }
        public string? GroupID { get; set; }


        public Student(string name, string surname, decimal score) : base(name, surname)
        {
            this.Score = score;
        }

        public override void ShowInfo()
        {
            Console.WriteLine($"Telebe Adi: {Name}, Soyadi: {Surname}");
        }
    }
}
