using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HCFOfTwoNumbers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter first number:");
            int num1=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter second number:");
            int num2 = Convert.ToInt32(Console.ReadLine());
           Console.WriteLine("HCF = {0}", CalculateHCF(num1, num2));

        }
        public static int CalculateHCF(int n1,int n2)
        {
            int x = n1;
            int y= n2;
            if (y != 0)
            {
                int r = x % y;
                x = y;
                y = r;
                return CalculateHCF(x, y);
            }
            else {
                return n1;
            }
            
        }
    }
}
