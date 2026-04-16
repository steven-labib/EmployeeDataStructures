using EmployeeDataStructures.Demos;

namespace EmployeeDataStructures
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // LinkedList
            LinkedListDemo.RunCustomLinkedList();
            LinkedListDemo.RunBuiltInLinkedList();
            LinkedListDemo.RunCircularLinkedList();

            // Stack & Queue
            StackDemo.Run();
            QueueDemo.Run();

            // Sorting
            SortingDemo.RunLinkedListSorting();
            SortingDemo.RunArraySorting();

            // Searching
            SearchDemo.RunBinarySearchInt();
            SearchDemo.RunBinarySearchEmployee();

            // Binary Search Tree
            BSTDemo.RunRecursive();
            BSTDemo.RunIterative();
        }
    }
}
