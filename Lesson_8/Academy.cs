using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson_8
{
    public class Academy
    {
        public string ID { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; }
        public List<Groups> Groups { get; set; } = new List<Groups>();
        public List<Teacher> Teachers { get; set; } = new List<Teacher>();
        public List<Student> Students { get; set; } = new List<Student>();

        public void AddNewGroups(Groups group)
        {
            foreach (var g in Groups)
            {
                if (g.ID == group.ID)
                {
                    Console.WriteLine("Bele bir Group artiq var");
                    return;
                }
                if (g.Name == group.Name)
                {
                    Console.WriteLine("Bele bir adda group artiq var");
                    return;  
                }
            }

            Groups.Add(group);
            Console.WriteLine("Group ugurla elave olundu!");

        }


        public void AddNewTeacher(Teacher teacher)
        {
            foreach (var g in Teachers)
            {
                if (g.ID == teacher.ID)
                {
                    Console.WriteLine("Bu ID de muellim var artiq");
                    return;

                }
            }
            Teachers.Add(teacher);
            Console.WriteLine("Yeni muellim ugurla yarandi!");

        }

        public void AddNewStudent(Student student)
        {
            foreach (var item in Students)
            {
                if(item.ID == student.ID)
                {
                    Console.WriteLine("Bele bir student artiq movcuddur");
                    return;
                }
            }

            Students.Add(student);
            Console.WriteLine("Yeni telebe elave olundu");
        }
    }
}
