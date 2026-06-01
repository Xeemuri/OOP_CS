using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fraction
{
    internal class Fraction
    {
        public int Integer { get; set; }
        public int Numerator { get; set; }
        int denominator;

        public int Denominator
        {
            get => denominator;
            set => denominator = value == 0 ? 1 : value;
        }

        public Fraction(int integer)
        {
            this.Integer = integer;
            this.Numerator = 0;
            this.Denominator = 1;
            Console.WriteLine($"DefaultConstructor:{this.GetHashCode()}");

        }
        public Fraction()
        {
            this.Integer = 0;
            this.Numerator = 0;
            this.Denominator = 1;
            Console.WriteLine($"1ArgConstructor:{this.GetHashCode()}");
        }
        public Fraction(int numerator, int denominator)
        {
            this.Integer = 0;
            this.Numerator = numerator;
            this.Denominator = denominator;
            Console.WriteLine($"Constructor:{this.GetHashCode()}");
        }
        public Fraction(int integer, int numerator, int denominator)
        {
            this.Integer = integer;
            this.Numerator = numerator;
            this.Denominator = denominator;
            Console.WriteLine($"Constructor:{this.GetHashCode()}");
        }
        public void Print()
        {
            if (Integer != 0) Console.Write(Integer);
            if (Numerator != 0)
            {
                if (Integer != 0) Console.Write("(");
                Console.Write($"{Numerator}/{Denominator}");
                if (Integer != 0) Console.Write(")");
            }
            else if (Integer == 0) Console.Write(0);
            Console.WriteLine();
        }
    }
}
