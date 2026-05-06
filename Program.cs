using System;

namespace NumericalIntegrationAndListProcessing
{
    public delegate double Function(double x);
    public delegate double BinaryFunction(double x, double y);

    public class NumericalIntegration
    {
        public double IntegrateRectangular(double a, double b, double epsilon, Function f)
        {
            double integral = 0.0;
            double integralPrev = 0.0;
            double delta = double.MaxValue;
            int n = 1;

            while (delta > epsilon)
            {
                integralPrev = integral;
                integral = 0.0;
                double h = (b - a) / Math.Pow(2, n);

                for (double x = a + h / 2; x < b; x += h)
                {
                    integral += f(x);
                }

                integral *= h;
                delta = RungeRule(integral, integralPrev, n);
                n++;
            }

            return integral;
        }

        private double RungeRule(double integral, double integralPrev, int n)
        {
            return Math.Abs(integral - integralPrev) / (Math.Pow(2, n) - 1);
        }
    }

    public class ListProcessing
    {
        public double FoldL(double[] array, BinaryFunction f)
        {
            double result = array[0];
            for (int i = 1; i < array.Length; i++)
            {
                result = f(result, array[i]);
            }
            return result;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Численное интегрирование
            Console.WriteLine("Интегралы:");

            NumericalIntegration numericalIntegration = new NumericalIntegration();

            Function[] functions = {
                x => (Math.Pow(x, 2) + Math.Sin(0.48 * (x + 2)) / Math.Exp(Math.Pow(x, 2) + 0.38)),
                x => (Math.Sqrt(2 + Math.Pow(x, 2))) / ((1 + Math.Cos(2 * x)) * Math.Sqrt(1 - Math.Pow(x, 2))),
                x => (x / Math.Pow(Math.Sin(2 * x), 3))
            };

            double[] aValues = { 0.4, 0.0, 0.1 };
            double[] bValues = { 0.6, 1.0, 0.5 };

            for (int i = 0; i < functions.Length; i++)
            {
                double integral = numericalIntegration.IntegrateRectangular(aValues[i], bValues[i], 0.0001, functions[i]);
                Console.WriteLine($"Integral {i + 1}: {integral}");
            }

            // Обработка списков
            Console.WriteLine("\nСписки:");

            ListProcessing listProcessing = new ListProcessing();

            double[] list = { 1, 2, 3, 4, 5 };

            Function[] mapFunctions = {
                x => Math.Exp(x),
                x => 1 / x,
                x => Math.Floor(x)
            };

            BinaryFunction[] foldFunctions = {
                (x, y) => Math.Sqrt(x * y),
                (x, y) => x + y,
                (x, y) => Math.Min(x, y)
            };

            foreach (var mapFunction in mapFunctions)
            {
                Console.WriteLine($"Map: {mapFunction(1) + " " + mapFunction(2) + " " + mapFunction(3) + " " + mapFunction(4) + " " + mapFunction(5)}");
            }

            foreach (var foldFunction in foldFunctions)
            {
                Console.WriteLine($"Fold: {listProcessing.FoldL(list, foldFunction)}");
            }
        }
    }
}
