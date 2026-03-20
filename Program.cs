using System;
using System.Collections.Generic;
using System.Linq;
namespace BT_LINQ
{ 
    public class Program
    {
        public class Student
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public int Age { get; set; }
            public double Score { get; set; }
            public string Khoa { get; set; }
            public int NamHoc { get; set; }
        }
        public static void Main()
        {
            Console.WriteLine("Truong Cong Minh Hai - 2415053122315 - 225LTC#02");
            Console.WriteLine("----------------------");
            Random rd = new Random();
            List<string> names = new List<string>
            {
                "An", "Binh", "Chi", "Dung", "Truc", "Huy", "Lan", "Mai", "Nam", "Oanh"
            };
            List<string> khoas = new List<string>
            {
                "CNS", "CNTT", "QTKD"
            };
            List<Student> students = new List<Student>();
            for (int i = 1; i <= 20; i++)
                students.Add(new Student
                {
                    Id = i,
                    Name = names[rd.Next(names.Count)],
                    Age = rd.Next(18, 25),
                    Score = Math.Round(rd.NextDouble() * 10, 2),
                    Khoa = khoas[rd.Next(khoas.Count)],
                    NamHoc = rd.Next(1, 5)
                });
            int maxAge = students.Max(s => s.Age);
            int minAge = students.Min(s => s.Age);
            Console.WriteLine($"Max tuoi: {maxAge}");
            Console.WriteLine($"Min tuoi: {minAge}");
            bool coCNS = students.Any(s => s.Khoa == "CNS");
            Console.WriteLine(coCNS ? "Co SV khoa CNS" : "Khong co SV khoa CNS");
            List<Student> top10CNS = students
                .Where(s => s.Khoa == "CNS")
                .OrderByDescending(s => s.Score)
                .Take(10)
                .ToList();
            Console.WriteLine("\nTop 10 SV co diem TB cao nhat khoa CNS:");
            foreach (var sv in top10CNS)
                Console.WriteLine($"{sv.Name} - {sv.Score}");
            List<Student> conLai = students
                .Where(s => s.NamHoc != 4)
                .ToList();
            Console.WriteLine("\nDanh sach SV khong phai nam cuoi:");
            foreach (var sv in conLai)
                Console.WriteLine($"{sv.Name} - Nam {sv.NamHoc}");
            Console.ReadLine();
        }
    }
}