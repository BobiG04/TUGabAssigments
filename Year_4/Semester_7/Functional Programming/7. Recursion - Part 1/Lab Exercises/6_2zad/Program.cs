namespace _6_2zad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double x = double.Parse(Console.ReadLine());
            int n = int.Parse(Console.ReadLine());

            Console.WriteLine(Math.Round(Expodent(x,n),2));
        }

        static double Expodent(double x, int n)
        {
            if (n <= 0) return 1.0;
            double currentTerm = Power(x, n) / Factorial(n);
            return currentTerm + Expodent(x, n - 1);
        }

        static double Factorial(int n)
        {
            if (n > 1) return n * Factorial(n - 1);
            else return 1.0;
        }

        static double Power(double x, int n)
        {
            if (n <= 0) return 1.0;
            return x * Power(x, n - 1);
        }
    }
}
