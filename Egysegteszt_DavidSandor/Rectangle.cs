using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Egysegteszt_DavidSandor
{
    public class Rectangle
    {
        public static double CalculateArea(double width, double height)
        {
            if (0 > width || height < 0) { throw new ArgumentException("NEGATÍV"); }  else { return width * height; }
        }
        static void Main(string[] args)
        {
            Console.Write("Add meg a téglalap a-oldalát: ");
            double a = Convert.ToDouble(Console.ReadLine());
            Console.Write("Add meg a téglalap b-oldalát: ");
            double b = Convert.ToDouble(Console.ReadLine());
            Console.Write($"A téglalap területe: {CalculateArea(a,b)}");
            Console.ReadKey();
        }
    }
}
