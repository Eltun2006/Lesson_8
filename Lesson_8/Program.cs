namespace Lesson_8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Academy academy = new Academy();

            while (true)
            {
                Console.WriteLine("1. Yeni Group yarat");
                Console.WriteLine("2. Gruplari goster");
                Console.WriteLine("0. Cixis");
                Console.Write("Secim: ");
                string secim = Console.ReadLine();

                if (secim == "1")
                {
                    // Group adi
                    Console.Write("Group adi: ");
                    string groupAdi = Console.ReadLine();

                    // Muellim al
                    Console.Write("Muellim adi: ");
                    string ad = Console.ReadLine();

                    Console.Write("Muellim soyadi: ");
                    string soyad = Console.ReadLine();

                    Console.Write("Maas: ");
                    decimal maas = decimal.Parse(Console.ReadLine());

                    Teacher muellim = new Teacher(ad, soyad, maas, null);
                    
                    academy.AddNewTeacher(muellim);

                    // Group yarat
                    Groups group = new Groups();
                    group.Name = groupAdi;
                    group.TeacherID = muellim.ID;

                    // Telebe menyusu
                    while (true)
                    {
                        Console.WriteLine("1. Telebe elave et");
                        Console.WriteLine("2. Cixis");
                        Console.Write("Secim: ");
                        string telSecim = Console.ReadLine();

                        if (telSecim == "1")
                        {
                            Console.Write("Telebe adi: ");
                            string tAd = Console.ReadLine();

                            Console.Write("Telebe soyadi: ");
                            string tSoyad = Console.ReadLine();

                            Console.Write("Bal: ");
                            decimal bal = decimal.Parse(Console.ReadLine());

                            Student telebe = new Student(tAd, tSoyad, bal);
                            telebe.GroupID = group.ID;
                            academy.AddNewStudent(telebe);
                        }
                        else if (telSecim == "2")
                        {
                            break;
                        }
                    }

                    academy.AddNewGroups(group);
                }
                else if (secim == "2")
                {
                    foreach (var g in academy.Groups)
                    {
                        Console.WriteLine($"Group: {g.Name}");

                        // Muelimi tap
                        foreach (var t in academy.Teachers)
                        {
                            if (t.ID == g.TeacherID)
                            {
                                Console.WriteLine($"Muellim: {t.Name} {t.Surname}");
                            }
                        }

                        // Telebeler
                        foreach (var s in academy.Students)
                        {
                            if (s.GroupID == g.ID)
                            {
                                Console.WriteLine($"Telebe: {s.Name} {s.Surname}, Bal: {s.Score}");
                            }
                        }
                    }
                }
                else if (secim == "0")
                {
                    break;
                }
            }
        }
    }
}