using System.Globalization;

namespace _6_5zad
{
    internal class Program
    {
        static ulong[] numbers;
        static void Main(string[] args)
        {
            uint n = uint.Parse(Console.ReadLine());

            Console.Write(Fibonachi1(n) + "\n");

            numbers = new ulong[n + 2];
            numbers[0] = 1;
            numbers[1] = 1;
            ulong result = Fibonachi2(n);
            Console.Write($"{n} -> {result} \n");

            Console.Write(FibonachiIterative(n) + "\n");
        }

        static ulong Fibonachi1 (uint n)
        {
            if (n <= 2) return 1;
            else return Fibonachi1(n - 1) + Fibonachi1(n - 2);
        }

        static ulong Fibonachi2 (uint n)
        {
            
            if (numbers[n]==0)
            {
                numbers[n] = Fibonachi2(n - 1) + Fibonachi2(n - 2);
            }
            return numbers[n];
        }

        static ulong FibonachiIterative(uint n)
        {
            ulong fn = 1;
            ulong fnMinus1 = 1;
            ulong fnMinus2 = 1;
            for(int i = 2; i<= n; i++)
            {
                fn = fnMinus1 + fnMinus2;
                fnMinus2 = fnMinus1;
                fnMinus1 = fn;
            }
            return fn;
        } 
    }
}
