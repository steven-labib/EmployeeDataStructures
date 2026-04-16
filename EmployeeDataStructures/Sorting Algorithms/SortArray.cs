using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace EmployeeDataStructures.Sorting_Algorithms
{
    public class SortArray
    {
        //===============================================
        //              Selection Sort
        //===============================================
        public static void SelectionSort(int[] arr)
        {
            // Loop over each index
            for (int i = 0; i < arr.Length - 1; i++)
            {
                // Find the index of the minimum element in the remaining array
                int minIndex = GetMinIndex(arr, i);

                // Swap if needed
                if (minIndex != i)
                    (arr[i], arr[minIndex]) = (arr[minIndex], arr[i]);
            }
        }


        private static int GetMinIndex(int[] arr, int startIndex)
        {
            int minIndex = startIndex;
            for (int i = startIndex + 1; i < arr.Length; i++)
            {
                if (arr[i] < arr[minIndex])
                {
                    minIndex = i;
                }
            }
            return minIndex;
        }



        //===============================================
        //               Bubble Sort
        //===============================================
        public static void BubbleSort(int[] arr)
        {
            int iteration = 0;
            bool sorted = false;
            while (iteration < arr.Length && !sorted)
            {
                sorted = true;
                for (int index = 0; index < arr.Length - iteration - 1; index++)
                {
                    // CompareTo returns:
                    //   positive -> element is greater
                    //   negative -> element is smaller
                    //   zero     -> elements are equal
                    if (arr[index].CompareTo(arr[index + 1]) > 0)
                    {
                        // Swap
                        (arr[index], arr[index + 1]) = (arr[index + 1], arr[index]);
                        sorted = false;
                    }
                }
                iteration++;
            }
        }



        //===============================================
        //                Merge Sort
        //===============================================
        public static void MergeSort(int[] arr)
        {
            MergeSort(arr, 0, arr.Length - 1);
        }


        private static void MergeSort(int[] arr, int left, int right)
        {
            // Base case
            if (left >= right)
            {
                return;
            }

            // Virtual divide
            int mid = (left + right) / 2;

            // Left side
            MergeSort(arr, left, mid);

            // Right side
            MergeSort(arr, mid + 1, right);

            // Merge the two halves
            Merge(arr, left, mid, mid + 1, right);
        }


        private static void Merge(int[] arr, int leftStart, int leftEnd, int rightStart, int rightEnd)
        {
            int[] Total = new int[rightEnd - leftStart + 1];
            int k = 0;
            int index = leftStart;

            // Merge: pick the smaller element from each side
            while (leftStart <= leftEnd && rightStart <= rightEnd)
            {
                if (arr[leftStart] < arr[rightStart])
                {
                    Total[k++] = arr[leftStart++];
                }
                else
                {
                    Total[k++] = arr[rightStart++];
                }
            }

            // Copy any remaining elements from the left side
            while (leftStart <= leftEnd)
            {
                Total[k++] = arr[leftStart++];
            }

            // Copy any remaining elements from the right side
            while (rightStart <= rightEnd)
            {
                Total[k++] = arr[rightStart++];
            }

            // Write back into the original array
            for (int i = 0; i < Total.Length; i++)
            {
                arr[index++] = Total[i];
            }
        }



        //===============================================
        //                Quick Sort
        //===============================================
        public static void QuickSort(int[] arr, int low, int high)
        {
            // Base case: one element or invalid range
            if (low >= high)
                return;

            int pivotIndex = Partition(arr, low, high);

            // Recursively sort left and right sides
            QuickSort(arr, low, pivotIndex - 1);
            QuickSort(arr, pivotIndex + 1, high);
        }


        // Note: low and high are indices (not values)
        //       pivot is a value
        private static int Partition(int[] arr, int low, int high)
        {
            int pivot = arr[high];
            int i = low - 1; // i starts outside the array

            for (int j = low; j < high; j++)
            {
                if (arr[j] < pivot)
                {
                    i++;
                    (arr[i], arr[j]) = (arr[j], arr[i]);
                }
            }

            (arr[i + 1], arr[high]) = (arr[high], arr[i + 1]);

            return i + 1;
        }



        //===============================================
        //              Insertion Sort
        //===============================================
        /*
            1. Pick the current element
            2. Compare it with the previous one
            3. If smaller -> shift the previous element forward and go back
               (keep going until a smaller element is found or the start is reached)
            4. If larger -> leave it in place
            5. Move to the next element and repeat
        */
        public static void InsertionSort(int[] Data)
        {
            for (int index = 1; index < Data.Length; index++)
            {
                int key = Data[index];
                int j = index - 1;
                while (j >= 0 && Data[j] > key)
                {
                    Data[j + 1] = Data[j];
                    j--;
                }

                Data[j + 1] = key;
            }
        }
    }
}
