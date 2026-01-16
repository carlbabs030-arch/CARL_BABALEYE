using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GDIDrawer;
using System.Drawing;
using System.Threading;

namespace lab1prac1666
{
    internal class Program
    {
        static void Main(string[] args)
        {

            double dCurrency = 0.0;
            CDrawer canvas= new CDrawer(800,600);
            Console.Write("How much money do you wish to convert?: ");
            double.TryParse(Console.ReadLine(),out dCurrency);

            double round = Math.Round(dCurrency *20) /20;

            Console.WriteLine($"User entry of {dCurrency:f2} interpreted and rounded to {round:f2}");
           // Consoe
        }
    }
}
