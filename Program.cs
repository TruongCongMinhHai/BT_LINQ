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

            List<int> numbers = new List<int> {1,2,3,4,5,6,7,8};

            var ds1 = numbers.Where(so => so % 2 == 0);

            Console.WriteLine("Cac so chan trong danh sach:");
            foreach(int i in ds1)
                Console.Write("{0} ", i);

            Console.ReadLine();
        }
    }
}