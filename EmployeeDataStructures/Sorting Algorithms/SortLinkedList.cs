using EmployeeDataStructures.DataStructure;
using EmployeeDataStructures.DataStructure.LinkedList;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Net.Http.Headers;
using System.Security;
using System.Security.Cryptography;
using System.Text;

namespace EmployeeDataStructures.Sorting_Algorithms
{
    public static class SortLinkedList
    {
        //===============================================
        //                 Bubble Sort
        //===============================================
        #region Bubble Sort

        /*
          Algorithm:
          1. Start with a "swapped" flag set to true
          2. Loop through the list comparing adjacent nodes
             - If current > next, swap the data and mark swapped = true
          3. Repeat the whole pass until no swaps happen (list is sorted)

            Outer loop:
                while (swapped)

            Inner loop:
                current = Head
                while (current.Next != null)
                    compare current.Data with current.Next.Data
                    if current > current.Next -> SwapData
                    current = current.Next
         */

        public static void BubbleSort(DoubleLinkedList dataList)
        {
            bool swappedFlag = true;

            while (swappedFlag) // if something was swapped in the last pass, do another one
            {
                swappedFlag = false; // assume no swap happened
                var current = dataList.GetHead(); // start from the first node

                while (current.Next != null) // is there a next node? if yes, enter
                {
                    if (current.Data.CompareTo(current.Next.Data) > 0) // current > next?
                    {
                        current.SwapData(current.Next); // swap
                        swappedFlag = true; // mark that a swap happened
                    }
                    current = current.Next; // move to the next node
                }
            }
        }
        #endregion




        //===============================================
        //               Selection Sort
        //===============================================
        #region Selection Sort
        public static void SelectionSort(DoubleLinkedList list)
        {
            var current = list.GetHead();
            while (current != null)
            {
                var minNode = GetMinNode(current);
                if (minNode != current)
                {
                    current.SwapData(minNode);
                }
                current = current.Next;
            }
        }

        private static Node GetMinNode(Node startNode)
        {
            var minNode = startNode;
            var search = startNode.Next;
            while (search != null)
            {
                if (search.Data.CompareTo(minNode.Data) < 0)
                {
                    minNode = search;
                }
                search = search.Next;
            }
            return minNode;
        }
        #endregion




        //===============================================
        //                 Merge Sort
        //===============================================
        #region Merge Sort

        /*
         * Physical Split:
         *
         * Before:  1 <-> 2 <-> 3 <-> 4 <-> 5
         *                  ^
         *                middle
         *
         * After:   1 <-> 2    3 <-> 4 <-> 5
         *               |      |
         *              null  null
         *           ------   ---------
         *           List1      List2
         */
        public static Node MergeSort(Node head)
        {
            // Base case
            if (head == null || head.Next == null)
                return head;

            // Find middle
            Node middle = GetMiddle(head);

            // Split
            middle.Previous.Next = null;
            middle.Previous = null;

            // Recursive calls
            Node left = MergeSort(head);
            Node right = MergeSort(middle);

            // Merge
            return Merge(left, right);
        }


        /*
         * Slow/Fast Pointer Technique:
         *
         * slow moves 1 step, fast moves 2 steps.
         * When fast reaches the end -> slow is in the middle.
         *
         * Example (5 nodes):
         * -----------------------------------------
         * Start:   1 <-> 2 <-> 3 <-> 4 <-> 5
         *          ^
         *       slow,fast
         *
         * Step 1:  1 <-> 2 <-> 3 <-> 4 <-> 5
         *              ^        ^
         *            slow     fast
         *
         * Step 2:  1 <-> 2 <-> 3 <-> 4 <-> 5 -> null
         *                  ^               ^
         *                slow            fast
         *
         * Result: slow = 3 (middle node)
         */
        private static Node GetMiddle(Node head)
        {
            var slow = head;
            var fast = head;

            while (fast != null && fast.Next != null)
            {
                slow = slow.Next;
                fast = fast.Next.Next;
            }
            return slow;
        }


        /*
         * Compare & Link Process:
         *
         * =======================================================
         * Initial State (after picking head):
         * =======================================================
         *
         *    Result:  1
         *             ^
         *         head,current
         *
         *    Left:    5 <-> 9          Right:  2 <-> 4 <-> 6
         *             ^                        ^
         *           left                     right
         *
         * =======================================================
         * Step 1: Compare left(5) vs right(2) -> 2 < 5 -> link right
         * =======================================================
         *
         *    current.Next = right      ->  1 -> 2
         *    right.Prev = current      ->  1 <-> 2
         *    current = current.Next    ->  current moves to 2
         *    right = right.Next        ->  right moves to 4
         *
         *    Result:  1 <-> 2
         *             ^     ^
         *          head  current
         *
         *    Left:    5 <-> 9          Right:  4 <-> 6
         *             ^                        ^
         *           left                     right
         *
         * =======================================================
         * Pointers Summary:
         * ---------------------------------------------------
         *    head    -> First node in result (FIXED)
         *    current -> Last added node (MOVES)
         *    left    -> Current node in left list (MOVES)
         *    right   -> Current node in right list (MOVES)
         */
        private static Node Merge(Node left, Node right)
        {
            // Pick the smaller head as the result head
            Node head;
            Node current;

            if (left.Data.CompareTo(right.Data) < 0)
            {
                head = left;
                left = left.Next;
            }
            else
            {
                head = right;
                right = right.Next;
            }
            current = head;

            // Compare and link
            while (left != null && right != null)
            {
                if (left.Data.CompareTo(right.Data) < 0)
                {
                    current.Next = left;
                    left.Previous = current;
                    current = current.Next;
                    left = left.Next;
                }
                else
                {
                    current.Next = right;
                    right.Previous = current;
                    current = current.Next;
                    right = right.Next;
                }
            }

            // Link any remaining elements
            if (left != null)
            {
                current.Next = left;
                left.Previous = current;
            }
            if (right != null)
            {
                current.Next = right;
                right.Previous = current;
            }

            return head;
        }
        #endregion




        //===============================================
        //              Insertion Sort
        //===============================================
        #region Insertion Sort
        /*
          Insertion Sort steps on a Doubly LinkedList:

          1. Pick the current element:
             - Start from the second node: current = Head.Next
             - The first node is considered "sorted" by default

          2. Compare current with the previous node:
             - Use a pointer j = current.Previous
             - Compare j.Data with current.Data

          3. If current is smaller than the previous:
             - Swap data between j and j.Next
             - Step backward: j = j.Previous
             - Repeat until a smaller element is reached or the head is reached

          4. If current is greater or we reached the head:
             - Leave current in place (it goes right after the smaller element)

          5. Move to the next element:
             - current = current.Next
             - Repeat for all nodes

          Notes:
             - We swap the Data inside Nodes (not the Nodes themselves)
             - This keeps the list sorted incrementally, like array-based Insertion Sort
        */

        public static void InsertionSort(DoubleLinkedList list)
        {
            Node head = list.GetHead();
            if (head == null) return; // empty list, exit

            Node current = head.Next; // start from the second node

            while (current != null)
            {
                var key = current.Data; // pick the current element
                Node j = current.Previous;

                // Compare current with previous nodes and shift as needed
                while (j != null && j.Data.CompareTo(key) > 0)
                {
                    j.Next.SwapData(j); // swap data instead of reassigning
                    j = j.Previous;     // step backward
                }

                current = current.Next; // move to next
            }
        }
        #endregion




        //===============================================
        //                 Quick Sort
        //===============================================
        #region Quick Sort
        public static Node QuickSort(Node head)
        {
            // 0 or 1 element -> already sorted
            if (head == null || head.Next == null)
                return head;

            // Heads/tails for 3 sub-lists
            Node lessHead = null;
            Node lessTail = null;

            Node equalHead = null;
            Node equalTail = null;

            Node greaterHead = null;
            Node greaterTail = null;

            // Pivot = first element
            Node pivot = head;


            Node current = head;
            while (current != null)
            {
                // Save next before disconnecting the current node
                Node next = current.Next;

                // Disconnect node from original list
                current.Previous = null;
                current.Next = null;


                if (current.Data.CompareTo(pivot.Data) < 0)
                {
                    if (lessHead == null)
                    {
                        lessHead = current;
                        lessTail = current;
                    }
                    else
                    {
                        lessTail.Next = current;
                        current.Previous = lessTail;
                        lessTail = current;
                    }
                }
                else if (current.Data.CompareTo(pivot.Data) > 0)
                {
                    if (greaterHead == null)
                    {
                        greaterHead = current;
                        greaterTail = current;
                    }
                    else
                    {
                        greaterTail.Next = current;
                        current.Previous = greaterTail;
                        greaterTail = current;
                    }
                }
                else
                {
                    if (equalHead == null)
                    {
                        equalHead = current;
                        equalTail = current;
                    }
                    else
                    {
                        equalTail.Next = current;
                        current.Previous = equalTail;
                        equalTail = current;
                    }
                }

                current = next;
            }


            // Recursively sort the less and greater partitions
            lessHead = QuickSort(lessHead);
            greaterHead = QuickSort(greaterHead);


            // Find new tails after sorting
            if (lessHead != null)
            {
                lessTail = lessHead;
                while (lessTail.Next != null)
                {
                    lessTail = lessTail.Next;
                }
            }

            if (greaterHead != null)
            {
                greaterTail = greaterHead;
                while (greaterTail.Next != null)
                {
                    greaterTail = greaterTail.Next;
                }
            }

            // Connect the 3 lists: Less <-> Equal <-> Greater
            if (lessTail != null)
            {
                lessTail.Next = equalHead;
                equalHead.Previous = lessTail;
            }

            if (greaterTail != null)
            {
                equalTail.Next = greaterHead;
                greaterHead.Previous = equalTail;
            }


            // Return the head of the combined list
            if (lessHead != null)
                return lessHead;
            else
                return equalHead;
        }
        #endregion
    }
}
