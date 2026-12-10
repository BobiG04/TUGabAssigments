namespace _6_4zad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());

            Console.WriteLine();
            PrintNumbers(n);
            Console.WriteLine();
            PrintNumbersReverse(n);
            Console.WriteLine();
            PrintStars(n);

        }

        static void PrintNumbers (int n)
        {

            if (n == 0) return;
            Console.Write(n + ", ");
            PrintNumbers(n - 1);

        }

        static void PrintNumbersReverse(int n)
        {
            if (n > 1) PrintNumbersReverse(n - 1);
            Console.Write(n + ", ");
            return;
        }

        static void PrintStars(int n)
        {
            if (n == 0) return;
            Console.Write("*");
            PrintStars(n-1);
        }
    }
}
