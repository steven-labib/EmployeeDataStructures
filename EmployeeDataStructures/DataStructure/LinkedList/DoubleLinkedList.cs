using EmployeeDataStructures.DataStructure.LinkedList;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Text;

namespace EmployeeDataStructures.DataStructure
{
    public class DoubleLinkedList
    {
        protected Node? Head { get; set; }
        protected Node? Tail { get; set; }
        public DoubleLinkedList()
        {
            Head = Tail = null;
        }


        #region IsEmpty / helper for Stack
        public bool IsEmpty()
        {
            if (Head == null)
                return true;
            return false;
        }
        #endregion




        #region GetFirst / helper for Stack
        public Employee? GetFirst()
        {
            if (IsEmpty())
                return null;
            return Head.Data;
        }
        #endregion





        #region GetHead / helper for Sort
        public Node? GetHead()
        {
            return Head;
        }
        #endregion




        #region Find
        /*
         [ID:1] <-> [ID:3] <-> [ID:6] <-> [ID:9]

         current = Head (ID:1)
         ID:1 == 6? No  -> current = current.Next
         ID:3 == 6? No  -> current = current.Next
         ID:6 == 6? Yes -> return current
         */

        private Node? find(int id)
        {
            var current = Head;
            while (current != null)
            {
                if (current.Data.ID == id)
                {
                    return current;
                }
                else
                {
                    current = current.Next;
                }
            }
            return null;
        }
        #endregion




        #region Display
        /*
            - Display
            current = head
            while current != null
                print current.data
                current = current.next
        */

        public virtual void Display()
        {
            Node? current = Head;
            while (current != null)
            {
                Console.WriteLine(current.Data);
                current = current.Next;
            }
            Console.WriteLine();
        }

        #endregion





        #region Search
        /*
         - Search
            current = head
            check current = null ??
                check current.data = data
                    return true
                current = current.next
        */

        // Q: why do we use 2 functions?
        // A: to follow the Single Responsibility Principle
        public bool Search(int id)
        {
            var node = find(id);
            if (node != null)
                return true;
            return false;
        }
        #endregion





        #region Delete
        /*
         - Delete
        FindNode
            - one element
                head = tail = null
            - not exist
            - tail
                tail = tail.previous
                tail.next = null
            - head
                head = head.next
                head.previous = null
            - between 2 elements
                node.next.previous = node.previous
                node.previous.next = node.next
         */


        public bool Delete(int id)
        {
            var Node = find(id);
            if (Node != null)
            {
                DeleteNode(Node);
                return true;
            }
            else
                return false;
        }


        private void DeleteNode(Node node)
        {
            // one element
            if (Head == Tail && Head != null)
            {
                Head = Tail = null;
            }
            // head
            else if (node == Head)
            {
                Head.Next.Previous = null;
                Head = Head.Next;
                node.Next = null;
            }
            // tail
            else if (node == Tail)
            {
                Tail.Previous.Next = null;
                Tail = Tail.Previous;
                node.Previous = null;
            }
            // between 2 elements
            else
            {
                node.Next.Previous = node.Previous;
                node.Previous.Next = node.Next;
                node.Next = null;
                node.Previous = null;
            }
        }


        #endregion





        #region AddFirst
        public void AddFirst(Employee newData)
        {
            var newNode = new Node(newData);

            if (Head == null)
            {
                Head = Tail = newNode;
            }
            else
            {
                newNode.Next = Head;
                Head.Previous = newNode;
                Head = newNode;
            }
        }
        #endregion




        #region AddLast / Insert
        /*
         - add / insert
            newNode = new Node(data)  --> create newNode
            check empty??
                head = tail = newNode
            check notEmpty??
                tail.next = newNode
                newNode.previous = tail
                tail = newNode
         */
        public void AddLast(Employee data)
        {
            var newNode = new Node(data);

            if (Head == null)
            {
                Head = Tail = newNode;
            }
            else
            {
                Tail.Next = newNode;
                newNode.Previous = Tail;
                Tail = newNode;
            }
        }
        #endregion




        #region AddAfter
        /*
        Steps:
        check if node exists => find(6)
        node exists?
            create new node
                is tail
                    insertAtLast new node
                is head || between
                    newNode.next = exist.next
                    newNode.prev = exist
                    newNode.next.prev = newNode
                    newNode.prev.next = newNode
         */

        public void AddAfter(int existingId, Employee newData)
        {
            var existNode = find(existingId);

            if (existNode == null)
                return;


            var newNode = new Node(newData);

            if (existNode == Tail)
            {
                AddLast(newData);
            }
            else
            {
                newNode.Next = existNode.Next;
                newNode.Previous = existNode;
                existNode.Next.Previous = newNode;
                existNode.Next = newNode;
            }
        }
        #endregion




        #region RemoveFirst
        public virtual void RemoveFirst()
        {
            if (IsEmpty())
                return;

            DeleteNode(Head);
        }
        #endregion




        #region RemoveLast
        public void RemoveLast()
        {
            if (Tail == null)
                return;

            DeleteNode(Tail);
        }
        #endregion




        #region Count
        /*
        [ID:1] <-> [ID:3] <-> [ID:6] <-> [ID:9]

        current = Head
        count = 0

        current = ID:1 -> count = 1
        current = ID:3 -> count = 2
        current = ID:6 -> count = 3
        current = ID:9 -> count = 4
        current = null -> stop

        return count
        */


        public int Count()
        {
            Node? current = Head;

            var count = 0;
            while (current != null)
            {
                count++;

                current = current.Next;
            }
            return count;
        }
        #endregion




        #region GetDataByIndex
        public Employee? GetDataByIndex(int index)
        {
            Node? current = Head;
            int i = 0;

            while (current != null)
            {
                if (i == index)
                    return current.Data;

                current = current.Next;
                i++;
            }
            return null;
        }
        #endregion
    }
}
