using System;

namespace LabWork
{
    class Program
    {
        static void Main()
        {
            DoublyLinkedList list = new DoublyLinkedList();

            Console.Write("Enter the number of elements: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Enter element {i + 1}: ");
                list.AddLast(long.Parse(Console.ReadLine()));
            }

            Console.WriteLine("\n--- Results ---");

            var f5 = list.FindFirstMultipleOfFive();
            Console.WriteLine("First multiple of 5: " + (f5?.ToString() ?? "not found"));

            Console.WriteLine("Sum of even positions: " + list.SumEvenPositions());

            if (list.Count > 0) Console.WriteLine($"Element at index 0: {list[0]}");

            Console.Write("\nEnter threshold for filtering: ");
            long threshold = long.Parse(Console.ReadLine());

            Console.Write("Filtered list: ");
            foreach (var val in list.FilterGreater(threshold))
            {
                Console.Write(val + " ");
            }
            Console.WriteLine();

            list.RemoveGreaterThenAverage();
            Console.Write("List after removing elements greater than average: ");
            foreach (var val in list)
            {
                Console.Write(val + " ");
            }
        }
    }
}
