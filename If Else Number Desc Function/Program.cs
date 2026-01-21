using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace If_Else_Number_Desc_Function
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("insert number 1: ");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.Write("insert into 2: ");
            int b = Convert.ToInt32(Console.ReadLine());
            Console.Write("insert into 3: ");
            int c = Convert.ToInt32(Console.ReadLine());
            Console.Write("insert into 4 ");
            int d = int.Parse(Console.ReadLine());

            if (a < b)
            {
                int t = a;
                a = b;
                b = t;
            }
            if (a < c)
            {
                int t = a;
                a = c;
                c = t;
            }
            if (a < d)
            {
                int t = a;
                a = d;
                d = t;
            }
            if (b < c)
            {
                int t = b;
                b = c;
                c = t;
            }
            if (b < d)
            {
                int t = b;
                b = d;
                d = t;
            }
            if (c < d)
            {
                int t = c;
                c = d;
                d = t;
            }

            Console.WriteLine($"A={a}, B={b}, C={c}, D={d}");
            Console.ReadKey();
        }

    }
}
