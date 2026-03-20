using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BT_LINQ
{
    internal class Program
    {
        public class Student
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public double Score { get; set; }
        }
        public static void Main(string[] args)
        {
            Console.WriteLine("Truong Cong Minh Hai - 2415053122315 - 225LTC#02");
            Console.WriteLine("----------------------");
            List<Student> students = new List<Student>()
            {
                new Student{Id=1, Name="An", Score=8},
                new Student{Id=2, Name="Binh", Score=6},
                new Student{Id=3, Name="Chi", Score=9},
                new Student{Id=4, Name="Dung", Score=5}
            };
            var nhom = students.GroupBy(sv => sv.Score >=8 ? "Gioi" : sv.Score >= 6 ? "Kha" : "Trung Binh");
            foreach(var ds in nhom)
            {
                Console.WriteLine("Nhom sinh vien: {0}", ds.Key);
                foreach (Student sv in ds)
                    Console.WriteLine("{0} - {1}", sv.Name, sv.Score);
            }
            Console.ReadLine();
        }
    }
}
