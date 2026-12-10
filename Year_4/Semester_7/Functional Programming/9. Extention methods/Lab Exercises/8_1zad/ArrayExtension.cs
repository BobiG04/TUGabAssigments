using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace _8_1zad
{
    public static class ArrayExtension
    {
        public static void BubbleSort(this int[] input)
        {
            for (int i=0; i < input.Length-1; i++)
            {
                for(int j = 0; j < input.Length-1-i;j++)
                {
                    if (input[j] > input[j + 1])
                    {
                        int temp = input[j];
                        input[j] = input[j + 1];
                        input[j + 1] = temp;
                    }
                }
            }
        }

        public static void SelectionSort(this int[] input)
        {
            for (int i = 0; i < input.Length - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < input.Length; j++)
                {
                    if (input[j] < input[minIndex])
                    {
                        minIndex = j;
                    }
                }

                if (minIndex !=1)
                {
                    int temp = input[i];
                    input[i] = input[minIndex];
                    input[minIndex] = temp;
                }
            }
        }

        public static void GetArrayElements(this int[] input)
        {
            foreach (var element in input)
            {
                Console.Write(element + " ");
                
            }
            Console.WriteLine();
        }

        public static void GetArrayElementsRev(this int[] input)
        {
            for(int i = input.Length-1; i >= 0; i--)
            {
                Console.Write(input[i] + " ");
            }
            Console.WriteLine();
        }
    }
}
