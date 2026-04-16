using EmployeeDataStructures.DataStructure.LinkedList;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace EmployeeDataStructures.DataStructure
{
    public class CircularLinkedList : DoubleLinkedList
    {
        public CircularLinkedList()
        {
            Head = Tail = null;
        }

        public void InsertAtLast(Employee data)
        {
            var newNode = new Node(data);

            if (Head == null)
            {
                Head = Tail = newNode;
                Head.Next = Head;
                Head.Previous = Head;
            }
            else
            {
                Tail.Next = newNode;
                newNode.Previous = Tail;
                Tail = newNode;
                Tail.Next = Head;
                Head.Previous = Tail;
            }
        }


        public override void RemoveFirst()
        {
            if (IsEmpty())
            {
                return;
            }
            else if (Head == Tail)
            {
                Head = Tail = null;
                return;
            }
            else
            {
                Head = Head.Next;
                Head.Previous = Tail;
                Tail.Next = Head;
            }
        }



        // Q: Why is do-while required here?
        // A: Because in a circular list, current never becomes null.
        //    A regular while loop would skip the head on the first check.
        //    do-while processes head first, then stops when we come back to it.
        public override void Display()
        {
            if (IsEmpty()) return;

            Node? current = Head;
            do
            {
                Console.WriteLine(current.Data);
                current = current.Next;
            } while (current != Head);

            Console.WriteLine();
        }
    }
}
