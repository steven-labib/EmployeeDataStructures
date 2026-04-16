using EmployeeDataStructures.DataStructure;
using EmployeeDataStructures.Helpers;
using EmployeeDataStructures.Sorting_Algorithms;
using System;
using System.Diagnostics;

namespace EmployeeDataStructures.Demos
{
    public static class SortingDemo
    {
        public static void RunLinkedListSorting()
        {
            Console.WriteLine("\n========== LinkedList Sorting ==========");


            // ====== Bubble Sort - Memory & Time ======
            Console.WriteLine("\n========== Bubble Sort ==========");
            PerformanceHelper.MeasureMemory(() =>
            {
                var list = new DoubleLinkedList();
                list.AddLast(new Employee(45, 52525, "Finance", "Adel"));
                list.AddLast(new Employee(20, 58525, "HR", "Basma"));
                list.AddLast(new Employee(35, 60000, "IT", "Fady"));
                list.AddLast(new Employee(22, 45000, "Marketing", "Rana"));

                SortLinkedList.BubbleSort(list);
            });

            PerformanceHelper.MeasureTime(() =>
            {
                var list = new DoubleLinkedList();
                list.AddLast(new Employee(45, 52525, "Finance", "Adel"));
                list.AddLast(new Employee(20, 58525, "HR", "Basma"));
                list.AddLast(new Employee(35, 60000, "IT", "Fady"));
                list.AddLast(new Employee(22, 45000, "Marketing", "Rana"));

                SortLinkedList.BubbleSort(list);
            });


            // ====== Selection Sort ======
            Console.WriteLine("\n======= Selection Sort (LinkedList) =======");

            var selectionList = new DoubleLinkedList();
            selectionList.AddLast(new Employee(45, 52525, "Finance", "Waleed"));
            selectionList.AddLast(new Employee(20, 58525, "HR", "Dina"));
            selectionList.AddLast(new Employee(35, 60000, "IT", "Ehab"));
            selectionList.AddLast(new Employee(22, 45000, "Marketing", "Yasmine"));

            Console.WriteLine("Before Sort:");
            selectionList.Display();

            PerformanceHelper.MeasureMemory(() =>
            {
                SortLinkedList.SelectionSort(selectionList);
            });
            PerformanceHelper.MeasureTime(() =>
            {
                SortLinkedList.SelectionSort(selectionList);
            });

            Console.WriteLine("After Sort:");
            selectionList.Display();
        }



        public static void RunArraySorting()
        {
            Stopwatch sw = new Stopwatch();

            Console.WriteLine("\n============= Array Sorting Scenarios ============");


            // Scenario 1: Ascending Order
            Console.WriteLine("\n========== Scenario 1 - Ascending Order ==========");
            PerformanceHelper.MeasureTime(() =>
            {
                string[] names = { "Steven", "Antony", "George" };
                Array.Sort(names);

                foreach (var name in names)
                {
                    Console.Write(name + " ");
                }
            });


            // Scenario 2: Descending Order
            Console.WriteLine("\n========== Scenario 2 - Descending Order ==========");
            PerformanceHelper.MeasureTime(() =>
            {
                int[] numbers = { 5, 4, 8, 1, 9, 3 };
                Array.Sort(numbers);
                Array.Reverse(numbers);

                foreach (var num in numbers)
                {
                    Console.Write(num + " ");
                }
            });


            // Scenario 3: Sub-range Sort
            Console.WriteLine("\n\n========== Scenario 3 - Partial Sort ==========");
            PerformanceHelper.MeasureTime(() =>
            {
                string[] orders = { "VIP-Ayman", "VIP-Fayek", "VIP-Ashraf", "Tony", "Bola", "Steven" };
                int[] distance = { 15, 34, 23, 19, 63, 11 };

                // Sort the orders starting at index 3 for 3 elements, using distance as the key
                Array.Sort(distance, orders, 3, 3);

                foreach (var order in orders)
                {
                    Console.Write(order + " ");
                }
            });


            // Quick Sort
            Console.WriteLine("\n\n======= Quick Sort =======");
            int[] arr = { 10, 3, 5, 12, 20, 25, 9, 11 };

            sw.Restart();
            SortArray.QuickSort(arr, 0, arr.Length - 1);
            sw.Stop();

            Console.WriteLine("Sorted array:");
            Console.WriteLine(string.Join(", ", arr));
            Console.WriteLine($"Time taken in Quick Sort: {sw.Elapsed}");


            // Insertion Sort
            Console.WriteLine("\n======= Insertion Sort =======");
            int[] data = { 10, 3, 5, 12, 20, 25, 9, 11 };

            sw.Restart();
            SortArray.InsertionSort(data);
            sw.Stop();

            Console.WriteLine("Sorted array:");
            Console.WriteLine(string.Join(", ", data)); // Fixed: now prints 'data' not 'arr'
            Console.WriteLine($"Time taken in Insertion Sort: {sw.Elapsed}");
        }
    }
}
