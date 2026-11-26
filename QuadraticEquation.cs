
using System;

namespace LAB07
{
    public class QuadraticEquation : Equation
    {
        public double A { get; private set; }
        public double B { get; private set; }
        public double C { get; private set; }
        public double Discriminant
        {
            get { return B * B - 4 * A * C; }
        }
        public QuadraticEquation(double a, double b, double c)
            : base(new double[] { a, b, c },
                   "Квадратное уравнение")
        {
            A = a;
            B = b;
            C = c;

            HasRealRoots = Solve().Length > 0;
        }

        public override double[] Solve()
        {
            const double eps = 1e-10;

            if (Math.Abs(A) < eps)
            {
                if (Math.Abs(B) < eps)
                {
                    HasRealRoots = Math.Abs(C) < eps;
                    return Array.Empty<double>();
                }

                HasRealRoots = true;
                return new double[] { -C / B };
            }

            double d = Discriminant;

            if (d < -eps)
            {
                HasRealRoots = false;
                return Array.Empty<double>();
            }

            if (Math.Abs(d) < eps)
            {
                HasRealRoots = true;

                double x = -B / (2 * A);

                return new double[] { x };
            }

            double sqrtD = Math.Sqrt(d);

            double x1 = (-B - sqrtD) / (2 * A);
            double x2 = (-B + sqrtD) / (2 * A);

            HasRealRoots = true;

            return new double[] { x1, x2 };
        }
        public override string ToString()
        {
            return $"Квадратное уравнение: {A}x² + {B}x + {C} = 0";
        }
    }
}
