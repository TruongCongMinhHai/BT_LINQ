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
            int dem = numbers.Count(so => so % 2 == 0);
            Console.WriteLine("So phan tu chan trong danh sach: {0}",dem);
            Console.ReadLine();
        }
    }
}
