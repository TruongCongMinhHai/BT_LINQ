using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BT_LINQ
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Truong Cong Minh Hai - 2415053122315 - 225LTC#02");
            Console.WriteLine("----------------------");
            List<int> numbers = new List<int> { 3, 2, 1, 4, 5, 6, 7, 8 };
            var ds1 = numbers.OrderByDescending(so => so);
            Console.WriteLine("Sap xep danh sach giam dan:");
            foreach (int i in ds1)
                Console.Write("{0} ", i);
            Console.ReadLine();
        }
    }
}
