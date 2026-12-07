using System;

namespace KT1
{
        public class Complex
    {
                public double Re { get; }

        public double Im { get; }

        public Complex(double re, double im)
        {
            Re = re;
            Im = im;
        }


        public static Complex operator +(Complex a, Complex b)
        {
            return new Complex(a.Re + b.Re, a.Im + b.Im);
        }


        public static Complex operator -(Complex a, Complex b)
        {
            return new Complex(a.Re - b.Re, a.Im - b.Im);
        }


        public static Complex operator -(Complex a)
        {
            return new Complex(-a.Re, -a.Im);
        }

    
        public static Complex operator *(Complex a, Complex b)
        {
            return new Complex(a.Re * b.Re - a.Im * b.Im,
                               a.Re * b.Im + a.Im * b.Re);
        }

        public static Complex operator /(Complex a, Complex b)
        {
            double denominator = b.Re * b.Re + b.Im * b.Im;
            if (denominator == 0)
                throw new DivideByZeroException("Деление на нулевое комплексное число.");

            return new Complex((a.Re * b.Re + a.Im * b.Im) / denominator,
                               (a.Im * b.Re - a.Re * b.Im) / denominator);
        }

        public static bool operator ==(Complex a, Complex b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return a.Re == b.Re && a.Im == b.Im;
        }

        public static bool operator !=(Complex a, Complex b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            if (obj is Complex other)
                return this == other;
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Re, Im);
        }

       
        public override string ToString()
        {
            string sign = Im >= 0 ? "+" : "-";
            double imAbs = Math.Abs(Im);
            return $"{Re} {sign} {imAbs}i";
        }
    }
}
