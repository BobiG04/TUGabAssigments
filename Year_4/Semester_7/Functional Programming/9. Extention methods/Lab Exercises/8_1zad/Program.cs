using System.Xml.Linq;

namespace _8_1zad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 5, 3, 1, 2, 4 };
            Console.Write("No sorted array: \n");
            foreach (var element in arr)
            {
                Console.Write(element + " ");
            }
            Console.WriteLine();
            Console.Write("Bubble sorted array: \n");
            arr.BubbleSort();
            arr.GetArrayElements();

            int[] arr2 = { 3, 2, 4, 1, 5 };

            Console.Write("No sorted array 2: \n");
            foreach (var element in arr2)
            {
                Console.Write(element + " ");
            }
            Console.WriteLine();
            Console.Write("Selection sorted array 2: \n");
            arr2.SelectionSort();
            arr2.GetArrayElements();

            Console.Write("Array 1 in order: \n");
            arr.GetArrayElements();
            Console.Write("Array 1 in reverse: \n");
            arr.GetArrayElementsRev();

            Console.Write("Array 2 in order: \n");
            arr2.GetArrayElements();
            Console.Write("Array 2 in reverse: \n");
            arr2.GetArrayElementsRev();
        }
    }
}
