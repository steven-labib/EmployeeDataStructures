using EmployeeDataStructures.Searching_Algorithms;
using EmployeeDataStructures.Sorting_Algorithms;
using System;

namespace EmployeeDataStructures.Demos
{
    public static class SearchDemo
    {
        public static void RunBinarySearchInt()
        {
            Console.WriteLine("\n========== Binary Search on int[] ==========");

            int[] searchArr = { 10, 3, 5, 12, 20, 25, 9, 11 };
            SortArray.InsertionSort(searchArr);

            Console.WriteLine($"Sorted array: {string.Join(", ", searchArr)}");

            // Fixed: must be Length - 1 (valid last index)
            bool found = Search.BinarySearch(searchArr, 9, 0, searchArr.Length - 1);
            Console.WriteLine($"Search 9  => {(found ? "Found" : "Not Found")}");

            bool notFound = Search.BinarySearch(searchArr, 100, 0, searchArr.Length - 1);
            Console.WriteLine($"Search 100 => {(notFound ? "Found" : "Not Found")}");
        }



        public static void RunBinarySearchEmployee()
        {
            Console.WriteLine("\n========== Binary Search on Employee[] ==========");

            // 1. Create array of employees
            Employee[] employees = {
                new Employee(25, 5000, "IT", "Ahmed"),
                new Employee(30, 7000, "HR", "Sara"),
                new Employee(22, 4500, "Finance", "Mohamed"),
                new Employee(28, 6000, "IT", "Fatma"),
                new Employee(35, 9000, "Marketing", "Ali"),
                new Employee(27, 5500, "HR", "Nour"),
                new Employee(32, 8000, "Finance", "Omar")
            };

            // 2. Print before sorting
            Console.WriteLine("Before Sort:");
            foreach (var emp in employees)
                Console.WriteLine($"  {emp}");

            // 3. Sort by ID (uses CompareTo)
            Array.Sort(employees);

            Console.WriteLine("\nAfter Sort (by ID):");
            foreach (var emp in employees)
                Console.WriteLine($"  {emp}");


            // 4. Use actual IDs from the sorted array to search
            int firstId = employees[0].ID;
            int lastId = employees[employees.Length - 1].ID;
            int middleId = employees[employees.Length / 2].ID;

            // 5. Search for existing and non-existing IDs
            Console.WriteLine("\n===== Search Results =====");

            int[] idsToSearch = { firstId, middleId, lastId, 9999 };

            foreach (var id in idsToSearch)
            {
                var result = Search.BinarySearch(employees, id, 0, employees.Length - 1);

                if (result != null)
                    Console.WriteLine($"ID {id}: Found -> {result}");
                else
                    Console.WriteLine($"ID {id}: Not Found");
            }
        }
    }
}
