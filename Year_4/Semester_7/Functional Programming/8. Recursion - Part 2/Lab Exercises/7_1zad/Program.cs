namespace _7_1zad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int m = int.Parse(Console.ReadLine());
            int n = int.Parse(Console.ReadLine());
            Console.Write("Expression 1: " + Expression1(n));
            Console.Write("\nExpression 2: " + Expression2(n));
            Console.Write("\nLucas Expression: " + LucasExpression(n));
            Console.Write("\nSumming Recursive: " + SumMNRecursive(m, n));
            Console.Write("\nSumming Iteral: " + SumMNIteral(m,n));
        }

        static double Expression1 (double n)
        {
            if (n <= 0) return 0.0;
            return Expression1(n - 1) + 1 / Math.Pow(2, n);
        }

        static double Expression2 (double n)
        {
            if (n <= 1) return 1.0;
            return (1 / n) + Expression2(n - 1);
        } 

        static double LucasExpression (double n)
        {
            if (n == 0) return 2;
            if (n == 1) return 1;
            return LucasExpression(n - 1) + LucasExpression(n - 2);
        }

        static int SumMNRecursive (int m, int n)
        {
            if (m > n) return 0;
            if (m == n) return m;
            return m + SumMNRecursive(m + 1, n);
        }

        static int SumMNIteral(int m, int n)
        {
            int sum = 0;
            for (int i = m; i <= n; i++)
                sum += i;
            return sum;
        }
    }
}
