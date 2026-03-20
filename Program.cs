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
        public static void Main(string[] args)
        {
            Console.WriteLine("Truong Cong Minh Hai - 2415053122315 - 225LTC#02");
            Console.WriteLine("----------------------");
            List<int> ds = new List<int> {1,2,2,3,4,4,5 };
            var dsKoTrung = ds.Distinct();
            Console.WriteLine("Danh sach khong trung:");
            foreach (int i in dsKoTrung)
                Console.Write("{0} ",i);
            Console.ReadLine();
        }
    }
}
