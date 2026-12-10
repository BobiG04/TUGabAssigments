namespace _6_3zad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = int.Parse(Console.ReadLine());

            Console.Write("Iterative solution: \n");
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine('\x3e');
            }

            Console.Write("Recursive solution: \n");
            NewLine(n);
        }

        static void NewLine(int n)
        {
            if (n == 0) return;
            Console.WriteLine('\x3e');
            NewLine(n - 1);
        }
    }
}
