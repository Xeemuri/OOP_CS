using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Point A = new Point(2,3);
            //A.SetX(2);
            //A.SetY(3);
            //A.X = 22;
            //A.Y = 33;
            A.Print();

            Point B = new Point(7, 8);
            Point C = A + B;
            C.Print();
        }

    }
}
