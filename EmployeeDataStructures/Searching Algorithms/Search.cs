using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeDataStructures.Searching_Algorithms
{
    public static class Search
    {
        /// <summary>
        /// Binary Search on a sorted int array. Returns true if target is found.
        /// Time Complexity: O(log n)
        /// </summary>
        public static bool BinarySearch(int[] arr, int target, int left, int right)
        {
            if (left > right)
            {
                return false;
            }

            // Prevents integer overflow on very large arrays
            int mid = left + (right - left) / 2;


            if (target == arr[mid])
            {
                return true;
            }

            if (target > arr[mid])
            {
                return BinarySearch(arr, target, mid + 1, right);
            }
            else
            {
                return BinarySearch(arr, target, left, mid - 1);
            }
        }



        /// <summary>
        /// Binary Search on a sorted Employee array by ID. Returns the Employee if found, otherwise null.
        /// Time Complexity: O(log n)
        /// </summary>
        public static Employee? BinarySearch(Employee[] arr, int targetId, int left, int right)
        {
            if (left > right)
            {
                return null;
            }

            int mid = left + (right - left) / 2;


            if (targetId == arr[mid].ID)
            {
                return arr[mid];
            }

            if (targetId > arr[mid].ID)
            {
                return BinarySearch(arr, targetId, mid + 1, right);
            }
            else
            {
                return BinarySearch(arr, targetId, left, mid - 1);
            }
        }
    }
}
