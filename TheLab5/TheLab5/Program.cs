using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace TheLab5
{
    internal class Program 
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите n");
            double n = Convert.ToDouble(Console.ReadLine());
            double s1 = 0;
            double s2 = 1;
            
            
            for (int i = 0; i <= n; i++)
            {
                s1 = Math.Pow(i, 2);

                for (int j = i; j <= n; j++)
                {
                    s2 = 2 * j;
                }
                    
            }
            Console.WriteLine(s1 - s2);
        }
    }
}
