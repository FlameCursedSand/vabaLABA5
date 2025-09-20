using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheLab5While
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите n");
            double n = Convert.ToDouble(Console.ReadLine());
            double s1 = 0;
            double s2 = 1;
            int i = 0;
            int j = i;

            while (i <= n)
            {
                s1 = Math.Pow(i, 2);

                while (j <= n)
                {
                    s2 = 2 * j;
                    j++;
                }
                i++;
            }
            Console.WriteLine(s1 - s2);
        }
    }
}
