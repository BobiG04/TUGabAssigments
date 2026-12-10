namespace _7_6zad
{
    internal class Program
    {
        static void Main(string[] args)
        {

            double resultIter = IterativeIntegral(0, 3, x => x * x, 1000);
            double resulRec = RecursiveIntegral(0, 3, x => x * x, 1000);


        }

        static double IterativeIntegral(double a, double b, Func<double, double> f, int steps = 1000)
        {
            double h = (b - a) / steps;
            double sum = 0.0;

            for(int i = 0; i<steps;i++)
            {
                double x = a + i * h;
                sum += f(x) * h;
            }
            return sum;
        }

        static double RecursiveIntegral(double a, double b, Func<double, double> f, int steps = 1000)
        {
            if (steps <= 0) return 0.0;

            double h = (b - a) / steps;
            return (f(a) * h) + RecursiveIntegral(a + h, b, f, steps - 1);
        }
    }
}
