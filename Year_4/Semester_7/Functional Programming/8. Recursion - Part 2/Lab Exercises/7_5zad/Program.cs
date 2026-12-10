namespace _7_5zad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());

            Console.Write("Binary number: ");
            PrintBinary(n);
        }

        static void PrintBinary(int n)
        {
            if(n==0)
            {
                Console.Write(0);
                return;
            }
            if (n < 0)
            {
                Console.Write("-");
                n = -n;
            }
            PrintBinaryHelper(n);
            Console.WriteLine();
        }

        static void PrintBinaryHelper(int n)
        {
            if (n == 0) return;
            PrintBinaryHelper(n / 2);
            Console.Write(n % 2);
        }
    }
}
