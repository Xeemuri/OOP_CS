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
        public Fraction(Fraction other)
        {
            this.Integer = other.Integer;
            this.Numerator = other.Numerator;
            this.Denominator = other.Denominator;

        }
        ~Fraction()
        {
            Console.WriteLine($"Destructor:{this.GetHashCode()}");
        }

        public static Fraction operator *(Fraction l, Fraction r)
        {
            Fraction left = new Fraction(l);
            Fraction right= new Fraction(r);
            left.ToImproper();
            right.ToImproper();
            return new
                Fraction(left.Numerator * right.Numerator, left.Denominator * right.Denominator).Reduce().ToProper();
        }
        public static Fraction operator/ (Fraction l, Fraction r)
        {
            return l * r.Inverted();
        }
        Fraction Reduce()
        {
            int more = Numerator, less = Denominator;
            int rest;
            do
            {
                rest = more % less;
                more = less;
                less = rest;
            } while (rest != 0);
            int GCD = more;
            Numerator /= GCD;
            Denominator /= GCD;
            return this;
        }

        public static Fraction operator ++(Fraction fraction)
        {
            fraction.Integer++;
            return fraction;
        }

        // Comparison operators:
        public static bool operator ==(Fraction l, Fraction r)
        {
           Fraction left = new Fraction(l);
            Fraction right = new Fraction(r);
            left.ToImproper();
            right.ToImproper();
            return left.Numerator * right.Denominator == right.Numerator * left.Denominator;
        }
        public static bool operator !=(Fraction l, Fraction r)
        {
            return !(l == r);
        }
        Fraction Inverted()
        {
            Fraction inverted = new Fraction(this);
            inverted.ToImproper();
            (inverted.Numerator, inverted.Denominator) = (inverted.Denominator, inverted.Numerator);
            return inverted;
        }
        Fraction ToImproper()
        {
            Numerator += Integer * Denominator;
            Integer = 0;
            return this;
        }
        Fraction ToProper()
        {
            Integer += Numerator / Denominator;
            Numerator %= Denominator;
            return this;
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
