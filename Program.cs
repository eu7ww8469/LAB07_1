using System;
using System.Linq;
namespace LAB07

{
    class Program
    {
        static void Main(string[] args)
        {
            Equation[] equations =
            {
                new LinearEquation(2, -6),
                new LinearEquation(3, -9),
                new LinearEquation(4, 8),
                new LinearEquation(5, -10),
                new LinearEquation(2, 4),

                new QuadraticEquation(1, -5, 6),
                new QuadraticEquation(1, -4, 4),
                new QuadraticEquation(1, 0, -9),
                new QuadraticEquation(1, 2, 5),
                new QuadraticEquation(2, -7, 3)
            };
            Equation maxEquation = equations[0];

            foreach (Equation equation in equations)
            {
                if (equation.Solve().Length >
                    maxEquation.Solve().Length)
                {
                    maxEquation = equation;
                }
            }

            Console.WriteLine("Уравнение с наибольшим количеством корней:");
            Console.WriteLine(maxEquation);
            Console.WriteLine(
                "Количество корней: " +
                maxEquation.Solve().Length);

            var quadraticEquations = equations
                .OfType<QuadraticEquation>()
                .ToArray();

            QuadraticEquation minD = quadraticEquations[0];

            foreach (QuadraticEquation equation in quadraticEquations)
            {
                if (equation.Discriminant < minD.Discriminant)
                {
                    minD = equation;
                }
            }

            Console.WriteLine("\nКвадратное уравнение с минимальным дискриминантом:");
            Console.WriteLine(minD);
            Console.WriteLine(
                "Дискриминант: " + minD.Discriminant);
        }
    }
}
