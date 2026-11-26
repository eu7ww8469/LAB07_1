
using System;

namespace LAB07
{
    public class LinearEquation : Equation
    {
        public double A { get; private set; }
        public double B { get; private set; }
        public LinearEquation(double a, double b)
            : base(new double[] { a, b }, "Линейное уравнение")
        {
            A = a;
            B = b;

            HasRealRoots = Math.Abs(A) > 1e-10 ||
                           Math.Abs(B) < 1e-10;
        }
        public override double[] Solve()
        {
            if (Math.Abs(A) < 1e-10)
            {
                HasRealRoots = Math.Abs(B) < 1e-10;
                return Array.Empty<double>();
            }

            HasRealRoots = true;

            double x = -B / A;

            return new double[] { x };
        }

        public override string ToString()
        {
            return $"Линейное уравнение: {A}x + {B} = 0";
        }
    }
}
