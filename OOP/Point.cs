using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP
{
    internal class Point
    {
        double x, y;

        //public double X
        //{
        //    get
        //    {
        //        return x;
        //    }
        //    set
        //    {
        //        if (value > 100) value = 100;
        //        x = value;
        //    }
        //}
        //public double Y
        //{
        //    get
        //    {
        //        return y;
        //    }
        //    set
        //    {
        //        if(value > 100) value = 50;
        //        y = value;
        //    }
        //}

        //public double GetX()
        //{
        //    return x;
        //}
        //public double GetY()
        //{
        //    return y;
        //}
        //public void SetX(double x)
        //{
        //    this.x = x;
        //}
        //public void SetY(double y)
        //{
        //    this.y = y;
        //}

        //      Methods:
        public double X{ get; set; }
        public double Y{ get; set; }
        public double Z{ get; set; }

        //          Constructors:
        public Point(double x, double y)
        {
            this.X = x;
            this.Y = y;
        }
        public Point()
        {
            this.X = 0;
            this.Y = 0;
        }

        //          Operators:
        public static Point operator +(Point left, Point right)
        {
            Point result = new Point(left.X + right.X, left.Y + right.Y);
            return result;
        }
        public static Point operator ++(Point point)
        {
            Point result = new Point(++point.X, ++point.Y);
            return result;
        }
        public static Point operator -(Point left, Point right)
        {
            Point result = new Point(left.X - right.X, left.Y - right.Y);
            return result;
        }
        public static Point operator --(Point point)
        {
            Point result = new Point(--point.X, --point.Y);
            return result;
        }
        public static Point operator *(Point left, Point right)
        {
            Point result = new Point(left.X * right.X, left.Y * right.Y);
            return result;
        }
        public static Point operator /(Point left, Point right)
        {
            Point result = new Point(left.X / right.X, left.Y / right.Y);
            return result;
        }
        public static bool operator ==(Point left, Point right)
        {
            return ((left.X == right.X) && (left.Y == right.Y));
        }
        public static bool operator >(Point left, Point right)
        {
            return ((left.X > right.X) && (left.Y > right.Y));
        }
        public static bool operator <(Point left, Point right)
        {
            return ((left.X < right.X) && (left.Y < right.Y));
        }
        public static bool operator !=(Point left, Point right)
        {
            return !(left == right);
        }


        public void Print()
        {
            Console.WriteLine($"X = {X}, Y = {Y}");
        }
        public double Distance(Point left, Point right)
        {
            return Math.Sqrt(Math.Pow((left.X - right.X), 2) + Math.Pow((left.Y - right.Y), 2));
        }
    }
}
