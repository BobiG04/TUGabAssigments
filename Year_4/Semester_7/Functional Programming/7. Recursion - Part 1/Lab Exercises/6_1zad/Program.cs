namespace _6_1zad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());

            Console.Write(SumNumber(n));
        }

        static int SumNumber(int n)
        {
            if (n <= 0) return 0;
            return n + SumNumber(n - 1);
        }
    }
}
