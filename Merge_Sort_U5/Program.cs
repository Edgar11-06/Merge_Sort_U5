using System;
using Merge_Sort_U5;

namespace Merge_Sort_U5
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] datos = { 38, 27, 43, 3, 9, 82, 10 };

            Order.MergeSortMethod(datos);

            Console.WriteLine("Arreglo ordenado (MergeSort):");
            foreach (int n in datos)
                Console.Write(n + " ");
        }
    }
}
